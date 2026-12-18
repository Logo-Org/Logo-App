using LogoAppBackend.DTOs.Admin.Tag;
using LogoAppBackend.DTOs.Common;

namespace LogoAppBackend.Services.Admin;

public interface IAdminTagService {

    Task CreateTag(TagRequestDto tagRequestDto);
    Task UpdateTag(long tagId, TagRequestDto tagRequestDto);
    Task<PagedResult<ReadTagDto>> GetTags(TagQueryDto tagsQueryDto);
    Task<ReadTagDto> GetTag(long tagId);

}