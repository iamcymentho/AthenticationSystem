using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBank.Application.Interfaces;
using MyBank.Application.Users.Response;
using MyBank.Domain.Exceptions.BaseException;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Users.Commands.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResponse>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IPasswordHashNode _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ICacheService _cacheService;
        public LoginUserCommandHandler(IApplicationDbContext applicationDbContext,
                                       IPasswordHashNode passwordHasher,
                                       IJwtTokenGenerator jwtTokenGenerator,
                                       ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _cacheService = cacheService;
        }

        public async Task<LoginUserResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
           var user = await _applicationDbContext.Users
                .FirstOrDefaultAsync(e => e.Email.ToLower() == request.Email.ToLower());

            if (user == null || _passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new DomainException("Invalid email or password");
            }

            // Generate JWT token 
            var token =  _jwtTokenGenerator.GenerateJwtToken(user.Id, user.Email, user.Role);

            // upodate cache 
            var cacheKey = $"user:{user.Id}";
            await _cacheService.SetAsync(cacheKey,
                                         new { user.Id, user.Email, user.FirstName, user.LastName, user.Role },
                                          TimeSpan.FromHours(1), cancellationToken);

            return new LoginUserResponse(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            token
        );

        }
    }
}
