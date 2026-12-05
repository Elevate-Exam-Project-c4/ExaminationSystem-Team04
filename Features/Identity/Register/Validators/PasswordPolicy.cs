using System.Text;

namespace exam_system.Features.Identity.Register.Validators
{
    public static class PasswordPolicy
    {
        public static string[] Validate(string? password)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(password))
            {
                errors.Add("Password is required.");
                return errors.ToArray();
            }

            // Count Unicode characters
            var characterCount = password.EnumerateRunes().Count();

            if (characterCount < 12)
            {
                errors.Add("Password must contain at least 12 characters.");
            }

            // Count UTF-8 bytes
            var byteCount = Encoding.UTF8.GetByteCount(password);

            if (byteCount > 72)
            {
                errors.Add("Password must not exceed 72 UTF-8 bytes.");
            }

            return errors.ToArray();
        }
    }
}
