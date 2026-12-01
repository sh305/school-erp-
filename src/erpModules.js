const searchableOptions = {
  grade: ["Pre-primary", ...Array.from({ length: 12 }, (_, index) => `Grade ${index + 1}`)],
  section: ["A", "B", "C", "D", "E"],
  status: ["Active", "Inactive", "Pending", "Approved", "Rejected", "Completed", "Locked"],
  attendanceStatus: ["Present", "Absent", "Late", "Excused"],
  teacher: ["Nisha Sethi", "Rohan Mehta", "Fatima Ali", "Vikram Kapoor"],
  classTeacher: ["Nisha Sethi", "Rohan Mehta", "Fatima Ali", "Vikram Kapoor"],
  employeeName: ["Nisha Sethi", "Rohan Mehta", "Fatima Ali", "Vikram Kapoor"],
  interviewer: ["Nisha Sethi", "Rohan Mehta", "Fatima Ali", "Vikram Kapoor"],
  manager: ["Nisha Sethi", "Rohan Mehta", "Fatima Ali", "Vikram Kapoor"],
  subject: ["Mathematics", "Science", "English", "Social studies", "Computer science", "Art"],
  department: ["Administration", "Academics", "Human Resources", "Finance", "Library", "Transport"],
  designation: ["Teacher", "Principal", "Coordinator", "Librarian", "Accountant", "Administrator"],
  role: ["Super Admin", "Branch Principal", "Fee Accountant", "Class Teacher", "Receptionist", "Admin", "Teacher", "Student", "Parent", "Librarian", "HR"],
  leaveType: ["Casual leave", "Sick leave", "Annual leave", "Unpaid leave"],
  availability: ["Available", "Not available"],
  day: ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"],
  paymentMethod: ["Cash", "Bank transfer", "Card", "Online"],
  audience: ["All", "Students", "Parents", "Teachers", "Staff"],
  academicYear: ["2024-25", "2025-26", "2026-27"],
  term: ["Term 1", "Term 2", "Term 3"],
  difficulty: ["Easy", "Medium", "Hard"],
  board: ["CBSE", "ICSE", "State Board", "IB", "Cambridge"],
  staffUser: ["Ankit Gupta (Group Accountant)", "Nisha Sethi (Teacher)", "Vikram Kapoor (Administrator)"],
  primaryBranch: ["SXPS-MAIN-01 (Main Campus)", "SXPS-SOUTH-02 (South Campus)", "SXPS-WEST-03 (West Campus)"],
  additionalBranches: ["SXPS-MAIN-01", "SXPS-SOUTH-02", "SXPS-WEST-03"],
  dataIsolation: ["Strict branch-wise isolation (branch_id)", "Shared group access"],
  branch: ["SXPS-MAIN-01 (Main Campus)", "SXPS-SOUTH-02 (South Campus)", "SXPS-WEST-03 (West Campus)"],
  wingHead: ["Mrs. Kavita Nair (PGT Physics)", "Mr. Rajesh Tiwari", "Nisha Sethi"],
  wing: ["Pre-Primary Wing", "Primary Wing", "Middle School Wing", "Senior Secondary Wing"],
  classTeacher: ["Mr. Rajesh Tiwari", "Nisha Sethi", "Rohan Mehta", "Fatima Ali"],
  subjectType: ["Theory", "Practical", "Theory + Practical"],
  subjectCategory: ["Core", "Elective / Optional"],
  applicableStream: ["Science (PCM)", "Science (PCB)", "Commerce", "Arts"],
  systemLanguage: ["English (India)", "Hindi"],
  timeZone: ["(UTC+05:30) Asia/Kolkata", "(UTC+00:00) UTC"],
  dateFormat: ["DD-MM-YYYY", "DD/MM/YYYY", "YYYY-MM-DD"],
  currency: ["INR (₹) - Indian Rupee", "USD ($) - US Dollar"],
  attendanceMode: ["Daily once (Morning)", "Period-wise"],
  entityType: ["Student admission number", "Fee receipt", "Staff ID"],
  zeroPadding: ["3 digits (001)", "4 digits (0001)", "5 digits (00001)", "6 digits (000001)"],
  applicableBranch: ["All branches", "SXPS-MAIN-01 (Main Campus)", "SXPS-SOUTH-02 (South Campus)", "SXPS-WEST-03 (West Campus)"],
  weeklyOffDays: ["Sunday", "2nd Saturday", "4th Saturday"],
  holidayType: ["Gazetted holiday", "Festival holiday", "School event"],
  hierarchyLevel: Array.from({ length: 10 }, (_, index) => `Level ${index + 1}`),
  dataScope: ["All Branches", "Single Branch", "Department Only", "Assigned Class / Section Only"],
  applicableTo: ["All Branches (Global)", "Selected Branches"],
  userType: ["Staff / Employee", "Teacher", "Administrator"],
  staffProfile: ["EMP-104 | Rajesh Sharma", "EMP-102 | Nisha Sethi", "EMP-101 | Rohan Mehta"],
  defaultBranch: ["DEL-01 | Delhi Main Campus", "NOI-02 | Noida Sector-62 Branch", "GGN-03 | Gurugram DLF Branch", "GZB-04 | Ghaziabad Indirapuram"],
  passwordSetupMode: ["Send invite link via email", "Admin sets temporary password"],
  forcePasswordReset: ["Yes on first login", "No"],
  accessMode: ["All Branches", "Single Branch Only", "Selected Multiple Branches"],
  allowedBranches: ["DEL-01 | Delhi Main Campus", "NOI-02 | Noida Sector-62 Branch", "GGN-03 | Gurugram DLF Branch", "GZB-04 | Ghaziabad Indirapuram"],
  menuFeature: ["Transport → Route Fee Setup", "Exam → Marks & Results", "Fees → Delete Receipt"],
  overrideAction: ["Grant View + Edit Access", "Grant Approve Access", "Deny Delete Access"],
  eventType: ["Login & Role Changes", "User Login", "Permission Change", "Branch Mapping", "Export", "Failed Login"],
  userName: ["Rajesh Sharma", "Neha Gupta", "Amit Kumar", "Dr. A. K. Verma"],
};

const field = (name, label, type = "text", required = false) => {
  const options = searchableOptions[name] ?? (
    label.toLowerCase().includes("attendance status") ? searchableOptions.attendanceStatus : undefined
  );
  return { name, label, type: options ? "autocomplete" : type, required, ...(options ? { options } : {}) };
};

const item = (id, label, icon, fields) => ({ id, label, icon, fields });

const section = (label, icon, children) => ({ label, icon, children });

export const erpNavigation = [
  {
    label: "OVERVIEW",
    items: [item("dashboard", "Dashboard", "dashboard", [])],
  },
  {
    label: "ADMISSIONS & STUDENTS",
    items: [
      section("Admissions", "admissions", [
        item("enquiry-inbox", "Enquiry inbox", "inbox", [field("parentName", "Parent / guardian", "text", true), field("studentName", "Student name", "text", true), field("email", "Email", "email"), field("phone", "Phone", "tel"), field("grade", "Grade applying for"), field("status", "Status")]),
        item("applications", "Applications", "application", [field("applicationNumber", "Application number", "text", true), field("studentName", "Student name", "text", true), field("grade", "Grade"), field("submittedOn", "Submitted on", "date"), field("status", "Status")]),
        item("admission-interviews", "Admission interviews", "calendar", [field("studentName", "Student name", "text", true), field("grade", "Grade"), field("interviewDate", "Interview date", "date"), field("interviewer", "Interviewer"), field("status", "Status")]),
        item("offers-enrollment", "Offers & enrollment", "badge", [field("studentName", "Student name", "text", true), field("grade", "Grade"), field("offerDate", "Offer date", "date"), field("enrollmentNumber", "Enrollment number"), field("status", "Status")]),
      ]),
      section("Student records", "students", [
        item("student-directory", "Students", "students", [field("studentNumber", "Student ID", "text", true), field("fullName", "Student name", "text", true), field("grade", "Grade"), field("section", "Section"), field("guardian", "Parent / guardian"), field("status", "Status")]),
        item("guardians-contacts", "Guardians & contacts", "contacts", [field("studentName", "Student name", "text", true), field("guardianName", "Guardian name", "text", true), field("relationship", "Relationship"), field("phone", "Phone", "tel"), field("email", "Email", "email")]),
        item("transfers-alumni", "Transfers & alumni", "transfer", [field("studentName", "Student name", "text", true), field("grade", "Last grade"), field("leavingDate", "Leaving date", "date"), field("destination", "New school / destination"), field("status", "Status")]),
      ]),
    ],
  },
  {
    label: "LEARNING MANAGEMENT",
    items: [
      section("LMS", "lms", [
        section("Classes & mapping", "classes", [
          item("classes-sections", "Classes & sections", "classes", [field("grade", "Grade", "text", true), field("section", "Section", "text", true), field("classTeacher", "Class teacher"), field("room", "Room"), field("academicYear", "Academic year")]),
          item("batch-management", "Class & batch management", "classes", [field("name", "Class / batch name", "text", true), field("grade", "Grade"), field("section", "Section"), field("academicYear", "Academic year"), field("status", "Status")]),
          item("subjects", "Subjects", "subjects", [field("subjectCode", "Subject code", "text", true), field("subjectName", "Subject name", "text", true), field("grade", "Grade"), field("teacher", "Assigned teacher"), field("status", "Status")]),
          item("teacher-subject-mapping", "Teacher-subject mapping", "staff", [field("teacher", "Teacher", "text", true), field("subject", "Subject", "text", true), field("grade", "Grade", "text", true), field("section", "Section", "text", true), field("periodsPerWeek", "Periods per week", "number", true), field("academicYear", "Academic year", "text", true)]),
          item("subject-allocation", "Class & subject allocation", "subjects", [field("grade", "Grade", "text", true), field("section", "Section"), field("subject", "Subject", "text", true), field("periodsPerWeek", "Periods per week", "number"), field("academicYear", "Academic year")]),
          item("student-subject-mapping", "Student-subject mapping", "students", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("subject", "Subject"), field("grade", "Grade"), field("academicYear", "Academic year")]),
          item("create-teacher", "Create teacher", "staff", [field("employeeId", "Teacher ID", "text", true), field("fullName", "Teacher name", "text", true), field("email", "Email", "email"), field("phone", "Phone", "tel"), field("status", "Status")]),
          item("map-subjects", "Map subjects", "subjects", [field("grade", "Grade", "text", true), field("section", "Section", "text", true), field("subject", "Subject", "text", true), field("academicYear", "Academic year")]),
          item("auxiliary-subjects", "Auxiliary & activity subjects", "subjects", [field("subjectName", "Subject name", "text", true), field("subjectType", "Subject type"), field("grade", "Grade"), field("academicYear", "Academic year"), field("status", "Status")]),
          item("section-allotment", "Section allotment", "classes", [field("grade", "Grade", "text", true), field("section", "Section", "text", true), field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("academicYear", "Academic year")]),
          item("lab-batch-allocation", "Batch-wise lab allocation", "classes", [field("grade", "Grade", "text", true), field("section", "Section"), field("batchName", "Batch name", "text", true), field("subject", "Subject"), field("teacher", "Teacher")]),
        ]),
        section("Timetable & classes", "timetable", [
          item("timetable", "Class timetable", "timetable", [field("grade", "Grade", "text", true), field("section", "Section"), field("day", "Day"), field("period", "Period"), field("subject", "Subject"), field("teacher", "Teacher")]),
          item("auto-timetable-generation", "Automatic timetable generation", "timetable", [field("academicYear", "Academic year"), field("grade", "Grade", "text", true), field("section", "Section"), field("periodsPerDay", "Periods per day", "number"), field("schoolDays", "School days"), field("status", "Status")]),
          item("time-slots", "Time slots & breaks", "calendar", [field("name", "Period / break name", "text", true), field("startTime", "Start time"), field("endTime", "End time"), field("periodOrder", "Order", "number"), field("status", "Status")]),
          item("teacher-availability", "Teacher availability", "staff", [field("teacher", "Teacher", "text", true), field("day", "Day"), field("period", "Period"), field("availability", "Availability"), field("academicYear", "Academic year")]),
          item("teacher-lecture-allotment", "Teacher lecture allotment", "staff", [field("teacher", "Teacher", "text", true), field("subject", "Subject"), field("grade", "Grade"), field("section", "Section"), field("periodsPerWeek", "Periods per week", "number")]),
          item("assign-classes", "Assign number of classes", "staff", [field("teacher", "Teacher", "text", true), field("subject", "Subject", "text", true), field("classesPerWeek", "Classes per week", "number", true), field("academicYear", "Academic year")]),
          item("fixed-periods", "Fixed periods", "timetable", [field("grade", "Grade", "text", true), field("section", "Section"), field("subject", "Subject", "text", true), field("teacher", "Teacher"), field("day", "Day"), field("period", "Period")]),
          item("manual-timetable", "Manual timetable", "timetable", [field("grade", "Grade", "text", true), field("section", "Section"), field("day", "Day"), field("period", "Period"), field("subject", "Subject"), field("teacher", "Teacher")]),
          item("daily-classes", "Daily classes", "calendar", [field("date", "Date", "date", true), field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("teacher", "Teacher"), field("status", "Status")]),
          item("period-extension", "Period extension & suspension", "calendar", [field("date", "Date", "date", true), field("grade", "Grade"), field("section", "Section"), field("period", "Period"), field("reason", "Reason"), field("status", "Status")]),
        ]),
        section("Teaching & materials", "lessonPlans", [
          item("recorded-lessons", "Recorded lessons", "video", [field("title", "Lesson title", "text", true), field("grade", "Grade", "text", true), field("section", "Section"), field("subject", "Subject", "text", true), field("teacher", "Teacher"), field("description", "Description")]),
          item("study-materials", "Study materials", "materials", [field("title", "Material title", "text", true), field("grade", "Grade"), field("subject", "Subject"), field("teacher", "Teacher"), field("validUntil", "Available until", "date")]),
          item("homework-assignments", "Homework & assignments", "homework", [field("title", "Assignment", "text", true), field("grade", "Grade"), field("subject", "Subject"), field("dueDate", "Due date", "date"), field("status", "Status")]),
          item("question-bank", "Question bank", "questionBank", [field("title", "Question / topic", "text", true), field("subject", "Subject"), field("grade", "Grade"), field("difficulty", "Difficulty"), field("status", "Status")]),
          item("mcq-download", "MCQ / subjective download", "documents", [field("subject", "Subject", "text", true), field("grade", "Grade"), field("questionType", "Question type"), field("date", "Date", "date")]),
          item("lesson-plans", "Lesson plans", "lessonPlans", [field("title", "Lesson title", "text", true), field("grade", "Grade"), field("subject", "Subject"), field("teacher", "Teacher"), field("date", "Lesson date", "date")]),
          item("teacher-lecture", "Teacher lecture diary", "lessonPlans", [field("teacher", "Teacher", "text", true), field("date", "Date", "date"), field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("topic", "Topic covered")]),
          item("staff-diary", "Staff diary", "staff", [field("employeeName", "Staff member", "text", true), field("date", "Date", "date"), field("title", "Entry title"), field("description", "Notes")]),
          item("teacher-diary", "Teacher diary", "lessonPlans", [field("teacher", "Teacher", "text", true), field("date", "Date", "date"), field("subject", "Subject"), field("title", "Topic covered"), field("description", "Notes")]),
        ]),
        section("Attendance & reports", "reports", [
          item("student-attendance", "Student attendance", "attendance", [field("date", "Date", "date", true), field("grade", "Grade"), field("section", "Section"), field("studentName", "Student name"), field("status", "Attendance status")]),
          item("staff-attendance", "Staff attendance", "staff", [field("date", "Date", "date", true), field("employeeName", "Employee name"), field("checkIn", "Check-in"), field("checkOut", "Check-out"), field("status", "Attendance status")]),
          item("attendance-details", "Attendance details", "attendance", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("subject", "Subject"), field("fromDate", "From", "date"), field("toDate", "To", "date")]),
          item("attendance-report", "Attendance report", "reports", [field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("fromDate", "From", "date"), field("toDate", "To", "date")]),
          item("student-subject-attendance-report", "Subject-wise attendance report", "reports", [field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("period", "Period"), field("status", "Status")]),
          item("student-total-attendance", "Student total attendance", "reports", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("grade", "Grade"), field("attendancePercentage", "Attendance percentage", "number"), field("academicYear", "Academic year")]),
          item("teacher-attendance", "Teacher attendance", "staff", [field("teacher", "Teacher", "text", true), field("date", "Date", "date"), field("status", "Attendance status"), field("remarks", "Remarks")]),
          item("teacher-periods", "Teacher periods", "reports", [field("teacher", "Teacher", "text", true), field("academicYear", "Academic year"), field("periodsAssigned", "Periods assigned", "number"), field("periodsCompleted", "Periods completed", "number")]),
          item("teacher-total-lecture", "Teacher total lectures", "reports", [field("teacher", "Teacher", "text", true), field("academicYear", "Academic year"), field("lecturesAssigned", "Lectures assigned", "number"), field("lecturesCompleted", "Lectures completed", "number")]),
          item("teacher-monthly-performance", "Teacher monthly performance", "reports", [field("teacher", "Teacher", "text", true), field("period", "Month"), field("attendancePercentage", "Attendance percentage", "number"), field("lecturesCompleted", "Lectures completed", "number")]),
          item("teacher-present-report", "Teacher present report", "reports", [field("date", "Date", "date"), field("teacher", "Teacher"), field("status", "Attendance status")]),
          item("teacher-subject-mapping-report", "Teacher-subject mapping report", "reports", [field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("teacher", "Teacher"), field("academicYear", "Academic year")]),
          item("teacher-lecture-report", "Teacher lecture reports", "reports", [field("teacher", "Teacher"), field("period", "Period"), field("lecturesAssigned", "Lectures assigned", "number"), field("lecturesCompleted", "Lectures completed", "number"), field("status", "Status")]),
          item("timetable-attendance-report", "Timetable vs attendance", "reports", [field("date", "Date", "date"), field("grade", "Grade"), field("section", "Section"), field("subject", "Subject"), field("status", "Status")]),
          item("upload-report", "Upload reports", "documents", [field("reportName", "Report name", "text", true), field("academicYear", "Academic year"), field("date", "Report date", "date"), field("status", "Status")]),
        ]),
        section("Student tools", "students", [
          item("student-register", "Student class register", "students", [field("grade", "Grade", "text", true), field("section", "Section"), field("academicYear", "Academic year"), field("studentName", "Student name"), field("status", "Status")]),
          item("student-documents", "Student documents", "documents", [field("studentName", "Student name", "text", true), field("documentType", "Document type"), field("documentNumber", "Document number"), field("expiryDate", "Expiry date", "date"), field("status", "Status")]),
          item("student-dashboard", "Student dashboard", "students", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("grade", "Grade"), field("section", "Section"), field("academicYear", "Academic year")]),
          item("search-mapping", "Search mapping", "subjects", [field("teacher", "Teacher"), field("studentName", "Student name"), field("grade", "Grade"), field("section", "Section"), field("subject", "Subject")]),
          item("teacher-documents", "Teacher documents", "documents", [field("teacher", "Teacher", "text", true), field("documentType", "Document type"), field("documentName", "Document name"), field("date", "Upload date", "date"), field("status", "Status")]),
        ]),
        section("Examinations", "exams", [
          item("examinations", "Exam schedules", "exams", [field("examName", "Examination", "text", true), field("grade", "Grade"), field("startDate", "Start date", "date"), field("endDate", "End date", "date"), field("status", "Status")]),
          item("exam-results", "Marks & results", "results", [field("studentName", "Student name", "text", true), field("examName", "Examination"), field("subject", "Subject"), field("marks", "Marks", "number"), field("grade", "Grade")]),
          item("report-cards", "Report cards", "reports", [field("studentName", "Student name", "text", true), field("grade", "Class"), field("term", "Term"), field("overallGrade", "Overall grade"), field("status", "Status")]),
        ]),
      ]),
    ],
  },
  {
    label: "HR & PAYROLL",
    items: [
      section("People", "people", [
        item("employees", "Employee records", "employees", [field("employeeId", "Employee ID", "text", true), field("fullName", "Employee name", "text", true), field("designation", "Designation"), field("department", "Department"), field("email", "Email", "email"), field("status", "Status")]),
        item("recruitment", "Recruitment & vacancies", "recruitment", [field("jobTitle", "Job title", "text", true), field("department", "Department"), field("openings", "Open positions", "number"), field("closingDate", "Closing date", "date"), field("status", "Status")]),
        item("interview-panels", "Interview panels & candidates", "recruitment", [field("jobTitle", "Vacancy", "text", true), field("candidateName", "Candidate name", "text", true), field("interviewer", "Panel member"), field("interviewDate", "Interview date", "date"), field("status", "Status")]),
        item("departments-designations", "Departments & designations", "organization", [field("name", "Name", "text", true), field("type", "Department or designation"), field("manager", "Manager"), field("status", "Status")]),
        section("Staff attendance & leave", "leave", [
          item("staff-attendance-register", "Staff attendance register", "attendance", [field("date", "Date", "date", true), field("employeeName", "Employee name"), field("checkIn", "Check-in"), field("checkOut", "Check-out"), field("status", "Status")]),
          item("attendance-regularization", "Attendance regularization", "attendance", [field("employeeName", "Employee name", "text", true), field("date", "Date", "date"), field("reason", "Reason"), field("requestedCheckIn", "Requested check-in"), field("status", "Approval status")]),
          item("attendance-processing", "Monthly attendance processing", "attendance", [field("period", "Month / period", "text", true), field("department", "Department"), field("workingDays", "Working days", "number"), field("processedOn", "Processed on", "date"), field("status", "Status")]),
          item("leave-requests", "Leave requests & approvals", "leave", [field("employeeName", "Employee name", "text", true), field("leaveType", "Leave type"), field("fromDate", "From", "date"), field("toDate", "To", "date"), field("status", "Approval status")]),
          item("leave-balances", "Leave balances", "leave", [field("employeeName", "Employee name", "text", true), field("leaveType", "Leave type"), field("openingBalance", "Opening balance", "number"), field("used", "Used", "number"), field("remaining", "Remaining", "number")]),
          item("holidays-shifts", "Holidays & shifts", "calendar", [field("name", "Holiday / shift name", "text", true), field("date", "Date", "date"), field("startTime", "Start time"), field("endTime", "End time"), field("status", "Status")]),
        ]),
        item("employee-documents", "Employee documents", "documents", [field("employeeName", "Employee name", "text", true), field("documentType", "Document type"), field("documentNumber", "Document number"), field("expiryDate", "Expiry date", "date"), field("status", "Status")]),
      ]),
      section("Payroll", "payroll", [
        item("salary-structures", "Salary structures", "salary", [field("name", "Structure name", "text", true), field("designation", "Designation"), field("basicSalary", "Basic salary", "number"), field("effectiveFrom", "Effective from", "date"), field("status", "Status")]),
        item("payroll-processing", "Payroll processing", "payroll", [field("period", "Pay period", "text", true), field("employeeName", "Employee name"), field("grossPay", "Gross pay", "number"), field("deductions", "Deductions", "number"), field("netPay", "Net pay", "number"), field("status", "Status")]),
        item("salary-register", "Salary register", "payroll", [field("period", "Pay period", "text", true), field("department", "Department"), field("employeeCount", "Employees", "number"), field("totalPay", "Total salary", "number"), field("status", "Status")]),
        item("payslips", "Payslips", "payslips", [field("employeeName", "Employee name", "text", true), field("period", "Pay period"), field("netPay", "Net pay", "number"), field("paymentDate", "Payment date", "date"), field("status", "Status")]),
        item("allowances-deductions", "Allowances & deductions", "compensation", [field("name", "Component name", "text", true), field("type", "Allowance or deduction"), field("amount", "Amount", "number"), field("employeeName", "Employee"), field("status", "Status")]),
        item("monthly-allowances", "Monthly employee allowances", "compensation", [field("employeeName", "Employee name", "text", true), field("period", "Pay period"), field("allowance", "Allowance", "number"), field("status", "Status")]),
        item("monthly-deductions", "Monthly employee deductions", "compensation", [field("employeeName", "Employee name", "text", true), field("period", "Pay period"), field("deduction", "Deduction", "number"), field("status", "Status")]),
        item("employee-loans", "Employee loans & advances", "payroll", [field("employeeName", "Employee name", "text", true), field("loanType", "Loan / advance type"), field("amount", "Amount", "number"), field("installment", "Monthly installment", "number"), field("status", "Status")]),
        item("salary-holds", "Salary holds", "payroll", [field("employeeName", "Employee name", "text", true), field("period", "Pay period"), field("reason", "Reason"), field("amount", "Held amount", "number"), field("status", "Status")]),
        item("bank-transfers", "Payroll bank transfers", "payments", [field("period", "Pay period", "text", true), field("employeeName", "Employee name"), field("accountNumber", "Bank account"), field("netPay", "Net pay", "number"), field("status", "Status")]),
        item("statutory-contributions", "PF, ESI & tax", "statutory", [field("employeeName", "Employee name", "text", true), field("period", "Pay period"), field("pf", "PF contribution", "number"), field("esi", "ESI contribution", "number"), field("tax", "Tax", "number")]),
      ]),
    ],
  },
  {
    label: "FINANCE",
    items: [
      section("Fees & billing", "fees", [
        item("fee-structures", "Fee structures", "fees", [field("name", "Fee plan", "text", true), field("grade", "Grade"), field("amount", "Amount", "number"), field("dueDate", "Due date", "date"), field("academicYear", "Academic year")]),
        item("fee-collection", "Fee collection", "payments", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("amount", "Amount", "number"), field("paymentDate", "Payment date", "date"), field("paymentMethod", "Payment method"), field("status", "Status")]),
        item("dues-reminders", "Outstanding dues", "dues", [field("studentName", "Student name", "text", true), field("studentId", "Student ID"), field("amountDue", "Amount due", "number"), field("dueDate", "Due date", "date"), field("status", "Status")]),
      ]),
      section("School accounts", "accounts", [
        item("expenses", "Expenses & purchases", "expenses", [field("description", "Description", "text", true), field("category", "Category"), field("amount", "Amount", "number"), field("date", "Date", "date"), field("vendor", "Vendor"), field("status", "Status")]),
        item("budgets", "Budgets", "budgets", [field("name", "Budget name", "text", true), field("department", "Department"), field("allocated", "Allocated", "number"), field("spent", "Spent", "number"), field("academicYear", "Academic year")]),
        item("scholarships", "Scholarships & concessions", "scholarships", [field("studentName", "Student name", "text", true), field("program", "Scholarship / concession"), field("amount", "Amount", "number"), field("academicYear", "Academic year"), field("status", "Status")]),
      ]),
    ],
  },
  {
    label: "SCHOOL OPERATIONS",
    items: [
      section("Transport", "transport", [
        item("transport-routes", "Routes & stops", "routes", [field("routeName", "Route name", "text", true), field("vehicle", "Vehicle"), field("driver", "Driver"), field("stops", "Stops"), field("status", "Status")]),
        item("transport-vehicles", "Vehicles & drivers", "vehicles", [field("vehicleNumber", "Vehicle number", "text", true), field("vehicleType", "Vehicle type"), field("driver", "Driver"), field("capacity", "Capacity", "number"), field("status", "Status")]),
        item("transport-stations", "Stations & pickup points", "routes", [field("stationName", "Station name", "text", true), field("routeName", "Route name"), field("address", "Address"), field("pickupTime", "Pickup time"), field("status", "Status")]),
        item("transport-route-details", "Route & stop sequence", "routes", [field("routeName", "Route name", "text", true), field("stopName", "Stop name", "text", true), field("stopOrder", "Stop order", "number"), field("arrivalTime", "Arrival time"), field("distanceKm", "Distance (km)", "number")]),
        item("transport-student-allocation", "Student transport allocation", "students", [field("studentId", "Student ID", "text", true), field("studentName", "Student name", "text", true), field("grade", "Class / grade"), field("routeName", "Route name", "text", true), field("pickupPoint", "Pickup point"), field("status", "Status")]),
        item("transport-time-zones", "Transport time settings", "calendar", [field("zoneName", "Time zone name", "text", true), field("routeName", "Route name"), field("startTime", "Start time"), field("endTime", "End time"), field("status", "Status")]),
        item("transport-change-requests", "Pickup change requests", "transfer", [field("studentId", "Student ID", "text", true), field("studentName", "Student name"), field("currentStop", "Current stop"), field("requestedStop", "Requested stop", "text", true), field("requestedOn", "Request date", "date"), field("status", "Approval status")]),
        item("transport-trip-log", "Daily trip log", "calendar", [field("tripDate", "Trip date", "date", true), field("routeName", "Route name", "text", true), field("vehicleNumber", "Vehicle number"), field("driver", "Driver"), field("departureTime", "Departure time"), field("arrivalTime", "Arrival time"), field("status", "Status")]),
      ]),
      section("Library", "library", [
        item("library-catalogue", "Book catalogue", "library", [field("title", "Book title", "text", true), field("author", "Author"), field("isbn", "ISBN"), field("copies", "Copies", "number"), field("category", "Category")]),
        item("library-categories", "Categories & subcategories", "library", [field("name", "Category name", "text", true), field("parentCategory", "Parent category"), field("description", "Description"), field("status", "Status")]),
        item("library-vendors", "Book vendors", "vendors", [field("name", "Vendor name", "text", true), field("contactPerson", "Contact person"), field("phone", "Phone", "tel"), field("email", "Email", "email"), field("status", "Status")]),
        item("library-members", "Library members", "users", [field("memberId", "Member ID", "text", true), field("fullName", "Member name", "text", true), field("memberType", "Student or staff"), field("grade", "Class / grade"), field("phone", "Phone", "tel"), field("status", "Status")]),
        item("library-issue", "Book issue & reissue", "circulation", [field("bookTitle", "Book title", "text", true), field("accessNumber", "Book access number"), field("borrower", "Student / staff"), field("issuedOn", "Issued on", "date"), field("dueDate", "Due date", "date")]),
        item("library-return", "Book returns", "circulation", [field("bookTitle", "Book title", "text", true), field("accessNumber", "Book access number"), field("borrower", "Student / staff"), field("returnedOn", "Returned on", "date"), field("condition", "Book condition")]),
        item("library-policies", "Issue & return policies", "menu", [field("policyName", "Policy name", "text", true), field("memberType", "Member type"), field("maxBooks", "Maximum books", "number"), field("loanDays", "Loan period (days)", "number"), field("renewalsAllowed", "Renewals allowed", "number")]),
        item("library-fines", "Fine types & overdue fines", "fees", [field("name", "Fine type", "text", true), field("amount", "Fine amount", "number"), field("dailyRate", "Daily overdue rate", "number"), field("status", "Status")]),
        item("library-ebooks", "E-books & e-reference", "materials", [field("title", "Title", "text", true), field("author", "Author"), field("category", "Category"), field("resourceType", "E-book or e-reference"), field("status", "Status")]),
        item("library-barcodes", "Book barcodes", "inventory", [field("bookTitle", "Book title", "text", true), field("accessNumber", "Access number"), field("barcode", "Barcode"), field("status", "Status")]),
        item("library-transactions", "Library transactions", "circulation", [field("transactionType", "Transaction type", "text", true), field("bookTitle", "Book title"), field("borrower", "Student / staff"), field("date", "Transaction date", "date"), field("status", "Status")]),
        item("library-issued-history", "Issued books & overdue list", "circulation", [field("accessNumber", "Access number", "text", true), field("bookTitle", "Book title"), field("borrower", "Member name"), field("dueDate", "Due date", "date"), field("fineAmount", "Fine amount", "number"), field("status", "Status")]),
        item("library-reports", "Library reports & summaries", "reports", [field("reportName", "Report name", "text", true), field("category", "Category"), field("period", "Period"), field("generatedOn", "Generated on", "date"), field("status", "Status")]),
      ]),
      item("inventory-assets", "Inventory & assets", "inventory", [field("itemName", "Item name", "text", true), field("category", "Category"), field("quantity", "Quantity", "number"), field("location", "Location"), field("status", "Status")]),
      item("facilities-maintenance", "Facilities & maintenance", "facilities", [field("request", "Request / issue", "text", true), field("location", "Location"), field("reportedBy", "Reported by"), field("reportedOn", "Reported on", "date"), field("status", "Status")]),
      item("visitor-management", "Visitors & gate log", "visitors", [field("visitorName", "Visitor name", "text", true), field("purpose", "Purpose"), field("personToVisit", "Person to visit"), field("checkIn", "Check-in"), field("checkOut", "Check-out")]),
    ],
  },
  {
    label: "COMMUNICATION",
    items: [
      item("notices", "Notices & announcements", "notices", [field("title", "Title", "text", true), field("audience", "Audience"), field("publishDate", "Publish date", "date"), field("expiryDate", "Expiry date", "date"), field("status", "Status")]),
      item("events-calendar", "Events calendar", "calendar", [field("title", "Event name", "text", true), field("date", "Date", "date"), field("location", "Location"), field("audience", "Audience"), field("status", "Status")]),
      item("parent-messages", "Parent–teacher communication", "messages", [field("studentName", "Student name", "text", true), field("parentName", "Parent / guardian"), field("subject", "Subject"), field("message", "Message"), field("status", "Status")]),
    ],
  },
  {
    label: "REPORTS & ADMIN",
    items: [
      item("reports", "Reports & analytics", "reports", [field("reportName", "Report name", "text", true), field("category", "Category"), field("period", "Period"), field("generatedBy", "Generated by"), field("status", "Status")]),
      section("Administration", "admin", [
        item("user-accounts", "User Management", "users", [field("fullName", "Staff / user name", "text", true), field("userType", "User type"), field("staffProfile", "Link staff profile"), field("username", "Login email / username", "text", true), field("email", "Login email", "email", true), field("mobile", "Mobile number (2FA / OTP)", "tel", true), field("role", "Primary role", "text", true), field("defaultBranch", "Default home branch"), field("passwordSetupMode", "Password setup mode"), field("forcePasswordReset", "Force password reset"), field("status", "Account status")]),
        item("roles-permissions", "Role Master", "roles", [field("roleName", "Role name", "text", true), field("roleCode", "Role code", "text", true), field("hierarchyLevel", "Hierarchy level"), field("dataScope", "Data visibility scope"), field("applicableTo", "Applicable to"), field("description", "Role description"), field("status", "Role status"), { ...field("isSystemRole", "System role (locked)"), type: "toggle" }]),
        item("role-menu-permissions", "Role Menu Permissions", "roles", [field("roleName", "Role name", "text", true), field("menuName", "Menu name", "text", true), field("moduleName", "Module"), field("canView", "View"), field("canCreate", "Create"), field("canEdit", "Edit"), field("canDelete", "Delete"), field("canExport", "Export"), field("canApprove", "Approve")]),
        item("user-branch-access", "Branch Access Map", "organization", [field("userName", "Select user", "text", true), field("accessMode", "Branch access mode"), { ...field("allowedBranches", "Allowed branches"), multiple: true }, { ...field("branchRoles", "Branch-specific roles (Branch = Role)"), type: "text" }, { ...field("canViewConsolidated", "Allow combined reports"), type: "toggle" }, { ...field("allowStudentTransfer", "Allow inter-branch student transfer"), type: "toggle" }]),
        item("user-permission-overrides", "User Special Overrides", "roles", [field("userName", "Select user", "text", true), field("baseRole", "Base role"), field("menuFeature", "Menu / feature"), field("overrideAction", "Override action"), field("validUntil", "Valid until (optional)", "date"), field("reason", "Reason / approval note", "text", true)]),
        item("security-audit-logs", "Login History & Audit Logs", "audit", [field("timestamp", "Timestamp"), field("userName", "User"), field("eventType", "Action / event"), field("branchIp", "Branch / IP"), field("status", "Status"), field("details", "Details")]),
        item("menu-management", "Menu & access setup", "menu", [field("menuName", "Menu name", "text", true), field("parentMenu", "Parent menu"), field("role", "Role"), field("displayOrder", "Display order", "number"), field("status", "Status")]),
        item("academic-years", "Academic years & terms", "academicYears", [field("name", "Academic year", "text", true), field("startDate", "Start date", "date"), field("endDate", "End date", "date"), field("currentTerm", "Current term"), field("status", "Status")]),
        item("school-settings", "School profile & settings", "settings", [field("schoolName", "School name", "text", true), field("address", "Address"), field("phone", "Phone", "tel"), field("email", "Email", "email"), field("website", "Website")]),
        item("audit-log", "Activity & audit log", "audit", [field("activity", "Activity", "text", true), field("user", "User"), field("module", "Module"), field("date", "Date", "date"), field("details", "Details")]),
      ]),
    ],
  },
];

export const erpModuleCards = [
  { id: "setup", label: "Setup", description: "School-wide configuration", icon: "settings" },
  { id: "user-management", label: "User & Access Management", description: "Roles, permissions, users and branch access", icon: "users" },
  { id: "lms", label: "LMS", description: "Classes, learning, attendance and exams", icon: "lms" },
  { id: "library", label: "Library", description: "Books, members, circulation and reports", icon: "library" },
  { id: "hrms", label: "HRMS", description: "Employees, attendance, leave and payroll", icon: "people" },
  { id: "hostel", label: "Hostel", description: "Rooms, allotment, bookings and residents", icon: "hostel" },
  { id: "transport", label: "Transport", description: "Routes, vehicles and student assignments", icon: "transport" },
];

const moduleGroup = (label) => erpNavigation.find((group) => group.label === label);
const dashboardGroup = moduleGroup("OVERVIEW");

const setupNavigation = [{
  label: "SETUP",
  items: [
    section("Organization & branch", "organization", [
      item("setup-organization-profile", "Organization profile", "organization", [
        field("trustName", "Organization / trust name", "text", true),
        field("registrationNumber", "Registration / trust number"),
        field("headOfficeEmail", "Head office email", "email", true),
        field("headOfficePhone", "Head office contact phone", "tel"),
        field("headOfficeAddress", "Head office full address"),
        { ...field("organizationLogo", "Organization logo (PNG/SVG)"), type: "file" },
        field("websiteUrl", "Website URL", "url"),
        { ...field("multiBranchMode", "Multi-branch mode"), type: "toggle" },
      ]),
      item("setup-branch-master", "Branch / campus master", "organization", [
        field("branchName", "Branch / school name", "text", true),
        field("branchCode", "Branch code (unique)", "text", true),
        field("board", "Education board affiliation"),
        field("affiliationNumber", "Affiliation / UDISE number"),
        field("principalName", "Branch principal name"),
        { ...field("principalSignature", "Principal digital signature"), type: "file" },
        field("branchAddress", "Branch address & city"),
        { ...field("branchStatus", "Branch status"), type: "toggle" },
      ]),
      item("setup-branch-access", "Branch access & switch", "organization", [
        field("staffUser", "Select staff / admin user"),
        field("primaryBranch", "Primary / default branch"),
        { ...field("additionalBranches", "Additional allowed branches"), multiple: true },
        { ...field("crossBranchView", "Cross-branch consolidated view"), type: "toggle" },
        { ...field("studentTransfer", "Allow inter-branch student transfer"), type: "toggle" },
        field("dataIsolation", "Data isolation level"),
      ]),
    ]),
    section("Academic & session", "academicYears", [
      item("setup-academic-session", "Academic year / session", "academicYears", [
        field("sessionTitle", "Session title / name", "text", true),
        field("sessionCode", "Session code", "text", true),
        field("sessionStartDate", "Session start date", "date", true),
        field("sessionEndDate", "Session end date", "date", true),
        { ...field("activeSession", "Set as current active session"), type: "toggle" },
        { ...field("lockPreviousSession", "Lock previous session editing"), type: "toggle" },
      ]),
      item("setup-wings", "Wings / school levels", "organization", [
        field("branch", "Select branch"),
        field("wingName", "Wing name", "text", true),
        field("wingCode", "Wing short code", "text", true),
        field("wingHead", "Wing head / coordinator"),
        field("schoolTiming", "Default school timing"),
        { ...field("wingStatus", "Wing active status"), type: "toggle" },
      ]),
      item("setup-classes-sections", "Classes & sections", "classes", [
        field("wing", "Select wing"),
        field("className", "Class / grade name", "text", true),
        field("promotionOrder", "Numeric order (for promotion)", "number", true),
        field("sections", "Sections to assign"),
        field("sectionCapacity", "Max student capacity per section", "number"),
        field("classTeacher", "Assign class teacher (Section A)"),
      ]),
      item("setup-subjects-streams", "Subjects & streams", "subjects", [
        field("subjectName", "Subject name", "text", true),
        field("subjectCode", "Subject code", "text", true),
        field("subjectType", "Subject type"),
        field("subjectCategory", "Category"),
        field("applicableStream", "Applicable stream (Classes 11–12)"),
        { ...field("includeInGpa", "Include in report card GPA"), type: "toggle" },
      ]),
    ]),
    section("General & system", "settings", [
      item("setup-system-preferences", "System preferences", "settings", [
        field("systemLanguage", "System language"),
        field("timeZone", "Time zone"),
        field("dateFormat", "Date display format"),
        field("currency", "Currency & symbol"),
        field("attendanceMode", "Attendance mode"),
        { ...field("adminTwoFactor", "2-factor auth for admin login"), type: "toggle" },
      ]),
      item("setup-numbering", "Prefix & numbering", "settings", [
        field("entityType", "Document / entity type"),
        field("prefixFormat", "Prefix format", "text", true),
        field("startingSequence", "Starting sequence number", "number", true),
        field("zeroPadding", "Zero padding digits"),
        { ...field("resetEverySession", "Reset counter every session"), type: "toggle" },
        field("feeReceiptPrefix", "Fee receipt prefix"),
      ]),
      item("setup-working-days", "Working days & holidays", "calendar", [
        field("applicableBranch", "Applicable branch"),
        { ...field("weeklyOffDays", "Weekly off days"), multiple: true },
        field("holidayName", "Holiday / event name"),
        field("holidayFrom", "From date", "date"),
        field("holidayTo", "To date", "date"),
        field("holidayType", "Holiday type"),
      ]),
    ]),
  ],
}];

function filterItems(items, predicate) {
  return items.flatMap((entry) => {
    if (entry.children) {
      const children = filterItems(entry.children, predicate);
      return children.length ? [{ ...entry, children }] : [];
    }
    if (entry.items) {
      const nestedItems = filterItems(entry.items, predicate);
      return nestedItems.length ? [{ ...entry, items: nestedItems }] : [];
    }
    return predicate(entry) ? [entry] : [];
  });
}

const hostelNavigation = [{
  label: "HOSTEL MANAGEMENT",
  items: [
    section("Hostel setup", "hostel", [
      item("hostel-house-master", "House master", "hostel", [field("houseName", "House name", "text", true), field("hostelType", "Hostel type"), field("warden", "Warden"), field("capacity", "Capacity", "number"), field("status", "Status")]),
      item("hostel-room-master", "Room master", "hostel", [field("roomNumber", "Room number", "text", true), field("houseName", "Hostel / house"), field("floor", "Floor"), field("capacity", "Bed capacity", "number"), field("status", "Status")]),
      item("hostel-amenities", "Amenity master", "facilities", [field("amenityName", "Amenity name", "text", true), field("description", "Description"), field("charge", "Charge", "number"), field("chargingFrequency", "Charging frequency"), field("status", "Status")]),
      item("hostel-room-inventory", "Room inventory", "inventory", [field("itemName", "Item name", "text", true), field("roomNumber", "Room number"), field("quantity", "Quantity", "number"), field("condition", "Condition"), field("status", "Status")]),
    ]),
    section("Residents & allotment", "students", [
      item("hostel-student-register", "Student register", "students", [field("studentId", "Student ID", "text", true), field("studentName", "Student name", "text", true), field("grade", "Class / grade"), field("guardianPhone", "Guardian phone", "tel"), field("hostelType", "Hostel type"), field("status", "Status")]),
      item("hostel-allotment", "Room allotment", "hostel", [field("studentId", "Student ID", "text", true), field("studentName", "Student name", "text", true), field("houseName", "Hostel / house", "text", true), field("roomNumber", "Room number", "text", true), field("bedNumber", "Bed number"), field("allotmentDate", "Allotment date", "date"), field("status", "Status")]),
      item("hostel-bulk-allotment", "Bulk allotment", "hostel", [field("studentIds", "Student IDs", "text", true), field("houseName", "Hostel / house", "text", true), field("roomType", "Room type"), field("allotmentDate", "Allotment date", "date"), field("status", "Status")]),
      item("hostel-room-transfer", "Room transfer", "transfer", [field("studentId", "Student ID", "text", true), field("studentName", "Student name"), field("fromRoom", "Current room"), field("toRoom", "New room", "text", true), field("transferDate", "Transfer date", "date"), field("status", "Approval status")]),
      item("hostel-checkout", "Check-out & booking cancel", "transfer", [field("studentId", "Student / booking ID", "text", true), field("studentName", "Student name"), field("roomNumber", "Room number"), field("checkOutDate", "Check-out date", "date"), field("reason", "Reason"), field("status", "Status")]),
      item("hostel-roll-call", "Roll call", "attendance", [field("date", "Date", "date", true), field("hostelName", "Hostel / house"), field("studentId", "Student ID"), field("studentName", "Student name"), field("attendanceStatus", "Attendance status")]),
    ]),
    section("Services & safety", "facilities", [
      item("hostel-complaints", "Complaints", "messages", [field("complaintNumber", "Complaint number", "text", true), field("studentName", "Student name"), field("roomNumber", "Room number"), field("complaint", "Complaint", "text", true), field("assignedTo", "Assigned to"), field("status", "Status")]),
      item("hostel-leave-requests", "Leave requests", "calendar", [field("studentId", "Student ID", "text", true), field("studentName", "Student name"), field("fromDate", "From", "date"), field("toDate", "To", "date"), field("reason", "Reason"), field("status", "Approval status")]),
      item("hostel-mess", "Mess & meal plans", "people", [field("planName", "Meal plan", "text", true), field("hostelName", "Hostel / house"), field("mealType", "Meal type"), field("effectiveFrom", "Effective from", "date"), field("status", "Status")]),
      item("hostel-visitors", "Visitor log", "visitors", [field("visitorName", "Visitor name", "text", true), field("studentName", "Visiting student"), field("relationship", "Relationship"), field("checkIn", "Check-in"), field("checkOut", "Check-out"), field("status", "Status")]),
      item("hostel-notices", "Notices", "notices", [field("title", "Notice title", "text", true), field("hostelName", "Hostel / house"), field("publishDate", "Publish date", "date"), field("description", "Details"), field("status", "Status")]),
    ]),
    section("Guest house", "visitors", [
      item("hostel-prebooking", "Guest pre-booking", "calendar", [field("guestName", "Guest name", "text", true), field("hostName", "Host / department"), field("bookingFrom", "From", "date"), field("bookingUntil", "Until", "date"), field("roomNumber", "Room number"), field("status", "Status")]),
      item("hostel-guest-billing", "Guest house billing", "fees", [field("bookingNumber", "Booking number", "text", true), field("guestName", "Guest name"), field("roomNumber", "Room number"), field("amount", "Amount", "number"), field("paymentStatus", "Payment status")]),
    ]),
  ],
}];

export function getErpNavigation(moduleId) {
  if (moduleId === "setup") return [dashboardGroup, ...setupNavigation];
  if (moduleId === "user-management") {
    const userGroup = moduleGroup("REPORTS & ADMIN");
    const administration = userGroup.items.find((entry) => entry.label === "Administration");
    return [{
      label: "ACCESS CONTROL",
      items: filterItems(administration.children, (entry) => ["roles-permissions", "role-menu-permissions", "user-accounts"].includes(entry.id)),
    }, {
      label: "BRANCH & SECURITY",
      items: filterItems(administration.children, (entry) => ["user-branch-access", "user-permission-overrides", "security-audit-logs"].includes(entry.id)),
    }];
  }
  if (moduleId === "lms") return [dashboardGroup, moduleGroup("LEARNING MANAGEMENT")];
  if (moduleId === "hrms") return [dashboardGroup, moduleGroup("HR & PAYROLL")];
  if (moduleId === "hostel") return [dashboardGroup, ...hostelNavigation];
  const operations = moduleGroup("SCHOOL OPERATIONS");
  const targetIds = moduleId === "library"
    ? ["library-catalogue", "library-categories", "library-vendors", "library-members", "library-issue", "library-return", "library-policies", "library-fines", "library-ebooks", "library-barcodes", "library-transactions", "library-issued-history", "library-reports"]
    : ["transport-routes", "transport-vehicles", "transport-stations", "transport-route-details", "transport-student-allocation", "transport-time-zones", "transport-change-requests", "transport-trip-log"];
  return [
    dashboardGroup,
    {
      label: moduleId === "library" ? "LIBRARY" : "TRANSPORT",
      items: filterItems(operations.items, (entry) => targetIds.includes(entry.id)),
    },
  ];
}

function flatten(items, result = []) {
  for (const entry of items) {
    if (entry.id && entry.id !== "dashboard") result.push(entry);
    if (entry.items) flatten(entry.items, result);
    if (entry.children) flatten(entry.children, result);
  }
  return result;
}

export const erpModules = [
  ...flatten(erpNavigation.flatMap((group) => group.items)),
  ...flatten(setupNavigation.flatMap((group) => group.items)),
  ...flatten(hostelNavigation.flatMap((group) => group.items)),
];
export const erpModuleByLabel = Object.fromEntries(erpModules.map((module) => [module.label, module]));

export function getRbacModuleMenus() {
  const groups = [
    ...erpNavigation,
    ...setupNavigation,
    ...getErpNavigation("user-management"),
    ...hostelNavigation,
  ];
  return groups
    .map((group) => {
      const id = group.label.toLowerCase().replace(/[^a-z0-9]+/g, "-");
      return {
        id,
        label: group.label,
        items: flatten(group.items)
          .map((entry) => ({ id: `${id}:${entry.id}`, menuId: entry.id, label: entry.label })),
      };
    })
    .filter((group) => group.items.length > 0);
}
