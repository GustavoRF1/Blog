namespace Blog.API.Models
{
    public class Role
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Slug { get; private set; }
        public List<User> Users { get; private set; }

        public Role() { }

        public Role(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }

        public void Update(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }
    }
}
