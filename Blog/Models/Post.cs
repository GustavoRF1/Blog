using Microsoft.AspNetCore.Identity;

namespace Blog.API.Models
{
    public class Post
    {
        public int Id { get; private set; }
        public int CategoryID { get; private set; }
        public int AuthorId { get; private set; }
        public string Title { get; private set; }
        public string Summary { get; private set; }
        public string Body { get; private set; }
        public string Slug { get; private set; }
        public DateTime CreateDate { get; private set; }
        public DateTime LastUpdateDate { get; private set; }

        public Post() { }

        public Post(int categoryID, int authorId, string title, string summary, string body, string slug)
        {
            CategoryID = categoryID;
            AuthorId = authorId;
            Title = title;
            Summary = summary;
            Body = body;
            Slug = slug;
            CreateDate = DateTime.Now;
            LastUpdateDate = DateTime.Now;
        }

        public void Update(string title, string summary, string body, string slug)
        {
            Title = title;
            Summary = summary;
            Body = body;
            Slug = slug;
            LastUpdateDate = DateTime.Now;
        }
    }
}
