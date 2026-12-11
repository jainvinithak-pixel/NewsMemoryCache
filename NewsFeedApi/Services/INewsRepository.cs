using NewsFeedApi.Models;

namespace NewsFeedApi.Services
{
    public interface INewsRepository
    {
        List<News> GetAllNews();

        News? GetNewsById(int id);

        List<News> GetNewsByAuthor(string authorName);

        void CreateNews(News news);

        bool DeleteNews(int id);
    }
}