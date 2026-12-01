using System.Text.Json;
using SimplifAiWeb.Models;

namespace SimplifAiWeb.Services;

public interface ISubmissionStore
{
    Task SaveContactAsync(StoredContactSubmission submission, CancellationToken ct = default);
    Task SaveNewsletterAsync(StoredNewsletterSubscriber subscriber, CancellationToken ct = default);
}

public sealed class JsonSubmissionStore : ISubmissionStore
{
    private readonly string _dataDir;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public JsonSubmissionStore(IWebHostEnvironment env)
    {
        _dataDir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(_dataDir);
    }

    public async Task SaveContactAsync(StoredContactSubmission submission, CancellationToken ct = default)
    {
        var path = Path.Combine(_dataDir, "contact_submissions.json");
        await AppendItemAsync(path, submission, ct);
    }

    public async Task SaveNewsletterAsync(StoredNewsletterSubscriber subscriber, CancellationToken ct = default)
    {
        var path = Path.Combine(_dataDir, "newsletter_subscribers.json");
        await AppendItemAsync(path, subscriber, ct);
    }

    private async Task AppendItemAsync<T>(string filePath, T item, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            List<T> items = new();
            if (File.Exists(filePath))
            {
                var existing = await File.ReadAllTextAsync(filePath, ct);
                if (!string.IsNullOrWhiteSpace(existing))
                {
                    items = JsonSerializer.Deserialize<List<T>>(existing) ?? new List<T>();
                }
            }

            items.Add(item);
            var json = JsonSerializer.Serialize(items, JsonOptions);
            await File.WriteAllTextAsync(filePath, json, ct);
        }
        finally
        {
            _lock.Release();
        }
    }
}
