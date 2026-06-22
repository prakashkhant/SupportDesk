using Microsoft.AspNetCore.Mvc;
using SupportDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace SupportDesk.Controllers
{
    public class KnowledgeController : Controller
    {
        private readonly SupportDeskDbContext _context;

        public KnowledgeController(SupportDeskDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search, int? categoryId)
        {
            var articles = _context.KnowledgeBases
                .Include(k => k.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                articles = articles.Where(a => a.Title.Contains(search) || a.Content.Contains(search));
            }

            if (categoryId.HasValue)
            {
                articles = articles.Where(a => a.CategoryId == categoryId);
            }

            ViewBag.Categories = _context.KnowledgeCategories.ToList();

            return View(articles.ToList());
        }

        public IActionResult Details(int id)
        {
            var article = _context.KnowledgeBases
                .Include(k => k.Category)
                .FirstOrDefault(k => k.ArticleId == id);

            if (article == null)
                return NotFound();

            return View(article);
        }
    }
}
