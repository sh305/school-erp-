// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MongoDB.Driver;

/// <summary>Typed fields for the Dashboard screen.</summary>
public sealed class ScreenDashboardModel : ErpScreenModel
{

}

/// <summary>Screen-specific service contract for Dashboard.</summary>
public interface IScreenDashboardService : IErpScreenService
{
}

[ErpScreen("dashboard")]
public sealed class ScreenDashboardService(IMongoDatabase database)
    : ErpScreenService<ScreenDashboardModel>(database, "dashboard"), IScreenDashboardService
{
}

/// <summary>Typed fields for the Enquiry inbox screen.</summary>
public sealed class ScreenEnquiryInboxModel : ErpScreenModel
{
    [JsonPropertyName("parentName")]
    [Display(Name = "Parent / guardian")]
    [StringLength(2000)]
    [Required]
    public string? ParentName { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade applying for")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Enquiry inbox.</summary>
public interface IScreenEnquiryInboxService : IErpScreenService
{
}

[ErpScreen("enquiry-inbox")]
public sealed class ScreenEnquiryInboxService(IMongoDatabase database)
    : ErpScreenService<ScreenEnquiryInboxModel>(database, "enquiry-inbox"), IScreenEnquiryInboxService
{
}

/// <summary>Typed fields for the Applications screen.</summary>
public sealed class ScreenApplicationsModel : ErpScreenModel
{
    [JsonPropertyName("applicationNumber")]
    [Display(Name = "Application number")]
    [StringLength(2000)]
    [Required]
    public string? ApplicationNumber { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("submittedOn")]
    [Display(Name = "Submitted on")]
    public DateTimeOffset? SubmittedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Applications.</summary>
public interface IScreenApplicationsService : IErpScreenService
{
}

[ErpScreen("applications")]
public sealed class ScreenApplicationsService(IMongoDatabase database)
    : ErpScreenService<ScreenApplicationsModel>(database, "applications"), IScreenApplicationsService
{
}

/// <summary>Typed fields for the Admission interviews screen.</summary>
public sealed class ScreenAdmissionInterviewsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("interviewDate")]
    [Display(Name = "Interview date")]
    public DateTimeOffset? InterviewDate { get; init; }

    [JsonPropertyName("interviewer")]
    [Display(Name = "Interviewer")]
    [StringLength(2000)]
    public string? Interviewer { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Admission interviews.</summary>
public interface IScreenAdmissionInterviewsService : IErpScreenService
{
}

[ErpScreen("admission-interviews")]
public sealed class ScreenAdmissionInterviewsService(IMongoDatabase database)
    : ErpScreenService<ScreenAdmissionInterviewsModel>(database, "admission-interviews"), IScreenAdmissionInterviewsService
{
}

/// <summary>Typed fields for the Offers & enrollment screen.</summary>
public sealed class ScreenOffersEnrollmentModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("offerDate")]
    [Display(Name = "Offer date")]
    public DateTimeOffset? OfferDate { get; init; }

    [JsonPropertyName("enrollmentNumber")]
    [Display(Name = "Enrollment number")]
    [StringLength(2000)]
    public string? EnrollmentNumber { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Offers & enrollment.</summary>
public interface IScreenOffersEnrollmentService : IErpScreenService
{
}

[ErpScreen("offers-enrollment")]
public sealed class ScreenOffersEnrollmentService(IMongoDatabase database)
    : ErpScreenService<ScreenOffersEnrollmentModel>(database, "offers-enrollment"), IScreenOffersEnrollmentService
{
}

/// <summary>Typed fields for the Students screen.</summary>
public sealed class ScreenStudentDirectoryModel : ErpScreenModel
{
    [JsonPropertyName("studentNumber")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentNumber { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("guardian")]
    [Display(Name = "Parent / guardian")]
    [StringLength(2000)]
    public string? Guardian { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Students.</summary>
public interface IScreenStudentDirectoryService : IErpScreenService
{
}

[ErpScreen("student-directory")]
public sealed class ScreenStudentDirectoryService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDirectoryModel>(database, "student-directory"), IScreenStudentDirectoryService
{
}

/// <summary>Typed fields for the Guardians & contacts screen.</summary>
public sealed class ScreenGuardiansContactsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("guardianName")]
    [Display(Name = "Guardian name")]
    [StringLength(2000)]
    [Required]
    public string? GuardianName { get; init; }

    [JsonPropertyName("relationship")]
    [Display(Name = "Relationship")]
    [StringLength(2000)]
    public string? Relationship { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

}

/// <summary>Screen-specific service contract for Guardians & contacts.</summary>
public interface IScreenGuardiansContactsService : IErpScreenService
{
}

[ErpScreen("guardians-contacts")]
public sealed class ScreenGuardiansContactsService(IMongoDatabase database)
    : ErpScreenService<ScreenGuardiansContactsModel>(database, "guardians-contacts"), IScreenGuardiansContactsService
{
}

/// <summary>Typed fields for the Transfers & alumni screen.</summary>
public sealed class ScreenTransfersAlumniModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Last grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("leavingDate")]
    [Display(Name = "Leaving date")]
    public DateTimeOffset? LeavingDate { get; init; }

    [JsonPropertyName("destination")]
    [Display(Name = "New school / destination")]
    [StringLength(2000)]
    public string? Destination { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Transfers & alumni.</summary>
public interface IScreenTransfersAlumniService : IErpScreenService
{
}

[ErpScreen("transfers-alumni")]
public sealed class ScreenTransfersAlumniService(IMongoDatabase database)
    : ErpScreenService<ScreenTransfersAlumniModel>(database, "transfers-alumni"), IScreenTransfersAlumniService
{
}

/// <summary>Typed fields for the Classes & sections screen.</summary>
public sealed class ScreenClassesSectionsModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("classTeacher")]
    [Display(Name = "Class teacher")]
    [StringLength(2000)]
    public string? ClassTeacher { get; init; }

    [JsonPropertyName("room")]
    [Display(Name = "Room")]
    [StringLength(2000)]
    public string? Room { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Classes & sections.</summary>
public interface IScreenClassesSectionsService : IErpScreenService
{
}

[ErpScreen("classes-sections")]
public sealed class ScreenClassesSectionsService(IMongoDatabase database)
    : ErpScreenService<ScreenClassesSectionsModel>(database, "classes-sections"), IScreenClassesSectionsService
{
}

/// <summary>Typed fields for the Class & batch management screen.</summary>
public sealed class ScreenBatchManagementModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Class / batch name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Class & batch management.</summary>
public interface IScreenBatchManagementService : IErpScreenService
{
}

[ErpScreen("batch-management")]
public sealed class ScreenBatchManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenBatchManagementModel>(database, "batch-management"), IScreenBatchManagementService
{
}

/// <summary>Typed fields for the Subjects screen.</summary>
public sealed class ScreenSubjectsModel : ErpScreenModel
{
    [JsonPropertyName("subjectCode")]
    [Display(Name = "Subject code")]
    [StringLength(2000)]
    [Required]
    public string? SubjectCode { get; init; }

    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Assigned teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Subjects.</summary>
public interface IScreenSubjectsService : IErpScreenService
{
}

[ErpScreen("subjects")]
public sealed class ScreenSubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenSubjectsModel>(database, "subjects"), IScreenSubjectsService
{
}

/// <summary>Typed fields for the Teacher-subject mapping screen.</summary>
public sealed class ScreenTeacherSubjectMappingModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("periodsPerWeek")]
    [Display(Name = "Periods per week")]
    [Required]
    public decimal? PeriodsPerWeek { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    [Required]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Teacher-subject mapping.</summary>
public interface IScreenTeacherSubjectMappingService : IErpScreenService
{
}

[ErpScreen("teacher-subject-mapping")]
public sealed class ScreenTeacherSubjectMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherSubjectMappingModel>(database, "teacher-subject-mapping"), IScreenTeacherSubjectMappingService
{
}

/// <summary>Typed fields for the Class & subject allocation screen.</summary>
public sealed class ScreenSubjectAllocationModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("periodsPerWeek")]
    [Display(Name = "Periods per week")]
    public decimal? PeriodsPerWeek { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Class & subject allocation.</summary>
public interface IScreenSubjectAllocationService : IErpScreenService
{
}

[ErpScreen("subject-allocation")]
public sealed class ScreenSubjectAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenSubjectAllocationModel>(database, "subject-allocation"), IScreenSubjectAllocationService
{
}

/// <summary>Typed fields for the Student-subject mapping screen.</summary>
public sealed class ScreenStudentSubjectMappingModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Student-subject mapping.</summary>
public interface IScreenStudentSubjectMappingService : IErpScreenService
{
}

[ErpScreen("student-subject-mapping")]
public sealed class ScreenStudentSubjectMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentSubjectMappingModel>(database, "student-subject-mapping"), IScreenStudentSubjectMappingService
{
}

/// <summary>Typed fields for the Create teacher screen.</summary>
public sealed class ScreenCreateTeacherModel : ErpScreenModel
{
    [JsonPropertyName("employeeId")]
    [Display(Name = "Teacher ID")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Teacher name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Create teacher.</summary>
public interface IScreenCreateTeacherService : IErpScreenService
{
}

[ErpScreen("create-teacher")]
public sealed class ScreenCreateTeacherService(IMongoDatabase database)
    : ErpScreenService<ScreenCreateTeacherModel>(database, "create-teacher"), IScreenCreateTeacherService
{
}

/// <summary>Typed fields for the Map subjects screen.</summary>
public sealed class ScreenMapSubjectsModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Map subjects.</summary>
public interface IScreenMapSubjectsService : IErpScreenService
{
}

[ErpScreen("map-subjects")]
public sealed class ScreenMapSubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenMapSubjectsModel>(database, "map-subjects"), IScreenMapSubjectsService
{
}

/// <summary>Typed fields for the Auxiliary & activity subjects screen.</summary>
public sealed class ScreenAuxiliarySubjectsModel : ErpScreenModel
{
    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("subjectType")]
    [Display(Name = "Subject type")]
    [StringLength(2000)]
    public string? SubjectType { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Auxiliary & activity subjects.</summary>
public interface IScreenAuxiliarySubjectsService : IErpScreenService
{
}

[ErpScreen("auxiliary-subjects")]
public sealed class ScreenAuxiliarySubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenAuxiliarySubjectsModel>(database, "auxiliary-subjects"), IScreenAuxiliarySubjectsService
{
}

/// <summary>Typed fields for the Section allotment screen.</summary>
public sealed class ScreenSectionAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Section allotment.</summary>
public interface IScreenSectionAllotmentService : IErpScreenService
{
}

[ErpScreen("section-allotment")]
public sealed class ScreenSectionAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenSectionAllotmentModel>(database, "section-allotment"), IScreenSectionAllotmentService
{
}

/// <summary>Typed fields for the Batch-wise lab allocation screen.</summary>
public sealed class ScreenLabBatchAllocationModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("batchName")]
    [Display(Name = "Batch name")]
    [StringLength(2000)]
    [Required]
    public string? BatchName { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

}

/// <summary>Screen-specific service contract for Batch-wise lab allocation.</summary>
public interface IScreenLabBatchAllocationService : IErpScreenService
{
}

[ErpScreen("lab-batch-allocation")]
public sealed class ScreenLabBatchAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenLabBatchAllocationModel>(database, "lab-batch-allocation"), IScreenLabBatchAllocationService
{
}

/// <summary>Typed fields for the Class timetable screen.</summary>
public sealed class ScreenTimetableModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("day")]
    [Display(Name = "Day")]
    [StringLength(2000)]
    public string? Day { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

}

/// <summary>Screen-specific service contract for Class timetable.</summary>
public interface IScreenTimetableService : IErpScreenService
{
}

[ErpScreen("timetable")]
public sealed class ScreenTimetableService(IMongoDatabase database)
    : ErpScreenService<ScreenTimetableModel>(database, "timetable"), IScreenTimetableService
{
}

/// <summary>Typed fields for the Automatic timetable generation screen.</summary>
public sealed class ScreenAutoTimetableGenerationModel : ErpScreenModel
{
    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("periodsPerDay")]
    [Display(Name = "Periods per day")]
    public decimal? PeriodsPerDay { get; init; }

    [JsonPropertyName("schoolDays")]
    [Display(Name = "School days")]
    [StringLength(2000)]
    public string? SchoolDays { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Automatic timetable generation.</summary>
public interface IScreenAutoTimetableGenerationService : IErpScreenService
{
}

[ErpScreen("auto-timetable-generation")]
public sealed class ScreenAutoTimetableGenerationService(IMongoDatabase database)
    : ErpScreenService<ScreenAutoTimetableGenerationModel>(database, "auto-timetable-generation"), IScreenAutoTimetableGenerationService
{
}

/// <summary>Typed fields for the Time slots & breaks screen.</summary>
public sealed class ScreenTimeSlotsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Period / break name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Start time")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "End time")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("periodOrder")]
    [Display(Name = "Order")]
    public decimal? PeriodOrder { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Time slots & breaks.</summary>
public interface IScreenTimeSlotsService : IErpScreenService
{
}

[ErpScreen("time-slots")]
public sealed class ScreenTimeSlotsService(IMongoDatabase database)
    : ErpScreenService<ScreenTimeSlotsModel>(database, "time-slots"), IScreenTimeSlotsService
{
}

/// <summary>Typed fields for the Teacher availability screen.</summary>
public sealed class ScreenTeacherAvailabilityModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("day")]
    [Display(Name = "Day")]
    [StringLength(2000)]
    public string? Day { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("availability")]
    [Display(Name = "Availability")]
    [StringLength(2000)]
    public string? Availability { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Teacher availability.</summary>
public interface IScreenTeacherAvailabilityService : IErpScreenService
{
}

[ErpScreen("teacher-availability")]
public sealed class ScreenTeacherAvailabilityService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherAvailabilityModel>(database, "teacher-availability"), IScreenTeacherAvailabilityService
{
}

/// <summary>Typed fields for the Teacher lecture allotment screen.</summary>
public sealed class ScreenTeacherLectureAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("periodsPerWeek")]
    [Display(Name = "Periods per week")]
    public decimal? PeriodsPerWeek { get; init; }

}

/// <summary>Screen-specific service contract for Teacher lecture allotment.</summary>
public interface IScreenTeacherLectureAllotmentService : IErpScreenService
{
}

[ErpScreen("teacher-lecture-allotment")]
public sealed class ScreenTeacherLectureAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureAllotmentModel>(database, "teacher-lecture-allotment"), IScreenTeacherLectureAllotmentService
{
}

/// <summary>Typed fields for the Assign number of classes screen.</summary>
public sealed class ScreenAssignClassesModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("classesPerWeek")]
    [Display(Name = "Classes per week")]
    [Required]
    public decimal? ClassesPerWeek { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Assign number of classes.</summary>
public interface IScreenAssignClassesService : IErpScreenService
{
}

[ErpScreen("assign-classes")]
public sealed class ScreenAssignClassesService(IMongoDatabase database)
    : ErpScreenService<ScreenAssignClassesModel>(database, "assign-classes"), IScreenAssignClassesService
{
}

/// <summary>Typed fields for the Fixed periods screen.</summary>
public sealed class ScreenFixedPeriodsModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("day")]
    [Display(Name = "Day")]
    [StringLength(2000)]
    public string? Day { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

}

/// <summary>Screen-specific service contract for Fixed periods.</summary>
public interface IScreenFixedPeriodsService : IErpScreenService
{
}

[ErpScreen("fixed-periods")]
public sealed class ScreenFixedPeriodsService(IMongoDatabase database)
    : ErpScreenService<ScreenFixedPeriodsModel>(database, "fixed-periods"), IScreenFixedPeriodsService
{
}

/// <summary>Typed fields for the Manual timetable screen.</summary>
public sealed class ScreenManualTimetableModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("day")]
    [Display(Name = "Day")]
    [StringLength(2000)]
    public string? Day { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

}

/// <summary>Screen-specific service contract for Manual timetable.</summary>
public interface IScreenManualTimetableService : IErpScreenService
{
}

[ErpScreen("manual-timetable")]
public sealed class ScreenManualTimetableService(IMongoDatabase database)
    : ErpScreenService<ScreenManualTimetableModel>(database, "manual-timetable"), IScreenManualTimetableService
{
}

/// <summary>Typed fields for the Daily classes screen.</summary>
public sealed class ScreenDailyClassesModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Daily classes.</summary>
public interface IScreenDailyClassesService : IErpScreenService
{
}

[ErpScreen("daily-classes")]
public sealed class ScreenDailyClassesService(IMongoDatabase database)
    : ErpScreenService<ScreenDailyClassesModel>(database, "daily-classes"), IScreenDailyClassesService
{
}

/// <summary>Typed fields for the Period extension & suspension screen.</summary>
public sealed class ScreenPeriodExtensionModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Period extension & suspension.</summary>
public interface IScreenPeriodExtensionService : IErpScreenService
{
}

[ErpScreen("period-extension")]
public sealed class ScreenPeriodExtensionService(IMongoDatabase database)
    : ErpScreenService<ScreenPeriodExtensionModel>(database, "period-extension"), IScreenPeriodExtensionService
{
}

/// <summary>Typed fields for the Recorded lessons screen.</summary>
public sealed class ScreenRecordedLessonsModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Lesson title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

}

/// <summary>Screen-specific service contract for Recorded lessons.</summary>
public interface IScreenRecordedLessonsService : IErpScreenService
{
}

[ErpScreen("recorded-lessons")]
public sealed class ScreenRecordedLessonsService(IMongoDatabase database)
    : ErpScreenService<ScreenRecordedLessonsModel>(database, "recorded-lessons"), IScreenRecordedLessonsService
{
}

/// <summary>Typed fields for the Study materials screen.</summary>
public sealed class ScreenStudyMaterialsModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Material title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("validUntil")]
    [Display(Name = "Available until")]
    public DateTimeOffset? ValidUntil { get; init; }

}

/// <summary>Screen-specific service contract for Study materials.</summary>
public interface IScreenStudyMaterialsService : IErpScreenService
{
}

[ErpScreen("study-materials")]
public sealed class ScreenStudyMaterialsService(IMongoDatabase database)
    : ErpScreenService<ScreenStudyMaterialsModel>(database, "study-materials"), IScreenStudyMaterialsService
{
}

/// <summary>Typed fields for the Homework & assignments screen.</summary>
public sealed class ScreenHomeworkAssignmentsModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Assignment")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Homework & assignments.</summary>
public interface IScreenHomeworkAssignmentsService : IErpScreenService
{
}

[ErpScreen("homework-assignments")]
public sealed class ScreenHomeworkAssignmentsService(IMongoDatabase database)
    : ErpScreenService<ScreenHomeworkAssignmentsModel>(database, "homework-assignments"), IScreenHomeworkAssignmentsService
{
}

/// <summary>Typed fields for the Question bank screen.</summary>
public sealed class ScreenQuestionBankModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Question / topic")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("difficulty")]
    [Display(Name = "Difficulty")]
    [StringLength(2000)]
    public string? Difficulty { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Question bank.</summary>
public interface IScreenQuestionBankService : IErpScreenService
{
}

[ErpScreen("question-bank")]
public sealed class ScreenQuestionBankService(IMongoDatabase database)
    : ErpScreenService<ScreenQuestionBankModel>(database, "question-bank"), IScreenQuestionBankService
{
}

/// <summary>Typed fields for the MCQ / subjective download screen.</summary>
public sealed class ScreenMcqDownloadModel : ErpScreenModel
{
    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("questionType")]
    [Display(Name = "Question type")]
    [StringLength(2000)]
    public string? QuestionType { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

}

/// <summary>Screen-specific service contract for MCQ / subjective download.</summary>
public interface IScreenMcqDownloadService : IErpScreenService
{
}

[ErpScreen("mcq-download")]
public sealed class ScreenMcqDownloadService(IMongoDatabase database)
    : ErpScreenService<ScreenMcqDownloadModel>(database, "mcq-download"), IScreenMcqDownloadService
{
}

/// <summary>Typed fields for the Lesson plans screen.</summary>
public sealed class ScreenLessonPlansModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Lesson title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Lesson date")]
    public DateTimeOffset? Date { get; init; }

}

/// <summary>Screen-specific service contract for Lesson plans.</summary>
public interface IScreenLessonPlansService : IErpScreenService
{
}

[ErpScreen("lesson-plans")]
public sealed class ScreenLessonPlansService(IMongoDatabase database)
    : ErpScreenService<ScreenLessonPlansModel>(database, "lesson-plans"), IScreenLessonPlansService
{
}

/// <summary>Typed fields for the Teacher lecture diary screen.</summary>
public sealed class ScreenTeacherLectureModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("topic")]
    [Display(Name = "Topic covered")]
    [StringLength(2000)]
    public string? Topic { get; init; }

}

/// <summary>Screen-specific service contract for Teacher lecture diary.</summary>
public interface IScreenTeacherLectureService : IErpScreenService
{
}

[ErpScreen("teacher-lecture")]
public sealed class ScreenTeacherLectureService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureModel>(database, "teacher-lecture"), IScreenTeacherLectureService
{
}

/// <summary>Typed fields for the Staff diary screen.</summary>
public sealed class ScreenStaffDiaryModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Staff member")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("title")]
    [Display(Name = "Entry title")]
    [StringLength(2000)]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Notes")]
    [StringLength(2000)]
    public string? Description { get; init; }

}

/// <summary>Screen-specific service contract for Staff diary.</summary>
public interface IScreenStaffDiaryService : IErpScreenService
{
}

[ErpScreen("staff-diary")]
public sealed class ScreenStaffDiaryService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffDiaryModel>(database, "staff-diary"), IScreenStaffDiaryService
{
}

/// <summary>Typed fields for the Teacher diary screen.</summary>
public sealed class ScreenTeacherDiaryModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("title")]
    [Display(Name = "Topic covered")]
    [StringLength(2000)]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Notes")]
    [StringLength(2000)]
    public string? Description { get; init; }

}

/// <summary>Screen-specific service contract for Teacher diary.</summary>
public interface IScreenTeacherDiaryService : IErpScreenService
{
}

[ErpScreen("teacher-diary")]
public sealed class ScreenTeacherDiaryService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherDiaryModel>(database, "teacher-diary"), IScreenTeacherDiaryService
{
}

/// <summary>Typed fields for the Student attendance screen.</summary>
public sealed class ScreenStudentAttendanceModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Student attendance.</summary>
public interface IScreenStudentAttendanceService : IErpScreenService
{
}

[ErpScreen("student-attendance")]
public sealed class ScreenStudentAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentAttendanceModel>(database, "student-attendance"), IScreenStudentAttendanceService
{
}

/// <summary>Typed fields for the Staff attendance screen.</summary>
public sealed class ScreenStaffAttendanceModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Staff attendance.</summary>
public interface IScreenStaffAttendanceService : IErpScreenService
{
}

[ErpScreen("staff-attendance")]
public sealed class ScreenStaffAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffAttendanceModel>(database, "staff-attendance"), IScreenStaffAttendanceService
{
}

/// <summary>Typed fields for the Attendance details screen.</summary>
public sealed class ScreenAttendanceDetailsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

}

/// <summary>Screen-specific service contract for Attendance details.</summary>
public interface IScreenAttendanceDetailsService : IErpScreenService
{
}

[ErpScreen("attendance-details")]
public sealed class ScreenAttendanceDetailsService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceDetailsModel>(database, "attendance-details"), IScreenAttendanceDetailsService
{
}

/// <summary>Typed fields for the Attendance report screen.</summary>
public sealed class ScreenAttendanceReportModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

}

/// <summary>Screen-specific service contract for Attendance report.</summary>
public interface IScreenAttendanceReportService : IErpScreenService
{
}

[ErpScreen("attendance-report")]
public sealed class ScreenAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceReportModel>(database, "attendance-report"), IScreenAttendanceReportService
{
}

/// <summary>Typed fields for the Subject-wise attendance report screen.</summary>
public sealed class ScreenStudentSubjectAttendanceReportModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Subject-wise attendance report.</summary>
public interface IScreenStudentSubjectAttendanceReportService : IErpScreenService
{
}

[ErpScreen("student-subject-attendance-report")]
public sealed class ScreenStudentSubjectAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentSubjectAttendanceReportModel>(database, "student-subject-attendance-report"), IScreenStudentSubjectAttendanceReportService
{
}

/// <summary>Typed fields for the Student total attendance screen.</summary>
public sealed class ScreenStudentTotalAttendanceModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("attendancePercentage")]
    [Display(Name = "Attendance percentage")]
    public decimal? AttendancePercentage { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Student total attendance.</summary>
public interface IScreenStudentTotalAttendanceService : IErpScreenService
{
}

[ErpScreen("student-total-attendance")]
public sealed class ScreenStudentTotalAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentTotalAttendanceModel>(database, "student-total-attendance"), IScreenStudentTotalAttendanceService
{
}

/// <summary>Typed fields for the Teacher attendance screen.</summary>
public sealed class ScreenTeacherAttendanceModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

    [JsonPropertyName("remarks")]
    [Display(Name = "Remarks")]
    [StringLength(2000)]
    public string? Remarks { get; init; }

}

/// <summary>Screen-specific service contract for Teacher attendance.</summary>
public interface IScreenTeacherAttendanceService : IErpScreenService
{
}

[ErpScreen("teacher-attendance")]
public sealed class ScreenTeacherAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherAttendanceModel>(database, "teacher-attendance"), IScreenTeacherAttendanceService
{
}

/// <summary>Typed fields for the Teacher periods screen.</summary>
public sealed class ScreenTeacherPeriodsModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("periodsAssigned")]
    [Display(Name = "Periods assigned")]
    public decimal? PeriodsAssigned { get; init; }

    [JsonPropertyName("periodsCompleted")]
    [Display(Name = "Periods completed")]
    public decimal? PeriodsCompleted { get; init; }

}

/// <summary>Screen-specific service contract for Teacher periods.</summary>
public interface IScreenTeacherPeriodsService : IErpScreenService
{
}

[ErpScreen("teacher-periods")]
public sealed class ScreenTeacherPeriodsService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherPeriodsModel>(database, "teacher-periods"), IScreenTeacherPeriodsService
{
}

/// <summary>Typed fields for the Teacher total lectures screen.</summary>
public sealed class ScreenTeacherTotalLectureModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("lecturesAssigned")]
    [Display(Name = "Lectures assigned")]
    public decimal? LecturesAssigned { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

}

/// <summary>Screen-specific service contract for Teacher total lectures.</summary>
public interface IScreenTeacherTotalLectureService : IErpScreenService
{
}

[ErpScreen("teacher-total-lecture")]
public sealed class ScreenTeacherTotalLectureService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherTotalLectureModel>(database, "teacher-total-lecture"), IScreenTeacherTotalLectureService
{
}

/// <summary>Typed fields for the Teacher monthly performance screen.</summary>
public sealed class ScreenTeacherMonthlyPerformanceModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Month")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("attendancePercentage")]
    [Display(Name = "Attendance percentage")]
    public decimal? AttendancePercentage { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

}

/// <summary>Screen-specific service contract for Teacher monthly performance.</summary>
public interface IScreenTeacherMonthlyPerformanceService : IErpScreenService
{
}

[ErpScreen("teacher-monthly-performance")]
public sealed class ScreenTeacherMonthlyPerformanceService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherMonthlyPerformanceModel>(database, "teacher-monthly-performance"), IScreenTeacherMonthlyPerformanceService
{
}

/// <summary>Typed fields for the Teacher present report screen.</summary>
public sealed class ScreenTeacherPresentReportModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Teacher present report.</summary>
public interface IScreenTeacherPresentReportService : IErpScreenService
{
}

[ErpScreen("teacher-present-report")]
public sealed class ScreenTeacherPresentReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherPresentReportModel>(database, "teacher-present-report"), IScreenTeacherPresentReportService
{
}

/// <summary>Typed fields for the Teacher-subject mapping report screen.</summary>
public sealed class ScreenTeacherSubjectMappingReportModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Teacher-subject mapping report.</summary>
public interface IScreenTeacherSubjectMappingReportService : IErpScreenService
{
}

[ErpScreen("teacher-subject-mapping-report")]
public sealed class ScreenTeacherSubjectMappingReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherSubjectMappingReportModel>(database, "teacher-subject-mapping-report"), IScreenTeacherSubjectMappingReportService
{
}

/// <summary>Typed fields for the Teacher lecture reports screen.</summary>
public sealed class ScreenTeacherLectureReportModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("lecturesAssigned")]
    [Display(Name = "Lectures assigned")]
    public decimal? LecturesAssigned { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Teacher lecture reports.</summary>
public interface IScreenTeacherLectureReportService : IErpScreenService
{
}

[ErpScreen("teacher-lecture-report")]
public sealed class ScreenTeacherLectureReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureReportModel>(database, "teacher-lecture-report"), IScreenTeacherLectureReportService
{
}

/// <summary>Typed fields for the Timetable vs attendance screen.</summary>
public sealed class ScreenTimetableAttendanceReportModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Timetable vs attendance.</summary>
public interface IScreenTimetableAttendanceReportService : IErpScreenService
{
}

[ErpScreen("timetable-attendance-report")]
public sealed class ScreenTimetableAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTimetableAttendanceReportModel>(database, "timetable-attendance-report"), IScreenTimetableAttendanceReportService
{
}

/// <summary>Typed fields for the Upload reports screen.</summary>
public sealed class ScreenUploadReportModel : ErpScreenModel
{
    [JsonPropertyName("reportName")]
    [Display(Name = "Report name")]
    [StringLength(2000)]
    [Required]
    public string? ReportName { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Report date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Upload reports.</summary>
public interface IScreenUploadReportService : IErpScreenService
{
}

[ErpScreen("upload-report")]
public sealed class ScreenUploadReportService(IMongoDatabase database)
    : ErpScreenService<ScreenUploadReportModel>(database, "upload-report"), IScreenUploadReportService
{
}

/// <summary>Typed fields for the Student class register screen.</summary>
public sealed class ScreenStudentRegisterModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Student class register.</summary>
public interface IScreenStudentRegisterService : IErpScreenService
{
}

[ErpScreen("student-register")]
public sealed class ScreenStudentRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentRegisterModel>(database, "student-register"), IScreenStudentRegisterService
{
}

/// <summary>Typed fields for the Student documents screen.</summary>
public sealed class ScreenStudentDocumentsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("documentType")]
    [Display(Name = "Document type")]
    [StringLength(2000)]
    public string? DocumentType { get; init; }

    [JsonPropertyName("documentNumber")]
    [Display(Name = "Document number")]
    [StringLength(2000)]
    public string? DocumentNumber { get; init; }

    [JsonPropertyName("expiryDate")]
    [Display(Name = "Expiry date")]
    public DateTimeOffset? ExpiryDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Student documents.</summary>
public interface IScreenStudentDocumentsService : IErpScreenService
{
}

[ErpScreen("student-documents")]
public sealed class ScreenStudentDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDocumentsModel>(database, "student-documents"), IScreenStudentDocumentsService
{
}

/// <summary>Typed fields for the Student dashboard screen.</summary>
public sealed class ScreenStudentDashboardModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Student dashboard.</summary>
public interface IScreenStudentDashboardService : IErpScreenService
{
}

[ErpScreen("student-dashboard")]
public sealed class ScreenStudentDashboardService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDashboardModel>(database, "student-dashboard"), IScreenStudentDashboardService
{
}

/// <summary>Typed fields for the Search mapping screen.</summary>
public sealed class ScreenSearchMappingModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

}

/// <summary>Screen-specific service contract for Search mapping.</summary>
public interface IScreenSearchMappingService : IErpScreenService
{
}

[ErpScreen("search-mapping")]
public sealed class ScreenSearchMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenSearchMappingModel>(database, "search-mapping"), IScreenSearchMappingService
{
}

/// <summary>Typed fields for the Teacher documents screen.</summary>
public sealed class ScreenTeacherDocumentsModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("documentType")]
    [Display(Name = "Document type")]
    [StringLength(2000)]
    public string? DocumentType { get; init; }

    [JsonPropertyName("documentName")]
    [Display(Name = "Document name")]
    [StringLength(2000)]
    public string? DocumentName { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Upload date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Teacher documents.</summary>
public interface IScreenTeacherDocumentsService : IErpScreenService
{
}

[ErpScreen("teacher-documents")]
public sealed class ScreenTeacherDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherDocumentsModel>(database, "teacher-documents"), IScreenTeacherDocumentsService
{
}

/// <summary>Typed fields for the Exam schedules screen.</summary>
public sealed class ScreenExaminationsModel : ErpScreenModel
{
    [JsonPropertyName("examName")]
    [Display(Name = "Examination")]
    [StringLength(2000)]
    [Required]
    public string? ExamName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("startDate")]
    [Display(Name = "Start date")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [Display(Name = "End date")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Exam schedules.</summary>
public interface IScreenExaminationsService : IErpScreenService
{
}

[ErpScreen("examinations")]
public sealed class ScreenExaminationsService(IMongoDatabase database)
    : ErpScreenService<ScreenExaminationsModel>(database, "examinations"), IScreenExaminationsService
{
}

/// <summary>Typed fields for the Marks & results screen.</summary>
public sealed class ScreenExamResultsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("examName")]
    [Display(Name = "Examination")]
    [StringLength(2000)]
    public string? ExamName { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("marks")]
    [Display(Name = "Marks")]
    public decimal? Marks { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

}

/// <summary>Screen-specific service contract for Marks & results.</summary>
public interface IScreenExamResultsService : IErpScreenService
{
}

[ErpScreen("exam-results")]
public sealed class ScreenExamResultsService(IMongoDatabase database)
    : ErpScreenService<ScreenExamResultsModel>(database, "exam-results"), IScreenExamResultsService
{
}

/// <summary>Typed fields for the Report cards screen.</summary>
public sealed class ScreenReportCardsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("term")]
    [Display(Name = "Term")]
    [StringLength(2000)]
    public string? Term { get; init; }

    [JsonPropertyName("overallGrade")]
    [Display(Name = "Overall grade")]
    [StringLength(2000)]
    public string? OverallGrade { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Report cards.</summary>
public interface IScreenReportCardsService : IErpScreenService
{
}

[ErpScreen("report-cards")]
public sealed class ScreenReportCardsService(IMongoDatabase database)
    : ErpScreenService<ScreenReportCardsModel>(database, "report-cards"), IScreenReportCardsService
{
}

/// <summary>Typed fields for the Employee records screen.</summary>
public sealed class ScreenEmployeesModel : ErpScreenModel
{
    [JsonPropertyName("employeeId")]
    [Display(Name = "Employee ID")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("designation")]
    [Display(Name = "Designation")]
    [StringLength(2000)]
    public string? Designation { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Employee records.</summary>
public interface IScreenEmployeesService : IErpScreenService
{
}

[ErpScreen("employees")]
public sealed class ScreenEmployeesService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeesModel>(database, "employees"), IScreenEmployeesService
{
}

/// <summary>Typed fields for the Recruitment & vacancies screen.</summary>
public sealed class ScreenRecruitmentModel : ErpScreenModel
{
    [JsonPropertyName("jobTitle")]
    [Display(Name = "Job title")]
    [StringLength(2000)]
    [Required]
    public string? JobTitle { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("openings")]
    [Display(Name = "Open positions")]
    public decimal? Openings { get; init; }

    [JsonPropertyName("closingDate")]
    [Display(Name = "Closing date")]
    public DateTimeOffset? ClosingDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Recruitment & vacancies.</summary>
public interface IScreenRecruitmentService : IErpScreenService
{
}

[ErpScreen("recruitment")]
public sealed class ScreenRecruitmentService(IMongoDatabase database)
    : ErpScreenService<ScreenRecruitmentModel>(database, "recruitment"), IScreenRecruitmentService
{
}

/// <summary>Typed fields for the Interview panels & candidates screen.</summary>
public sealed class ScreenInterviewPanelsModel : ErpScreenModel
{
    [JsonPropertyName("jobTitle")]
    [Display(Name = "Vacancy")]
    [StringLength(2000)]
    [Required]
    public string? JobTitle { get; init; }

    [JsonPropertyName("candidateName")]
    [Display(Name = "Candidate name")]
    [StringLength(2000)]
    [Required]
    public string? CandidateName { get; init; }

    [JsonPropertyName("interviewer")]
    [Display(Name = "Panel member")]
    [StringLength(2000)]
    public string? Interviewer { get; init; }

    [JsonPropertyName("interviewDate")]
    [Display(Name = "Interview date")]
    public DateTimeOffset? InterviewDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Interview panels & candidates.</summary>
public interface IScreenInterviewPanelsService : IErpScreenService
{
}

[ErpScreen("interview-panels")]
public sealed class ScreenInterviewPanelsService(IMongoDatabase database)
    : ErpScreenService<ScreenInterviewPanelsModel>(database, "interview-panels"), IScreenInterviewPanelsService
{
}

/// <summary>Typed fields for the Departments & designations screen.</summary>
public sealed class ScreenDepartmentsDesignationsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("type")]
    [Display(Name = "Department or designation")]
    [StringLength(2000)]
    public string? Type { get; init; }

    [JsonPropertyName("manager")]
    [Display(Name = "Manager")]
    [StringLength(2000)]
    public string? Manager { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Departments & designations.</summary>
public interface IScreenDepartmentsDesignationsService : IErpScreenService
{
}

[ErpScreen("departments-designations")]
public sealed class ScreenDepartmentsDesignationsService(IMongoDatabase database)
    : ErpScreenService<ScreenDepartmentsDesignationsModel>(database, "departments-designations"), IScreenDepartmentsDesignationsService
{
}

/// <summary>Typed fields for the Staff attendance register screen.</summary>
public sealed class ScreenStaffAttendanceRegisterModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Staff attendance register.</summary>
public interface IScreenStaffAttendanceRegisterService : IErpScreenService
{
}

[ErpScreen("staff-attendance-register")]
public sealed class ScreenStaffAttendanceRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffAttendanceRegisterModel>(database, "staff-attendance-register"), IScreenStaffAttendanceRegisterService
{
}

/// <summary>Typed fields for the Attendance regularization screen.</summary>
public sealed class ScreenAttendanceRegularizationModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("requestedCheckIn")]
    [Display(Name = "Requested check-in")]
    [StringLength(2000)]
    public string? RequestedCheckIn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Attendance regularization.</summary>
public interface IScreenAttendanceRegularizationService : IErpScreenService
{
}

[ErpScreen("attendance-regularization")]
public sealed class ScreenAttendanceRegularizationService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceRegularizationModel>(database, "attendance-regularization"), IScreenAttendanceRegularizationService
{
}

/// <summary>Typed fields for the Monthly attendance processing screen.</summary>
public sealed class ScreenAttendanceProcessingModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Month / period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("workingDays")]
    [Display(Name = "Working days")]
    public decimal? WorkingDays { get; init; }

    [JsonPropertyName("processedOn")]
    [Display(Name = "Processed on")]
    public DateTimeOffset? ProcessedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Monthly attendance processing.</summary>
public interface IScreenAttendanceProcessingService : IErpScreenService
{
}

[ErpScreen("attendance-processing")]
public sealed class ScreenAttendanceProcessingService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceProcessingModel>(database, "attendance-processing"), IScreenAttendanceProcessingService
{
}

/// <summary>Typed fields for the Leave requests & approvals screen.</summary>
public sealed class ScreenLeaveRequestsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("leaveType")]
    [Display(Name = "Leave type")]
    [StringLength(2000)]
    public string? LeaveType { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Leave requests & approvals.</summary>
public interface IScreenLeaveRequestsService : IErpScreenService
{
}

[ErpScreen("leave-requests")]
public sealed class ScreenLeaveRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenLeaveRequestsModel>(database, "leave-requests"), IScreenLeaveRequestsService
{
}

/// <summary>Typed fields for the Leave balances screen.</summary>
public sealed class ScreenLeaveBalancesModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("leaveType")]
    [Display(Name = "Leave type")]
    [StringLength(2000)]
    public string? LeaveType { get; init; }

    [JsonPropertyName("openingBalance")]
    [Display(Name = "Opening balance")]
    public decimal? OpeningBalance { get; init; }

    [JsonPropertyName("used")]
    [Display(Name = "Used")]
    public decimal? Used { get; init; }

    [JsonPropertyName("remaining")]
    [Display(Name = "Remaining")]
    public decimal? Remaining { get; init; }

}

/// <summary>Screen-specific service contract for Leave balances.</summary>
public interface IScreenLeaveBalancesService : IErpScreenService
{
}

[ErpScreen("leave-balances")]
public sealed class ScreenLeaveBalancesService(IMongoDatabase database)
    : ErpScreenService<ScreenLeaveBalancesModel>(database, "leave-balances"), IScreenLeaveBalancesService
{
}

/// <summary>Typed fields for the Holidays & shifts screen.</summary>
public sealed class ScreenHolidaysShiftsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Holiday / shift name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Start time")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "End time")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Holidays & shifts.</summary>
public interface IScreenHolidaysShiftsService : IErpScreenService
{
}

[ErpScreen("holidays-shifts")]
public sealed class ScreenHolidaysShiftsService(IMongoDatabase database)
    : ErpScreenService<ScreenHolidaysShiftsModel>(database, "holidays-shifts"), IScreenHolidaysShiftsService
{
}

/// <summary>Typed fields for the Employee documents screen.</summary>
public sealed class ScreenEmployeeDocumentsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("documentType")]
    [Display(Name = "Document type")]
    [StringLength(2000)]
    public string? DocumentType { get; init; }

    [JsonPropertyName("documentNumber")]
    [Display(Name = "Document number")]
    [StringLength(2000)]
    public string? DocumentNumber { get; init; }

    [JsonPropertyName("expiryDate")]
    [Display(Name = "Expiry date")]
    public DateTimeOffset? ExpiryDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Employee documents.</summary>
public interface IScreenEmployeeDocumentsService : IErpScreenService
{
}

[ErpScreen("employee-documents")]
public sealed class ScreenEmployeeDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeeDocumentsModel>(database, "employee-documents"), IScreenEmployeeDocumentsService
{
}

/// <summary>Typed fields for the Salary structures screen.</summary>
public sealed class ScreenSalaryStructuresModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Structure name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("designation")]
    [Display(Name = "Designation")]
    [StringLength(2000)]
    public string? Designation { get; init; }

    [JsonPropertyName("basicSalary")]
    [Display(Name = "Basic salary")]
    public decimal? BasicSalary { get; init; }

    [JsonPropertyName("effectiveFrom")]
    [Display(Name = "Effective from")]
    public DateTimeOffset? EffectiveFrom { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Salary structures.</summary>
public interface IScreenSalaryStructuresService : IErpScreenService
{
}

[ErpScreen("salary-structures")]
public sealed class ScreenSalaryStructuresService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryStructuresModel>(database, "salary-structures"), IScreenSalaryStructuresService
{
}

/// <summary>Typed fields for the Payroll processing screen.</summary>
public sealed class ScreenPayrollProcessingModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("grossPay")]
    [Display(Name = "Gross pay")]
    public decimal? GrossPay { get; init; }

    [JsonPropertyName("deductions")]
    [Display(Name = "Deductions")]
    public decimal? Deductions { get; init; }

    [JsonPropertyName("netPay")]
    [Display(Name = "Net pay")]
    public decimal? NetPay { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Payroll processing.</summary>
public interface IScreenPayrollProcessingService : IErpScreenService
{
}

[ErpScreen("payroll-processing")]
public sealed class ScreenPayrollProcessingService(IMongoDatabase database)
    : ErpScreenService<ScreenPayrollProcessingModel>(database, "payroll-processing"), IScreenPayrollProcessingService
{
}

/// <summary>Typed fields for the Salary register screen.</summary>
public sealed class ScreenSalaryRegisterModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("employeeCount")]
    [Display(Name = "Employees")]
    public decimal? EmployeeCount { get; init; }

    [JsonPropertyName("totalPay")]
    [Display(Name = "Total salary")]
    public decimal? TotalPay { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Salary register.</summary>
public interface IScreenSalaryRegisterService : IErpScreenService
{
}

[ErpScreen("salary-register")]
public sealed class ScreenSalaryRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryRegisterModel>(database, "salary-register"), IScreenSalaryRegisterService
{
}

/// <summary>Typed fields for the Payslips screen.</summary>
public sealed class ScreenPayslipsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("netPay")]
    [Display(Name = "Net pay")]
    public decimal? NetPay { get; init; }

    [JsonPropertyName("paymentDate")]
    [Display(Name = "Payment date")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Payslips.</summary>
public interface IScreenPayslipsService : IErpScreenService
{
}

[ErpScreen("payslips")]
public sealed class ScreenPayslipsService(IMongoDatabase database)
    : ErpScreenService<ScreenPayslipsModel>(database, "payslips"), IScreenPayslipsService
{
}

/// <summary>Typed fields for the Allowances & deductions screen.</summary>
public sealed class ScreenAllowancesDeductionsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Component name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("type")]
    [Display(Name = "Allowance or deduction")]
    [StringLength(2000)]
    public string? Type { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Allowances & deductions.</summary>
public interface IScreenAllowancesDeductionsService : IErpScreenService
{
}

[ErpScreen("allowances-deductions")]
public sealed class ScreenAllowancesDeductionsService(IMongoDatabase database)
    : ErpScreenService<ScreenAllowancesDeductionsModel>(database, "allowances-deductions"), IScreenAllowancesDeductionsService
{
}

/// <summary>Typed fields for the Monthly employee allowances screen.</summary>
public sealed class ScreenMonthlyAllowancesModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("allowance")]
    [Display(Name = "Allowance")]
    public decimal? Allowance { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Monthly employee allowances.</summary>
public interface IScreenMonthlyAllowancesService : IErpScreenService
{
}

[ErpScreen("monthly-allowances")]
public sealed class ScreenMonthlyAllowancesService(IMongoDatabase database)
    : ErpScreenService<ScreenMonthlyAllowancesModel>(database, "monthly-allowances"), IScreenMonthlyAllowancesService
{
}

/// <summary>Typed fields for the Monthly employee deductions screen.</summary>
public sealed class ScreenMonthlyDeductionsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("deduction")]
    [Display(Name = "Deduction")]
    public decimal? Deduction { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Monthly employee deductions.</summary>
public interface IScreenMonthlyDeductionsService : IErpScreenService
{
}

[ErpScreen("monthly-deductions")]
public sealed class ScreenMonthlyDeductionsService(IMongoDatabase database)
    : ErpScreenService<ScreenMonthlyDeductionsModel>(database, "monthly-deductions"), IScreenMonthlyDeductionsService
{
}

/// <summary>Typed fields for the Employee loans & advances screen.</summary>
public sealed class ScreenEmployeeLoansModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("loanType")]
    [Display(Name = "Loan / advance type")]
    [StringLength(2000)]
    public string? LoanType { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("installment")]
    [Display(Name = "Monthly installment")]
    public decimal? Installment { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Employee loans & advances.</summary>
public interface IScreenEmployeeLoansService : IErpScreenService
{
}

[ErpScreen("employee-loans")]
public sealed class ScreenEmployeeLoansService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeeLoansModel>(database, "employee-loans"), IScreenEmployeeLoansService
{
}

/// <summary>Typed fields for the Salary holds screen.</summary>
public sealed class ScreenSalaryHoldsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Held amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Salary holds.</summary>
public interface IScreenSalaryHoldsService : IErpScreenService
{
}

[ErpScreen("salary-holds")]
public sealed class ScreenSalaryHoldsService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryHoldsModel>(database, "salary-holds"), IScreenSalaryHoldsService
{
}

/// <summary>Typed fields for the Payroll bank transfers screen.</summary>
public sealed class ScreenBankTransfersModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("accountNumber")]
    [Display(Name = "Bank account")]
    [StringLength(2000)]
    public string? AccountNumber { get; init; }

    [JsonPropertyName("netPay")]
    [Display(Name = "Net pay")]
    public decimal? NetPay { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Payroll bank transfers.</summary>
public interface IScreenBankTransfersService : IErpScreenService
{
}

[ErpScreen("bank-transfers")]
public sealed class ScreenBankTransfersService(IMongoDatabase database)
    : ErpScreenService<ScreenBankTransfersModel>(database, "bank-transfers"), IScreenBankTransfersService
{
}

/// <summary>Typed fields for the PF, ESI & tax screen.</summary>
public sealed class ScreenStatutoryContributionsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("pf")]
    [Display(Name = "PF contribution")]
    public decimal? Pf { get; init; }

    [JsonPropertyName("esi")]
    [Display(Name = "ESI contribution")]
    public decimal? Esi { get; init; }

    [JsonPropertyName("tax")]
    [Display(Name = "Tax")]
    public decimal? Tax { get; init; }

}

/// <summary>Screen-specific service contract for PF, ESI & tax.</summary>
public interface IScreenStatutoryContributionsService : IErpScreenService
{
}

[ErpScreen("statutory-contributions")]
public sealed class ScreenStatutoryContributionsService(IMongoDatabase database)
    : ErpScreenService<ScreenStatutoryContributionsModel>(database, "statutory-contributions"), IScreenStatutoryContributionsService
{
}

/// <summary>Typed fields for the Fee structures screen.</summary>
public sealed class ScreenFeeStructuresModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Fee plan")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Fee structures.</summary>
public interface IScreenFeeStructuresService : IErpScreenService
{
}

[ErpScreen("fee-structures")]
public sealed class ScreenFeeStructuresService(IMongoDatabase database)
    : ErpScreenService<ScreenFeeStructuresModel>(database, "fee-structures"), IScreenFeeStructuresService
{
}

/// <summary>Typed fields for the Fee collection screen.</summary>
public sealed class ScreenFeeCollectionModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("paymentDate")]
    [Display(Name = "Payment date")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonPropertyName("paymentMethod")]
    [Display(Name = "Payment method")]
    [StringLength(2000)]
    public string? PaymentMethod { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Fee collection.</summary>
public interface IScreenFeeCollectionService : IErpScreenService
{
}

[ErpScreen("fee-collection")]
public sealed class ScreenFeeCollectionService(IMongoDatabase database)
    : ErpScreenService<ScreenFeeCollectionModel>(database, "fee-collection"), IScreenFeeCollectionService
{
}

/// <summary>Typed fields for the Outstanding dues screen.</summary>
public sealed class ScreenDuesRemindersModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("amountDue")]
    [Display(Name = "Amount due")]
    public decimal? AmountDue { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Outstanding dues.</summary>
public interface IScreenDuesRemindersService : IErpScreenService
{
}

[ErpScreen("dues-reminders")]
public sealed class ScreenDuesRemindersService(IMongoDatabase database)
    : ErpScreenService<ScreenDuesRemindersModel>(database, "dues-reminders"), IScreenDuesRemindersService
{
}

/// <summary>Typed fields for the Expenses & purchases screen.</summary>
public sealed class ScreenExpensesModel : ErpScreenModel
{
    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    [Required]
    public string? Description { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("vendor")]
    [Display(Name = "Vendor")]
    [StringLength(2000)]
    public string? Vendor { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Expenses & purchases.</summary>
public interface IScreenExpensesService : IErpScreenService
{
}

[ErpScreen("expenses")]
public sealed class ScreenExpensesService(IMongoDatabase database)
    : ErpScreenService<ScreenExpensesModel>(database, "expenses"), IScreenExpensesService
{
}

/// <summary>Typed fields for the Budgets screen.</summary>
public sealed class ScreenBudgetsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Budget name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("allocated")]
    [Display(Name = "Allocated")]
    public decimal? Allocated { get; init; }

    [JsonPropertyName("spent")]
    [Display(Name = "Spent")]
    public decimal? Spent { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}

/// <summary>Screen-specific service contract for Budgets.</summary>
public interface IScreenBudgetsService : IErpScreenService
{
}

[ErpScreen("budgets")]
public sealed class ScreenBudgetsService(IMongoDatabase database)
    : ErpScreenService<ScreenBudgetsModel>(database, "budgets"), IScreenBudgetsService
{
}

/// <summary>Typed fields for the Scholarships & concessions screen.</summary>
public sealed class ScreenScholarshipsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("program")]
    [Display(Name = "Scholarship / concession")]
    [StringLength(2000)]
    public string? Program { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Scholarships & concessions.</summary>
public interface IScreenScholarshipsService : IErpScreenService
{
}

[ErpScreen("scholarships")]
public sealed class ScreenScholarshipsService(IMongoDatabase database)
    : ErpScreenService<ScreenScholarshipsModel>(database, "scholarships"), IScreenScholarshipsService
{
}

/// <summary>Typed fields for the Routes & stops screen.</summary>
public sealed class ScreenTransportRoutesModel : ErpScreenModel
{
    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("vehicle")]
    [Display(Name = "Vehicle")]
    [StringLength(2000)]
    public string? Vehicle { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("stops")]
    [Display(Name = "Stops")]
    [StringLength(2000)]
    public string? Stops { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Routes & stops.</summary>
public interface IScreenTransportRoutesService : IErpScreenService
{
}

[ErpScreen("transport-routes")]
public sealed class ScreenTransportRoutesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportRoutesModel>(database, "transport-routes"), IScreenTransportRoutesService
{
}

/// <summary>Typed fields for the Vehicles & drivers screen.</summary>
public sealed class ScreenTransportVehiclesModel : ErpScreenModel
{
    [JsonPropertyName("vehicleNumber")]
    [Display(Name = "Vehicle number")]
    [StringLength(2000)]
    [Required]
    public string? VehicleNumber { get; init; }

    [JsonPropertyName("vehicleType")]
    [Display(Name = "Vehicle type")]
    [StringLength(2000)]
    public string? VehicleType { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Vehicles & drivers.</summary>
public interface IScreenTransportVehiclesService : IErpScreenService
{
}

[ErpScreen("transport-vehicles")]
public sealed class ScreenTransportVehiclesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportVehiclesModel>(database, "transport-vehicles"), IScreenTransportVehiclesService
{
}

/// <summary>Typed fields for the Stations & pickup points screen.</summary>
public sealed class ScreenTransportStationsModel : ErpScreenModel
{
    [JsonPropertyName("stationName")]
    [Display(Name = "Station name")]
    [StringLength(2000)]
    [Required]
    public string? StationName { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    public string? RouteName { get; init; }

    [JsonPropertyName("address")]
    [Display(Name = "Address")]
    [StringLength(2000)]
    public string? Address { get; init; }

    [JsonPropertyName("pickupTime")]
    [Display(Name = "Pickup time")]
    [StringLength(2000)]
    public string? PickupTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Stations & pickup points.</summary>
public interface IScreenTransportStationsService : IErpScreenService
{
}

[ErpScreen("transport-stations")]
public sealed class ScreenTransportStationsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportStationsModel>(database, "transport-stations"), IScreenTransportStationsService
{
}

/// <summary>Typed fields for the Route & stop sequence screen.</summary>
public sealed class ScreenTransportRouteDetailsModel : ErpScreenModel
{
    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("stopName")]
    [Display(Name = "Stop name")]
    [StringLength(2000)]
    [Required]
    public string? StopName { get; init; }

    [JsonPropertyName("stopOrder")]
    [Display(Name = "Stop order")]
    public decimal? StopOrder { get; init; }

    [JsonPropertyName("arrivalTime")]
    [Display(Name = "Arrival time")]
    [StringLength(2000)]
    public string? ArrivalTime { get; init; }

    [JsonPropertyName("distanceKm")]
    [Display(Name = "Distance (km)")]
    public decimal? DistanceKm { get; init; }

}

/// <summary>Screen-specific service contract for Route & stop sequence.</summary>
public interface IScreenTransportRouteDetailsService : IErpScreenService
{
}

[ErpScreen("transport-route-details")]
public sealed class ScreenTransportRouteDetailsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportRouteDetailsModel>(database, "transport-route-details"), IScreenTransportRouteDetailsService
{
}

/// <summary>Typed fields for the Student transport allocation screen.</summary>
public sealed class ScreenTransportStudentAllocationModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("pickupPoint")]
    [Display(Name = "Pickup point")]
    [StringLength(2000)]
    public string? PickupPoint { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Student transport allocation.</summary>
public interface IScreenTransportStudentAllocationService : IErpScreenService
{
}

[ErpScreen("transport-student-allocation")]
public sealed class ScreenTransportStudentAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportStudentAllocationModel>(database, "transport-student-allocation"), IScreenTransportStudentAllocationService
{
}

/// <summary>Typed fields for the Transport time settings screen.</summary>
public sealed class ScreenTransportTimeZonesModel : ErpScreenModel
{
    [JsonPropertyName("zoneName")]
    [Display(Name = "Time zone name")]
    [StringLength(2000)]
    [Required]
    public string? ZoneName { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    public string? RouteName { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Start time")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "End time")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Transport time settings.</summary>
public interface IScreenTransportTimeZonesService : IErpScreenService
{
}

[ErpScreen("transport-time-zones")]
public sealed class ScreenTransportTimeZonesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportTimeZonesModel>(database, "transport-time-zones"), IScreenTransportTimeZonesService
{
}

/// <summary>Typed fields for the Pickup change requests screen.</summary>
public sealed class ScreenTransportChangeRequestsModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("currentStop")]
    [Display(Name = "Current stop")]
    [StringLength(2000)]
    public string? CurrentStop { get; init; }

    [JsonPropertyName("requestedStop")]
    [Display(Name = "Requested stop")]
    [StringLength(2000)]
    [Required]
    public string? RequestedStop { get; init; }

    [JsonPropertyName("requestedOn")]
    [Display(Name = "Request date")]
    public DateTimeOffset? RequestedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Pickup change requests.</summary>
public interface IScreenTransportChangeRequestsService : IErpScreenService
{
}

[ErpScreen("transport-change-requests")]
public sealed class ScreenTransportChangeRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportChangeRequestsModel>(database, "transport-change-requests"), IScreenTransportChangeRequestsService
{
}

/// <summary>Typed fields for the Daily trip log screen.</summary>
public sealed class ScreenTransportTripLogModel : ErpScreenModel
{
    [JsonPropertyName("tripDate")]
    [Display(Name = "Trip date")]
    [Required]
    public DateTimeOffset? TripDate { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("vehicleNumber")]
    [Display(Name = "Vehicle number")]
    [StringLength(2000)]
    public string? VehicleNumber { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("departureTime")]
    [Display(Name = "Departure time")]
    [StringLength(2000)]
    public string? DepartureTime { get; init; }

    [JsonPropertyName("arrivalTime")]
    [Display(Name = "Arrival time")]
    [StringLength(2000)]
    public string? ArrivalTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Daily trip log.</summary>
public interface IScreenTransportTripLogService : IErpScreenService
{
}

[ErpScreen("transport-trip-log")]
public sealed class ScreenTransportTripLogService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportTripLogModel>(database, "transport-trip-log"), IScreenTransportTripLogService
{
}

/// <summary>Typed fields for the Book catalogue screen.</summary>
public sealed class ScreenLibraryCatalogueModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("author")]
    [Display(Name = "Author")]
    [StringLength(2000)]
    public string? Author { get; init; }

    [JsonPropertyName("isbn")]
    [Display(Name = "ISBN")]
    [StringLength(2000)]
    public string? Isbn { get; init; }

    [JsonPropertyName("copies")]
    [Display(Name = "Copies")]
    public decimal? Copies { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

}

/// <summary>Screen-specific service contract for Book catalogue.</summary>
public interface IScreenLibraryCatalogueService : IErpScreenService
{
}

[ErpScreen("library-catalogue")]
public sealed class ScreenLibraryCatalogueService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryCatalogueModel>(database, "library-catalogue"), IScreenLibraryCatalogueService
{
}

/// <summary>Typed fields for the Categories & subcategories screen.</summary>
public sealed class ScreenLibraryCategoriesModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Category name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("parentCategory")]
    [Display(Name = "Parent category")]
    [StringLength(2000)]
    public string? ParentCategory { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Categories & subcategories.</summary>
public interface IScreenLibraryCategoriesService : IErpScreenService
{
}

[ErpScreen("library-categories")]
public sealed class ScreenLibraryCategoriesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryCategoriesModel>(database, "library-categories"), IScreenLibraryCategoriesService
{
}

/// <summary>Typed fields for the Book vendors screen.</summary>
public sealed class ScreenLibraryVendorsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Vendor name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("contactPerson")]
    [Display(Name = "Contact person")]
    [StringLength(2000)]
    public string? ContactPerson { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Book vendors.</summary>
public interface IScreenLibraryVendorsService : IErpScreenService
{
}

[ErpScreen("library-vendors")]
public sealed class ScreenLibraryVendorsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryVendorsModel>(database, "library-vendors"), IScreenLibraryVendorsService
{
}

/// <summary>Typed fields for the Library members screen.</summary>
public sealed class ScreenLibraryMembersModel : ErpScreenModel
{
    [JsonPropertyName("memberId")]
    [Display(Name = "Member ID")]
    [StringLength(2000)]
    [Required]
    public string? MemberId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Member name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("memberType")]
    [Display(Name = "Student or staff")]
    [StringLength(2000)]
    public string? MemberType { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Library members.</summary>
public interface IScreenLibraryMembersService : IErpScreenService
{
}

[ErpScreen("library-members")]
public sealed class ScreenLibraryMembersService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryMembersModel>(database, "library-members"), IScreenLibraryMembersService
{
}

/// <summary>Typed fields for the Book issue & reissue screen.</summary>
public sealed class ScreenLibraryIssueModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Book access number")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("issuedOn")]
    [Display(Name = "Issued on")]
    public DateTimeOffset? IssuedOn { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

}

/// <summary>Screen-specific service contract for Book issue & reissue.</summary>
public interface IScreenLibraryIssueService : IErpScreenService
{
}

[ErpScreen("library-issue")]
public sealed class ScreenLibraryIssueService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryIssueModel>(database, "library-issue"), IScreenLibraryIssueService
{
}

/// <summary>Typed fields for the Book returns screen.</summary>
public sealed class ScreenLibraryReturnModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Book access number")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("returnedOn")]
    [Display(Name = "Returned on")]
    public DateTimeOffset? ReturnedOn { get; init; }

    [JsonPropertyName("condition")]
    [Display(Name = "Book condition")]
    [StringLength(2000)]
    public string? Condition { get; init; }

}

/// <summary>Screen-specific service contract for Book returns.</summary>
public interface IScreenLibraryReturnService : IErpScreenService
{
}

[ErpScreen("library-return")]
public sealed class ScreenLibraryReturnService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryReturnModel>(database, "library-return"), IScreenLibraryReturnService
{
}

/// <summary>Typed fields for the Issue & return policies screen.</summary>
public sealed class ScreenLibraryPoliciesModel : ErpScreenModel
{
    [JsonPropertyName("policyName")]
    [Display(Name = "Policy name")]
    [StringLength(2000)]
    [Required]
    public string? PolicyName { get; init; }

    [JsonPropertyName("memberType")]
    [Display(Name = "Member type")]
    [StringLength(2000)]
    public string? MemberType { get; init; }

    [JsonPropertyName("maxBooks")]
    [Display(Name = "Maximum books")]
    public decimal? MaxBooks { get; init; }

    [JsonPropertyName("loanDays")]
    [Display(Name = "Loan period (days)")]
    public decimal? LoanDays { get; init; }

    [JsonPropertyName("renewalsAllowed")]
    [Display(Name = "Renewals allowed")]
    public decimal? RenewalsAllowed { get; init; }

}

/// <summary>Screen-specific service contract for Issue & return policies.</summary>
public interface IScreenLibraryPoliciesService : IErpScreenService
{
}

[ErpScreen("library-policies")]
public sealed class ScreenLibraryPoliciesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryPoliciesModel>(database, "library-policies"), IScreenLibraryPoliciesService
{
}

/// <summary>Typed fields for the Fine types & overdue fines screen.</summary>
public sealed class ScreenLibraryFinesModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Fine type")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Fine amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("dailyRate")]
    [Display(Name = "Daily overdue rate")]
    public decimal? DailyRate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Fine types & overdue fines.</summary>
public interface IScreenLibraryFinesService : IErpScreenService
{
}

[ErpScreen("library-fines")]
public sealed class ScreenLibraryFinesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryFinesModel>(database, "library-fines"), IScreenLibraryFinesService
{
}

/// <summary>Typed fields for the E-books & e-reference screen.</summary>
public sealed class ScreenLibraryEbooksModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("author")]
    [Display(Name = "Author")]
    [StringLength(2000)]
    public string? Author { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("resourceType")]
    [Display(Name = "E-book or e-reference")]
    [StringLength(2000)]
    public string? ResourceType { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for E-books & e-reference.</summary>
public interface IScreenLibraryEbooksService : IErpScreenService
{
}

[ErpScreen("library-ebooks")]
public sealed class ScreenLibraryEbooksService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryEbooksModel>(database, "library-ebooks"), IScreenLibraryEbooksService
{
}

/// <summary>Typed fields for the Book barcodes screen.</summary>
public sealed class ScreenLibraryBarcodesModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Access number")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("barcode")]
    [Display(Name = "Barcode")]
    [StringLength(2000)]
    public string? Barcode { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Book barcodes.</summary>
public interface IScreenLibraryBarcodesService : IErpScreenService
{
}

[ErpScreen("library-barcodes")]
public sealed class ScreenLibraryBarcodesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryBarcodesModel>(database, "library-barcodes"), IScreenLibraryBarcodesService
{
}

/// <summary>Typed fields for the Library transactions screen.</summary>
public sealed class ScreenLibraryTransactionsModel : ErpScreenModel
{
    [JsonPropertyName("transactionType")]
    [Display(Name = "Transaction type")]
    [StringLength(2000)]
    [Required]
    public string? TransactionType { get; init; }

    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    public string? BookTitle { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Transaction date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Library transactions.</summary>
public interface IScreenLibraryTransactionsService : IErpScreenService
{
}

[ErpScreen("library-transactions")]
public sealed class ScreenLibraryTransactionsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryTransactionsModel>(database, "library-transactions"), IScreenLibraryTransactionsService
{
}

/// <summary>Typed fields for the Issued books & overdue list screen.</summary>
public sealed class ScreenLibraryIssuedHistoryModel : ErpScreenModel
{
    [JsonPropertyName("accessNumber")]
    [Display(Name = "Access number")]
    [StringLength(2000)]
    [Required]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    public string? BookTitle { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Member name")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("fineAmount")]
    [Display(Name = "Fine amount")]
    public decimal? FineAmount { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Issued books & overdue list.</summary>
public interface IScreenLibraryIssuedHistoryService : IErpScreenService
{
}

[ErpScreen("library-issued-history")]
public sealed class ScreenLibraryIssuedHistoryService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryIssuedHistoryModel>(database, "library-issued-history"), IScreenLibraryIssuedHistoryService
{
}

/// <summary>Typed fields for the Library reports & summaries screen.</summary>
public sealed class ScreenLibraryReportsModel : ErpScreenModel
{
    [JsonPropertyName("reportName")]
    [Display(Name = "Report name")]
    [StringLength(2000)]
    [Required]
    public string? ReportName { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("generatedOn")]
    [Display(Name = "Generated on")]
    public DateTimeOffset? GeneratedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Library reports & summaries.</summary>
public interface IScreenLibraryReportsService : IErpScreenService
{
}

[ErpScreen("library-reports")]
public sealed class ScreenLibraryReportsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryReportsModel>(database, "library-reports"), IScreenLibraryReportsService
{
}

/// <summary>Typed fields for the Inventory & assets screen.</summary>
public sealed class ScreenInventoryAssetsModel : ErpScreenModel
{
    [JsonPropertyName("itemName")]
    [Display(Name = "Item name")]
    [StringLength(2000)]
    [Required]
    public string? ItemName { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("quantity")]
    [Display(Name = "Quantity")]
    public decimal? Quantity { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Location")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Inventory & assets.</summary>
public interface IScreenInventoryAssetsService : IErpScreenService
{
}

[ErpScreen("inventory-assets")]
public sealed class ScreenInventoryAssetsService(IMongoDatabase database)
    : ErpScreenService<ScreenInventoryAssetsModel>(database, "inventory-assets"), IScreenInventoryAssetsService
{
}

/// <summary>Typed fields for the Facilities & maintenance screen.</summary>
public sealed class ScreenFacilitiesMaintenanceModel : ErpScreenModel
{
    [JsonPropertyName("request")]
    [Display(Name = "Request / issue")]
    [StringLength(2000)]
    [Required]
    public string? Request { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Location")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("reportedBy")]
    [Display(Name = "Reported by")]
    [StringLength(2000)]
    public string? ReportedBy { get; init; }

    [JsonPropertyName("reportedOn")]
    [Display(Name = "Reported on")]
    public DateTimeOffset? ReportedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Facilities & maintenance.</summary>
public interface IScreenFacilitiesMaintenanceService : IErpScreenService
{
}

[ErpScreen("facilities-maintenance")]
public sealed class ScreenFacilitiesMaintenanceService(IMongoDatabase database)
    : ErpScreenService<ScreenFacilitiesMaintenanceModel>(database, "facilities-maintenance"), IScreenFacilitiesMaintenanceService
{
}

/// <summary>Typed fields for the Visitors & gate log screen.</summary>
public sealed class ScreenVisitorManagementModel : ErpScreenModel
{
    [JsonPropertyName("visitorName")]
    [Display(Name = "Visitor name")]
    [StringLength(2000)]
    [Required]
    public string? VisitorName { get; init; }

    [JsonPropertyName("purpose")]
    [Display(Name = "Purpose")]
    [StringLength(2000)]
    public string? Purpose { get; init; }

    [JsonPropertyName("personToVisit")]
    [Display(Name = "Person to visit")]
    [StringLength(2000)]
    public string? PersonToVisit { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

}

/// <summary>Screen-specific service contract for Visitors & gate log.</summary>
public interface IScreenVisitorManagementService : IErpScreenService
{
}

[ErpScreen("visitor-management")]
public sealed class ScreenVisitorManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenVisitorManagementModel>(database, "visitor-management"), IScreenVisitorManagementService
{
}

/// <summary>Typed fields for the Notices & announcements screen.</summary>
public sealed class ScreenNoticesModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("audience")]
    [Display(Name = "Audience")]
    [StringLength(2000)]
    public string? Audience { get; init; }

    [JsonPropertyName("publishDate")]
    [Display(Name = "Publish date")]
    public DateTimeOffset? PublishDate { get; init; }

    [JsonPropertyName("expiryDate")]
    [Display(Name = "Expiry date")]
    public DateTimeOffset? ExpiryDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Notices & announcements.</summary>
public interface IScreenNoticesService : IErpScreenService
{
}

[ErpScreen("notices")]
public sealed class ScreenNoticesService(IMongoDatabase database)
    : ErpScreenService<ScreenNoticesModel>(database, "notices"), IScreenNoticesService
{
}

/// <summary>Typed fields for the Events calendar screen.</summary>
public sealed class ScreenEventsCalendarModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Event name")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Location")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("audience")]
    [Display(Name = "Audience")]
    [StringLength(2000)]
    public string? Audience { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Events calendar.</summary>
public interface IScreenEventsCalendarService : IErpScreenService
{
}

[ErpScreen("events-calendar")]
public sealed class ScreenEventsCalendarService(IMongoDatabase database)
    : ErpScreenService<ScreenEventsCalendarModel>(database, "events-calendar"), IScreenEventsCalendarService
{
}

/// <summary>Typed fields for the Parent–teacher communication screen.</summary>
public sealed class ScreenParentMessagesModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("parentName")]
    [Display(Name = "Parent / guardian")]
    [StringLength(2000)]
    public string? ParentName { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("message")]
    [Display(Name = "Message")]
    [StringLength(2000)]
    public string? Message { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Parent–teacher communication.</summary>
public interface IScreenParentMessagesService : IErpScreenService
{
}

[ErpScreen("parent-messages")]
public sealed class ScreenParentMessagesService(IMongoDatabase database)
    : ErpScreenService<ScreenParentMessagesModel>(database, "parent-messages"), IScreenParentMessagesService
{
}

/// <summary>Typed fields for the Reports & analytics screen.</summary>
public sealed class ScreenReportsModel : ErpScreenModel
{
    [JsonPropertyName("reportName")]
    [Display(Name = "Report name")]
    [StringLength(2000)]
    [Required]
    public string? ReportName { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("generatedBy")]
    [Display(Name = "Generated by")]
    [StringLength(2000)]
    public string? GeneratedBy { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Reports & analytics.</summary>
public interface IScreenReportsService : IErpScreenService
{
}

[ErpScreen("reports")]
public sealed class ScreenReportsService(IMongoDatabase database)
    : ErpScreenService<ScreenReportsModel>(database, "reports"), IScreenReportsService
{
}

/// <summary>Typed fields for the User Management screen.</summary>
public sealed class ScreenUserAccountsModel : ErpScreenModel
{
    [JsonPropertyName("fullName")]
    [Display(Name = "Staff / user name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("userType")]
    [Display(Name = "User type")]
    [StringLength(2000)]
    public string? UserType { get; init; }

    [JsonPropertyName("staffProfile")]
    [Display(Name = "Link staff profile")]
    [StringLength(2000)]
    public string? StaffProfile { get; init; }

    [JsonPropertyName("username")]
    [Display(Name = "Login email / username")]
    [StringLength(2000)]
    [Required]
    public string? Username { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Login email")]
    [StringLength(2000)]
    [Required]
    public string? Email { get; init; }

    [JsonPropertyName("mobile")]
    [Display(Name = "Mobile number (2FA / OTP)")]
    [StringLength(2000)]
    [Required]
    public string? Mobile { get; init; }

    [JsonPropertyName("role")]
    [Display(Name = "Primary role")]
    [StringLength(2000)]
    [Required]
    public string? Role { get; init; }

    [JsonPropertyName("defaultBranch")]
    [Display(Name = "Default home branch")]
    [StringLength(2000)]
    public string? DefaultBranch { get; init; }

    [JsonPropertyName("passwordSetupMode")]
    [Display(Name = "Password setup mode")]
    [StringLength(2000)]
    public string? PasswordSetupMode { get; init; }

    [JsonPropertyName("forcePasswordReset")]
    [Display(Name = "Force password reset")]
    [StringLength(2000)]
    public string? ForcePasswordReset { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Account status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for User Management.</summary>
public interface IScreenUserAccountsService : IErpScreenService
{
}

[ErpScreen("user-accounts")]
public sealed class ScreenUserAccountsService(IMongoDatabase database)
    : ErpScreenService<ScreenUserAccountsModel>(database, "user-accounts"), IScreenUserAccountsService
{
}

/// <summary>Typed fields for the Role Master screen.</summary>
public sealed class ScreenRolesPermissionsModel : ErpScreenModel
{
    [JsonPropertyName("roleName")]
    [Display(Name = "Role name")]
    [StringLength(2000)]
    [Required]
    public string? RoleName { get; init; }

    [JsonPropertyName("roleCode")]
    [Display(Name = "Role code")]
    [StringLength(2000)]
    [Required]
    public string? RoleCode { get; init; }

    [JsonPropertyName("hierarchyLevel")]
    [Display(Name = "Hierarchy level")]
    [StringLength(2000)]
    public string? HierarchyLevel { get; init; }

    [JsonPropertyName("dataScope")]
    [Display(Name = "Data visibility scope")]
    [StringLength(2000)]
    public string? DataScope { get; init; }

    [JsonPropertyName("applicableTo")]
    [Display(Name = "Applicable to")]
    [StringLength(2000)]
    public string? ApplicableTo { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Role description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Role status")]
    [StringLength(2000)]
    public string? Status { get; init; }

    [JsonPropertyName("isSystemRole")]
    [Display(Name = "System role (locked)")]
    public bool? IsSystemRole { get; init; }

}

/// <summary>Screen-specific service contract for Role Master.</summary>
public interface IScreenRolesPermissionsService : IErpScreenService
{
}

[ErpScreen("roles-permissions")]
public sealed class ScreenRolesPermissionsService(IMongoDatabase database)
    : ErpScreenService<ScreenRolesPermissionsModel>(database, "roles-permissions"), IScreenRolesPermissionsService
{
}

/// <summary>Typed fields for the Role Menu Permissions screen.</summary>
public sealed class ScreenRoleMenuPermissionsModel : ErpScreenModel
{
    [JsonPropertyName("roleName")]
    [Display(Name = "Role name")]
    [StringLength(2000)]
    [Required]
    public string? RoleName { get; init; }

    [JsonPropertyName("menuName")]
    [Display(Name = "Menu name")]
    [StringLength(2000)]
    [Required]
    public string? MenuName { get; init; }

    [JsonPropertyName("moduleName")]
    [Display(Name = "Module")]
    [StringLength(2000)]
    public string? ModuleName { get; init; }

    [JsonPropertyName("canView")]
    [Display(Name = "View")]
    [StringLength(2000)]
    public string? CanView { get; init; }

    [JsonPropertyName("canCreate")]
    [Display(Name = "Create")]
    [StringLength(2000)]
    public string? CanCreate { get; init; }

    [JsonPropertyName("canEdit")]
    [Display(Name = "Edit")]
    [StringLength(2000)]
    public string? CanEdit { get; init; }

    [JsonPropertyName("canDelete")]
    [Display(Name = "Delete")]
    [StringLength(2000)]
    public string? CanDelete { get; init; }

    [JsonPropertyName("canExport")]
    [Display(Name = "Export")]
    [StringLength(2000)]
    public string? CanExport { get; init; }

    [JsonPropertyName("canApprove")]
    [Display(Name = "Approve")]
    [StringLength(2000)]
    public string? CanApprove { get; init; }

}

/// <summary>Screen-specific service contract for Role Menu Permissions.</summary>
public interface IScreenRoleMenuPermissionsService : IErpScreenService
{
}

[ErpScreen("role-menu-permissions")]
public sealed class ScreenRoleMenuPermissionsService(IMongoDatabase database)
    : ErpScreenService<ScreenRoleMenuPermissionsModel>(database, "role-menu-permissions"), IScreenRoleMenuPermissionsService
{
}

/// <summary>Typed fields for the Branch Access Map screen.</summary>
public sealed class ScreenUserBranchAccessModel : ErpScreenModel
{
    [JsonPropertyName("userName")]
    [Display(Name = "Select user")]
    [StringLength(2000)]
    [Required]
    public string? UserName { get; init; }

    [JsonPropertyName("accessMode")]
    [Display(Name = "Branch access mode")]
    [StringLength(2000)]
    public string? AccessMode { get; init; }

    [JsonPropertyName("allowedBranches")]
    [Display(Name = "Allowed branches")]
    [StringLength(2000)]
    public string? AllowedBranches { get; init; }

    [JsonPropertyName("branchRoles")]
    [Display(Name = "Branch-specific roles (Branch = Role)")]
    [StringLength(2000)]
    public string? BranchRoles { get; init; }

    [JsonPropertyName("canViewConsolidated")]
    [Display(Name = "Allow combined reports")]
    public bool? CanViewConsolidated { get; init; }

    [JsonPropertyName("allowStudentTransfer")]
    [Display(Name = "Allow inter-branch student transfer")]
    public bool? AllowStudentTransfer { get; init; }

}

/// <summary>Screen-specific service contract for Branch Access Map.</summary>
public interface IScreenUserBranchAccessService : IErpScreenService
{
}

[ErpScreen("user-branch-access")]
public sealed class ScreenUserBranchAccessService(IMongoDatabase database)
    : ErpScreenService<ScreenUserBranchAccessModel>(database, "user-branch-access"), IScreenUserBranchAccessService
{
}

/// <summary>Typed fields for the User Special Overrides screen.</summary>
public sealed class ScreenUserPermissionOverridesModel : ErpScreenModel
{
    [JsonPropertyName("userName")]
    [Display(Name = "Select user")]
    [StringLength(2000)]
    [Required]
    public string? UserName { get; init; }

    [JsonPropertyName("baseRole")]
    [Display(Name = "Base role")]
    [StringLength(2000)]
    public string? BaseRole { get; init; }

    [JsonPropertyName("menuFeature")]
    [Display(Name = "Menu / feature")]
    [StringLength(2000)]
    public string? MenuFeature { get; init; }

    [JsonPropertyName("overrideAction")]
    [Display(Name = "Override action")]
    [StringLength(2000)]
    public string? OverrideAction { get; init; }

    [JsonPropertyName("validUntil")]
    [Display(Name = "Valid until (optional)")]
    public DateTimeOffset? ValidUntil { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason / approval note")]
    [StringLength(2000)]
    [Required]
    public string? Reason { get; init; }

}

/// <summary>Screen-specific service contract for User Special Overrides.</summary>
public interface IScreenUserPermissionOverridesService : IErpScreenService
{
}

[ErpScreen("user-permission-overrides")]
public sealed class ScreenUserPermissionOverridesService(IMongoDatabase database)
    : ErpScreenService<ScreenUserPermissionOverridesModel>(database, "user-permission-overrides"), IScreenUserPermissionOverridesService
{
}

/// <summary>Typed fields for the Login History & Audit Logs screen.</summary>
public sealed class ScreenSecurityAuditLogsModel : ErpScreenModel
{
    [JsonPropertyName("timestamp")]
    [Display(Name = "Timestamp")]
    [StringLength(2000)]
    public string? Timestamp { get; init; }

    [JsonPropertyName("userName")]
    [Display(Name = "User")]
    [StringLength(2000)]
    public string? UserName { get; init; }

    [JsonPropertyName("eventType")]
    [Display(Name = "Action / event")]
    [StringLength(2000)]
    public string? EventType { get; init; }

    [JsonPropertyName("branchIp")]
    [Display(Name = "Branch / IP")]
    [StringLength(2000)]
    public string? BranchIp { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

    [JsonPropertyName("details")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Details { get; init; }

}

/// <summary>Screen-specific service contract for Login History & Audit Logs.</summary>
public interface IScreenSecurityAuditLogsService : IErpScreenService
{
}

[ErpScreen("security-audit-logs")]
public sealed class ScreenSecurityAuditLogsService(IMongoDatabase database)
    : ErpScreenService<ScreenSecurityAuditLogsModel>(database, "security-audit-logs"), IScreenSecurityAuditLogsService
{
}

/// <summary>Typed fields for the Menu & access setup screen.</summary>
public sealed class ScreenMenuManagementModel : ErpScreenModel
{
    [JsonPropertyName("menuName")]
    [Display(Name = "Menu name")]
    [StringLength(2000)]
    [Required]
    public string? MenuName { get; init; }

    [JsonPropertyName("parentMenu")]
    [Display(Name = "Parent menu")]
    [StringLength(2000)]
    public string? ParentMenu { get; init; }

    [JsonPropertyName("role")]
    [Display(Name = "Role")]
    [StringLength(2000)]
    public string? Role { get; init; }

    [JsonPropertyName("displayOrder")]
    [Display(Name = "Display order")]
    public decimal? DisplayOrder { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Menu & access setup.</summary>
public interface IScreenMenuManagementService : IErpScreenService
{
}

[ErpScreen("menu-management")]
public sealed class ScreenMenuManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenMenuManagementModel>(database, "menu-management"), IScreenMenuManagementService
{
}

/// <summary>Typed fields for the Academic years & terms screen.</summary>
public sealed class ScreenAcademicYearsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("startDate")]
    [Display(Name = "Start date")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [Display(Name = "End date")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("currentTerm")]
    [Display(Name = "Current term")]
    [StringLength(2000)]
    public string? CurrentTerm { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Academic years & terms.</summary>
public interface IScreenAcademicYearsService : IErpScreenService
{
}

[ErpScreen("academic-years")]
public sealed class ScreenAcademicYearsService(IMongoDatabase database)
    : ErpScreenService<ScreenAcademicYearsModel>(database, "academic-years"), IScreenAcademicYearsService
{
}

/// <summary>Typed fields for the School profile & settings screen.</summary>
public sealed class ScreenSchoolSettingsModel : ErpScreenModel
{
    [JsonPropertyName("schoolName")]
    [Display(Name = "School name")]
    [StringLength(2000)]
    [Required]
    public string? SchoolName { get; init; }

    [JsonPropertyName("address")]
    [Display(Name = "Address")]
    [StringLength(2000)]
    public string? Address { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("website")]
    [Display(Name = "Website")]
    [StringLength(2000)]
    public string? Website { get; init; }

}

/// <summary>Screen-specific service contract for School profile & settings.</summary>
public interface IScreenSchoolSettingsService : IErpScreenService
{
}

[ErpScreen("school-settings")]
public sealed class ScreenSchoolSettingsService(IMongoDatabase database)
    : ErpScreenService<ScreenSchoolSettingsModel>(database, "school-settings"), IScreenSchoolSettingsService
{
}

/// <summary>Typed fields for the Activity & audit log screen.</summary>
public sealed class ScreenAuditLogModel : ErpScreenModel
{
    [JsonPropertyName("activity")]
    [Display(Name = "Activity")]
    [StringLength(2000)]
    [Required]
    public string? Activity { get; init; }

    [JsonPropertyName("user")]
    [Display(Name = "User")]
    [StringLength(2000)]
    public string? User { get; init; }

    [JsonPropertyName("module")]
    [Display(Name = "Module")]
    [StringLength(2000)]
    public string? Module { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("details")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Details { get; init; }

}

/// <summary>Screen-specific service contract for Activity & audit log.</summary>
public interface IScreenAuditLogService : IErpScreenService
{
}

[ErpScreen("audit-log")]
public sealed class ScreenAuditLogService(IMongoDatabase database)
    : ErpScreenService<ScreenAuditLogModel>(database, "audit-log"), IScreenAuditLogService
{
}

/// <summary>Typed fields for the Organization profile screen.</summary>
public sealed class ScreenSetupOrganizationProfileModel : ErpScreenModel
{
    [JsonPropertyName("trustName")]
    [Display(Name = "Organization / trust name")]
    [StringLength(2000)]
    [Required]
    public string? TrustName { get; init; }

    [JsonPropertyName("registrationNumber")]
    [Display(Name = "Registration / trust number")]
    [StringLength(2000)]
    public string? RegistrationNumber { get; init; }

    [JsonPropertyName("headOfficeEmail")]
    [Display(Name = "Head office email")]
    [StringLength(2000)]
    [Required]
    public string? HeadOfficeEmail { get; init; }

    [JsonPropertyName("headOfficePhone")]
    [Display(Name = "Head office contact phone")]
    [StringLength(2000)]
    public string? HeadOfficePhone { get; init; }

    [JsonPropertyName("headOfficeAddress")]
    [Display(Name = "Head office full address")]
    [StringLength(2000)]
    public string? HeadOfficeAddress { get; init; }

    [JsonPropertyName("organizationLogo")]
    [Display(Name = "Organization logo (PNG/SVG)")]
    [StringLength(2000)]
    public string? OrganizationLogo { get; init; }

    [JsonPropertyName("websiteUrl")]
    [Display(Name = "Website URL")]
    [StringLength(2000)]
    public string? WebsiteUrl { get; init; }

    [JsonPropertyName("multiBranchMode")]
    [Display(Name = "Multi-branch mode")]
    public bool? MultiBranchMode { get; init; }

}

/// <summary>Screen-specific service contract for Organization profile.</summary>
public interface IScreenSetupOrganizationProfileService : IErpScreenService
{
}

[ErpScreen("setup-organization-profile")]
public sealed class ScreenSetupOrganizationProfileService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupOrganizationProfileModel>(database, "setup-organization-profile"), IScreenSetupOrganizationProfileService
{
}

/// <summary>Typed fields for the Branch / campus master screen.</summary>
public sealed class ScreenSetupBranchMasterModel : ErpScreenModel
{
    [JsonPropertyName("branchName")]
    [Display(Name = "Branch / school name")]
    [StringLength(2000)]
    [Required]
    public string? BranchName { get; init; }

    [JsonPropertyName("branchCode")]
    [Display(Name = "Branch code (unique)")]
    [StringLength(2000)]
    [Required]
    public string? BranchCode { get; init; }

    [JsonPropertyName("board")]
    [Display(Name = "Education board affiliation")]
    [StringLength(2000)]
    public string? Board { get; init; }

    [JsonPropertyName("affiliationNumber")]
    [Display(Name = "Affiliation / UDISE number")]
    [StringLength(2000)]
    public string? AffiliationNumber { get; init; }

    [JsonPropertyName("principalName")]
    [Display(Name = "Branch principal name")]
    [StringLength(2000)]
    public string? PrincipalName { get; init; }

    [JsonPropertyName("principalSignature")]
    [Display(Name = "Principal digital signature")]
    [StringLength(2000)]
    public string? PrincipalSignature { get; init; }

    [JsonPropertyName("branchAddress")]
    [Display(Name = "Branch address & city")]
    [StringLength(2000)]
    public string? BranchAddress { get; init; }

    [JsonPropertyName("branchStatus")]
    [Display(Name = "Branch status")]
    public bool? BranchStatus { get; init; }

}

/// <summary>Screen-specific service contract for Branch / campus master.</summary>
public interface IScreenSetupBranchMasterService : IErpScreenService
{
}

[ErpScreen("setup-branch-master")]
public sealed class ScreenSetupBranchMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupBranchMasterModel>(database, "setup-branch-master"), IScreenSetupBranchMasterService
{
}

/// <summary>Typed fields for the Branch access & switch screen.</summary>
public sealed class ScreenSetupBranchAccessModel : ErpScreenModel
{
    [JsonPropertyName("staffUser")]
    [Display(Name = "Select staff / admin user")]
    [StringLength(2000)]
    public string? StaffUser { get; init; }

    [JsonPropertyName("primaryBranch")]
    [Display(Name = "Primary / default branch")]
    [StringLength(2000)]
    public string? PrimaryBranch { get; init; }

    [JsonPropertyName("additionalBranches")]
    [Display(Name = "Additional allowed branches")]
    [StringLength(2000)]
    public string? AdditionalBranches { get; init; }

    [JsonPropertyName("crossBranchView")]
    [Display(Name = "Cross-branch consolidated view")]
    public bool? CrossBranchView { get; init; }

    [JsonPropertyName("studentTransfer")]
    [Display(Name = "Allow inter-branch student transfer")]
    public bool? StudentTransfer { get; init; }

    [JsonPropertyName("dataIsolation")]
    [Display(Name = "Data isolation level")]
    [StringLength(2000)]
    public string? DataIsolation { get; init; }

}

/// <summary>Screen-specific service contract for Branch access & switch.</summary>
public interface IScreenSetupBranchAccessService : IErpScreenService
{
}

[ErpScreen("setup-branch-access")]
public sealed class ScreenSetupBranchAccessService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupBranchAccessModel>(database, "setup-branch-access"), IScreenSetupBranchAccessService
{
}

/// <summary>Typed fields for the Academic year / session screen.</summary>
public sealed class ScreenSetupAcademicSessionModel : ErpScreenModel
{
    [JsonPropertyName("sessionTitle")]
    [Display(Name = "Session title / name")]
    [StringLength(2000)]
    [Required]
    public string? SessionTitle { get; init; }

    [JsonPropertyName("sessionCode")]
    [Display(Name = "Session code")]
    [StringLength(2000)]
    [Required]
    public string? SessionCode { get; init; }

    [JsonPropertyName("sessionStartDate")]
    [Display(Name = "Session start date")]
    [Required]
    public DateTimeOffset? SessionStartDate { get; init; }

    [JsonPropertyName("sessionEndDate")]
    [Display(Name = "Session end date")]
    [Required]
    public DateTimeOffset? SessionEndDate { get; init; }

    [JsonPropertyName("activeSession")]
    [Display(Name = "Set as current active session")]
    public bool? ActiveSession { get; init; }

    [JsonPropertyName("lockPreviousSession")]
    [Display(Name = "Lock previous session editing")]
    public bool? LockPreviousSession { get; init; }

}

/// <summary>Screen-specific service contract for Academic year / session.</summary>
public interface IScreenSetupAcademicSessionService : IErpScreenService
{
}

[ErpScreen("setup-academic-session")]
public sealed class ScreenSetupAcademicSessionService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupAcademicSessionModel>(database, "setup-academic-session"), IScreenSetupAcademicSessionService
{
}

/// <summary>Typed fields for the Wings / school levels screen.</summary>
public sealed class ScreenSetupWingsModel : ErpScreenModel
{
    [JsonPropertyName("branch")]
    [Display(Name = "Select branch")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("wingName")]
    [Display(Name = "Wing name")]
    [StringLength(2000)]
    [Required]
    public string? WingName { get; init; }

    [JsonPropertyName("wingCode")]
    [Display(Name = "Wing short code")]
    [StringLength(2000)]
    [Required]
    public string? WingCode { get; init; }

    [JsonPropertyName("wingHead")]
    [Display(Name = "Wing head / coordinator")]
    [StringLength(2000)]
    public string? WingHead { get; init; }

    [JsonPropertyName("schoolTiming")]
    [Display(Name = "Default school timing")]
    [StringLength(2000)]
    public string? SchoolTiming { get; init; }

    [JsonPropertyName("wingStatus")]
    [Display(Name = "Wing active status")]
    public bool? WingStatus { get; init; }

}

/// <summary>Screen-specific service contract for Wings / school levels.</summary>
public interface IScreenSetupWingsService : IErpScreenService
{
}

[ErpScreen("setup-wings")]
public sealed class ScreenSetupWingsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupWingsModel>(database, "setup-wings"), IScreenSetupWingsService
{
}

/// <summary>Typed fields for the Classes & sections screen.</summary>
public sealed class ScreenSetupClassesSectionsModel : ErpScreenModel
{
    [JsonPropertyName("wing")]
    [Display(Name = "Select wing")]
    [StringLength(2000)]
    public string? Wing { get; init; }

    [JsonPropertyName("className")]
    [Display(Name = "Class / grade name")]
    [StringLength(2000)]
    [Required]
    public string? ClassName { get; init; }

    [JsonPropertyName("promotionOrder")]
    [Display(Name = "Numeric order (for promotion)")]
    [Required]
    public decimal? PromotionOrder { get; init; }

    [JsonPropertyName("sections")]
    [Display(Name = "Sections to assign")]
    [StringLength(2000)]
    public string? Sections { get; init; }

    [JsonPropertyName("sectionCapacity")]
    [Display(Name = "Max student capacity per section")]
    public decimal? SectionCapacity { get; init; }

    [JsonPropertyName("classTeacher")]
    [Display(Name = "Assign class teacher (Section A)")]
    [StringLength(2000)]
    public string? ClassTeacher { get; init; }

}

/// <summary>Screen-specific service contract for Classes & sections.</summary>
public interface IScreenSetupClassesSectionsService : IErpScreenService
{
}

[ErpScreen("setup-classes-sections")]
public sealed class ScreenSetupClassesSectionsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupClassesSectionsModel>(database, "setup-classes-sections"), IScreenSetupClassesSectionsService
{
}

/// <summary>Typed fields for the Subjects & streams screen.</summary>
public sealed class ScreenSetupSubjectsStreamsModel : ErpScreenModel
{
    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("subjectCode")]
    [Display(Name = "Subject code")]
    [StringLength(2000)]
    [Required]
    public string? SubjectCode { get; init; }

    [JsonPropertyName("subjectType")]
    [Display(Name = "Subject type")]
    [StringLength(2000)]
    public string? SubjectType { get; init; }

    [JsonPropertyName("subjectCategory")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? SubjectCategory { get; init; }

    [JsonPropertyName("applicableStream")]
    [Display(Name = "Applicable stream (Classes 11–12)")]
    [StringLength(2000)]
    public string? ApplicableStream { get; init; }

    [JsonPropertyName("includeInGpa")]
    [Display(Name = "Include in report card GPA")]
    public bool? IncludeInGpa { get; init; }

}

/// <summary>Screen-specific service contract for Subjects & streams.</summary>
public interface IScreenSetupSubjectsStreamsService : IErpScreenService
{
}

[ErpScreen("setup-subjects-streams")]
public sealed class ScreenSetupSubjectsStreamsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupSubjectsStreamsModel>(database, "setup-subjects-streams"), IScreenSetupSubjectsStreamsService
{
}

/// <summary>Typed fields for the System preferences screen.</summary>
public sealed class ScreenSetupSystemPreferencesModel : ErpScreenModel
{
    [JsonPropertyName("systemLanguage")]
    [Display(Name = "System language")]
    [StringLength(2000)]
    public string? SystemLanguage { get; init; }

    [JsonPropertyName("timeZone")]
    [Display(Name = "Time zone")]
    [StringLength(2000)]
    public string? TimeZone { get; init; }

    [JsonPropertyName("dateFormat")]
    [Display(Name = "Date display format")]
    [StringLength(2000)]
    public string? DateFormat { get; init; }

    [JsonPropertyName("currency")]
    [Display(Name = "Currency & symbol")]
    [StringLength(2000)]
    public string? Currency { get; init; }

    [JsonPropertyName("attendanceMode")]
    [Display(Name = "Attendance mode")]
    [StringLength(2000)]
    public string? AttendanceMode { get; init; }

    [JsonPropertyName("adminTwoFactor")]
    [Display(Name = "2-factor auth for admin login")]
    public bool? AdminTwoFactor { get; init; }

}

/// <summary>Screen-specific service contract for System preferences.</summary>
public interface IScreenSetupSystemPreferencesService : IErpScreenService
{
}

[ErpScreen("setup-system-preferences")]
public sealed class ScreenSetupSystemPreferencesService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupSystemPreferencesModel>(database, "setup-system-preferences"), IScreenSetupSystemPreferencesService
{
}

/// <summary>Typed fields for the Prefix & numbering screen.</summary>
public sealed class ScreenSetupNumberingModel : ErpScreenModel
{
    [JsonPropertyName("entityType")]
    [Display(Name = "Document / entity type")]
    [StringLength(2000)]
    public string? EntityType { get; init; }

    [JsonPropertyName("prefixFormat")]
    [Display(Name = "Prefix format")]
    [StringLength(2000)]
    [Required]
    public string? PrefixFormat { get; init; }

    [JsonPropertyName("startingSequence")]
    [Display(Name = "Starting sequence number")]
    [Required]
    public decimal? StartingSequence { get; init; }

    [JsonPropertyName("zeroPadding")]
    [Display(Name = "Zero padding digits")]
    [StringLength(2000)]
    public string? ZeroPadding { get; init; }

    [JsonPropertyName("resetEverySession")]
    [Display(Name = "Reset counter every session")]
    public bool? ResetEverySession { get; init; }

    [JsonPropertyName("feeReceiptPrefix")]
    [Display(Name = "Fee receipt prefix")]
    [StringLength(2000)]
    public string? FeeReceiptPrefix { get; init; }

}

/// <summary>Screen-specific service contract for Prefix & numbering.</summary>
public interface IScreenSetupNumberingService : IErpScreenService
{
}

[ErpScreen("setup-numbering")]
public sealed class ScreenSetupNumberingService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupNumberingModel>(database, "setup-numbering"), IScreenSetupNumberingService
{
}

/// <summary>Typed fields for the Working days & holidays screen.</summary>
public sealed class ScreenSetupWorkingDaysModel : ErpScreenModel
{
    [JsonPropertyName("applicableBranch")]
    [Display(Name = "Applicable branch")]
    [StringLength(2000)]
    public string? ApplicableBranch { get; init; }

    [JsonPropertyName("weeklyOffDays")]
    [Display(Name = "Weekly off days")]
    [StringLength(2000)]
    public string? WeeklyOffDays { get; init; }

    [JsonPropertyName("holidayName")]
    [Display(Name = "Holiday / event name")]
    [StringLength(2000)]
    public string? HolidayName { get; init; }

    [JsonPropertyName("holidayFrom")]
    [Display(Name = "From date")]
    public DateTimeOffset? HolidayFrom { get; init; }

    [JsonPropertyName("holidayTo")]
    [Display(Name = "To date")]
    public DateTimeOffset? HolidayTo { get; init; }

    [JsonPropertyName("holidayType")]
    [Display(Name = "Holiday type")]
    [StringLength(2000)]
    public string? HolidayType { get; init; }

}

/// <summary>Screen-specific service contract for Working days & holidays.</summary>
public interface IScreenSetupWorkingDaysService : IErpScreenService
{
}

[ErpScreen("setup-working-days")]
public sealed class ScreenSetupWorkingDaysService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupWorkingDaysModel>(database, "setup-working-days"), IScreenSetupWorkingDaysService
{
}

/// <summary>Typed fields for the House master screen.</summary>
public sealed class ScreenHostelHouseMasterModel : ErpScreenModel
{
    [JsonPropertyName("houseName")]
    [Display(Name = "House name")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("hostelType")]
    [Display(Name = "Hostel type")]
    [StringLength(2000)]
    public string? HostelType { get; init; }

    [JsonPropertyName("warden")]
    [Display(Name = "Warden")]
    [StringLength(2000)]
    public string? Warden { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for House master.</summary>
public interface IScreenHostelHouseMasterService : IErpScreenService
{
}

[ErpScreen("hostel-house-master")]
public sealed class ScreenHostelHouseMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelHouseMasterModel>(database, "hostel-house-master"), IScreenHostelHouseMasterService
{
}

/// <summary>Typed fields for the Room master screen.</summary>
public sealed class ScreenHostelRoomMasterModel : ErpScreenModel
{
    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    [Required]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HouseName { get; init; }

    [JsonPropertyName("floor")]
    [Display(Name = "Floor")]
    [StringLength(2000)]
    public string? Floor { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Bed capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Room master.</summary>
public interface IScreenHostelRoomMasterService : IErpScreenService
{
}

[ErpScreen("hostel-room-master")]
public sealed class ScreenHostelRoomMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomMasterModel>(database, "hostel-room-master"), IScreenHostelRoomMasterService
{
}

/// <summary>Typed fields for the Amenity master screen.</summary>
public sealed class ScreenHostelAmenitiesModel : ErpScreenModel
{
    [JsonPropertyName("amenityName")]
    [Display(Name = "Amenity name")]
    [StringLength(2000)]
    [Required]
    public string? AmenityName { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("charge")]
    [Display(Name = "Charge")]
    public decimal? Charge { get; init; }

    [JsonPropertyName("chargingFrequency")]
    [Display(Name = "Charging frequency")]
    [StringLength(2000)]
    public string? ChargingFrequency { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Amenity master.</summary>
public interface IScreenHostelAmenitiesService : IErpScreenService
{
}

[ErpScreen("hostel-amenities")]
public sealed class ScreenHostelAmenitiesService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelAmenitiesModel>(database, "hostel-amenities"), IScreenHostelAmenitiesService
{
}

/// <summary>Typed fields for the Room inventory screen.</summary>
public sealed class ScreenHostelRoomInventoryModel : ErpScreenModel
{
    [JsonPropertyName("itemName")]
    [Display(Name = "Item name")]
    [StringLength(2000)]
    [Required]
    public string? ItemName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("quantity")]
    [Display(Name = "Quantity")]
    public decimal? Quantity { get; init; }

    [JsonPropertyName("condition")]
    [Display(Name = "Condition")]
    [StringLength(2000)]
    public string? Condition { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Room inventory.</summary>
public interface IScreenHostelRoomInventoryService : IErpScreenService
{
}

[ErpScreen("hostel-room-inventory")]
public sealed class ScreenHostelRoomInventoryService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomInventoryModel>(database, "hostel-room-inventory"), IScreenHostelRoomInventoryService
{
}

/// <summary>Typed fields for the Student register screen.</summary>
public sealed class ScreenHostelStudentRegisterModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("guardianPhone")]
    [Display(Name = "Guardian phone")]
    [StringLength(2000)]
    public string? GuardianPhone { get; init; }

    [JsonPropertyName("hostelType")]
    [Display(Name = "Hostel type")]
    [StringLength(2000)]
    public string? HostelType { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Student register.</summary>
public interface IScreenHostelStudentRegisterService : IErpScreenService
{
}

[ErpScreen("hostel-student-register")]
public sealed class ScreenHostelStudentRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelStudentRegisterModel>(database, "hostel-student-register"), IScreenHostelStudentRegisterService
{
}

/// <summary>Typed fields for the Room allotment screen.</summary>
public sealed class ScreenHostelAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    [Required]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("bedNumber")]
    [Display(Name = "Bed number")]
    [StringLength(2000)]
    public string? BedNumber { get; init; }

    [JsonPropertyName("allotmentDate")]
    [Display(Name = "Allotment date")]
    public DateTimeOffset? AllotmentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Room allotment.</summary>
public interface IScreenHostelAllotmentService : IErpScreenService
{
}

[ErpScreen("hostel-allotment")]
public sealed class ScreenHostelAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelAllotmentModel>(database, "hostel-allotment"), IScreenHostelAllotmentService
{
}

/// <summary>Typed fields for the Bulk allotment screen.</summary>
public sealed class ScreenHostelBulkAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("studentIds")]
    [Display(Name = "Student IDs")]
    [StringLength(2000)]
    [Required]
    public string? StudentIds { get; init; }

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("roomType")]
    [Display(Name = "Room type")]
    [StringLength(2000)]
    public string? RoomType { get; init; }

    [JsonPropertyName("allotmentDate")]
    [Display(Name = "Allotment date")]
    public DateTimeOffset? AllotmentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Bulk allotment.</summary>
public interface IScreenHostelBulkAllotmentService : IErpScreenService
{
}

[ErpScreen("hostel-bulk-allotment")]
public sealed class ScreenHostelBulkAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelBulkAllotmentModel>(database, "hostel-bulk-allotment"), IScreenHostelBulkAllotmentService
{
}

/// <summary>Typed fields for the Room transfer screen.</summary>
public sealed class ScreenHostelRoomTransferModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("fromRoom")]
    [Display(Name = "Current room")]
    [StringLength(2000)]
    public string? FromRoom { get; init; }

    [JsonPropertyName("toRoom")]
    [Display(Name = "New room")]
    [StringLength(2000)]
    [Required]
    public string? ToRoom { get; init; }

    [JsonPropertyName("transferDate")]
    [Display(Name = "Transfer date")]
    public DateTimeOffset? TransferDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Room transfer.</summary>
public interface IScreenHostelRoomTransferService : IErpScreenService
{
}

[ErpScreen("hostel-room-transfer")]
public sealed class ScreenHostelRoomTransferService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomTransferModel>(database, "hostel-room-transfer"), IScreenHostelRoomTransferService
{
}

/// <summary>Typed fields for the Check-out & booking cancel screen.</summary>
public sealed class ScreenHostelCheckoutModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student / booking ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("checkOutDate")]
    [Display(Name = "Check-out date")]
    public DateTimeOffset? CheckOutDate { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Check-out & booking cancel.</summary>
public interface IScreenHostelCheckoutService : IErpScreenService
{
}

[ErpScreen("hostel-checkout")]
public sealed class ScreenHostelCheckoutService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelCheckoutModel>(database, "hostel-checkout"), IScreenHostelCheckoutService
{
}

/// <summary>Typed fields for the Roll call screen.</summary>
public sealed class ScreenHostelRollCallModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("attendanceStatus")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? AttendanceStatus { get; init; }

}

/// <summary>Screen-specific service contract for Roll call.</summary>
public interface IScreenHostelRollCallService : IErpScreenService
{
}

[ErpScreen("hostel-roll-call")]
public sealed class ScreenHostelRollCallService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRollCallModel>(database, "hostel-roll-call"), IScreenHostelRollCallService
{
}

/// <summary>Typed fields for the Complaints screen.</summary>
public sealed class ScreenHostelComplaintsModel : ErpScreenModel
{
    [JsonPropertyName("complaintNumber")]
    [Display(Name = "Complaint number")]
    [StringLength(2000)]
    [Required]
    public string? ComplaintNumber { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("complaint")]
    [Display(Name = "Complaint")]
    [StringLength(2000)]
    [Required]
    public string? Complaint { get; init; }

    [JsonPropertyName("assignedTo")]
    [Display(Name = "Assigned to")]
    [StringLength(2000)]
    public string? AssignedTo { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Complaints.</summary>
public interface IScreenHostelComplaintsService : IErpScreenService
{
}

[ErpScreen("hostel-complaints")]
public sealed class ScreenHostelComplaintsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelComplaintsModel>(database, "hostel-complaints"), IScreenHostelComplaintsService
{
}

/// <summary>Typed fields for the Leave requests screen.</summary>
public sealed class ScreenHostelLeaveRequestsModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Leave requests.</summary>
public interface IScreenHostelLeaveRequestsService : IErpScreenService
{
}

[ErpScreen("hostel-leave-requests")]
public sealed class ScreenHostelLeaveRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelLeaveRequestsModel>(database, "hostel-leave-requests"), IScreenHostelLeaveRequestsService
{
}

/// <summary>Typed fields for the Mess & meal plans screen.</summary>
public sealed class ScreenHostelMessModel : ErpScreenModel
{
    [JsonPropertyName("planName")]
    [Display(Name = "Meal plan")]
    [StringLength(2000)]
    [Required]
    public string? PlanName { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("mealType")]
    [Display(Name = "Meal type")]
    [StringLength(2000)]
    public string? MealType { get; init; }

    [JsonPropertyName("effectiveFrom")]
    [Display(Name = "Effective from")]
    public DateTimeOffset? EffectiveFrom { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Mess & meal plans.</summary>
public interface IScreenHostelMessService : IErpScreenService
{
}

[ErpScreen("hostel-mess")]
public sealed class ScreenHostelMessService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelMessModel>(database, "hostel-mess"), IScreenHostelMessService
{
}

/// <summary>Typed fields for the Visitor log screen.</summary>
public sealed class ScreenHostelVisitorsModel : ErpScreenModel
{
    [JsonPropertyName("visitorName")]
    [Display(Name = "Visitor name")]
    [StringLength(2000)]
    [Required]
    public string? VisitorName { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Visiting student")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("relationship")]
    [Display(Name = "Relationship")]
    [StringLength(2000)]
    public string? Relationship { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Visitor log.</summary>
public interface IScreenHostelVisitorsService : IErpScreenService
{
}

[ErpScreen("hostel-visitors")]
public sealed class ScreenHostelVisitorsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelVisitorsModel>(database, "hostel-visitors"), IScreenHostelVisitorsService
{
}

/// <summary>Typed fields for the Notices screen.</summary>
public sealed class ScreenHostelNoticesModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Notice title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("publishDate")]
    [Display(Name = "Publish date")]
    public DateTimeOffset? PublishDate { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Notices.</summary>
public interface IScreenHostelNoticesService : IErpScreenService
{
}

[ErpScreen("hostel-notices")]
public sealed class ScreenHostelNoticesService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelNoticesModel>(database, "hostel-notices"), IScreenHostelNoticesService
{
}

/// <summary>Typed fields for the Guest pre-booking screen.</summary>
public sealed class ScreenHostelPrebookingModel : ErpScreenModel
{
    [JsonPropertyName("guestName")]
    [Display(Name = "Guest name")]
    [StringLength(2000)]
    [Required]
    public string? GuestName { get; init; }

    [JsonPropertyName("hostName")]
    [Display(Name = "Host / department")]
    [StringLength(2000)]
    public string? HostName { get; init; }

    [JsonPropertyName("bookingFrom")]
    [Display(Name = "From")]
    public DateTimeOffset? BookingFrom { get; init; }

    [JsonPropertyName("bookingUntil")]
    [Display(Name = "Until")]
    public DateTimeOffset? BookingUntil { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}

/// <summary>Screen-specific service contract for Guest pre-booking.</summary>
public interface IScreenHostelPrebookingService : IErpScreenService
{
}

[ErpScreen("hostel-prebooking")]
public sealed class ScreenHostelPrebookingService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelPrebookingModel>(database, "hostel-prebooking"), IScreenHostelPrebookingService
{
}

/// <summary>Typed fields for the Guest house billing screen.</summary>
public sealed class ScreenHostelGuestBillingModel : ErpScreenModel
{
    [JsonPropertyName("bookingNumber")]
    [Display(Name = "Booking number")]
    [StringLength(2000)]
    [Required]
    public string? BookingNumber { get; init; }

    [JsonPropertyName("guestName")]
    [Display(Name = "Guest name")]
    [StringLength(2000)]
    public string? GuestName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("paymentStatus")]
    [Display(Name = "Payment status")]
    [StringLength(2000)]
    public string? PaymentStatus { get; init; }

}

/// <summary>Screen-specific service contract for Guest house billing.</summary>
public interface IScreenHostelGuestBillingService : IErpScreenService
{
}

[ErpScreen("hostel-guest-billing")]
public sealed class ScreenHostelGuestBillingService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelGuestBillingModel>(database, "hostel-guest-billing"), IScreenHostelGuestBillingService
{
}
