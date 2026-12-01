namespace SimplifAiWeb.Models;

public sealed class SiteContent
{
    public string Lang { get; init; } = "en";
    public bool IsRtl => Lang == "ar";
    public string Dir => IsRtl ? "rtl" : "ltr";

    // Brand & Contact
    public string CompanyName { get; init; } = string.Empty;
    public string ShortName { get; init; } = "SimplifAi IT";
    public string Tagline { get; init; } = string.Empty;
    public string Slogan { get; init; } = string.Empty;
    public string Headline { get; init; } = string.Empty;
    public string CeoName { get; init; } = string.Empty;
    public string CeoTitle { get; init; } = string.Empty;
    public string LogoUrl { get; init; } = "https://horizons-cdn.hostinger.com/9242ef73-5c01-4bc4-b075-8d1b1949a4f8/simplifai-logo-for-white-MU1P9OlovVWWkebx.png?width=768&fit=scale-down";
    public string FaviconUrl { get; init; } = "https://horizons-cdn.hostinger.com/9242ef73-5c01-4bc4-b075-8d1b1949a4f8/simplifai-logo-for-white-MU1P9OlovVWWkebx.png?width=128&fit=scale-down";
    public string Email { get; init; } = "info@simplifaiit.com";
    public string PhoneDisplay { get; init; } = "+20 104 110 6646";
    public string PhoneHref { get; init; } = "tel:+201041106646";
    public string WhatsappHref { get; init; } = "https://wa.me/201041106646";
    public string Address { get; init; } = string.Empty;
    public string Hours { get; init; } = string.Empty;
    public List<SocialLink> Socials { get; init; } = new();

    // Navigation & Footer
    public List<NavItem> NavLinks { get; init; } = new();
    public string TalkToUs { get; init; } = string.Empty;
    public string TalkToUsWhatsApp { get; init; } = string.Empty;
    public string SwitchLangLabel { get; init; } = string.Empty;
    public string SwitchLangTarget { get; init; } = "ar";
    public string FooterDescription { get; init; } = string.Empty;
    public string FooterNavHeading { get; init; } = string.Empty;
    public string FooterContactHeading { get; init; } = string.Empty;
    public string FooterStayUpdated { get; init; } = string.Empty;
    public string FooterNewsletterDesc { get; init; } = string.Empty;
    public string FooterEmailPlaceholder { get; init; } = string.Empty;
    public string FooterSubscribeBtn { get; init; } = string.Empty;
    public string FooterSubscribing { get; init; } = string.Empty;
    public string FooterSubscribeSuccess { get; init; } = string.Empty;
    public string FooterSubscribeError { get; init; } = string.Empty;
    public string CopyrightText { get; init; } = string.Empty;

    // Home
    public string HomeTitle { get; init; } = string.Empty;
    public string HomeMetaDesc { get; init; } = string.Empty;
    public string HomeHeroEyebrow { get; init; } = string.Empty;
    public string HomeHeroTitleStart { get; init; } = string.Empty;
    public string HomeHeroTitleHighlight { get; init; } = string.Empty;
    public string HomeHeroSubtitle { get; init; } = string.Empty;
    public string BookConsultation { get; init; } = string.Empty;
    public string ExploreServices { get; init; } = string.Empty;
    public List<string> HomeHeroChecks { get; init; } = new();
    public string IntegratedApproachTitle { get; init; } = string.Empty;
    public string OurPromisePill { get; init; } = string.Empty;
    public List<MethodologyPillar> Methodology { get; init; } = new();

    public string PlatformsLabel { get; init; } = string.Empty;
    public string ViewCapabilities { get; init; } = string.Empty;
    public List<PlatformItem> Platforms { get; init; } = new();

    public string BeyondErpEyebrow { get; init; } = string.Empty;
    public string BeyondErpTitle { get; init; } = string.Empty;
    public string BeyondErpDesc { get; init; } = string.Empty;
    public List<CapabilityCard> HomeCapabilities { get; init; } = new();

    public string HowItWorksEyebrow { get; init; } = string.Empty;
    public string HowItWorksDesc { get; init; } = string.Empty;

    public string IndustriesEyebrow { get; init; } = string.Empty;
    public string IndustriesTitle { get; init; } = string.Empty;
    public string IndustriesDesc { get; init; } = string.Empty;
    public List<NamedDetail> Industries { get; init; } = new();

    public string TestimonialQuote { get; init; } = string.Empty;
    public string TestimonialAuthor { get; init; } = string.Empty;
    public string TestimonialRole { get; init; } = string.Empty;

    public string HomeCtaEyebrow { get; init; } = string.Empty;
    public string HomeCtaTitle { get; init; } = string.Empty;
    public string HomeCtaDesc { get; init; } = string.Empty;
    public string WhatsAppUs { get; init; } = string.Empty;
    public string EmailUs { get; init; } = string.Empty;

    // Services
    public string ServicesTitle { get; init; } = string.Empty;
    public string ServicesMetaDesc { get; init; } = string.Empty;
    public string ServicesHeroEyebrow { get; init; } = string.Empty;
    public string ServicesHeroTitleStart { get; init; } = string.Empty;
    public string ServicesHeroTitleHighlight { get; init; } = string.Empty;
    public string ServicesHeroSubtitle { get; init; } = string.Empty;
    public string ExploreAiSolutions { get; init; } = string.Empty;
    public string PlatformExpertiseEyebrow { get; init; } = string.Empty;
    public string PlatformExpertiseTitle { get; init; } = string.Empty;
    public string PlatformExpertiseDesc { get; init; } = string.Empty;
    public string OpenSourceBadge { get; init; } = string.Empty;
    public string OpenSourceTitle { get; init; } = string.Empty;
    public string OpenSourceDesc { get; init; } = string.Empty;
    public List<NamedDetail> OpenSourcePlatforms { get; init; } = new();
    public string EnterpriseBadge { get; init; } = string.Empty;
    public string EnterpriseTitle { get; init; } = string.Empty;
    public string EnterpriseDesc { get; init; } = string.Empty;
    public List<NamedDetail> EnterpriseSystems { get; init; } = new();
    public string LifecycleEyebrow { get; init; } = string.Empty;
    public string LifecycleTitle { get; init; } = string.Empty;
    public string LifecycleDesc { get; init; } = string.Empty;
    public string PhasePrefix { get; init; } = string.Empty;
    public List<LifecycleService> LifecycleServices { get; init; } = new();
    public string AutomationEyebrow { get; init; } = string.Empty;
    public string AutomationTitle { get; init; } = string.Empty;
    public string AutomationDesc1 { get; init; } = string.Empty;
    public string AutomationDesc2 { get; init; } = string.Empty;
    public string AutomationCta { get; init; } = string.Empty;
    public string AutomationPanelTitle { get; init; } = string.Empty;
    public string AutomationPanelPill { get; init; } = string.Empty;
    public List<string> AutomationSolutions { get; init; } = new();
    public string ServicesConsultEyebrow { get; init; } = string.Empty;
    public string ServicesConsultTitle { get; init; } = string.Empty;
    public string ServicesConsultDesc { get; init; } = string.Empty;
    public List<string> ServicesConsultPoints { get; init; } = new();

    // Solutions
    public string SolutionsTitle { get; init; } = string.Empty;
    public string SolutionsMetaDesc { get; init; } = string.Empty;
    public string SolutionsHeroEyebrow { get; init; } = string.Empty;
    public string SolutionsHeroTitleStart { get; init; } = string.Empty;
    public string SolutionsHeroTitleHighlight { get; init; } = string.Empty;
    public string SolutionsHeroSubtitle { get; init; } = string.Empty;
    public string SolutionsHeroCta1 { get; init; } = string.Empty;
    public string SolutionsHeroCta2 { get; init; } = string.Empty;
    public string AiCatalogEyebrow { get; init; } = string.Empty;
    public string AiCatalogTitle { get; init; } = string.Empty;
    public string AiCatalogDesc { get; init; } = string.Empty;
    public List<CategoryTab> AiCategories { get; init; } = new();
    public List<AiSolutionItem> AiSolutions { get; init; } = new();
    public string EcosystemTitle { get; init; } = string.Empty;
    public string EcosystemDesc { get; init; } = string.Empty;
    public List<NamedDetail> BeyondErpPillars { get; init; } = new();
    public string FaqEyebrow { get; init; } = string.Empty;
    public string FaqTitle { get; init; } = string.Empty;
    public string FaqDesc { get; init; } = string.Empty;
    public List<FaqItem> Faqs { get; init; } = new();
    public string SolutionsCtaTitle { get; init; } = string.Empty;
    public string SolutionsCtaDesc { get; init; } = string.Empty;
    public string ContactTeamBtn { get; init; } = string.Empty;

    // About
    public string AboutTitle { get; init; } = string.Empty;
    public string AboutMetaDesc { get; init; } = string.Empty;
    public string AboutHeroEyebrow { get; init; } = string.Empty;
    public string AboutHeroTitleStart { get; init; } = string.Empty;
    public string AboutHeroTitleHighlight { get; init; } = string.Empty;
    public string AboutHeroSubtitle { get; init; } = string.Empty;
    public string AboutApproachEyebrow { get; init; } = string.Empty;
    public string AboutPara1 { get; init; } = string.Empty;
    public string AboutPara2 { get; init; } = string.Empty;
    public string JoinOurTeamBtn { get; init; } = string.Empty;
    public string ExecutiveCommitmentLabel { get; init; } = string.Empty;
    public string ExecutiveCommitmentQuote { get; init; } = string.Empty;
    public string VisionTitle { get; init; } = string.Empty;
    public string VisionText { get; init; } = string.Empty;
    public string MissionTitle { get; init; } = string.Empty;
    public string MissionText { get; init; } = string.Empty;
    public string WhyEyebrow { get; init; } = string.Empty;
    public string WhyTitle { get; init; } = string.Empty;
    public string WhyPartnerStatement { get; init; } = string.Empty;
    public string WhyPartnerClosing { get; init; } = string.Empty;
    public List<string> WhyOutcomes { get; init; } = new();
    public string HubEyebrow { get; init; } = string.Empty;
    public string HubTitle { get; init; } = string.Empty;
    public string HubDesc { get; init; } = string.Empty;
    public string HeadquartersLabel { get; init; } = string.Empty;
    public string BusinessHoursLabel { get; init; } = string.Empty;
    public string EmailLabel { get; init; } = string.Empty;
    public string PhoneLabel { get; init; } = string.Empty;

    // Contact Form Labels
    public FormLabels Form { get; init; } = new();
}

public sealed record SocialLink(string Key, string Label, string Href);
public sealed record NavItem(string Key, string Label, string Path);
public sealed record MethodologyPillar(string Step, string Title, string Short, string Description);
public sealed record PlatformItem(string Name, string Tag);
public sealed record CapabilityCard(string Badge, string Title, string Description, List<string> Highlights);
public sealed record NamedDetail(string Name, string Detail);
public sealed record LifecycleService(string Number, string Title, string Description);
public sealed record CategoryTab(string Key, string Label);
public sealed record AiSolutionItem(string CategoryKey, string CategoryLabel, string Title, string Description);
public sealed record FaqItem(string Question, string Answer);

public sealed class FormLabels
{
    public string ServicesFormTitle { get; init; } = string.Empty;
    public string ServicesFormSubtitle { get; init; } = string.Empty;
    public string AboutFormTitle { get; init; } = string.Empty;
    public string AboutFormSubtitle { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string FullNamePlaceholder { get; init; } = string.Empty;
    public string WorkEmail { get; init; } = string.Empty;
    public string WorkEmailPlaceholder { get; init; } = string.Empty;
    public string Organization { get; init; } = string.Empty;
    public string OrganizationPlaceholder { get; init; } = string.Empty;
    public string PrimaryFocus { get; init; } = string.Empty;
    public List<string> FocusOptions { get; init; } = new();
    public string MessageLabel { get; init; } = string.Empty;
    public string MessagePlaceholder { get; init; } = string.Empty;
    public string SubmitBtn { get; init; } = string.Empty;
    public string SendingBtn { get; init; } = string.Empty;
    public string WhatsAppDirect { get; init; } = string.Empty;
    public string SuccessTitle { get; init; } = string.Empty;
    public string SuccessBody { get; init; } = string.Empty;
    public string SendAnother { get; init; } = string.Empty;
    public string ValidationRequired { get; init; } = string.Empty;
    public string ValidationEmail { get; init; } = string.Empty;
}
