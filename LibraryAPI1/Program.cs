namespace LibraryAPI1;
using LibraryApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        // Denne listen lever så lenge API-et kjører.
        var books = new List<Book>
        {
            new Book("Sult", "Knut Hamsun"),
            new Book("Et dukkehjem", "Henrik Ibsen")
        };

        app.MapGet("/boker", () =>
        {
            var result = new List<BookDto>();
            for (int i = 0; i < books.Count; i++)
            {
                result.Add(new BookDto(i+1, books[i]));
            }
            return result;
        });

        app.MapPost("/boker/{number:int}/utlan", (int number) =>
        {
            if (number < 1 || number > books.Count) return Results.NotFound();
            Book book = books[number - 1];
            if(!book.Lend())return Results.Conflict("Boken er allerede utlånt");
            return Results.NoContent();
        });

    app.Run();
    }
}