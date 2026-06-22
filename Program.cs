//here we are creating a web appplication builder
var builder = WebApplication.CreateBuilder(args);

//Add controllers
builder.Services.AddControllers();

//Add Swagger Support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Resolving the 500 internal server error
//dependency injection for book service
//if someone asks from IBookService, give them BookService
builder.Services.AddSingleton<IBookService, BookService>();

var app = builder.Build();

//Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

//Register RequestLoggingMiddleware
app.UseMiddleware<RequestLoggingMiddleware>();

//here we to tell API to use controllers
app.MapControllers();

app.Run();
