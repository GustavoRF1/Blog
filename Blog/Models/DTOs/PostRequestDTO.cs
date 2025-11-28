namespace Blog.API.Models.DTOs
{
    public class PostRequestDTO
    {
        public int AuthorID  { get; set; }
        public int CategoryID { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Body { get; set; }
    }
}
