using System.Text.Json;
using System.Text.RegularExpressions;
using SimplifAiWeb.Models;

namespace SimplifAiWeb.Services;

public interface ICareerStore
{
    Task<List<JobOffer>> GetJobsAsync(bool activeOnly = false, CancellationToken ct = default);
    Task<JobOffer?> GetJobByIdAsync(string id, CancellationToken ct = default);
    Task<JobOffer> SaveJobAsync(JobUpsertRequest request, CancellationToken ct = default);
    Task<JobOffer?> ToggleJobActiveAsync(string id, CancellationToken ct = default);
    Task<bool> DeleteJobAsync(string id, CancellationToken ct = default);

    Task<List<JobApplication>> GetApplicationsAsync(CancellationToken ct = default);
    Task<JobApplication?> GetApplicationByIdAsync(string id, CancellationToken ct = default);
    Task<JobApplication> SaveApplicationAsync(CareerApplyRequest request, CancellationToken ct = default);
    Task<JobApplication?> UpdateApplicationStatusAsync(string id, string status, CancellationToken ct = default);
    Task<bool> DeleteApplicationAsync(string id, CancellationToken ct = default);
    string? GetCvFilePath(JobApplication application);
}

public sealed class JsonCareerStore : ICareerStore
{
    private readonly string _dataDir;
    private readonly string _uploadsDir;
    private readonly string _jobsPath;
    private readonly string _appsPath;
    private readonly SemaphoreSlim _jobsLock = new(1, 1);
    private readonly SemaphoreSlim _appsLock = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "New", "In Review", "Shortlisted", "Rejected"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx"
    };

    public JsonCareerStore(IWebHostEnvironment env)
    {
        _dataDir = Path.Combine(env.ContentRootPath, "App_Data");
        _uploadsDir = Path.Combine(_dataDir, "uploads");
        _jobsPath = Path.Combine(_dataDir, "jobs.json");
        _appsPath = Path.Combine(_dataDir, "applications.json");

        Directory.CreateDirectory(_dataDir);
        Directory.CreateDirectory(_uploadsDir);
        EnsureSeedJobs();
    }

    private void EnsureSeedJobs()
    {
        if (File.Exists(_jobsPath))
        {
            var existing = File.ReadAllText(_jobsPath);
            if (!string.IsNullOrWhiteSpace(existing))
            {
                return;
            }
        }

        var seeded = BuildDefaultJobs();
        File.WriteAllText(_jobsPath, JsonSerializer.Serialize(seeded, JsonOptions));
    }

    public async Task<List<JobOffer>> GetJobsAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        await _jobsLock.WaitAsync(ct);
        try
        {
            var jobs = await ReadJobsUnlockedAsync(ct);
            var ordered = jobs
                .OrderBy(j => j.DisplayOrder)
                .ThenByDescending(j => j.CreatedAtUtc);

            return activeOnly
                ? ordered.Where(j => j.IsActive).ToList()
                : ordered.ToList();
        }
        finally
        {
            _jobsLock.Release();
        }
    }

    public async Task<JobOffer?> GetJobByIdAsync(string id, CancellationToken ct = default)
    {
        await _jobsLock.WaitAsync(ct);
        try
        {
            var jobs = await ReadJobsUnlockedAsync(ct);
            return jobs.FirstOrDefault(j => j.Id == id);
        }
        finally
        {
            _jobsLock.Release();
        }
    }

    public async Task<JobOffer> SaveJobAsync(JobUpsertRequest request, CancellationToken ct = default)
    {
        await _jobsLock.WaitAsync(ct);
        try
        {
            var jobs = await ReadJobsUnlockedAsync(ct);
            var now = DateTimeOffset.UtcNow;

            var cleanSections = (request.Sections ?? new List<JobSection>())
                .Where(s => !string.IsNullOrWhiteSpace(s.Title))
                .Select(s => new JobSection
                {
                    Title = s.Title.Trim(),
                    Items = (s.Items ?? new List<string>())
                        .Select(i => i.Trim())
                        .Where(i => !string.IsNullOrWhiteSpace(i))
                        .ToList()
                })
                .Where(s => s.Items.Count > 0)
                .ToList();

            var cleanQuestions = (request.Questions ?? new List<JobQuestion>())
                .Where(q => !string.IsNullOrWhiteSpace(q.Label))
                .Select((q, idx) => new JobQuestion
                {
                    Name = string.IsNullOrWhiteSpace(q.Name) ? $"custom_q_{idx + 1}" : SanitizeSlug(q.Name),
                    Label = q.Label.Trim(),
                    Type = NormalizeQuestionType(q.Type),
                    Required = q.Required,
                    Placeholder = string.IsNullOrWhiteSpace(q.Placeholder) ? null : q.Placeholder.Trim(),
                    Options = (q.Options ?? new List<string>())
                        .Select(o => o.Trim())
                        .Where(o => !string.IsNullOrWhiteSpace(o))
                        .ToList()
                })
                .ToList();

            JobOffer? existing = string.IsNullOrWhiteSpace(request.Id)
                ? null
                : jobs.FirstOrDefault(j => j.Id == request.Id);

            if (existing is not null)
            {
                existing.Title = request.Title.Trim();
                existing.Department = request.Department.Trim();
                existing.Location = request.Location.Trim();
                existing.EmploymentType = request.EmploymentType.Trim();
                existing.Summary = request.Summary.Trim();
                existing.IsActive = request.IsActive;
                existing.DisplayOrder = request.DisplayOrder > 0 ? request.DisplayOrder : 1;
                existing.UpdatedAtUtc = now;
                existing.Sections = cleanSections;
                existing.Questions = cleanQuestions;

                await WriteJobsUnlockedAsync(jobs, ct);
                return existing;
            }

            var created = new JobOffer
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = request.Title.Trim(),
                Department = request.Department.Trim(),
                Location = request.Location.Trim(),
                EmploymentType = request.EmploymentType.Trim(),
                Summary = request.Summary.Trim(),
                IsActive = request.IsActive,
                DisplayOrder = request.DisplayOrder > 0 ? request.DisplayOrder : (jobs.Count + 1),
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                Sections = cleanSections,
                Questions = cleanQuestions
            };

            jobs.Add(created);
            await WriteJobsUnlockedAsync(jobs, ct);
            return created;
        }
        finally
        {
            _jobsLock.Release();
        }
    }

    public async Task<JobOffer?> ToggleJobActiveAsync(string id, CancellationToken ct = default)
    {
        await _jobsLock.WaitAsync(ct);
        try
        {
            var jobs = await ReadJobsUnlockedAsync(ct);
            var job = jobs.FirstOrDefault(j => j.Id == id);
            if (job is null) return null;

            job.IsActive = !job.IsActive;
            job.UpdatedAtUtc = DateTimeOffset.UtcNow;
            await WriteJobsUnlockedAsync(jobs, ct);
            return job;
        }
        finally
        {
            _jobsLock.Release();
        }
    }

    public async Task<bool> DeleteJobAsync(string id, CancellationToken ct = default)
    {
        await _jobsLock.WaitAsync(ct);
        try
        {
            var jobs = await ReadJobsUnlockedAsync(ct);
            var removed = jobs.RemoveAll(j => j.Id == id) > 0;
            if (removed)
            {
                await WriteJobsUnlockedAsync(jobs, ct);
            }
            return removed;
        }
        finally
        {
            _jobsLock.Release();
        }
    }

    public async Task<List<JobApplication>> GetApplicationsAsync(CancellationToken ct = default)
    {
        await _appsLock.WaitAsync(ct);
        try
        {
            var apps = await ReadAppsUnlockedAsync(ct);
            return apps.OrderByDescending(a => a.SubmittedAtUtc).ToList();
        }
        finally
        {
            _appsLock.Release();
        }
    }

    public async Task<JobApplication?> GetApplicationByIdAsync(string id, CancellationToken ct = default)
    {
        await _appsLock.WaitAsync(ct);
        try
        {
            var apps = await ReadAppsUnlockedAsync(ct);
            return apps.FirstOrDefault(a => a.Id == id);
        }
        finally
        {
            _appsLock.Release();
        }
    }

    public async Task<JobApplication> SaveApplicationAsync(CareerApplyRequest request, CancellationToken ct = default)
    {
        await _appsLock.WaitAsync(ct);
        try
        {
            var apps = await ReadAppsUnlockedAsync(ct);
            var id = Guid.NewGuid().ToString("N");
            var f = request.Fields ?? new Dictionary<string, string>();

            string GetField(string key) => f.TryGetValue(key, out var val) ? (val ?? string.Empty).Trim() : string.Empty;

            var salaryAmt = GetField("salary_amount");
            var salaryCur = GetField("salary_currency");
            var salaryBasis = GetField("salary_basis");
            var expectedSalary = string.IsNullOrWhiteSpace(salaryAmt)
                ? string.Empty
                : $"{salaryAmt} {salaryCur} {salaryBasis}".Trim();

            string cvFileName = string.Empty;
            string cvStoredName = string.Empty;
            string cvContentType = "application/octet-stream";
            long cvSize = 0;

            if (request.Cv is not null && !string.IsNullOrWhiteSpace(request.Cv.Base64) && !string.IsNullOrWhiteSpace(request.Cv.Name))
            {
                var originalName = Path.GetFileName(request.Cv.Name.Trim());
                var ext = Path.GetExtension(originalName).ToLowerInvariant();
                if (AllowedExtensions.Contains(ext))
                {
                    try
                    {
                        var bytes = Convert.FromBase64String(request.Cv.Base64);
                        if (bytes.Length > 0 && bytes.Length <= 6 * 1024 * 1024)
                        {
                            var safeBase = Regex.Replace(Path.GetFileNameWithoutExtension(originalName), @"[^a-zA-Z0-9_\-\.]", "_");
                            if (string.IsNullOrWhiteSpace(safeBase)) safeBase = "cv";
                            if (safeBase.Length > 60) safeBase = safeBase[..60];

                            cvFileName = originalName;
                            cvStoredName = $"{id}_{safeBase}{ext}";
                            cvContentType = string.IsNullOrWhiteSpace(request.Cv.Type) ? "application/octet-stream" : request.Cv.Type;
                            cvSize = bytes.Length;

                            var fullPath = Path.Combine(_uploadsDir, cvStoredName);
                            await File.WriteAllBytesAsync(fullPath, bytes, ct);
                        }
                    }
                    catch
                    {
                        // Ignore malformed base64; still persist application metadata
                    }
                }
            }

            var submittedAt = DateTimeOffset.TryParse(request.SubmittedAt, out var parsed)
                ? parsed.ToUniversalTime()
                : DateTimeOffset.UtcNow;

            var record = new JobApplication
            {
                Id = id,
                SubmittedAtUtc = submittedAt,
                FullName = GetField("name"),
                Email = GetField("email"),
                Phone = GetField("phone"),
                City = GetField("city"),
                Position = GetField("position"),
                EmploymentTypes = GetField("employment_types"),
                WorkModes = GetField("work_modes"),
                ExpectedSalary = expectedSalary,
                StartDate = GetField("start_date"),
                ExperienceYears = GetField("experience_years"),
                CurrentRole = GetField("current_role"),
                Projects = GetField("projects"),
                Links = GetField("links"),
                Source = GetField("source"),
                Message = GetField("message"),
                Summary = request.Summary ?? string.Empty,
                Answers = request.Answers ?? new List<JobApplicationAnswer>(),
                CvFileName = cvFileName,
                CvStoredFileName = cvStoredName,
                CvContentType = cvContentType,
                CvSizeBytes = cvSize,
                DriveSynced = request.DriveSynced,
                Status = "New"
            };

            apps.Add(record);
            await WriteAppsUnlockedAsync(apps, ct);
            return record;
        }
        finally
        {
            _appsLock.Release();
        }
    }

    public async Task<JobApplication?> UpdateApplicationStatusAsync(string id, string status, CancellationToken ct = default)
    {
        if (!AllowedStatuses.Contains(status)) return null;
        var canonical = AllowedStatuses.First(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));

        await _appsLock.WaitAsync(ct);
        try
        {
            var apps = await ReadAppsUnlockedAsync(ct);
            var app = apps.FirstOrDefault(a => a.Id == id);
            if (app is null) return null;

            app.Status = canonical;
            await WriteAppsUnlockedAsync(apps, ct);
            return app;
        }
        finally
        {
            _appsLock.Release();
        }
    }

    public async Task<bool> DeleteApplicationAsync(string id, CancellationToken ct = default)
    {
        await _appsLock.WaitAsync(ct);
        try
        {
            var apps = await ReadAppsUnlockedAsync(ct);
            var target = apps.FirstOrDefault(a => a.Id == id);
            if (target is null) return false;

            if (!string.IsNullOrWhiteSpace(target.CvStoredFileName))
            {
                var path = Path.Combine(_uploadsDir, Path.GetFileName(target.CvStoredFileName));
                if (File.Exists(path))
                {
                    try { File.Delete(path); } catch { }
                }
            }

            apps.Remove(target);
            await WriteAppsUnlockedAsync(apps, ct);
            return true;
        }
        finally
        {
            _appsLock.Release();
        }
    }

    public string? GetCvFilePath(JobApplication application)
    {
        if (string.IsNullOrWhiteSpace(application.CvStoredFileName)) return null;
        var safe = Path.GetFileName(application.CvStoredFileName);
        var full = Path.Combine(_uploadsDir, safe);
        return File.Exists(full) ? full : null;
    }

    private async Task<List<JobOffer>> ReadJobsUnlockedAsync(CancellationToken ct)
    {
        if (!File.Exists(_jobsPath)) return BuildDefaultJobs();
        var raw = await File.ReadAllTextAsync(_jobsPath, ct);
        if (string.IsNullOrWhiteSpace(raw)) return BuildDefaultJobs();
        return JsonSerializer.Deserialize<List<JobOffer>>(raw, JsonOptions) ?? new List<JobOffer>();
    }

    private Task WriteJobsUnlockedAsync(List<JobOffer> jobs, CancellationToken ct)
        => File.WriteAllTextAsync(_jobsPath, JsonSerializer.Serialize(jobs, JsonOptions), ct);

    private async Task<List<JobApplication>> ReadAppsUnlockedAsync(CancellationToken ct)
    {
        if (!File.Exists(_appsPath)) return new List<JobApplication>();
        var raw = await File.ReadAllTextAsync(_appsPath, ct);
        if (string.IsNullOrWhiteSpace(raw)) return new List<JobApplication>();
        return JsonSerializer.Deserialize<List<JobApplication>>(raw, JsonOptions) ?? new List<JobApplication>();
    }

    private Task WriteAppsUnlockedAsync(List<JobApplication> apps, CancellationToken ct)
        => File.WriteAllTextAsync(_appsPath, JsonSerializer.Serialize(apps, JsonOptions), ct);

    private static string SanitizeSlug(string input)
    {
        var slug = Regex.Replace(input.Trim().ToLowerInvariant(), @"[^a-z0-9_]+", "_").Trim('_');
        return string.IsNullOrWhiteSpace(slug) ? "question" : slug;
    }

    private static string NormalizeQuestionType(string? type) => (type ?? "text").Trim().ToLowerInvariant() switch
    {
        "textarea" => "textarea",
        "select" => "select",
        "checkbox" => "checkbox",
        _ => "text"
    };

    private static List<JobOffer> BuildDefaultJobs()
    {
        var generalReq = new JobSection
        {
            Title = "General requirements",
            Items = new()
            {
                "Minimum 5 years of relevant professional experience, with proven hands-on Odoo Enterprise implementation experience",
                "Strong techno-functional capabilities: business process analysis, solution design, system configuration, customization and integration",
                "Ability to translate complex business requirements into practical, scalable ERP solutions",
                "Familiarity with Odoo Enterprise, Odoo.sh, APIs and AI-enabled automation is highly desirable",
                "Strong communication, problem-solving and client-facing consulting skills"
            }
        };

        var qOdooYears = new JobQuestion
        {
            Name = "odoo_years",
            Label = "Years of hands-on Odoo implementation experience",
            Type = "select",
            Required = true,
            Options = new() { "Less than 1 year", "1 to 3 years", "3 to 5 years", "5 to 8 years", "8+ years" }
        };

        var qOdooVersions = new JobQuestion
        {
            Name = "odoo_versions",
            Label = "Odoo versions and editions you have worked with",
            Type = "text",
            Required = true,
            Placeholder = "e.g. 16, 17, 18, Enterprise, Odoo.sh"
        };

        var qAiLevel = new JobQuestion
        {
            Name = "ai_level",
            Label = "Experience with APIs and AI-enabled automation (n8n, LLMs, RPA)",
            Type = "select",
            Required = false,
            Options = new() { "None yet", "Basic", "Hands-on in projects", "Advanced" }
        };

        return new()
        {
            new JobOffer
            {
                Id = "odoo-financial-accounting-consultant",
                Title = "Odoo Financial & Accounting Consultant",
                Department = "Senior Techno-Functional",
                Location = "Cairo, Egypt",
                EmploymentType = "Full-time / Part-time / Project-based",
                Summary = "Lead Odoo financial implementations for enterprise clients in Egypt, from accounting localization to e-invoicing and reporting.",
                IsActive = true,
                DisplayOrder = 1,
                Sections = new()
                {
                    new JobSection
                    {
                        Title = "Required expertise",
                        Items = new()
                        {
                            "Odoo Enterprise Financials and Egyptian accounting localization",
                            "Egyptian Tax Authority (ETA) e-invoicing integration, VAT, withholding taxes and statutory requirements",
                            "Financial controlling, budgeting, cost centers and project profitability",
                            "Accounts payable, accounts receivable, fixed assets and cash management",
                            "Month-end and year-end closing, financial statement generation and reconciliation",
                            "Financial dashboards, management reporting and KPIs"
                        }
                    },
                    generalReq
                },
                Questions = new()
                {
                    qOdooYears,
                    qOdooVersions,
                    new JobQuestion { Name = "eta_einvoicing", Label = "Have you implemented ETA e-invoicing in Odoo?", Type = "select", Required = true, Options = new() { "Yes, live in production", "Yes, tested only", "No" } },
                    new JobQuestion { Name = "finance_projects", Label = "Odoo finance implementations you led or took part in", Type = "select", Required = true, Options = new() { "0", "1 to 2", "3 to 5", "More than 5" } },
                    new JobQuestion { Name = "finance_background", Label = "Accounting background or certifications", Type = "text", Required = false, Placeholder = "e.g. B.Com Accounting, ACCA, CMA" },
                    new JobQuestion { Name = "finance_case", Label = "Describe one finance implementation you delivered: the challenge and your role", Type = "textarea", Required = true },
                    qAiLevel
                }
            },
            new JobOffer
            {
                Id = "odoo-facility-management-consultant",
                Title = "Odoo Facility Management & Maintenance Consultant",
                Department = "Senior Techno-Functional",
                Location = "Cairo, Egypt",
                EmploymentType = "Full-time / Part-time / Project-based",
                Summary = "Design and implement Odoo for facility management, real estate and maintenance operations.",
                IsActive = true,
                DisplayOrder = 2,
                Sections = new()
                {
                    new JobSection
                    {
                        Title = "Required expertise",
                        Items = new()
                        {
                            "Facility management, real estate and property management business processes",
                            "Preventive and corrective maintenance, work orders and asset lifecycle management",
                            "Procurement, contracting, subcontractor management and progress billing (المستخلصات)",
                            "Fleet management, equipment maintenance, spare parts and operational cost control",
                            "Operational dashboards, service-level agreements (SLAs) and performance KPIs"
                        }
                    },
                    generalReq
                },
                Questions = new()
                {
                    qOdooYears,
                    qOdooVersions,
                    new JobQuestion
                    {
                        Name = "fm_modules",
                        Label = "Which of these have you implemented in Odoo?",
                        Type = "checkbox",
                        Required = true,
                        Options = new()
                        {
                            "Maintenance (preventive and corrective)",
                            "Work orders and assets",
                            "Purchase and procurement",
                            "Subcontractors and progress billing",
                            "Fleet",
                            "Helpdesk and SLAs",
                            "Dashboards and KPIs",
                            "Real estate / property management"
                        }
                    },
                    new JobQuestion { Name = "fm_case", Label = "Describe a facility, real estate or maintenance project you worked on and your role", Type = "textarea", Required = true },
                    qAiLevel
                }
            },
            new JobOffer
            {
                Id = "junior-odoo-ai-automation",
                Title = "Fresh Graduate: Junior Odoo & AI Automation",
                Department = "Engineering",
                Location = "Cairo, Egypt",
                EmploymentType = "Part-time / Project-based",
                Summary = "Start your career on real Odoo and AI automation projects, working alongside our senior consultants and engineers.",
                IsActive = true,
                DisplayOrder = 3,
                Sections = new()
                {
                    new JobSection
                    {
                        Title = "What you'll do",
                        Items = new()
                        {
                            "Assist with Odoo configuration, testing and documentation",
                            "Support the team on automation workflows and integrations",
                            "Learn on live client projects with guidance from senior team members"
                        }
                    },
                    new JobSection
                    {
                        Title = "What we're looking for",
                        Items = new()
                        {
                            "Fresh graduate or final-year student (engineering, computer science, information systems or accounting)",
                            "Interest in ERP, Odoo or AI automation; basic Python or Odoo knowledge is a plus",
                            "Good English, eager to learn and available for part-time or project-based work"
                        }
                    }
                },
                Questions = new()
                {
                    new JobQuestion { Name = "university", Label = "University and major", Type = "text", Required = true, Placeholder = "e.g. Mansoura University, Communications Engineering" },
                    new JobQuestion { Name = "grad_year", Label = "Graduation year (or expected)", Type = "select", Required = true, Options = new() { "2027 or later", "2026", "2025", "2024", "Earlier" } },
                    new JobQuestion
                    {
                        Name = "skills",
                        Label = "What do you already know?",
                        Type = "checkbox",
                        Required = false,
                        Options = new() { "Python", "SQL / PostgreSQL", "Odoo", "JavaScript", "n8n or workflow automation", "LLM APIs and AI agents", "Accounting", "Git" }
                    },
                    new JobQuestion { Name = "interest", Label = "Which area interests you most?", Type = "select", Required = true, Options = new() { "Odoo development", "Odoo functional / ERP consulting", "AI automation", "Not sure yet" } },
                    new JobQuestion { Name = "weekly_hours", Label = "Hours per week you can commit", Type = "select", Required = true, Options = new() { "Up to 10", "10 to 20", "20 to 30", "30 or more" } }
                }
            }
        };
    }
}
