public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int Id);
    Task Create(Book book);
    Task Update(Book book);
    Task Delete(int id);
}