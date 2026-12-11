
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NewsFeedApi.Models;
using NewsFeedApi.Services;

[ApiController]
[Route("api/[controller]")]
public class NewsFeedController : ControllerBase
{
    private readonly INewsRepository _repository;
    private readonly IMemoryCache _memoryCache;

    public NewsFeedController(INewsRepository repository, IMemoryCache memoryCache)
    {
        _repository = repository;
        _memoryCache = memoryCache;
    }

    [HttpPost]
    public ActionResult CreateNews(News news)
    {
        _repository.CreateNews(news);
        _memoryCache.Remove("NewsFeed");
        return Ok();
    }

    [HttpGet]
    public ActionResult<List<News>> GetNews([FromQuery] string? AuthorNames)
    {
        string cacheKey = "NewsFeed";

        if (!_memoryCache.TryGetValue(cacheKey, out List<News> cachedNews) || cachedNews == null)
        {
            cachedNews = _repository.GetAllNews();
            _memoryCache.Set(cacheKey, cachedNews);
        }

        if (!string.IsNullOrWhiteSpace(AuthorNames))
        {
            var filterednews = cachedNews.
                Where(a=>a.AuthorName.Contains(AuthorNames, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(filterednews);
        }
        return Ok(cachedNews);
    }

    [HttpGet("{id}")]
    public ActionResult<News> GetNewsById(int id)
    {
        var news = _repository.GetNewsById(id);
        if (news == null)
        {
            return NotFound();
        }
        return Ok(news);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteNews(int id)
    {
        var result = _repository.DeleteNews(id);
        if (result)
        {
            _memoryCache.Remove("NewsFeed");
            return NoContent();
        }
        else
        {
            return NotFound();
        }
    }

}