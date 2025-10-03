using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanShop.Application.Abstractions.Auth;

namespace CleanShop.Infrastructure.Persistence.Repositories
{
    public sealed class RefreshTokenRepository(AppDbContext db) : IRefreshTokenRepository
    {
        
    }
}