using exam_system.Common.Enums;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.Validators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RequestResponse<RegisteredUserResult>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RegisterCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<RequestResponse<RegisteredUserResult>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate Password
            var passwordErrors = PasswordPolicy.Validate(request.Password);

            if (passwordErrors.Length > 0)
            {
                var errors = new Dictionary<string, string[]>
                {
                    ["Password"] = passwordErrors
                };

                return RequestResponse<RegisteredUserResult>.Fail(
                    400,
                    errors
                );
            }

            // 1. Normaliz The Input
            var email = request.Email.Trim();
            var fullName = request.FullName.Trim();

            // 2.Check If The Email Is Already Registered
            var existingUser = await _userManager.FindByEmailAsync(email);
            if(existingUser is not null)
            {
                return EmailAlreadyRegistered();
            }

            var user = new ApplicationUser
            {
                FullName = fullName,
                Email = email,
                UserName = email,
                Role = UserRole.Student,
                AccountStatus = AccountStatus.Pending,
                EmailConfirmed = false,
            };

            // 4. Create The User And hash The Password

            var result = await _userManager.CreateAsync(user, request.Password);

            if(!result.Succeeded)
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
                return RequestResponse<RegisteredUserResult>.Fail
                 (
                        400,
                        errors
                 );
            }

            // 5. Return Internal Registeration Data To The Orchestrator
            var registeredUser = new RegisteredUserResult(user.Id, user.Email);
            return RequestResponse<RegisteredUserResult>.OK(
                registeredUser,
                201
            );
        }

        private RequestResponse<RegisteredUserResult> EmailAlreadyRegistered()
        {
            var errors = new Dictionary<string, string[]>
            {
                ["Email"] = ["Email already registered"]
            };

            return RequestResponse<RegisteredUserResult>.Fail(
                409,
                errors
            );
        }
    }
}
