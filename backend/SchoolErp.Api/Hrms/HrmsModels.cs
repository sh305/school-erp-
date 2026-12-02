using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

/// <summary>School geofence coordinates and radius.</summary>
public sealed record GeofenceRequest(
    double Latitude,
    double Longitude,
    double RadiusMeters,
    string? BranchCode = null);

/// <summary>Saved school geofence details.</summary>
public sealed record GeofenceResponse(
    double Latitude,
    double Longitude,
    double RadiusMeters,
    bool Enabled,
    DateTimeOffset UpdatedAt,
    string BranchCode = "school");

/// <summary>Attendance start time and permitted late-arrival grace period.</summary>
public sealed record AttendancePolicyRequest(string SchoolStartTime, int GraceMinutes);

/// <summary>Attendance policy returned to the school app.</summary>
public sealed record AttendancePolicyResponse(string SchoolStartTime, int GraceMinutes);

/// <summary>Teacher's submitted profile and review status.</summary>
public sealed record TeacherProfileResponse(
    string AccountId,
    string Name,
    string FatherName,
    string MotherName,
    string Gender,
    string Email,
    string Address,
    string IdProofType,
    string IdProofNumber,
    string Status,
    string? PhotoFileId,
    string? IdProofFileId,
    DateTimeOffset SubmittedAt,
    string? ReviewNote,
    string? BranchCode = null,
    string? Username = null,
    string? Role = null,
    string? Grade = null,
    string? Section = null,
    bool IsDeactivated = false);

/// <summary>Principal's decision on a teacher profile or leave request.</summary>
public sealed record ReviewDecisionRequest(string Decision, string? Note);

/// <summary>Teacher's check-out location.</summary>
public sealed record CheckOutRequest(double Latitude, double Longitude);

/// <summary>Attendance record returned to a teacher or administrator.</summary>
public sealed record AttendanceResponse(
    string Id,
    string AccountId,
    string TeacherName,
    string Date,
    DateTimeOffset CheckInAt,
    DateTimeOffset? CheckOutAt,
    int LateMinutes,
    int CheckInDistanceMeters,
    int? CheckOutDistanceMeters,
    string? CheckInPhotoFileId,
    string? BranchCode = null);

public sealed record HrmsEmployeeOption(
    string AccountId,
    string DisplayName,
    string Username,
    string Role,
    string? BranchCode);

public sealed record HrmsAbsentEmployee(
    string AccountId,
    string DisplayName,
    string Role,
    string? BranchCode);

public sealed record HrmsDailyTrendPoint(
    string Date,
    string Label,
    int Present,
    int Late,
    int Absent);

public sealed record HrmsDashboardResponse(
    string Date,
    int TotalEmployees,
    int PunchedCount,
    int PresentCount,
    int AbsentCount,
    int LateCount,
    int PendingApprovalsCount,
    IReadOnlyList<AttendanceResponse> PunchedEmployees,
    IReadOnlyList<HrmsAbsentEmployee> AbsentEmployees,
    IReadOnlyList<AttendanceResponse> LateEmployees,
    IReadOnlyList<HrmsDailyTrendPoint> WeeklyTrend,
    IReadOnlyList<HrmsEmployeeOption> Employees);

public sealed record PagedAttendanceResponse(
    IReadOnlyList<AttendanceResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

/// <summary>Teacher leave application.</summary>
public sealed record CreateLeaveRequest(
    string LeaveType,
    DateTimeOffset FromDate,
    DateTimeOffset ToDate,
    string Reason);

/// <summary>Leave request returned to teachers and administrators.</summary>
public sealed record LeaveResponse(
    string Id,
    string AccountId,
    string TeacherName,
    string LeaveType,
    DateTimeOffset FromDate,
    DateTimeOffset ToDate,
    string Reason,
    string Status,
    DateTimeOffset CreatedAt);

/// <summary>Student question directed to the teaching team.</summary>
public sealed record CreateDoubtRequest(string Question);

/// <summary>Teacher's reply to a student question.</summary>
public sealed record ReplyDoubtRequest(string Answer);

/// <summary>Student question and its teacher reply.</summary>
public sealed record DoubtResponse(
    string Id,
    string StudentAccountId,
    string StudentName,
    string Grade,
    string Section,
    string Question,
    string? Answer,
    DateTimeOffset CreatedAt);

/// <summary>Monthly attendance totals alongside the supplied fixed salary.</summary>
public sealed record PayrollSummaryResponse(
    string Month,
    string AccountId,
    string TeacherName,
    decimal MonthlySalary,
    int AttendanceDays,
    int LatePunches,
    int LateMinutes,
    decimal NetSalary);

/// <summary>In-app notification shown to school administrators.</summary>
public sealed record SchoolNotificationResponse(
    string Id,
    string Type,
    string Message,
    string? RelatedId,
    DateTimeOffset CreatedAt,
    bool IsRead);

public sealed class SchoolGeofence
{
    [BsonId]
    public string Id { get; set; } = "school";

    public string BranchCode { get; set; } = "school";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double RadiusMeters { get; set; }
    public bool Enabled { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public sealed class SchoolAttendancePolicy
{
    [BsonId]
    public string Id { get; set; } = "school";

    public string SchoolStartTime { get; set; } = "08:00";
    public int GraceMinutes { get; set; } = 10;
}

public sealed class TeacherProfile
{
    [BsonId]
    public required string AccountId { get; set; }

    public required string Name { get; set; }
    public required string FatherName { get; set; }
    public required string MotherName { get; set; }
    public string Gender { get; set; } = string.Empty;
    public required string Email { get; set; }
    public required string Address { get; set; }
    public string IdProofType { get; set; } = string.Empty;
    public string IdProofNumber { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? Role { get; set; }
    public string? BranchCode { get; set; }
    public required string Status { get; set; }
    public string? PhotoFileId { get; set; }
    public string? IdProofFileId { get; set; }
    public DateTime SubmittedAtUtc { get; set; }
    public string? ReviewNote { get; set; }
    public string? ReviewedByAccountId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

public sealed class TeacherAttendance
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string AccountId { get; set; }
    public required string TeacherName { get; set; }
    public required string Date { get; set; }
    public DateTime CheckInAtUtc { get; set; }
    public DateTime? CheckOutAtUtc { get; set; }
    public int LateMinutes { get; set; }
    public int CheckInDistanceMeters { get; set; }
    public int? CheckOutDistanceMeters { get; set; }
    public string? CheckInPhotoFileId { get; set; }
    public string? BranchCode { get; set; }
}

public sealed class TeacherLeave
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string AccountId { get; set; }
    public required string TeacherName { get; set; }
    public required string LeaveType { get; set; }
    public DateTime FromDateUtc { get; set; }
    public DateTime ToDateUtc { get; set; }
    public required string Reason { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? ReviewNote { get; set; }
}

public sealed class StudentDoubt
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string StudentAccountId { get; set; }
    public required string StudentName { get; set; }
    public required string Grade { get; set; }
    public required string Section { get; set; }
    public required string Question { get; set; }
    public string? Answer { get; set; }
    public string? AnsweredByAccountId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? AnsweredAtUtc { get; set; }
}

public sealed class SchoolNotification
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string Type { get; set; }
    public required string Message { get; set; }
    public string? RelatedId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool IsRead { get; set; }
}
