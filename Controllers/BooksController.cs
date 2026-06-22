using Microsoft.AspNetCore.Mvc;

// receives HTTP requests
// calls the service
// returns response (JSON)


[ApiController]
// creating a route for the controller
[Route("api/[controller]")]
public class BooksController : ControllerBase //ControllerBase --> base class for API controllers provide with API features like ok(), NotFound() etc
{
        private readonly IBookService _bookService; //Dependency Injection
    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()  //IActionResult --> “I will return an HTTP response result” returns status code
    {                                          //IActionResult<T> --> “I will return an HTTP response result with data of type T”
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById(int Id)
    {
        var book = await _bookService.GetByIdAsync(Id);
        return Ok(book);
    }
}