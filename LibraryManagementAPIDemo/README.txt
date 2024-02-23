##Package Installation

   "AutoMapper"
   "AutoMapper.Extensions.Microsoft.DependencyInjection"
   "Microsoft.AspNetCore.Authentication.JwtBearer" 
   "Microsoft.EntityFrameworkCore" 
   "Microsoft.EntityFrameworkCore.SqlServer" 
   "Microsoft.EntityFrameworkCore.Tools" 
   "Swashbuckle.AspNetCore"
   "Swashbuckle.AspNetCore.Filters"

##InvariantGlobalization false in "LibraryManagementAPIDemo"

##Add Connection String in appsetings.json to connect with database
##Make LibraryContext and add entity of model class
##Add Dbcontext to program.cs to join connection string with context

public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public int GenreId { get; set; }
    public int PublicationYear { get; set; }
    public string ISBN { get; set; }
    public int TotalCopies { get; set; }
}

public class Author
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Nationality { get; set; }
}

public class Member
{
    public int MemberId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime MembershipStartDate { get; set; }
    public DateTime? MembershipEndDate { get; set; }
}

public class Borrowing
{
    public int BorrowingId { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }
}

public class Genre
{
    public int GenreId { get; set; }
    public string GenreName { get; set; }
    public string Description { get; set; }
}

public class Penalty
{
    public int PenaltyId { get; set; }
    public int BorrowingId { get; set; }
    public int MemberId { get; set; }
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }
}

public class LibraryStaff
{
    public int StaffId { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
}

 public async Task<IActionResult> DownloadFile(string filename)
        {
            // Assuming filename contains the path to the file
            byte[] fileContent = await System.IO.File.ReadAllBytesAsync(filename);

            // Convert the file content to Base64 string
            var base64File = Convert.ToBase64String(fileContent);
            return new ObjectResult(base64File);

            
            //var filePath = Directory.GetCurrentDirectory() + "\\uploads\\" + filename;
            //var provider = new FileExtensionContentTypeProvider();
            //if (!provider.TryGetContentType(filePath, out var contentType))
            //{
            //    contentType = "application/octet-stream";
            //}
            //var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
            //return File(bytes, contentType, Path.GetFileName(filePath));



            //var filePath = Directory.GetCurrentDirectory() + "\\uploads\\" + filename;
            //var provider = new FileExtensionContentTypeProvider();
            //if (!provider.TryGetContentType(filePath, out var contentType))
            //{
            //    contentType = "application/octet-stream";
            //}
            //var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
            //return File(bytes, contentType, Path.GetFileName(filePath));
        }

        "Serilog": {
"Using": [ "Serilog. Sinks.MSSqlServer" ],
"MinimumLevel": {
"Default": "Information",
"Override": {
"Microsoft": "Error"
"WriteTo": [
{
"Name": "MSSqlServer",
"Args": {
"connectionString": "Data Source=(localdb)\\MSSQLLocalDB; Integrated Security=true; Database-MyDatabase",
"tableName": "Logs",
"autoCreateSqlTable": true
}
"Name": "MSSqlServer",
        "Args": {
          "connectionString": "Server=DESKTOP-6TEOK7F;Database=LibraryAPI;Trusted_Connection=True;TrustServerCertificate=True;",
          "tableName": "Logs",
          "autoCreateSqlTable": true
