using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories;
using Blog.API.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace Blog.API.Services
{
    public class CategoryService
    {
        private CategoryRepository _categoryRepository;

        public CategoryService(CategoryRepository categoryrepository)
        {
            _categoryRepository = categoryrepository;
        }

        public async Task<List<CategoryResponseDTO>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllCategoriesAsync();
        }

        public async Task<CategoryResponseDTO> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(id);

            if (category == null)
                return null;

            return new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug
            };
        }

        public async Task CreateCategoryAsync(CategoryRequestDTO category)
        {
            var newCategory = new Category(category.Name, 
                                           category.Name.ToLower().Replace(" ", "-"));

            await _categoryRepository.CreateCategoryAsync(newCategory);
        }

        public async Task<CategoryResponseDTO> UpdateCategoryAsync(int id, CategoryRequestDTO request)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(id);

            category.Update(
                request.Name,
                request.Name.ToLower().Replace(" ", "-")
            );

            await _categoryRepository.UpdateCategoryAsync(category);

            return new CategoryResponseDTO
            {
                Name = category.Name,
                Slug = category.Slug
            };
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _categoryRepository.DeleteCategoryAsync(id);
        }
    }
}
