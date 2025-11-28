namespace Blog.API.Models.DTOs
{
    public class PostUpdateDTO
    {
            public string Title { get; set; }
            public string Summary { get; set; }
            public string Body { get; set; }
            public string Slug { get; set; }
    }
}
