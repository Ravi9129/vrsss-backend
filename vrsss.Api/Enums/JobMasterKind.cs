namespace vrsss.Api.Enums;

/// <summary>The dropdown that a value belongs to. Work locations are cities.</summary>
public enum JobMasterKind
{
    Role,
    Team,
    Experience,
    WorkMode,
    EmploymentType,
    Ctc,

    /// <summary>Highest education on the application form.</summary>
    Education,

    /// <summary>Service on the contact form.</summary>
    EnquiryService,

    /// <summary>Industry of a client company.</summary>
    Industry,

    /// <summary>How an interview takes place, such as video call or in person.</summary>
    InterviewMode,

    /// <summary>Hiring status of an application, such as Shortlisted or HR round, in the order the team added them.</summary>
    ApplicationStatus
}
