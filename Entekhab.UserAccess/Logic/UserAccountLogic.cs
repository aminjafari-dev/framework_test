using Entekhab.Core.Logics;
using Entekhab.Core.Logics.Enums;
using Entekhab.Core.Logics.Models;
using Entekhab.Core.Persistence.Interfaces;
using Entekhab.Services.UserAccess.Constants;
using Entekhab.Services.UserAccess.Entities;
using Entekhab.Services.UserAccess.Enums;
using Entekhab.Services.UserAccess.Logic.Interface;
using Entekhab.Services.UserAccess.Models.Generated;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Linq.Expressions;

namespace Entekhab.Services.UserAccess.Logic;

/// <summary>
/// Implements the business rules for managing user accounts.
/// </summary>
public class UserAccountLogic : Logic<UserAccountModel, UserAccount, Guid>, IUserAccountLogic
{
    private readonly IPersistence<UserAccount, Guid> _persistence;
    private readonly ILogger<UserAccountLogic> _logger;

    public UserAccountLogic(IPersistence<UserAccount, Guid> persistence, ILogger<UserAccountLogic> logger)
        : base(persistence, logger)
    {
        _persistence = persistence ?? throw new ArgumentNullException(nameof(persistence));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Registers a new user via existing AddAsync pipeline to benefit from validation hooks.
    /// </summary>
    public Task<OperationResult<UserAccountModel>> RegisterAsync(UserAccountModel model, CancellationToken cancellationToken = default)
        => AddAsync(model, cancellationToken);

    /// <summary>
    /// Authenticates user via username and access code.
    /// </summary>
    public async Task<OperationResult<UserAccountModel>> LoginAsync(string username, string accessCode, CancellationToken cancellationToken = default)
    {
        var entity = await FirstOrDefaultAsync(u => u.Username == username && u.AccessCode == accessCode, cancellationToken);

        if (entity is null)
        {
            return OperationResult<UserAccountModel>.Failed(OperationResultStatus.NotFound, ErrorCodes.InvalidCredentials, "Invalid username or code.");
        }

        entity.LastLoginUtc = DateTime.UtcNow;
        await UpdateEntityAsync(entity, cancellationToken);

        return await GetRowAsync(entity.UserAccountId, cancellationToken);
    }

    public async Task<OperationResult<UserAccountModel>> UpdateProfileAsync(Guid userId, UserAccountModel model, CancellationToken cancellationToken = default)
    {
        var existing = await GetRowAsync(userId, cancellationToken);
        if (existing?.Data is null)
        {
            return OperationResult<UserAccountModel>.Failed(OperationResultStatus.NotFound, ErrorCodes.UserNotFound, "User not found.");
        }

        model.UserAccountId = userId;
        return await UpdateAsync(userId, model, cancellationToken);
    }

    public async Task<OperationResult<UserAccountModel>> UpdateProfileImageAsync(Guid userId, string imagePath, CancellationToken cancellationToken = default)
    {
        var entity = await FirstOrDefaultAsync(u => u.UserAccountId == userId, cancellationToken);
        if (entity is null)
        {
            return OperationResult<UserAccountModel>.Failed(OperationResultStatus.NotFound, ErrorCodes.UserNotFound, "User not found.");
        }

        entity.ProfileImagePath = imagePath;
        await UpdateEntityAsync(entity, cancellationToken);

        return await GetRowAsync(userId, cancellationToken);
    }

    protected override Task BeforeAddAsync(UserAccount entity, CancellationToken cancellationToken)
    {
        entity.UserAccountId = entity.UserAccountId == Guid.Empty ? Guid.NewGuid() : entity.UserAccountId;
        entity.Status = UserStatus.Active;
        entity.LastLoginUtc = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    protected override async Task ValidateAddAsync(UserAccount entity, List<ValidationError> errors, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(entity.Username))
        {
            errors.Add(new ValidationError(nameof(entity.Username), "Username is required."));
        }

        if (string.IsNullOrWhiteSpace(entity.AccessCode))
        {
            errors.Add(new ValidationError(nameof(entity.AccessCode), "Access code is required."));
        }

        if (!errors.Any())
        {
            var exists = await _persistence.AnyAsync(u => u.Username == entity.Username, cancellationToken);
            if (exists)
            {
                errors.Add(new ValidationError(nameof(entity.Username), "Username already exists."));
            }
        }
    }

    private async Task<UserAccount?> FirstOrDefaultAsync(Expression<Func<UserAccount, bool>> predicate, CancellationToken cancellationToken)
        => await _persistence.FirstOrDefaultAsync(predicate, cancellationToken);

    private async Task UpdateEntityAsync(UserAccount entity, CancellationToken cancellationToken)
        => await _persistence.UpdateAsync(entity.UserAccountId, entity, cancellationToken);
}

