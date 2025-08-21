using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBank.Application.Interfaces;
using MyBank.Application.Users.Response;
using MyBank.Domain.Entities;
using MyBank.Domain.Exceptions.ChildExceptions;

namespace MyBank.Application.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResponse>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IPasswordHashNode _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ICacheService _cacheService;
        public RegisterUserCommandHandler(IApplicationDbContext applicationDbContext,
                                          IPasswordHashNode passwordHasher,
                                          IJwtTokenGenerator jwtTokenGenerator,
                                          ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _cacheService = cacheService;
        }
        public async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // check if the user already exists 
            var existingUser = await _applicationDbContext.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

            if (existingUser != null)
            {
                throw new UserAlreadyExistsException(request.Email);
            }
            // create new user
            var user = new User()
            {
                Email = request.Email.ToLower(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = "Customer"
            };
            _applicationDbContext.Users.Add(user);
            await _applicationDbContext.SaveChangesAsync();

            // Generate JWT token
            var token = _jwtTokenGenerator.GenerateJwtToken(user.Id, user.Email, user.Role);

            // cache user info
            var cacheKey = $"user:{user.Id}";
            await _cacheService.SetAsync(cacheKey, new { user.Id, user.Email, user.FirstName, user.LastName, user.Role },
                TimeSpan.FromHours(1), cancellationToken);

            return new RegisterUserResponse(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                token
                );
        }
    }
}
