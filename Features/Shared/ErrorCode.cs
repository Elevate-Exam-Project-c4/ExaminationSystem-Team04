namespace exam_system.Features.Shared;

public enum ErrorCode
{
    None = 0,
    ValidationError = 1000,
    DiplomaNotFound = 2001,
    DiplomaHasActiveEnrollments = 2002,
    AlreadyEnrolled = 2003,


   // Attempts
   AttemptNotFound = 3001,
   AttemptDoesnotBelongToStudent = 3002,
   AttemptNotActive = 3003,
   AttemptDeadlineExpired =3004,
   CurrentQuestionNotFound = 3005
}
