using LogoAppBackend.DTOs.Admin.Tag;
using LogoAppBackend.DTOs.Common;

namespace LogoAppBackend.Services.Admin;

public class AdminTagService : IAdminTagService {

    public Task CreateTag(TagRequestDto tagRequestDto) {
        throw new NotImplementedException();
    }

    public Task UpdateTag(long tagId, TagRequestDto tagRequestDto) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<TagResponseDto>> GetTags(TagQueryDto tagsQueryDto) {
        throw new NotImplementedException();
    }

    public Task<TagResponseDto> GetTag(long tagId) {
        throw new NotImplementedException();
    }

}