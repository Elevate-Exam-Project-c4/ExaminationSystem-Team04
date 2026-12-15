namespace exam_system.Common.Interfaces
{
    public interface IRefreshTokenService
    {
        string GenerateToken();

        string HashToken(string token);

        DateTime GetExpirationDate();
    }
}
