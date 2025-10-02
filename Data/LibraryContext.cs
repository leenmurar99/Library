
using Microsoft.EntityFrameworkCore;
using LibraryMVc.Models;

namespace LibraryMvc.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}
