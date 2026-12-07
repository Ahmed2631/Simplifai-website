using SimplifAiWeb.Models;

namespace SimplifAiWeb.Services;

public interface ISiteContentService
{
    SiteContent GetContent(string lang);
}

public sealed class SiteContentService : ISiteContentService
{
    private static readonly List<SocialLink> SharedSocials = new()
    {
        new SocialLink(
            "linkedin",
            "LinkedIn",
            "https://www.linkedin.com/company/simplifai-it/"
           // "https://www.linkedin.com/company/146660294/?lipi=urn%3Ali%3Apage%3Ad_flagship3_profile_view_base%3BX3gWceJGQNaq4jpLbKCl%2BQ%3D%3D"
        ),
        new SocialLink(
            "facebook",
            "Facebook",
            "https://www.facebook.com/profile.php?id=61593355513300&mibextid=wwXIfr&rdid=WblxEhmnDWfA3aZ3&share_url=https%3A%2F%2Fwww.facebook.com%2Fshare%2F1CBMwfQJ15%2F%3Fmibextid%3DwwXIfr%26ref%3D1"
        ),
        new SocialLink(
            "instagram",
            "Instagram",
            "https://www.instagram.com/simplifaiit/"
        ),
        new SocialLink(
            "x",
            "X",
            "https://x.com/Simplifaiit"
        )
    };

    private static readonly SiteContent English = BuildEnglish();
    private static readonly SiteContent Arabic = BuildArabic();

    public SiteContent GetContent(string lang)
        => string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase) ? Arabic : English;

    private static SiteContent BuildEnglish() => new()
    {
        Lang = "en",
        CompanyName = "SimplifAi IT Corporation",
        ShortName = "SimplifAi IT",
        Tagline = "Strategy • Architecture • AI • Automation • Transformation",
        Slogan = "Simplify Your Digital Future.",
        Headline = "Building Smarter Businesses Through Intelligent Technology",
        CeoName = "Tarek Elguindy",
        CeoTitle = "Chief Executive Officer",
        Address = "Building 1, Lotus 2, North 90, New Cairo, Cairo 11234, Egypt",
        Hours = "Sunday – Thursday, 9:00 AM – 6:00 PM (EET)",
        Socials = SharedSocials,

        NavLinks = new()
        {
            new NavItem("home", "Home", "/"),
            new NavItem("services", "Services", "/services"),
            new NavItem("solutions", "Solutions", "/solutions"),
            new NavItem("about", "About", "/about"),
            new NavItem("careers", "Careers", "/careers"),
        },
        TalkToUs = "Talk to us",
        TalkToUsWhatsApp = "Talk to us on WhatsApp",
        SwitchLangLabel = "العربية",
        SwitchLangTarget = "ar",
        FooterDescription = "AI-driven Digital Transformation and Enterprise Solutions consultancy helping organizations simplify operations and build future-ready digital ecosystems.",
        FooterNavHeading = "Navigation",
        FooterContactHeading = "Contact",
        FooterStayUpdated = "Stay Updated",
        FooterNewsletterDesc = "Receive practical insights on ERP modernization, n8n workflows, and enterprise AI automation.",
        FooterEmailPlaceholder = "Enter your work email",
        FooterSubscribeBtn = "Subscribe",
        FooterSubscribing = "Subscribing...",
        FooterSubscribeSuccess = "Thanks for subscribing!",
        FooterSubscribeError = "Please enter a valid email address.",
        CopyrightText = "© 2026 SimplifAi IT Corporation. All rights reserved.",

        // Home
        HomeTitle = "SimplifAi IT Corporation | AI-Driven Digital Transformation & ERP Consultancy",
        HomeMetaDesc = "SimplifAi IT Corporation simplifies operations, automates workflows, and embeds practical AI with Odoo ERP, ERPNext, n8n, and enterprise architecture.",
        HomeHeroEyebrow = "AI-Driven Digital Transformation Consultancy",
        HomeHeroTitleStart = "Simplify Your ",
        HomeHeroTitleHighlight = "Digital Future.",
        HomeHeroSubtitle = "At SimplifAi IT Corporation, we believe technology should do more than support a business—it should transform it. We redesign processes, connect enterprise systems, automate repetitive work, and embed practical AI into everyday operations.",
        BookConsultation = "Book a Consultation",
        ExploreServices = "Explore Our Services",
        HomeHeroChecks = new()
        {
            "Odoo & ERPNext Specialists",
            "AI-First Operational Design",
            "Cairo & Regional Delivery"
        },
        IntegratedApproachTitle = "One Integrated Approach",
        OurPromisePill = "Our Promise",
        Methodology = new()
        {
            new("01", "Strategy", "Business goals first", "Every engagement begins with understanding your business objectives, operational bottlenecks, and target ROI before selecting technology."),
            new("02", "Architecture", "The right design", "We design resilient enterprise architectures where applications, data pipelines, security, and teams work in alignment."),
            new("03", "AI", "Part of daily work", "We embed practical Artificial Intelligence directly into everyday workflows—never isolated experiments."),
            new("04", "Automation", "Less manual effort", "We eliminate repetitive work and manual handoffs through n8n workflows, enterprise APIs, and intelligent approvals."),
            new("05", "Transformation", "Lasting value", "We deliver measurable, sustainable operational change that scales with your organization long after go-live.")
        },
        PlatformsLabel = "Enterprise Ecosystems & Automation Platforms We Architect",
        ViewCapabilities = "View full capabilities",
        Platforms = new()
        {
            new("Odoo ERP", "Primary Open-Source ERP"),
            new("ERPNext", "Agile Enterprise ERP"),
            new("n8n", "Intelligent Automation"),
            new("Oracle", "Enterprise Systems"),
            new("SAP", "Enterprise Integration"),
            new("Microsoft", "Business Technologies")
        },
        BeyondErpEyebrow = "Beyond ERP",
        BeyondErpTitle = "An ERP system alone does not transform a business.",
        BeyondErpDesc = "Unlike traditional ERP implementation companies, we don’t simply deploy software. We unite business strategy, architecture, intelligent automation, and practical AI into one connected ecosystem that produces lasting value.",
        HomeCapabilities = new()
        {
            new("Core Expertise", "ERP Implementation & Modernization", "Full-cycle Odoo ERP and ERPNext implementation, upgrades, custom modules, data migration, and enterprise consulting across Oracle, SAP, and Microsoft landscapes.", new() { "Odoo ERP & ERPNext", "Oracle, SAP & Microsoft", "Data Migration & Upgrades" }),
            new("Practical AI", "AI-First Operational Solutions", "Production-grade AI assistants, customer service automation, help desk triage, document intelligence, and executive copilots built directly into daily operations.", new() { "Document Intelligence", "Executive Copilots", "AI Help Desk & HR" }),
            new("Workflow Engine", "Intelligent Automation (n8n)", "Orchestrated automation using platforms like n8n and custom enterprise integrations to remove repetitive manual work across finance, HR, CRM, and operations.", new() { "n8n Orchestration", "Approval Pipelines", "Cross-System Sync" }),
            new("Connected Ecosystem", "Enterprise System Integration", "API-first integration architecture that eliminates data silos, connects legacy systems with modern platforms, and delivers real-time operational visibility.", new() { "REST & Webhook APIs", "Legacy Modernization", "Unified Data Flow" }),
            new("Consulting", "Business Process Optimization", "Structured business analysis and process redesign that simplify complex operations and establish clear governance before technology deployment.", new() { "Process Redesign", "Operational Clarity", "Measurable ROI" }),
            new("Long-Term Partner", "Solution Architecture & Ongoing Support", "End-to-end technical leadership from strategic blueprint through user training, change management, and dedicated post-go-live support.", new() { "Agile Delivery", "Team Enablement", "Continuous Improvement" })
        },
        HowItWorksEyebrow = "How Every Project Works",
        HowItWorksDesc = "This is more than our methodology—it is our promise. Every engagement follows a disciplined, outcome-driven path from initial blueprint to measurable business value.",
        IndustriesEyebrow = "Sector Experience",
        IndustriesTitle = "Industries We Support",
        IndustriesDesc = "Our consultants bring hands-on enterprise transformation experience across 10 core sectors, aligning technology with each industry’s operational realities and compliance needs.",
        Industries = new()
        {
            new("Government", "Public sector modernization & citizen service workflows"),
            new("Shopping Malls", "Tenant management, leasing, billing & operations"),
            new("Property Management", "Portfolio lifecycle, contracts & maintenance tracking"),
            new("Facility Management", "Preventive maintenance, SLA dispatch & asset control"),
            new("Security Services", "Workforce command, patrol operations & incident control"),
            new("Insurance", "Policy workflows, claims automation & compliance"),
            new("Financial Services", "Automated controls, reporting & document intelligence"),
            new("Manufacturing", "Production planning, inventory & supply chain ERP"),
            new("Retail", "Omnichannel POS, stock visibility & customer analytics"),
            new("Professional Services", "Project delivery, resource utilization & billing")
        },
        TestimonialQuote = "SimplifAi IT transformed our ERP system, making processes smoother and saving us countless hours every week.",
        TestimonialAuthor = "Salah Elgendy",
        TestimonialRole = "Enterprise Client",
        HomeCtaEyebrow = "Ready to Transform?",
        HomeCtaTitle = "Planning an ERP, AI, or intelligent automation initiative?",
        HomeCtaDesc = "Tell us what slows your organization down. We’ll help you design a practical roadmap focused on measurable operational value.",
        WhatsAppUs = "WhatsApp Us",
        EmailUs = "Email Us",

        // Services
        ServicesTitle = "Enterprise Solutions & Services | SimplifAi IT Corporation",
        ServicesMetaDesc = "End-to-end Odoo ERP, ERPNext, Oracle, SAP, Microsoft integration, n8n intelligent automation, and full-lifecycle enterprise consulting.",
        ServicesHeroEyebrow = "Enterprise Solutions & Consulting",
        ServicesHeroTitleStart = "Modern Enterprise Services Built for ",
        ServicesHeroTitleHighlight = "Long-Term Growth.",
        ServicesHeroSubtitle = "We partner with clients from business strategy through implementation and post-go-live support—delivering measurable operational outcomes rather than isolated software deployments.",
        ExploreAiSolutions = "Explore AI Solutions",
        PlatformExpertiseEyebrow = "Platform Expertise",
        PlatformExpertiseTitle = "Open-Source Agility Meets Enterprise-Grade Integration",
        PlatformExpertiseDesc = "Whether modernizing around open-source ERP platforms or integrating existing global enterprise suites, we architect solutions tailored to your business landscape.",
        OpenSourceBadge = "Primary Expertise",
        OpenSourceTitle = "Open Source Enterprise Applications",
        OpenSourceDesc = "Flexible, transparent, and cost-efficient open-source platforms customized around your exact business processes without vendor lock-in.",
        OpenSourcePlatforms = new()
        {
            new("Odoo ERP", "Full-suite open-source ERP implementation, localization, custom modules, and upgrades."),
            new("ERPNext", "Agile open-source ERP deployment tailored for growing multi-department enterprises."),
            new("Open Source CRM Solutions", "Flexible customer relationship management aligned to your sales and service pipelines."),
            new("Industry-Specific Open Source Applications", "Specialized vertical platforms customized for facility, property, security, and retail operations.")
        },
        EnterpriseBadge = "Enterprise Landscapes",
        EnterpriseTitle = "Enterprise Business Systems",
        EnterpriseDesc = "Consulting, integration, customization, and business solution services around leading enterprise platforms where they form part of your wider technology ecosystem.",
        EnterpriseSystems = new()
        {
            new("Oracle", "Consulting, integration, customization, and business solution services across Oracle landscapes."),
            new("SAP", "Enterprise advisory, process alignment, and seamless system integration around SAP environments."),
            new("Microsoft Business Technologies", "Dynamics, Power Platform, and enterprise ecosystem integration tailored to existing infrastructure.")
        },
        LifecycleEyebrow = "Full-Cycle Delivery",
        LifecycleTitle = "From First Analysis to Ongoing Support",
        LifecycleDesc = "Every implementation is backed by nine structured engineering and consulting disciplines designed to de-risk change and maximize adoption.",
        PhasePrefix = "PHASE",
        LifecycleServices = new()
        {
            new("01", "Business Analysis", "Deep operational discovery to align technology scope with measurable business objectives."),
            new("02", "Solution Architecture", "End-to-end blueprint defining how applications, data models, AI, and teams fit together."),
            new("03", "ERP Implementation", "Structured configuration, localization, and phased rollout around your core operations."),
            new("04", "Custom Development", "Clean, upgrade-safe bespoke engineering for capabilities standard modules do not cover."),
            new("05", "System Integration", "Reliable API and event-driven connectivity unifying ERP, CRM, portals, and third-party tools."),
            new("06", "Data Migration", "Audited extraction, cleansing, validation, and secure cutover from legacy systems."),
            new("07", "ERP Upgrades", "Controlled version migrations that preserve business continuity while unlocking modern features."),
            new("08", "User Training", "Role-based hands-on enablement so your teams adopt new systems with confidence."),
            new("09", "Ongoing Support", "Proactive post-go-live SLA support, optimization, and continuous digital evolution.")
        },
        AutomationEyebrow = "Intelligent Automation",
        AutomationTitle = "Manual Processes Slow Businesses Down.",
        AutomationDesc1 = "We use intelligent automation platforms such as n8n together with enterprise API integrations and custom workflows to eliminate repetitive work and connect your business applications end-to-end.",
        AutomationDesc2 = "The result is faster execution, greater accuracy, improved visibility, and a more efficient organization across finance, HR, CRM, and customer operations.",
        AutomationCta = "Discuss an Automation Workflow",
        AutomationPanelTitle = "11 Automation Capabilities",
        AutomationPanelPill = "Powered by n8n & APIs",
        AutomationSolutions = new()
        {
            "Workflow Automation", "Approval Processes", "ERP Automation", "CRM Automation",
            "HR & Payroll Automation", "Finance Automation", "Help Desk Automation",
            "Document Workflows", "Business Notifications", "API Integration", "Custom Business Workflows"
        },
        ServicesConsultEyebrow = "Start the Conversation",
        ServicesConsultTitle = "Not Sure Which Service Fits Your Roadmap?",
        ServicesConsultDesc = "Start with a focused architectural conversation about your operations. We’ll help you identify the highest-impact opportunities across ERP, automation, and AI.",
        ServicesConsultPoints = new()
        {
            "No one-size-fits-all templates—scoped to your KPIs",
            "Clear implementation phases, timelines, and milestones",
            "Direct access to senior ERP and AI architects"
        },

        // Solutions
        SolutionsTitle = "AI-First Solutions & Connected Ecosystems | SimplifAi IT Corporation",
        SolutionsMetaDesc = "Practical enterprise AI solutions—business assistants, document intelligence, help desk, executive copilots, and Beyond ERP digital ecosystems.",
        SolutionsHeroEyebrow = "AI-First by Design",
        SolutionsHeroTitleStart = "Practical AI Built Into ",
        SolutionsHeroTitleHighlight = "Everyday Operations.",
        SolutionsHeroSubtitle = "Artificial Intelligence is at the heart of every modern business. We design production-ready AI solutions that integrate directly with your ERP, CRM, and workflows—never standalone experiments.",
        SolutionsHeroCta1 = "Explore AI for Your Team",
        SolutionsHeroCta2 = "See ERP & Automation Services",
        AiCatalogEyebrow = "9 AI Capabilities",
        AiCatalogTitle = "Enterprise AI Solutions Across Every Department",
        AiCatalogDesc = "By embedding AI directly into core business processes, organizations improve productivity, elevate customer experience, and enable faster, better-informed decision-making.",
        AiCategories = new()
        {
            new("all", "All"),
            new("operations", "Operations"),
            new("customer", "Customer"),
            new("finance-hr", "Finance & HR"),
            new("intelligence", "Intelligence"),
            new("leadership", "Leadership")
        },
        AiSolutions = new()
        {
            new("operations", "Operations", "AI Business Assistants", "Equip teams with intelligent internal assistants that surface answers, trigger workflows, and accelerate routine operational tasks."),
            new("customer", "Customer", "AI Customer Service", "Deliver faster, consistent, round-the-clock customer responses connected directly to your CRM and order history."),
            new("operations", "Operations", "AI Help Desk", "Automatically classify, prioritize, route, and resolve recurring internal IT and facility support requests."),
            new("finance-hr", "Finance & HR", "AI Finance & Accounting", "Streamline invoice matching, expense verification, reconciliation support, and financial anomaly review."),
            new("finance-hr", "Finance & HR", "AI HR Assistants", "Answer employee policy inquiries, assist onboarding, and support HR teams with structured request handling."),
            new("intelligence", "Intelligence", "AI Document Intelligence", "Extract, validate, and structure data from contracts, invoices, forms, and operational documents automatically."),
            new("intelligence", "Intelligence", "AI Knowledge Management", "Transform scattered SOPs, policies, and manuals into a secure, instantly searchable institutional knowledge base."),
            new("leadership", "Leadership", "AI Executive Copilots", "Provide leadership with concise, real-time operational briefings, risk flags, and performance summaries."),
            new("leadership", "Leadership", "AI Analytics & Decision Support", "Turn raw ERP and operational data into actionable forecasts and clearer strategic decisions.")
        },
        EcosystemTitle = "One Connected Digital Ecosystem",
        EcosystemDesc = "Real transformation happens when business processes, people, enterprise systems, and Artificial Intelligence work together. Every SimplifAi engagement unites these eight disciplines.",
        BeyondErpPillars = new()
        {
            new("Business Strategy", "Aligning digital initiatives directly with executive KPIs and long-term growth."),
            new("Enterprise Architecture", "Scalable, future-ready blueprints connecting applications, cloud, and data."),
            new("Business Process Optimization", "Redesigning legacy workflows to eliminate friction before automating them."),
            new("Enterprise Applications", "Open-source and enterprise ERP/CRM platforms configured around your operations."),
            new("Artificial Intelligence", "Domain-tuned assistants, copilots, and document intelligence embedded in daily work."),
            new("Intelligent Automation", "Orchestrated n8n workflows and automated approvals across departments."),
            new("System Integration", "Seamless API-first connectivity uniting disparate systems into one ecosystem."),
            new("Custom Business Solutions", "Bespoke modules and applications engineered where off-the-shelf software stops.")
        },
        FaqEyebrow = "FAQ",
        FaqTitle = "Frequently Asked Questions",
        FaqDesc = "Clear answers on how we architect, customize, and support enterprise ERP and AI initiatives.",
        Faqs = new()
        {
            new("What makes SimplifAi IT different from traditional ERP vendors?", "Traditional ERP companies focus on deploying software out of the box. At SimplifAi IT Corporation, we start with business strategy and process optimization, design the right enterprise architecture, connect your systems, automate repetitive work with platforms like n8n, and embed practical AI directly into daily operations."),
            new("How does your AI help in everyday business operations?", "We build practical, production-ready AI solutions—not standalone experiments. From AI Document Intelligence and Help Desk triage to Finance, HR Assistants, and Executive Copilots, our AI reduces manual processing, accelerates response times, and improves decision accuracy."),
            new("Which enterprise platforms do you work with?", "Our primary expertise is in modern open-source enterprise platforms including Odoo ERP, ERPNext, and open-source CRM systems. We also deliver consulting, integration, and customization around Oracle, SAP, and Microsoft business technologies when they are part of your wider landscape."),
            new("Can you tailor solutions to our existing workflows and legacy systems?", "Yes. We do not believe in one-size-fits-all deployments. Every engagement begins with Business Analysis and Solution Architecture to redesign bottlenecks, integrate legacy systems via APIs, and build custom modules where standard features fall short."),
            new("How long does an implementation typically take, and do you provide ongoing support?", "Timelines depend on scope and complexity, but we use Agile, phased delivery to achieve fast value while minimizing operational downtime. Every project includes structured User Training and dedicated Ongoing Support to ensure long-term adoption and scalability.")
        },
        SolutionsCtaTitle = "Have a manual process you want to automate with AI?",
        SolutionsCtaDesc = "Describe the workflow to our engineering team and we’ll walk you through practical architecture and ROI options.",
        ContactTeamBtn = "Contact Our Team",

        // About
        AboutTitle = "About Us | SimplifAi IT Corporation",
        AboutMetaDesc = "Learn about SimplifAi IT Corporation—an AI-driven Digital Transformation and Enterprise Solutions consultancy led from New Cairo, Egypt.",
        AboutHeroEyebrow = "Who We Are",
        AboutHeroTitleStart = "A Long-Term Partner for ",
        AboutHeroTitleHighlight = "Intelligent Transformation.",
        AboutHeroSubtitle = "SimplifAi IT Corporation is an AI-driven Digital Transformation and Enterprise Solutions consultancy helping organizations modernize how they operate—from strategic blueprint to measurable business outcomes.",
        AboutApproachEyebrow = "Our Consultancy Approach",
        AboutPara1 = "Our leadership team brings extensive experience from enterprise transformation programs and global consulting environments, combining business consulting expertise with practical implementation experience across multiple industries.",
        AboutPara2 = "We don’t believe in one-size-fits-all solutions. Every engagement is designed around your business objectives, your people, and your future growth—delivering measurable business outcomes rather than just completed IT projects.",
        JoinOurTeamBtn = "Join Our Team",
        ExecutiveCommitmentLabel = "Executive Commitment",
        ExecutiveCommitmentQuote = "“Our goal is simple: help businesses work smarter, operate faster, reduce operational costs, and create lasting business value.”",
        VisionTitle = "Our Vision",
        VisionText = "To become a trusted regional and international partner for AI-driven Digital Transformation, enabling organizations to build intelligent, connected, and future-ready enterprises.",
        MissionTitle = "Our Mission",
        MissionText = "To simplify digital transformation by combining strategy, enterprise architecture, Artificial Intelligence, intelligent automation, and enterprise solutions into practical business outcomes that create measurable value for our clients.",
        WhyEyebrow = "Why SimplifAi?",
        WhyTitle = "Business Consulting Combined With Modern Engineering",
        WhyPartnerStatement = "Whether you are planning your first ERP implementation, modernizing legacy systems, introducing Artificial Intelligence, or automating complex business operations, SimplifAi provides the expertise to guide your transformation journey from strategy to successful delivery.",
        WhyPartnerClosing = "We are more than an implementation partner. We are a long-term transformation partner committed to helping organizations unlock the full potential of intelligent technology.",
        WhyOutcomes = new()
        {
            "Simplify complex operations",
            "Modernize legacy business processes",
            "Deploy intelligent enterprise solutions",
            "Automate repetitive tasks",
            "Integrate Artificial Intelligence into daily operations",
            "Improve productivity and operational efficiency",
            "Enable better business decisions",
            "Build scalable and future-ready digital organizations"
        },
        HubEyebrow = "Our Hub & Contact",
        HubTitle = "Let’s Simplify Your Operations",
        HubDesc = "Tell us about your operations and what you want to improve. Reach our consulting team in New Cairo directly or submit your inquiry.",
        HeadquartersLabel = "Headquarters",
        BusinessHoursLabel = "Business Hours",
        EmailLabel = "Email",
        PhoneLabel = "Phone / WhatsApp",

        Form = new()
        {
            ServicesFormTitle = "Book a Services Consultation",
            ServicesFormSubtitle = "Share your current systems or operational goals and we will reach out with next steps.",
            AboutFormTitle = "Contact SimplifAi IT",
            AboutFormSubtitle = "Share your goals and a senior consultant will respond within one business day.",
            FullName = "Full Name *",
            FullNamePlaceholder = "Your full name",
            WorkEmail = "Work Email *",
            WorkEmailPlaceholder = "name@company.com",
            Organization = "Organization",
            OrganizationPlaceholder = "Company or entity name",
            PrimaryFocus = "Primary Focus",
            FocusOptions = new()
            {
                "ERP Implementation (Odoo / ERPNext)",
                "AI Solutions & Copilots",
                "Intelligent Automation (n8n / APIs)",
                "Enterprise Systems (SAP / Oracle / Microsoft)",
                "Strategy & Process Optimization"
            },
            MessageLabel = "How can we help? *",
            MessagePlaceholder = "Briefly describe your operational challenge, systems in place, or goals...",
            SubmitBtn = "Request Consultation",
            SendingBtn = "Sending...",
            WhatsAppDirect = "WhatsApp Direct",
            SuccessTitle = "Thank you for reaching out",
            SuccessBody = "Our consulting team has received your inquiry and will get back to you shortly.",
            SendAnother = "Send another inquiry",
            ValidationRequired = "Please fill in your name, work email, and project details.",
            ValidationEmail = "Please enter a valid email address."
        }
    };

    private static SiteContent BuildArabic() => new()
    {
        Lang = "ar",
        CompanyName = "شركة سيمبليفاي لتكنولوجيا المعلومات (SimplifAi IT)",
        ShortName = "SimplifAi IT",
        Tagline = "الاستراتيجية • البنية المؤسسية • الذكاء الاصطناعي • الأتمتة • التحول الرقمي",
        Slogan = "بسّط مستقبلك الرقمي.",
        Headline = "بناء أعمال أكثر ذكاءً من خلال التكنولوجيا الذكية",
        CeoName = "طارق الجندي",
        CeoTitle = "الرئيس التنفيذي",
        Address = "مبنى 1، اللوتس 2، شارع التسعين الشمالي، القاهرة الجديدة، القاهرة 11234، مصر",
        Hours = "الأحد – الخميس، 9:00 صباحاً – 6:00 مساءً (بتوقيت القاهرة)",
        Socials = SharedSocials,

        NavLinks = new()
        {
            new NavItem("home", "الرئيسية", "/"),
            new NavItem("services", "الخدمات", "/services"),
            new NavItem("solutions", "الحلول", "/solutions"),
            new NavItem("about", "من نحن", "/about"),
            new NavItem("careers", "الوظائف", "/careers"),
        },
        TalkToUs = "تحدث معنا",
        TalkToUsWhatsApp = "تحدث معنا عبر واتساب",
        SwitchLangLabel = "English",
        SwitchLangTarget = "en",
        FooterDescription = "شركة استشارية رائدة في التحول الرقمي المدعوم بالذكاء الاصطناعي والحلول المؤسسية، نساعد المؤسسات على تبسيط عملياتها وبناء منظومات رقمية متكاملة وجاهزة للمستقبل.",
        FooterNavHeading = "روابط سريعة",
        FooterContactHeading = "تواصل معنا",
        FooterStayUpdated = "ابقَ على اطلاع",
        FooterNewsletterDesc = "احصل على أحدث الرؤى العملية حول تحديث أنظمة ERP، وأتمتة n8n، والذكاء الاصطناعي المؤسسي.",
        FooterEmailPlaceholder = "أدخل بريدك الإلكتروني للعمل",
        FooterSubscribeBtn = "اشترك الآن",
        FooterSubscribing = "جاري الاشتراك...",
        FooterSubscribeSuccess = "شكراً لاشتراكك معنا!",
        FooterSubscribeError = "يرجى إدخال بريد إلكتروني صحيح.",
        CopyrightText = "© 2026 شركة SimplifAi IT Corporation. جميع الحقوق محفوظة.",

        // Home
        HomeTitle = "SimplifAi IT Corporation | التحول الرقمي بالذكاء الاصطناعي وحلول ERP",
        HomeMetaDesc = "تساعد SimplifAi IT المؤسسات على تبسيط العمليات وأتمتة سير العمل ودمج الذكاء الاصطناعي مع أنظمة Odoo وERPNext وn8n.",
        HomeHeroEyebrow = "استشارات التحول الرقمي المدعوم بالذكاء الاصطناعي",
        HomeHeroTitleStart = "بسّط ",
        HomeHeroTitleHighlight = "مستقبلك الرقمي.",
        HomeHeroSubtitle = "في SimplifAi IT Corporation، نؤمن بأن التكنولوجيا يجب أن تفعل أكثر من مجرد دعم الأعمال—يجب أن تُحدث تحولاً حقيقياً فيها. نعيد تصميم العمليات، ونربط الأنظمة المؤسسية، ونؤتمت المهام المتكررة، وندمج الذكاء الاصطناعي العملي في العمل اليومي.",
        BookConsultation = "احجز استشارة",
        ExploreServices = "استكشف خدماتنا",
        HomeHeroChecks = new()
        {
            "خبراء Odoo و ERPNext",
            "تصميم تشغيلي يعتمد على الذكاء الاصطناعي",
            "تنفيذ في القاهرة والمنطقة"
        },
        IntegratedApproachTitle = "منهجية متكاملة واحدة",
        OurPromisePill = "وعدنا لك",
        Methodology = new()
        {
            new("01", "الاستراتيجية", "أهداف الأعمال أولاً", "تبدأ كل رحلة بفهم أهداف عملك وتحديات التشغيل والعائد المستهدف قبل اختيار أي تقنية."),
            new("02", "البنية المؤسسية", "التصميم الصحيح", "نصمم بنية تقنية مرنة تربط التطبيقات وتدفق البيانات والأمان وفرق العمل في تناغم تام."),
            new("03", "الذكاء الاصطناعي", "جزء من العمل اليومي", "ندمج الذكاء الاصطناعي العملي مباشرة في سير العمل اليومي—وليس كتجارب معزولة."),
            new("04", "الأتمتة الذكية", "جهد يدوي أقل", "نزيل الأعمال المتكررة والموافقات اليدوية عبر منصات مثل n8n وواجهات البرمجة والتكامل المؤسسي."),
            new("05", "التحول الرقمي", "قيمة مستدامة", "نحقق تحولاً تشغيلياً ملموساً ومستداماً ينمو مع مؤسستك بعد الإطلاق.")
        },
        PlatformsLabel = "المنظومات المؤسسية ومنصات الأتمتة التي نصممها",
        ViewCapabilities = "عرض كافة القدرات",
        Platforms = new()
        {
            new("Odoo ERP", "نظام ERP مفتوح المصدر الرائد"),
            new("ERPNext", "نظام ERP مرن للمؤسسات"),
            new("n8n", "منصة الأتمتة الذكية"),
            new("Oracle", "أنظمة الأعمال المؤسسية"),
            new("SAP", "التكامل والاستشارات المؤسسية"),
            new("Microsoft", "تقنيات الأعمال السحابية")
        },
        BeyondErpEyebrow = "ما بعد أنظمة ERP",
        BeyondErpTitle = "نظام ERP وحده لا يصنع تحولاً حقيقياً في الأعمال.",
        BeyondErpDesc = "على عكس شركات تطبيق ERP التقليدية، نحن لا نكتفي بتنصيب البرامج. نحن نوحّد استراتيجية الأعمال، والبنية المؤسسية، والأتمتة الذكية، والذكاء الاصطناعي العملي في منظومة رقمية مترابطة تحقق قيمة حقيقية.",
        HomeCapabilities = new()
        {
            new("خبرة أساسية", "تطبيق وتحديث أنظمة ERP", "تطبيق شامل لأنظمة Odoo وERPNext، والترقيات، وتطوير الوحدات المخصصة، وترحيل البيانات، بالإضافة إلى استشارات وتكامل Oracle وSAP وMicrosoft.", new() { "Odoo و ERPNext", "Oracle و SAP و Microsoft", "ترحيل البيانات والترقيات" }),
            new("ذكاء اصطناعي عملي", "حلول الذكاء الاصطناعي التشغيلية", "مساعدو أعمال أذكياء، وأتمتة خدمة العملاء، ومكتب مساعدة ذكي، وفهم المستندات، ومساعدون تنفيذيون مدمجون في العمليات اليومية.", new() { "ذكاء المستندات", "مساعدون تنفيذيون", "دعم فني وموارد بشرية" }),
            new("محرك سير العمل", "الأتمتة الذكية عبر n8n", "أتمتة متكاملة باستخدام منصات مثل n8n والتكاملات المخصصة للقضاء على العمل اليدوي المتكرر في المالية والموارد البشرية والمبيعات.", new() { "تدفقات n8n", "سلاسل الموافقات", "مزامنة الأنظمة" }),
            new("منظومة مترابطة", "تكامل الأنظمة المؤسسية", "بنية تكامل تعتمد على APIs لإزالة الجزر المنعزلة للبيانات وربط الأنظمة القديمة بالمنصات الحديثة برؤية فورية.", new() { "واجهات REST و Webhooks", "تحديث الأنظمة القديمة", "توحيد تدفق البيانات" }),
            new("استشارات الأعمال", "تحسين وإعادة هندسة العمليات", "تحليل أعمال منهجي وإعادة تصميم للعمليات المعقدة لتحقيق الوضوح والحوكمة التشغيلية قبل الأتمتة.", new() { "إعادة تصميم العمليات", "وضوح تشغيلي", "عائد استثمار ملموس" }),
            new("شريك طويل الأمد", "هندسة الحلول والدعم المستمر", "قيادة تقنية متكاملة من المخطط الاستراتيجي وحتى تدريب الفرق وإدارة التغيير والدعم الفني المستمر بعد التشغيل.", new() { "تنفيذ رشيق Agile", "تمكين فرق العمل", "تطوير مستمر" })
        },
        HowItWorksEyebrow = "كيف ننفذ كل مشروع",
        HowItWorksDesc = "هذه أكثر من مجرد منهجية عمل—إنها وعدنا لعملائنا. يتبع كل مشروع مساراً منضبطاً يركز على النتائج الفعلية من التخطيط وحتى تحقيق القيمة.",
        IndustriesEyebrow = "خبراتنا القطاعية",
        IndustriesTitle = "القطاعات التي نخدمها",
        IndustriesDesc = "يمتلك مستشارونا خبرة عملية واسعة في تنفيذ حلول التحول الرقمي عبر 10 قطاعات رئيسية، بما يتوافق مع طبيعة كل قطاع ومتطلباته التشغيلية.",
        Industries = new()
        {
            new("القطاع الحكومي", "تحديث الخدمات العامة وأتمتة الإجراءات المؤسسية"),
            new("المراكز التجارية والمولات", "إدارة المستأجرين والتأجير والفوترة والتشغيل"),
            new("إدارة العقارات", "دورة حياة المحفظة العقارية والعقود والصيانة"),
            new("إدارة المرافق", "الصيانة الوقائية وإدارة الأصول ومستويات الخدمة SLA"),
            new("خدمات الأمن والحراسة", "قيادة الفرق الميدانية والدوريات وإدارة البلاغات"),
            new("التأمين", "تدفقات الوثائق وأتمتة المطالبات والامتثال"),
            new("الخدمات المالية", "الرقابة المؤتمتة والتقارير وذكاء المستندات"),
            new("التصنيع", "تخطيط الإنتاج والمخزون وسلاسل الإمداد"),
            new("التجزئة", "نقاط البيع المتكاملة ورؤية المخزون وتحليلات العملاء"),
            new("الخدمات المهنية", "إدارة المشاريع واستغلال الموارد والفوترة")
        },
        TestimonialQuote = "قامت SimplifAi IT بتحويل نظام ERP لدينا بالكامل، مما جعل عملياتنا أكثر سلاسة ووفّر علينا ساعات لا تُحصى كل أسبوع.",
        TestimonialAuthor = "صلاح الجندي",
        TestimonialRole = "عميل مؤسسي",
        HomeCtaEyebrow = "هل أنت مستعد للتحول؟",
        HomeCtaTitle = "تخطط لمشروع ERP أو ذكاء اصطناعي أو أتمتة ذكية؟",
        HomeCtaDesc = "أخبرنا بما يبطئ أعمالك اليوم، وسنساعدك في تصميم خارطة طريق عملية تركز على نتائج تشغيلية ملموسة.",
        WhatsAppUs = "راسلنا عبر واتساب",
        EmailUs = "راسلنا بالبريد",

        // Services
        ServicesTitle = "الحلول والخدمات المؤسسية | SimplifAi IT Corporation",
        ServicesMetaDesc = "تطبيق Odoo وERPNext وتكامل Oracle وSAP وMicrosoft والأتمتة الذكية عبر n8n والاستشارات المؤسسية الشاملة.",
        ServicesHeroEyebrow = "الحلول المؤسسية والاستشارات",
        ServicesHeroTitleStart = "خدمات مؤسسية حديثة مصممة ",
        ServicesHeroTitleHighlight = "للنمو طويل الأمد.",
        ServicesHeroSubtitle = "نرافق عملاءنا من صياغة الاستراتيجية وحتى التنفيذ والدعم المستمر، مع تركيز كامل على تحقيق نتائج أعمال ملموسة وليس مجرد تسليم مشروع تقني.",
        ExploreAiSolutions = "استكشف حلول الذكاء الاصطناعي",
        PlatformExpertiseEyebrow = "خبرتنا في المنصات",
        PlatformExpertiseTitle = "مرونة المصدر المفتوح مع قوة التكامل المؤسسي",
        PlatformExpertiseDesc = "سواء كنت تتجه لتحديث أعمالك عبر أنظمة ERP مفتوحة المصدر أو تكامل منصات مؤسسية عالمية قائمة، نصمم الحل الأمثل لبيئة عملك.",
        OpenSourceBadge = "خبرتنا الأساسية",
        OpenSourceTitle = "تطبيقات المؤسسات مفتوحة المصدر",
        OpenSourceDesc = "منصات مرنة وشفافة وعالية الكفاءة يتم تخصيصها بالكامل حول عملياتك الفعلية دون قيود احتكارية.",
        OpenSourcePlatforms = new()
        {
            new("Odoo ERP", "تطبيق متكامل وتوطين محاسبي وضريبي وتطوير وحدات مخصصة وترقيات مستمرة."),
            new("ERPNext", "نشر سريع ومرن لنظام ERP متكامل يواكب نمو المؤسسات متعددة الإدارات."),
            new("أنظمة CRM مفتوحة المصدر", "إدارة علاقات عملاء مرنة متوافقة مع مسارات المبيعات وخدمة العملاء."),
            new("تطبيقات قطاعية مفتوحة المصدر", "منصات متخصصة لإدارة المرافق والعقارات والأمن والتجزئة.")
        },
        EnterpriseBadge = "البيئات المؤسسية الكبرى",
        EnterpriseTitle = "أنظمة الأعمال المؤسسية",
        EnterpriseDesc = "خدمات الاستشارات والتكامل والتخصيص وحلول الأعمال حول المنصات العالمية الكبرى كجزء من منظومتك التقنية الشاملة.",
        EnterpriseSystems = new()
        {
            new("Oracle", "استشارات وتكامل وتخصيص وحلول أعمال متكاملة ضمن بيئات Oracle."),
            new("SAP", "استشارات مؤسسية ومواءمة عمليات وتكامل سلس مع أنظمة SAP."),
            new("تقنيات أعمال Microsoft", "تكامل Dynamics وPower Platform مع البنية التحتية القائمة لمؤسستك.")
        },
        LifecycleEyebrow = "دورة تنفيذ متكاملة",
        LifecycleTitle = "من التحليل الأولي وحتى الدعم المستمر",
        LifecycleDesc = "يستند كل مشروع إلى تسعة مسارات هندسية واستشارية منظمة لضمان تقليل المخاطر وتعظيم تبني الفرق للنظام.",
        PhasePrefix = "المرحلة",
        LifecycleServices = new()
        {
            new("01", "تحليل الأعمال", "دراسة عميقة للعمليات لربط النطاق التقني بأهداف تجارية واضحة وقابلة للقياس."),
            new("02", "هندسة الحلول", "تصميم المخطط الشامل لتكامل التطبيقات ونماذج البيانات والذكاء الاصطناعي وفرق العمل."),
            new("03", "تطبيق أنظمة ERP", "تهيئة وتوطين وإطلاق مرحلي للنظام بما يتناسب مع طبيعة عملياتك."),
            new("04", "التطوير المخصص", "تطوير برمجي نظيف وقابل للترقية لتغطية الاحتياجات التي لا توفرها الوحدات القياسية."),
            new("05", "تكامل الأنظمة", "ربط موثوق عبر APIs لتوحيد ERP وCRM والبوابات والأنظمة الخارجية."),
            new("06", "ترحيل البيانات", "استخراج وتنقية وتحقق آمن لبياناتك عند الانتقال من الأنظمة القديمة."),
            new("07", "ترقية أنظمة ERP", "ترحيل منظم للإصدارات الأحدث مع الحفاظ على استمرارية الأعمال دون توقف."),
            new("08", "تدريب المستخدمين", "تأهيل عملي حسب الأدوار لتمكين فريقك من استخدام النظام بثقة وكفاءة."),
            new("09", "الدعم المستمر", "دعم فني استباقي بعد الإطلاق وتحسين متواصل يواكب توسع أعمالك.")
        },
        AutomationEyebrow = "الأتمتة الذكية",
        AutomationTitle = "العمليات اليدوية تبطئ نمو الأعمال.",
        AutomationDesc1 = "نستخدم منصات الأتمتة الذكية مثل n8n إلى جانب التكاملات المؤسسية وسير العمل المخصص للقضاء على المهام المتكررة وربط تطبيقات أعمالك بالكامل.",
        AutomationDesc2 = "النتيجة هي تنفيذ أسرع، ودقة أعلى، ورؤية أوضح، وكفاءة تشغيلية متقدمة عبر الإدارات المالية والموارد البشرية والمبيعات والدعم الفني.",
        AutomationCta = "ناقش مسار الأتمتة لمؤسستك",
        AutomationPanelTitle = "11 مجالاً للأتمتة الذكية",
        AutomationPanelPill = "مدعومة بـ n8n و APIs",
        AutomationSolutions = new()
        {
            "أتمتة سير العمل", "مسارات الموافقات", "أتمتة أنظمة ERP", "أتمتة CRM",
            "أتمتة الموارد البشرية والرواتب", "أتمتة العمليات المالية", "أتمتة مكتب المساعدة",
            "تدفقات المستندات", "إشعارات الأعمال الذكية", "تكامل واجهات API", "مسارات أعمال مخصصة"
        },
        ServicesConsultEyebrow = "ابدأ المحادثة",
        ServicesConsultTitle = "غير متأكد من الخدمة الأنسب لخارطة طريقك؟",
        ServicesConsultDesc = "ابدأ بجلسة استشارية مركزة حول عملياتك الحالية، وسنساعدك في تحديد الفرص الأعلى أثراً عبر ERP والأتمتة والذكاء الاصطناعي.",
        ServicesConsultPoints = new()
        {
            "لا نؤمن بالحلول الجاهزة الموحدة—كل مشروع يُصمم لأهدافك",
            "مراحل تنفيذ واضحة وجداول زمنية ومعالم قابلة للقياس",
            "تواصل مباشر مع كبار مهندسي ERP والذكاء الاصطناعي"
        },

        // Solutions
        SolutionsTitle = "حلول الذكاء الاصطناعي والمنظومات المترابطة | SimplifAi IT",
        SolutionsMetaDesc = "حلول ذكاء اصطناعي عملية للمؤسسات: مساعدو الأعمال، ذكاء المستندات، مكتب المساعدة، المساعدون التنفيذيون، ومنظومة ما بعد ERP.",
        SolutionsHeroEyebrow = "الذكاء الاصطناعي في صميم التصميم",
        SolutionsHeroTitleStart = "ذكاء اصطناعي عملي مدمج في ",
        SolutionsHeroTitleHighlight = "العمليات اليومية.",
        SolutionsHeroSubtitle = "أصبح الذكاء الاصطناعي في قلب كل مؤسسة حديثة. نصمم حلول ذكاء اصطناعي جاهزة للإنتاج تتكامل مباشرة مع أنظمة ERP وCRM وسير العمل—وليس مجرد تجارب منفصلة.",
        SolutionsHeroCta1 = "استكشف الذكاء الاصطناعي لفريقك",
        SolutionsHeroCta2 = "تعرّف على خدمات ERP والأتمتة",
        AiCatalogEyebrow = "9 قدرات للذكاء الاصطناعي",
        AiCatalogTitle = "حلول الذكاء الاصطناعي المؤسسي لكل إدارة",
        AiCatalogDesc = "من خلال دمج الذكاء الاصطناعي مباشرة في العمليات الأساسية، ترفع المؤسسات إنتاجيتها وتحسّن تجربة العملاء وتسرّع اتخاذ القرارات الدقيقة.",
        AiCategories = new()
        {
            new("all", "الكل"),
            new("operations", "العمليات"),
            new("customer", "خدمة العملاء"),
            new("finance-hr", "المالية والموارد البشرية"),
            new("intelligence", "المعرفة والمستندات"),
            new("leadership", "الإدارة التنفيذية")
        },
        AiSolutions = new()
        {
            new("operations", "العمليات", "مساعدو الأعمال بالذكاء الاصطناعي", "تمكين فرق العمل بمساعدين داخليين أذكياء للوصول السريع للإجابات وتنفيذ المهام الروتينية."),
            new("customer", "خدمة العملاء", "خدمة العملاء بالذكاء الاصطناعي", "تقديم ردود أسرع وأكثر اتساقاً للعملاء على مدار الساعة مع ربط مباشر بـ CRM وسجل الطلبات."),
            new("operations", "العمليات", "مكتب المساعدة الذكي", "تصنيف وتوجيه وحل طلبات الدعم الداخلي لتقنية المعلومات والمرافق تلقائياً."),
            new("finance-hr", "المالية والموارد البشرية", "الذكاء الاصطناعي للمالية والمحاسبة", "تسريع مطابقة الفواتير ومراجعة المصروفات والتسويات واكتشاف التباينات المالية."),
            new("finance-hr", "المالية والموارد البشرية", "مساعدو الموارد البشرية", "الإجابة على استفسارات الموظفين حول السياسات ودعم التعيين وإدارة الطلبات بكفاءة."),
            new("intelligence", "المعرفة والمستندات", "ذكاء المستندات", "استخراج البيانات والتحقق منها وهيكلة العقود والفواتير والنماذج تلقائياً."),
            new("intelligence", "المعرفة والمستندات", "إدارة المعرفة المؤسسية", "تحويل السياسات والأدلة والإجراءات المتفرقة إلى قاعدة معرفية آمنة وسريعة البحث."),
            new("leadership", "الإدارة التنفيذية", "المساعدون التنفيذيون (Executive Copilots)", "تزويد القيادة بملخصات فورية للأداء التشغيلي ومؤشرات المخاطر وأهم المستجدات."),
            new("leadership", "الإدارة التنفيذية", "التحليلات ودعم القرار", "تحويل بيانات ERP والعمليات إلى تنبؤات دقيقة وقرارات استراتيجية أوضح.")
        },
        EcosystemTitle = "منظومة رقمية مترابطة واحدة",
        EcosystemDesc = "يحدث التحول الحقيقي عندما تعمل العمليات والأشخاص والأنظمة والذكاء الاصطناعي معاً في منظومة واحدة. يجمع كل مشروع لدينا هذه الركائز الثماني.",
        BeyondErpPillars = new()
        {
            new("استراتيجية الأعمال", "مواءمة المبادرات الرقمية مباشرة مع مؤشرات الأداء والنمو طويل الأمد."),
            new("البنية المؤسسية", "مخططات تقنية قابلة للتوسع تربط التطبيقات والسحابة والبيانات."),
            new("تحسين العمليات", "إعادة تصميم الإجراءات التقليدية لإزالة التعقيد قبل أتمتتها."),
            new("تطبيقات المؤسسات", "منصات ERP وCRM مفتوحة المصدر ومؤسسية مهيأة لعملياتك."),
            new("الذكاء الاصطناعي", "مساعدون أذكياء وذكاء مستندات مدمجون في العمل اليومي."),
            new("الأتمتة الذكية", "تدفقات n8n وموافقات مؤتمتة بين مختلف الإدارات."),
            new("تكامل الأنظمة", "ربط سلس عبر APIs لتوحيد الأنظمة المتفرقة في بيئة واحدة."),
            new("حلول أعمال مخصصة", "وحدات وتطبيقات مصممة خصيصاً حيث تتوقف البرامج الجاهزة.")
        },
        FaqEyebrow = "الأسئلة الشائعة",
        FaqTitle = "إجابات واضحة حول منهجيتنا وحلولنا",
        FaqDesc = "كل ما تحتاج معرفته حول كيفية تصميم وتخصيص ودعم مشاريع ERP والذكاء الاصطناعي.",
        Faqs = new()
        {
            new("ما الذي يميز SimplifAi IT عن شركات تطبيق ERP التقليدية؟", "تركز الشركات التقليدية على تنصيب البرنامج كما هو. أما في SimplifAi IT Corporation فنبدأ باستراتيجية الأعمال وتحسين العمليات، ثم نصمم البنية المؤسسية المناسبة، ونربط الأنظمة، ونؤتمت المهام المتكررة عبر n8n، وندمج الذكاء الاصطناعي العملي في التشغيل اليومي."),
            new("كيف يساعد الذكاء الاصطناعي في العمليات اليومية؟", "نبني حلولاً عملية جاهزة للإنتاج وليست تجارب معزولة. من ذكاء المستندات ومكتب المساعدة وحتى المالية والموارد البشرية والمساعدين التنفيذيين، تقلل حلولنا الجهد اليدوي وتسرّع الاستجابة وترفع دقة القرار."),
            new("ما المنصات المؤسسية التي تعملون عليها؟", "خبرتنا الأساسية في المنصات مفتوحة المصدر الحديثة مثل Odoo ERP وERPNext وأنظمة CRM مفتوحة المصدر، كما نقدم خدمات الاستشارات والتكامل والتخصيص حول أنظمة Oracle وSAP وMicrosoft ضمن بيئتك التقنية."),
            new("هل يمكن تخصيص الحلول لتناسب عملياتنا وأنظمتنا الحالية؟", "نعم، لا نؤمن بالحلول الموحدة الجاهزة. يبدأ كل مشروع بتحليل الأعمال وهندسة الحلول لإعادة تصميم نقاط الاختناق، وربط الأنظمة القديمة عبر APIs، وتطوير وحدات مخصصة عند الحاجة."),
            new("كم تستغرق مدة التنفيذ؟ وهل تقدمون دعماً مستمراً؟", "تعتمد المدة على نطاق المشروع، لكننا نعتمد التسليم المرحلي الرشيق (Agile) لتحقيق قيمة سريعة بأقل تأثير على سير العمل، مع تدريب شامل للفرق ودعم فني مستمر بعد الإطلاق.")
        },
        SolutionsCtaTitle = "هل لديك عملية يدوية ترغب في أتمتتها بالذكاء الاصطناعي؟",
        SolutionsCtaDesc = "اشرح لنا طبيعة العمل وسيعرض عليك فريقنا الهندسي أفضل خيارات البنية والعائد المتوقع.",
        ContactTeamBtn = "تواصل مع فريقنا",

        // About
        AboutTitle = "من نحن | SimplifAi IT Corporation",
        AboutMetaDesc = "تعرّف على SimplifAi IT Corporation — شركة استشارات التحول الرقمي بالذكاء الاصطناعي والحلول المؤسسية في القاهرة الجديدة.",
        AboutHeroEyebrow = "من نحن",
        AboutHeroTitleStart = "شريك طويل الأمد ",
        AboutHeroTitleHighlight = "للتحول الذكي.",
        AboutHeroSubtitle = "SimplifAi IT Corporation هي شركة استشارية متخصصة في التحول الرقمي المدعوم بالذكاء الاصطناعي والحلول المؤسسية، تساعد المؤسسات على تحديث أسلوب عملها من الاستراتيجية وحتى النتائج الملموسة.",
        AboutApproachEyebrow = "منهجيتنا الاستشارية",
        AboutPara1 = "يمتلك فريق قيادتنا خبرة واسعة في برامج التحول المؤسسي وبيئات الاستشارات العالمية، جامعاً بين الخبرة الاستشارية في الأعمال والتطبيق العملي عبر قطاعات متعددة.",
        AboutPara2 = "نحن لا نؤمن بحلول تناسب الجميع. يُصمم كل حل حول أهداف عملك، وفريقك، ونموك المستقبلي—لتحقيق نتائج تجارية قابلة للقياس وليس مجرد إنجاز مشروع تقني.",
        JoinOurTeamBtn = "انضم إلى فريقنا",
        ExecutiveCommitmentLabel = "التزام القيادة",
        ExecutiveCommitmentQuote = "«هدفنا بسيط: مساعدة الشركات على العمل بذكاء أكبر، وتشغيل أسرع، وتقليل التكاليف التشغيلية، وخلق قيمة مستدامة للأعمال.»",
        VisionTitle = "رؤيتنا",
        VisionText = "أن نصبح شريكاً إقليمياً ودولياً موثوقاً للتحول الرقمي المدعوم بالذكاء الاصطناعي، نُمكّن المؤسسات من بناء أعمال ذكية ومترابطة وجاهزة للمستقبل.",
        MissionTitle = "رسالتنا",
        MissionText = "تبسيط التحول الرقمي من خلال دمج الاستراتيجية والبنية المؤسسية والذكاء الاصطناعي والأتمتة الذكية والحلول المؤسسية في نتائج عملية تحقق قيمة ملموسة لعملائنا.",
        WhyEyebrow = "لماذا SimplifAi؟",
        WhyTitle = "استشارات أعمال متكاملة مع هندسة تقنية حديثة",
        WhyPartnerStatement = "سواء كنت تخطط لأول تطبيق لنظام ERP، أو تحديث أنظمة قديمة، أو إدخال الذكاء الاصطناعي، أو أتمتة عمليات معقدة، توفر لك SimplifAi الخبرة الكاملة لقيادة رحلة التحول من التخطيط وحتى التسليم الناجح.",
        WhyPartnerClosing = "نحن أكثر من مجرد شريك تنفيذ؛ نحن شريك تحول طويل الأمد ملتزم بمساعدة المؤسسات على استثمار كامل إمكانات التكنولوجيا الذكية.",
        WhyOutcomes = new()
        {
            "تبسيط العمليات المعقدة",
            "تحديث إجراءات العمل التقليدية",
            "تطبيق حلول مؤسسية ذكية",
            "أتمتة المهام المتكررة",
            "دمج الذكاء الاصطناعي في العمل اليومي",
            "رفع الإنتاجية والكفاءة التشغيلية",
            "تمكين قرارات أعمال أدق وأسرع",
            "بناء مؤسسات رقمية قابلة للتوسع"
        },
        HubEyebrow = "مقرنا والتواصل",
        HubTitle = "دعنا نبسّط عملياتك",
        HubDesc = "أخبرنا عن عملياتك وما ترغب في تطويره. تواصل مع فريقنا الاستشاري في القاهرة الجديدة مباشرة أو أرسل استفسارك.",
        HeadquartersLabel = "المقر الرئيسي",
        BusinessHoursLabel = "ساعات العمل",
        EmailLabel = "البريد الإلكتروني",
        PhoneLabel = "الهاتف / واتساب",

        Form = new()
        {
            ServicesFormTitle = "احجز استشارة لخدماتنا",
            ServicesFormSubtitle = "شاركنا أنظمتك الحالية أو أهدافك التشغيلية وسنتواصل معك بالخطوات التالية.",
            AboutFormTitle = "تواصل مع SimplifAi IT",
            AboutFormSubtitle = "شاركنا أهدافك وسيرد عليك أحد كبار مستشارينا خلال يوم عمل واحد.",
            FullName = "الاسم الكامل *",
            FullNamePlaceholder = "اكتب اسمك الكامل",
            WorkEmail = "البريد الإلكتروني للعمل *",
            WorkEmailPlaceholder = "name@company.com",
            Organization = "المؤسسة / الشركة",
            OrganizationPlaceholder = "اسم الشركة أو الجهة",
            PrimaryFocus = "مجال الاهتمام الرئيسي",
            FocusOptions = new()
            {
                "تطبيق أنظمة ERP (Odoo / ERPNext)",
                "حلول الذكاء الاصطناعي والمساعدون الأذكياء",
                "الأتمتة الذكية (n8n / APIs)",
                "الأنظمة المؤسسية (SAP / Oracle / Microsoft)",
                "الاستراتيجية وتحسين العمليات"
            },
            MessageLabel = "كيف يمكننا مساعدتك؟ *",
            MessagePlaceholder = "اشرح باختصار التحدي التشغيلي أو الأنظمة الحالية أو الأهداف المطلوبة...",
            SubmitBtn = "إرسال طلب الاستشارة",
            SendingBtn = "جاري الإرسال...",
            WhatsAppDirect = "واتساب مباشر",
            SuccessTitle = "شكراً لتواصلك معنا",
            SuccessBody = "استلم فريقنا الاستشاري رسالتك وسيتواصل معك في أقرب وقت.",
            SendAnother = "إرسال استفسار آخر",
            ValidationRequired = "يرجى إدخال الاسم والبريد الإلكتروني وتفاصيل الطلب.",
            ValidationEmail = "يرجى إدخال بريد إلكتروني صحيح."
        }
    };
}
