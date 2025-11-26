using Entekhab.Core.Logics.Interfaces;
using Entekhab.Core.Logics.Models;
using Entekhab.Services.UserAccess.Entities;
using Entekhab.Services.UserAccess.Models.Generated;

namespace Entekhab.Services.UserAccess.Logic.Interface;

/// <summary>
/// Exposes user-account specific business operations beyond the generic CRUD surface.
/// </summary>
public interface IUserAccountLogic : ILogic<UserAccountModel, UserAccount, Guid>
{
    Task<OperationResult<UserAccountModel>> RegisterAsync(UserAccountModel model, CancellationToken cancellationToken = default);

    Task<OperationResult<UserAccountModel>> LoginAsync(string username, string accessCode, CancellationToken cancellationToken = default);

    Task<OperationResult<UserAccountModel>> UpdateProfileAsync(Guid userId, UserAccountModel model, CancellationToken cancellationToken = default);

    Task<OperationResult<UserAccountModel>> UpdateProfileImageAsync(Guid userId, string imagePath, CancellationToken cancellationToken = default);
}

