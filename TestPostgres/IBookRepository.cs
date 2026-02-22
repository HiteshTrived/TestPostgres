namespace TestPostgres
{
    public interface IBookRepository
    {
        Task<IEnumerable<books>> GetBookDetails();
    }
}
