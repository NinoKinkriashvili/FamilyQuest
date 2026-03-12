// Copyright (C) FamQuest. All Rights Reserved.

using System.Security.Claims;
using FamQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Api.Middleware
{
    public class TestAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public TestAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            if (context.Request.Headers.TryGetValue("Authorization", out var userIdStr))
            {
                if (Guid.TryParse(userIdStr, out var userId))
                {
                    var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);

                    if (user != null)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Username),
                            new Claim(ClaimTypes.Role, user.Role),
                            new Claim("FamilyId", user.FamilyId.ToString())
                        };

                        var identity = new ClaimsIdentity(claims, "TestAuth");
                        context.User = new ClaimsPrincipal(identity);
                    }
                }
            }

            await _next(context);
        }
    }
}
