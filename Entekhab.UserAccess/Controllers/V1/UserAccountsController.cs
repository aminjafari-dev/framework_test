using Entekhab.Global.Interfaces;
using Entekhab.Host.Web.BaseClasses;
using Entekhab.Services.UserAccess.Logic.Interface;
using Entekhab.Services.UserAccess.Models.Generated;
using Entekhab.Services.UserAccess.Requests;
using Entekhab.Services.UserAccess.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Entekhab.Services.UserAccess.Controllers.V1;

/// <summary>
/// Exposes CRUD + authentication endpoints for user accounts.
/// </summary>
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
#if DEBUG
[AllowAnonymous]
#endif
public class UserAccountsController : ApiBaseController
{
    private readonly IStringLocalizer<UserAccountsController> _localizer;

    public UserAccountsController(
        ISharedLocalizer sharedLocalizer,
        IStringLocalizer<UserAccountsController> localizer,
        ILogger<UserAccountsController> logger) : base(sharedLocalizer, logger)
    {
        _localizer = localizer;
    }

    /// <summary>
    /// Registers a new user with username/code combo.
    /// </summary>
    [HttpPost("[action]")]
    public async Task<IActionResult> Register(
        [FromServices] IUserAccountLogic logic,
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var model = new UserAccountModel
        {
            Username = request.Username,
            AccessCode = request.AccessCode,
            DisplayName = request.DisplayName ?? request.Username,
            Email = request.Email,
            Bio = request.Bio
        };

        var result = await logic.RegisterAsync(model, cancellationToken);
        return ReturnResult(result);
    }

    /// <summary>
    /// Authenticates a user by username and code.
    /// </summary>
    [HttpPost("[action]")]
    public async Task<IActionResult> Login(
        [FromServices] IUserAccountLogic logic,
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await logic.LoginAsync(request.Username, request.AccessCode, cancellationToken);
        return ReturnResult(result);
    }

    /// <summary>
    /// Retrieves a user account by identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(
        [FromServices] IUserAccountLogic logic,
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await logic.GetRowAsync(id, cancellationToken);
        return ReturnResult(result);
    }

    /// <summary>
    /// Updates profile fields like email, display name and bio.
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProfile(
        [FromServices] IUserAccountLogic logic,
        Guid id,
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var model = new UserAccountModel
        {
            UserAccountId = id,
            DisplayName = request.DisplayName,
            Email = request.Email,
            Bio = request.Bio,
            Status = request.Status
        };

        var result = await logic.UpdateProfileAsync(id, model, cancellationToken);
        return ReturnResult(result);
    }

    /// <summary>
    /// Deletes a user.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromServices] IUserAccountLogic logic,
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await logic.RemoveAsync(id, cancellationToken);
        return ReturnResult(result);
    }

    /// <summary>
    /// Uploads or replaces the profile image for a user.
    /// </summary>
    [HttpPost("{id:guid}/profile-image")]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> UploadProfileImage(
        [FromServices] IUserAccountLogic logic,
        [FromServices] IProfileStorageService storageService,
        Guid id,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(_localizer["FileIsRequired"]);
        }

        var imagePath = await storageService.SaveProfileImageAsync(id, file, cancellationToken);
        var result = await logic.UpdateProfileImageAsync(id, imagePath, cancellationToken);
        return ReturnResult(result);
    }
}

