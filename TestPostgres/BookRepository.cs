
using Microsoft.EntityFrameworkCore;

namespace TestPostgres
{
    public class BookRepository : IBookRepository
    {
        private readonly AuthorDbContext _authorDbContext;

        public BookRepository(AuthorDbContext authorDbContext)
        {
            _authorDbContext = authorDbContext;
        }
        public async Task<IEnumerable<books>> GetBookDetails()
        {
            return await _authorDbContext.books.ToListAsync();
        }
    }
}
