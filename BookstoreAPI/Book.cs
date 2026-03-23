using System.ComponentModel.DataAnnotations;

namespace BookstoreAPI;

public class Book
{
    [Key]
    public int BookId { get; set; } // Matches "BookID" in your database 
    public string Title { get; set; }
    public string Author { get; set; }
    public string Publisher { get; set; }
    public string ISBN { get; set; }
    public string Classification { get; set; }
    public string Category { get; set; }
    public int PageCount { get; set; }
    public double Price { get; set; }
}