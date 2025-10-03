using System;
using CleanShop.Application.Abstractions.Auth;

namespace CleanShop.Application.Abstractions;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IRolRepository Rols { get; }
    IUserMemberRepository UserMembers { get; }
    IUserMemberRolRepository UserMemberRols { get; }
    // Task<int> SaveAsync();
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default);
}
