using System.Security.Claims;
using AnswerNowLite.Business.Models;
using AnswerNowLite.Business.Services;
using AnswerNowLite.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace AnswerNowLite.Api.Services
{ 
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CurrentUserService> _logger;
        private readonly IHostEnvironment _environment;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor,
            IUserRepository userRepository,
            ILogger<CurrentUserService> logger,
            IHostEnvironment environment)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _logger = logger;
            _environment = environment;
        }

        public async Task<CurrentUser> GetAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var isAuth = user?.Identity?.IsAuthenticated == true;

            //if (!isAuth)
            //{
            //    return new CurrentUser
            //    {
            //        IsAuthenticated = false
            //    };
            //}

            if (!isAuth)
            {
                if (_environment.IsDevelopment())
                {
                    var devUser = await _userRepository.GetByUserNameAsync("dev.admin");

                    if (devUser != null)
                    {
                        _logger.LogInformation(
                            "Using development fallback user. UserName={UserName}",
                            devUser.UserName);

                        return new CurrentUser
                        {
                            IsAuthenticated = true,
                            UserId = devUser.Id,
                            UserName = devUser.UserName,
                            Role = devUser.Role
                        };
                    }

                    _logger.LogWarning(
                        "Development fallback user 'dev.admin' was not found in Users table.");
                }

                return new CurrentUser
                {
                    IsAuthenticated = false
                };
            }


            var userName =
                user?.Identity?.Name ??
                user?.FindFirst(ClaimTypes.Name)?.Value ??
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation(
            "Current user lookup. IsAuthenticated={IsAuthenticated}, IdentityName={IdentityName}",
            isAuth,
            user?.Identity?.Name);

            if (string.IsNullOrWhiteSpace(userName))
            {
                return new CurrentUser
                {
                    IsAuthenticated = true
                };
            }

            var appUser = await _userRepository.GetByUserNameAsync(userName);

            if (appUser == null)
            {
                _logger.LogWarning(
                "Authenticated user was not found in Users table. IdentityName={IdentityName}",
                userName);

                return new CurrentUser
                {
                    IsAuthenticated = true,
                    UserName = userName
                };
            }

            return new CurrentUser
            {
                IsAuthenticated = true,
                UserId = appUser.Id,
                UserName = appUser.UserName,
                Role = appUser.Role
            };
        }
    }
}