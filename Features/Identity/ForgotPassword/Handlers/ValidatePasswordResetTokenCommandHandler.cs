using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Dtos;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class ValidatePasswordResetTokenCommandHandler : IRequestHandler<ValidatePasswordResetTokenCommand, RequestResponse<ValidatedPasswordResetTokenResult>>
    {
        private readonly IGenericRepository<PasswordResetToken, int> _passwordResetTokenRepository;
        public ValidatePasswordResetTokenCommandHandler(IGenericRepository<PasswordResetToken, int> passwordResetTokenRepository)
        {
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }

        public async Task<RequestResponse<ValidatedPasswordResetTokenResult>> Handle(ValidatePasswordResetTokenCommand request, CancellationToken cancellationToken)
        {

            var tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));
            var resetToken = await _passwordResetTokenRepository
                                   .GetAll()
                                   .FirstOrDefaultAsync(
                                       x => x.TokenHash == tokenHash &&
                                               !x.IsUsed &&
                                               !x.IsDeleted,
                                       cancellationToken);

            if (resetToken is null)
            {
                return RequestResponse<ValidatedPasswordResetTokenResult>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Token"] = ["Invalid reset token."]
                    });
            }

            if (resetToken.ExpiresAt <= DateTime.UtcNow)
            {
                return RequestResponse<ValidatedPasswordResetTokenResult>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Token"] = ["Reset token has expired."]
                    });
            }

            return RequestResponse<ValidatedPasswordResetTokenResult>.OK(
            new ValidatedPasswordResetTokenResult 
            {
               UserId = resetToken.UserId,
               TokenId = resetToken.Id
            });
        }
    }
}
