using Microsoft.Identity.Client;

namespace Blog.API.Models.DTOs
{
    public class CategoryResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }

    }
}
