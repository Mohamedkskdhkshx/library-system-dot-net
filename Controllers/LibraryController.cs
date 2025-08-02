using Backend.Dto;
using Backend.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {


      ApplicationDbContext _context = new ApplicationDbContext() ;
       

       

        [HttpGet("GetBooks")]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _context.Books.Include(b => b.BookCategory).ToListAsync();
            if (books.Count > 0)
            {
                return Ok(books);
            }
            return NotFound();
        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook(BookDto dto)
        {
            if (ModelState.IsValid)
            {
                var book = new Book { 
                    Author = dto.Author,
                    Title = dto.Title,
                    Price = dto.Price,
                    Isbn = dto.Isbn,
                    Id = dto.Id,
                    Ordered = dto.Ordered,
                    Rack = dto.Rack,
                  BookCategory = dto.BookCategory,
                  BookCategoryId = dto.BookCategoryId,
                    
                };
               
                await   _context.Books.AddAsync(book);
                await _context.SaveChangesAsync();
                return Ok("Inserted");
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("DeleteBook/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                return Ok("Deleted");
            }
            return NotFound();
        }
        [HttpGet("GetBook/{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                return Ok(book);
            }
            return NotFound();
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult>  GetCategories()
        {
            var categories = await _context.BookCategories.ToListAsync();
            if (categories.Any())
            {
                return Ok(categories);
            }
            return NotFound();
        }

        [HttpGet("GetCategory/{id}")]
        public async Task<IActionResult> GetCategory(int id )
        {
            var categories = await _context.BookCategories.FindAsync(id);

           
                return Ok(categories);
        }



        [HttpGet("OrderBook/{userId}/{bookId}")]
        public async Task<IActionResult>  OrderBook(int userId, int bookId)
        {
            
            
                _context.Orders.Add(new()
                {
                    UserId = userId,
                    BookId = bookId,
                    OrderDate = DateTime.Now,
                    ReturnDate = null,
                    Returned = false,
                    FinePaid = 0
                });

                var book = await _context.Books.FindAsync(bookId);
                if (book is not null)
                {
                    book.Ordered = true;
                }


                _context.SaveChanges();
                return Ok("ordered");
         
        }

        [HttpPost("Register")]
        public async Task<IActionResult>  Register(UserDto dto)
        {


            User user = new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,    
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                Password = dto.Password,  
                UserType = UserType.STUDENT,
                CreatedOn = DateTime.Now

        };

           
            await _context.Users.AddAsync(user);
            _context.SaveChanges();

           

            return Ok(@"Created");
        }






        [HttpGet("Login/{email}/{password}")]
        public async Task<IActionResult>  Login(string email, string password)
        {
            if (_context.Users.Any(u => u.Email.Equals(email) && u.Password.Equals(password)))
            {
                var user =await _context.Users.SingleAsync(user => user.Email.Equals(email) && user.Password.Equals(password));


                return Ok("Welcome");
            }
            return Ok("not found");
        }
        [HttpGet("GetOrders")]
        public async Task<IActionResult>  GetAllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Book)
                .Include(o => o.User)
                .ToListAsync();

            if (orders.Any())
            {
                return Ok(orders);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpGet(" GetUser/{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(); 
            }

            return Ok(user); 
        }

        [HttpGet("GetUserByEmail/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return Ok("not found");
            }

            return Ok(user);
        }
        [HttpGet("GetBookByIsbn/{isbn}")]
        public async Task<IActionResult> GetBookByIsbn(string isbn)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == isbn);
            if (book != null)
            {
                return Ok(book);
            }
            return Ok("Not found");
        }




    }

}


