using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FirstAPI.Models;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //Foi feito dessa maneira pois essa lista será salva a cada modificação. Ao invés de criar uma nova lista toda vez que a API é chamada.
        static private List<Book> books = new List<Book>
        {
            new Book
            {
                ID = 1,
                Title = "Entendendo Algoritmos",
                Author = "Aditya Y. Bhargava",
                YearPublished = 2016
            },
            new Book
            {
                ID = 2,
                Title = "A morte de Ivan Ilitch",
                Author = "Liev Tolstói",
                YearPublished = 1886
            },
            new Book
            {
                ID = 3,
                Title = "Memórias póstumas de Brás Cubas",
                Author = "Machado de Assis",
                YearPublished = 1881
            },
            new Book
            {
                ID = 4,
                Title = "Rashômon",
                Author = "Akutagawa",
                YearPublished = 1915
            }
        };

        [HttpGet]
        //A resposta também vai retornar o código (200, 404 etc...)
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }
        [HttpGet("{ID}")]
        public ActionResult<Book> GetIdBook(int ID)
        {
            //Procura o livro na lista de livros
            var book = books.FirstOrDefault(x => x.ID == ID);

            if(book == null)
                return NotFound();
                
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();
            
            books.Add(newBook);
            return CreatedAtAction(nameof(GetIdBook), new { ID = newBook.ID }, newBook);
        }

        [HttpPut("{ID}")]
        public IActionResult UpdateBook(int ID, Book UpdatedBook)
        {
            var book = books.FirstOrDefault(x => x.ID == ID);
            if (book == null)
                return NotFound();
            
            book.Title = UpdatedBook.Title; 
            book.Author = UpdatedBook.Author;
            book.YearPublished = UpdatedBook.YearPublished;

            return NoContent();
        }

        [HttpDelete("{ID}")]
        public IActionResult DeleteBook(int ID)
        {
            var book = books.FirstOrDefault(x => x.ID == ID);
            if (book == null)
                return NotFound();

            books.Remove(book);
            return NoContent();
        }
    }
}
