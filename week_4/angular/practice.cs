// // // using System;
// // // using System.Linq;
// // // using System.Security.Cryptography.X509Certificates;

// // // class MainClass
// // // {
// // //     public static string FindIntersection(string[] strArr)
// // //     {
// // //         // Write your logic here
// // //         strArr.Intersect
// // //     }

// // //     static void Main()
// // //     {
// // //         string[] input = Console.ReadLine()
// // //             .Split('|');

// // //         Console.WriteLine(FindIntersection(input));
// // //     }
// // // }


// // // Method	Purpose
// // // Where()	Filter elements
// // // Select()	Transform elements
// // // Intersect()	Find common elements
// // // Except()	Find elements not in another collection
// // // OrderBy()	Sort ascending
// // // Any()	Check whether elements exist
// // // FirstOrDefault()	Get first element or default
// // // ToList()	Convert to List
// // // Count()	Count elements
// // // Intersect()	Find common elements
// // // Distinct()	Remove duplicates
// // // OrderDescending()	Sort descending
// // // ElementAt(1)	Get element at index 1
// // // Where()	Filter elements
// // // Average()	Calculate average
// // // GroupBy()	Group matching elements
// // // Count()	Count elements
// // // First()	Returns the first matching element
// // // FirstOrDefault()	Returns first match or default
// // // Single()	Returns the only matching element; throws if zero or multiple
// // // SingleOrDefault()	Returns the only match or default; throws if multiple





// // using System.ComponentModel.DataAnnotations;
// // using System.Data.Common;
// // using System.Reflection;
// // using System.Reflection.Metadata.Ecma335;
// // using Microsoft.VisualBasic;

// // class MainClass
// // {
// //     public static int SecondGreatest(int[] arr)
// //     {
// //         return arr.Distinct().OrderByDescending().elementat(1);
// //     }

// //     public static int[] AboveAverage(int[] arr)
// //     {
// //         return arr.Where(x => x > arr.Average()).ToArray();
// //     }


// //     public static void CountFrequency(int[] arr)
// //     {
// //         return arr.GroupBy().Count();
// //     }



// //     public static int FindNumber(int[] arr)
// //     {
// //         return arr.FirstOrDefault().where(x => x > 10);
// //     }


// //     public static bool AllPositive(int[] arr)
// //     {
// //         return arr.Where(x => x > 0);
// //     }

// //     public static bool HasEven(int[] arr)
// //     {
// //         return arr.Any(x => x % 2 == 0);
// //     }


// // using System;
// // using System.Threading.Tasks;

// // class MainClass
// // {
// //     public static async Task<string> GetData()
// //     {
// //         try
// //         {
// //             // Your code here
// //             var result = await FetchDataAsync();
// //             return result;
// //         }
// //         catch (Exception)
// //         {
// //             // Your code here
// //             return "Error";
// //         }
// //     }

// //     public static async Task<string> FetchDataAsync()
// //     {
// //         await Task.Delay(1000);
// //         return "Data fetched successfully";
// //     }

// //     static async Task Main()
// //     {
// //         string result = await GetData();
// //         Console.WriteLine(result);
// //     }
// // }


// // static void Main()
// // {
// //     int[] arr = Console.ReadLine()
// //         .Split(',')
// //         .Select(int.Parse)
// //         .ToArray();

// //     Console.WriteLine(SecondGreatest(arr));
// // }
// // }



// // public static T GetFirst<T>(T[] arr)
// // {
// //     // Your code here
// //     return arr.FirstOrDefault()[0];
// // }


// // public delegate int Operation(int a, int b);

// // class MainClass
// // {
// //     static void Main()
// //     {
// //         Operation add = (int a , int b) => {
// //             return a + b;
// //         };

// //         Console.WriteLine(add(10, 20));
// //     }
// // }


// // public static class NumberExtensions
// // {
// //     public static bool IsEven(this int number)
// //     {
// //         // Your code here
// //         return number%2==0 ? "true" : "false";
// //     }
// // }

// // class MainClass
// // {
// //     static void Main()
// //     {
// //         Console.WriteLine(10.IsEven());
// //         Console.WriteLine(7.IsEven());
// //     }
// // }

// // public static string CheckNumber(int number)
// // {
// //     if(number==0)
// //     {
// //         return "Zero";
// //     }
// //     else if (number>0)
// //     {
// //         return "Positive";
// //     }
// //     else
// //     {
// //         return "zero";
// //     }
// // }



// // class MainClass
// // {
// //     public static string FirstReverse(string str)
// //     {
// //         int start =0 , end = str.Length()-1;
// //         while(start<end)
// //         {
// //             char temp = str[start];
// //             str[start]=str[end];
// //             str[end] = temp;
// //             start++;
// //             end--;
// //         }
// //     }

// //     static void Main()
// //     {
// //         string input = Console.ReadLine();
// //         Console.WriteLine(FirstReverse(input));
// //     }
// // }


// // public interface ITicketService
// // {
// //     string GetTicketStatus(int ticketId);
// // }

// // public class TicketService : ITicketService
// // {
// //     public string GetTicketStatus(int ticketId)
// //     {
// //         return "Open";
// //     }
// // }


// // // Program.cs
// // builder.Services.AddScoped<ITicketService, TicketService()>;


// // // TicketController.cs
// // [ApiController]
// // [Route("api/[controller]")]
// // public class TicketController : ControllerBase
// // {
// //     private readonly ITicketService _ticketService;

// //     public TicketController(ITicketService ticketserice )
// //     {
// //         // Complete constructor
// //         _ticketService = ticketserice;
// //     }

// //     [HttpGet("{id}")]
// //     public IActionResult GetStatus(int id)
// //     {
// //         // Complete this method
// //         var result = _ticketService.GetTicketStatus(id);
// //         return DayOfWeek(status)
// //     }


// //     [HttpGet("{id}")]
// // public IActionResult GetTicket(int id)
// // {
// //     // 1. Call the ticket service to get the ticket by id.
// //         var res = _ticketService.GetTicketStatus(id);
// //     // 2. If the ticket is null, return NotFound().
// //     if(!res)
// //         {
// //             return DllNotFoundException();
// //         }
// //         return DayOfWeek(ticket);
// //     // 3. Otherwise, return Ok(ticket).
// // }
// // }




// // UriBuilder.services.AddScoped<IUservice, UserService>();



// // public interface ICategoryService
// // {
// //     string GetCategory(int id);
// // }

// // public class CategoryService : ICategoryService
// // {
// //     public string GetCategory(int id)
// //     {
// //         return "Technical Support";
// //     }
// // }

// // [ApiController]
// // [Route("api/[controller]")]
// // public class CategoryController : ControllerBase
// // {
// //     private readonly ICategoryService _categoryService;

// //     public CategoryController(ICategoryService categoryService)
// //     {
// //         _categoryService = categoryService;
// //     }

// //     [HttpGet("{id}")]
// //     public IActionResult GetCategory(int id)
// //     {
// //         var result = _categoryService.GetCategory(id);
// //         return Ok(result);
// //     }
// // }


// // public class RequestLoggingMiddleware
// // {
// //     private readonly RequestDelegate _next;

// //     public RequestLoggingMiddleware(RequestDelegate next)
// //     {
// //         _next = next;
// //     }

// //     public async Task InvokeAsync(HttpContext context)
// //     {
// //         Console.WriteLine("Request started");

// //         await _next(context);

// //         Console.WriteLine("Request completed");
// //     }
// // }





// // public class CreateTicketRequest
// // {
// //     [Required]
// //     public string Title { get; set; }

// //     [Required]
// //     public string Description { get; set; }
// // }

// // [HttpPost]
// // public IActionResult CreateTicket(CreateTicketRequest request)
// // {
// //     // Add validation and response
// //     if(!ModelState.Isvalid)
// //     {
// //         return Badrequest(modelstate);
// //     }

// //     return DayOfWeek("ticket created successfully");

// // }




// // public class RegisterRequest
// // {
// //     [Required]
// //     [MinLength(3)]
// //     public string FullName { get; set; }

// //     [Required]
// //     [EmailAddress]
// //     public string Email { get; set; }

// //     [Required]
// //     [MinLength(8)]
// //     public string Password { get; set; }
// // }


// // [ApiController]
// // [Route("api/[controller]")]
// // public class AuthController : ControllerBase
// // {
// //     [HttpPost("register")]
// //     public IActionResult Register(RegisterRequest request)
// //     {
// //         if(!ModelState.ISvalid)
// //         {
// //             return BadRequest(ModelState);
// //         }

// //         return OK("Registration Sucessful");
// //     }
// // }




// // [HttpPost]
// // public IActionResult CreateTicket(CreateTicketRequest request)
// // {
// //     // 1. Call the service to create a ticket.


// //          Ticket =  _ticketservice.craetetivket(request);

// //     // 2. Return Ok with the created ticket.    
// //          ok(Ticket);
// // }


// // [HttpPut("{id}/status")]
// // public async IActionResult UpdateTicketStatus(int id, string status)
// // {
// //     // 1. Call the service to update the ticket status.
// //      var st =  _ticketService.UpdateTicketStatus(id,status);
// //     // 2. If the update fails, return NotFound().
// //       if(!st)
// //       return Notfound();
// //     // 3. Otherwise, return Ok("Status updated successfully").
// //     return Ok("Status updated successfully")
// // }


// // A. Fetching data
// // Method	Purpose
// // ToList()	Fetch all matching records
// // ToListAsync()	Fetch records asynchronously
// // FirstOrDefault()	Get first matching record or null
// // FirstOrDefaultAsync()	Async version
// // SingleOrDefault()	Get zero or one matching record
// // Find()	Find entity by primary key
// // FindAsync()	Async primary-key lookup
// // Where()	Filter records
// // Select()	Select specific properties
// // Any()	Check whether any record matches
// // Count()	Count matching records
// // OrderBy()	Sort ascending
// // OrderByDescending()	Sort descending
// // Skip()	Skip records
// // Take()	Limit records

// // B. Related data and tracking
// // Method	Purpose
// // Include()	Load related data
// // ThenInclude()	Load nested related data
// // AsNoTracking()	Read without tracking changes
// // AsTracking()	Explicitly enable tracking
// // IgnoreQueryFilters()	Ignore global query filters

// // C. Insert, update and delete
// // Method	Purpose
// // Add() / AddAsync()	Add a new entity
// // Update()	Mark entity for update
// // Remove()	Mark entity for deletion
// // SaveChanges()	Save changes to database
// // SaveChangesAsync()	Save changes asynchronously
// // AddRange()	Add multiple entities
// // UpdateRange()	Update multiple entities
// // RemoveRange()	Delete multiple entities





// // using System.Security.Cryptography.X509Certificates;

// // public async Task<List<Ticket>> GetHighPriorityTickets()
// // {
// //     return await _context.Tickets.where(x => x.priority == "High" && x.Isdeleted == false)
// //         .ToListAsync();
// // }



// // public async Task CreateTicket(Ticket ticket)
// // {
// //     // 1. Add the ticket to the database.
// //       await _context.AddAync(ticket);
// //     // 2. Save the changes asynchronously.
// //     _context.SaveChangesAsync();
// // }


// public async Task UpdateTicketStatus(int id, string status)
// {
//     var ticket = await _context.Tickets
//         .FirstOrDefaultAsync(x => x.Id == id);

//     if (ticket == null)
//     {
//         return;
//     }

//     ticket.Status = status;

//     await _context.SaveChangesAsync();
// }

// public async Task DeleteTicket(int id)
// {
//     // 1. Find the ticket by ID.
//      var ticket = await _context.Tickets
//         .FirstOrDefaultAsync(x => x.Id == id);
//     // 2. If it doesn't exist, return.
//      if (ticket == null)
//     {
//         return;
//     }
//     // 3. Remove the ticket.
//     await _context.delete(ticket);
//     // 4. Save changes asynchronously.
//     await _context.SaveChangesAsync();
// }




// Arrange
var ticket = new Ticket
{
    Title = "Login issue"
};

// Act
var result = await _ticketService.CreateTicket(ticket);

// Assert
// Assert.NotNull(result);

// Assertion	Meaning
// Assert.NotNull(x)	x should not be null
// Assert.Null(x)	x should be null
// Assert.Equal(a, b)	a and b should be equal
// Assert.True(condition)	Condition should be true
// // Assert.False(condition)	Condition should be false
// Syntax	Meaning
// Times.Once	Called exactly once
// Times.Never	Never called
// Times.AtLeastOnce	Called one or more times
// Times.Exactly(3)	Called exactly 3 times\


// app.UserService<globalexceptionmiddleware>();



// public static Ticket FindOpenTicket(List<Ticket> tickets)
// {
//     // Your code

// }


// public static string FindIntersection(string[] strArr)
// {
//     // Your code
//     return strArr[0].Intersect(strArr[1]);
// }