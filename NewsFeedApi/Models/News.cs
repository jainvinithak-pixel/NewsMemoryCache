
namespace NewsFeedApi.Models
{
    public class News
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public string AuthorName { get; set; }

        public bool AllowComments { get; set; }

        public long DateCreated { get; set; }
    }
}
