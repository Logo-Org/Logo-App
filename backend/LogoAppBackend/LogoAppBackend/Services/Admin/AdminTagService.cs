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

    public Task<PagedResult<ReadTagDto>> GetTags(TagQueryDto tagsQueryDto) {
        throw new NotImplementedException();
    }

    public Task<ReadTagDto> GetTag(long tagId) {
        throw new NotImplementedException();
    }

}