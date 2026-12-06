using exam_system.Common.Enums;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.Validators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RequestResponse<Guid>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RegisterCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<RequestResponse<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // 2.Check If The Email Is Already Registered
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if(existingUser is not null)
            {
                return EmailAlreadyRegistered();
            }

            var user = new ApplicationUser
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email,
                Role = UserRole.Student,
                AccountStatus = AccountStatus.Pending,
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            // 4. Create The User And hash The Password

            IdentityResult result;
            try
            {
                result = await _userManager.CreateAsync(user, request.Password);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException
                { Number: 2601 or 2627 } sql &&
                (sql.Message.Contains("EmailIndex", StringComparison.OrdinalIgnoreCase) ||
                 sql.Message.Contains("UserNameIndex", StringComparison.OrdinalIgnoreCase)))
            {
                return EmailAlreadyRegistered();
            }

            if (!result.Succeeded)
            {
                // Handle duplicate Email OR UserName
                if(result.Errors.Any(e => 
                e.Code == "DuplicateEmail" || 
                e.Code == "DuplicateUserName"
                ))
                {
                    return EmailAlreadyRegistered();
                }
                // Return Other Identity Erros
                var errors = result.Errors
                    .GroupBy(e => e.Code)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(e => e.Description).ToArray()
                    );
                return RequestResponse<Guid>.Fail
                 (
                        400,
                        errors
                 );
            }

            // 5. Return Internal Registeration Id To The Orchestrator
            return RequestResponse<Guid>.OK(user.Id,201);
        }

        private RequestResponse<Guid> EmailAlreadyRegistered()
        {
            var errors = new Dictionary<string, string[]>
            {
                ["Email"] = ["Email already registered"]
            };

            return RequestResponse<Guid>.Fail(
                409,
                errors
            );
        }
    }
}
