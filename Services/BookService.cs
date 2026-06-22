public class BookService : IBookService
{
    public Task<List<Book>> GetAllAsync()
    {
        foreach(var book in InMemoryStore.book)
        {
            book.Author = InMemoryStore.author.FirstOrDefault(a=>a.Id == book.AuthorId)!;
        }
        return Task.FromResult(InMemoryStore.book);
    }
    public Task<Book?> GetByIdAsync(int Id)
    {
        var byid =
            (from book in InMemoryStore.book
             where book.Id == Id
             select book).FirstOrDefault();
        if (byid == null)
            throw new BookNotFoundException(Id);

            byid.Author =
                (from a in InMemoryStore.author
                 where a.Id == byid.AuthorId
                 select a).FirstOrDefault()!;

        return Task.FromResult<Book?>(byid);
    }
    public async Task Create(Book book)
    {
        InMemoryStore.book.Add(book);
        return;
    }
    public async Task Update(Book book)
    {
        var old = await GetByIdAsync(book.Id);
        if (old == null) { return; }
        old.Title = book.Title;
        old.PageCount = book.PageCount;
        old.Year = book.Year;
        old.AuthorId = book.AuthorId;
    }
    public async Task Delete(int Id)
    {
        var dltbook =
            (from book in InMemoryStore.book
             where book.Id == Id
             select book).FirstOrDefault();
        if (dltbook != null)
            InMemoryStore.book.Remove(dltbook);
    }
}
// check it and run 
