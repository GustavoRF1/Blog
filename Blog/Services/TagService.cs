using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories;
using Blog.API.Repositories.Interfaces;
using System.Data.Common;

namespace Blog.API.Services
{
    public class TagService
    {
        private TagRepository _tagRepository;

        public TagService(TagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<List<TagResponseDTO>> GetAllTagsAsync()
        {
            return await _tagRepository.GetAllTagsAsync();
        }

        public async Task<TagResponseDTO> GetTagByIdAsync(int id)
        {
            var tag = await _tagRepository.GetTagByIdAsync(id);

            if (tag == null)
                return null;

            return new TagResponseDTO
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = tag.Slug
            };
        }

        public async Task CreateTagAsync(TagRequestDTO tag)
        {
            var newTag = new Tag(tag.Name,
                                 tag.Name.ToLower().Replace(" ", "-"));

            await _tagRepository.CreateTagAsync(newTag);
        }

        public async Task<TagResponseDTO> UpdateTagAsync(int id, TagRequestDTO request)
        {
            var tag = await _tagRepository.GetTagByIdAsync(id);

            tag.Update(
                request.Name,
                request.Name.ToLower().Replace(" ", "-")
            );

            await _tagRepository.UpdateTagAsync(tag);

            return new TagResponseDTO
            {
                Name = tag.Name,
                Slug = tag.Slug
            };
        }

        public async Task DeleteTagAsync(int id)
        {
            await _tagRepository.DeleteTagAsync(id);
        }
    }
}
