using ATX.Application.DTOs;

namespace ATX.Application.Services;

public interface IPublicInviteService
{
    Task<GroupInvitePreviewDto> GetPreviewAsync(string token, CancellationToken cancellationToken);
}
