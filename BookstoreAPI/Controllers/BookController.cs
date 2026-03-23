using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private BookstoreContext _context;

    public BookController(BookstoreContext temp)
    {
        _context = temp;
    }

    [HttpGet]
    public IEnumerable<Book> Get()
    {
        // This returns the list of books sorted by Title as requested
        return _context.Books
            .OrderBy(b => b.Title)
            .ToArray();
    }
}