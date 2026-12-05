namespace exam_system.Features.Shared;

public enum ErrorCode
{
    None = 0,
    ValidationError = 1000,
    DiplomaNotFound = 2001,
    DiplomaHasActiveEnrollments = 2002,
    AlreadyEnrolled = 2003
}
