namespace beveikE_backend.Controllers;

using System.Linq;
using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BookBuyRecommendationController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookBuyRecommendationController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("get-recommendations")]
    public async Task<IActionResult> GetRecommendations()
    {
        var threeMonthsAgo = DateTime.Now.AddMonths(-3);

        var recentOrders = await _context.Užsakymas
            .Include(o => o.Knyga)
            .Where(o => o.Užsakymo_data >= threeMonthsAgo && o.Knyga.Pavadinimas != null)
            .ToListAsync();

        if (!recentOrders.Any())
            return Ok(new List<BookRecommendationDTO>());

        var activeOrders = recentOrders.Where(o => o.būsena == Užsakymo_būsena.Aktyvi).ToList();
        var waitingOrders = recentOrders.Where(o => o.būsena == Užsakymo_būsena.Laukiama).ToList();
        var completedOrActiveOrders = recentOrders
            .Where(o => o.būsena == Užsakymo_būsena.Baigta || o.būsena == Užsakymo_būsena.Aktyvi)
            .ToList();

        // Book popularity
        var bookCounts = completedOrActiveOrders
            .GroupBy(o => o.Knyga.Pavadinimas!)
            .ToDictionary(g => g.Key, g => g.Count());

        var waitingBookCounts = waitingOrders
            .GroupBy(o => o.Knyga.Pavadinimas!)
            .ToDictionary(g => g.Key, g => g.Count());

        var activeBookCounts = activeOrders
            .GroupBy(o => o.Knyga.Pavadinimas!)
            .ToDictionary(g => g.Key, g => g.Count());

        int bookThreshold = bookCounts.Count > 3
            ? bookCounts.Values.OrderBy(v => v).ElementAt((int)Math.Ceiling(0.75 * bookCounts.Count) - 1)
            : (int)bookCounts.Values.Average();

        var recommendedBooks = new Dictionary<string, int>();

        foreach (var kvp in bookCounts.Where(kvp => kvp.Value >= bookThreshold))
        {
            if (waitingBookCounts.TryGetValue(kvp.Key, out int waitingCount))
                recommendedBooks[kvp.Key] = (int)Math.Ceiling(waitingCount / 2.0);
        }

        // Genre-based recommendation
        var orderedTitles = completedOrActiveOrders.Select(o => o.Knyga.Pavadinimas!).Distinct().ToList();
        var activeTitles = activeOrders.Select(o => o.Knyga.Pavadinimas!).Distinct().ToList();

        var genresMap = await _context.Turi
            .Include(t => t.Žanras)
            .Include(t => t.Knyga)
            .Where(t => orderedTitles.Contains(t.Knyga.Pavadinimas!))
            .GroupBy(t => t.Žanras.Pavadinimas)
            .ToDictionaryAsync(g => g.Key!, g => g.Count());

        var activeGenres = await _context.Turi
            .Include(t => t.Žanras)
            .Include(t => t.Knyga)
            .Where(t => activeTitles.Contains(t.Knyga.Pavadinimas!))
            .GroupBy(t => t.Žanras.Pavadinimas)
            .ToDictionaryAsync(g => g.Key!, g => g.Count());

        int genreThreshold = genresMap.Count > 3
            ? genresMap.Values.OrderBy(v => v).ElementAt((int)Math.Ceiling(0.75 * genresMap.Count) - 1)
            : (int)genresMap.Values.Average();

        foreach (var genre in genresMap.Where(kvp => kvp.Value >= genreThreshold))
        {
            if (activeGenres.TryGetValue(genre.Key, out int activeCount))
            {
                var mostPopularBook = await _context.Turi
                    .Include(t => t.Knyga)
                    .Include(t => t.Žanras)
                    .Where(t => t.Žanras.Pavadinimas == genre.Key && orderedTitles.Contains(t.Knyga.Pavadinimas!))
                    .GroupBy(t => t.Knyga.Pavadinimas)
                    .Select(g => new { BookName = g.Key!, Count = g.Count() })
                    .OrderByDescending(b => b.Count)
                    .FirstOrDefaultAsync();

                if (mostPopularBook != null)
                {
                    if (recommendedBooks.ContainsKey(mostPopularBook.BookName))
                        recommendedBooks[mostPopularBook.BookName] += (int)Math.Ceiling(activeCount / 2.0);
                    else
                        recommendedBooks[mostPopularBook.BookName] = (int)Math.Ceiling(activeCount / 2.0);
                }
            }
        }

        // Author-based recommendation
        var authorCounts = completedOrActiveOrders
            .SelectMany(o => o.Knyga.Autorius?.Split(',').Select(a => a.Trim()) ?? Enumerable.Empty<string>())
            .GroupBy(a => a)
            .ToDictionary(g => g.Key, g => g.Count());

        var activeAuthorCounts = activeOrders
            .SelectMany(o => o.Knyga.Autorius?.Split(',').Select(a => a.Trim()) ?? Enumerable.Empty<string>())
            .GroupBy(a => a)
            .ToDictionary(g => g.Key, g => g.Count());

        int authorThreshold = authorCounts.Count > 3
            ? authorCounts.Values.OrderBy(v => v).ElementAt((int)Math.Ceiling(0.75 * authorCounts.Count) - 1)
            : (int)authorCounts.Values.Average();

        foreach (var author in authorCounts.Where(kvp => kvp.Value >= authorThreshold))
        {
            if (activeAuthorCounts.TryGetValue(author.Key, out int activeCount))
            {
                var bookByAuthor = completedOrActiveOrders
                    .Select(o => o.Knyga)
                    .FirstOrDefault(b => b.Autorius?.Split(',').Select(a => a.Trim()).Contains(author.Key) == true);

                if (bookByAuthor?.Pavadinimas != null)
                {
                    var title = bookByAuthor.Pavadinimas;
                    if (recommendedBooks.ContainsKey(title))
                        recommendedBooks[title] += (int)Math.Ceiling(activeCount / 2.0);
                    else
                        recommendedBooks[title] = (int)Math.Ceiling(activeCount / 2.0);
                }
            }
        }

        // Final result list
        var result = recommendedBooks.Select(kvp => new BookRecommendationDTO
        {
            Title = kvp.Key,
            Score = kvp.Value
        }).ToList();

        return Ok(result);
    }
}
