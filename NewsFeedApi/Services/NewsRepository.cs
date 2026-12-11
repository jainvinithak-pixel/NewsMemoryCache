using NewsFeedApi.Models;

namespace NewsFeedApi.Services
{
    public class NewsRepository : INewsRepository
    {
        private readonly List<News> _news = new()
        {
            new News
            {
                Id = 1,
                Title = "Technology News",
                Body = "Latest updates in technology.",
                AuthorName = "Rick D.",
                AllowComments = true,
                DateCreated = 1573843210
            },
            new News
            {
                Id = 2,
                Title = "Business News",
                Body = "Latest business updates.",
                AuthorName = "John",
                AllowComments = false,
                DateCreated = 1573843211
            },
            new News
            {
                Id = 3,
                Title = "Sports News",
                Body = "Latest sports updates.",
                AuthorName = "Rick D.",
                AllowComments = true,
                DateCreated = 1573843212
            }
        };

        public List<News> GetAllNews()
        {
            // Simulate a slow database query
            Thread.Sleep(2000);

            return _news.ToList();
        }

        public News? GetNewsById(int id)
        {
            return _news.FirstOrDefault(n => n.Id == id);
        }

        public List<News> GetNewsByAuthor(string authorName)
        {
            return _news
                .Where(n => n.AuthorName.Equals(
                    authorName,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void CreateNews(News news)
        {
            news.Id = _news.Any()
                ? _news.Max(n => n.Id) + 1
                : 1;

            _news.Add(news);
        }

        public bool DeleteNews(int id)
        {
            var news = GetNewsById(id);

            if (news == null)
                return false;

            _news.Remove(news);
            return true;
        }
    }
}