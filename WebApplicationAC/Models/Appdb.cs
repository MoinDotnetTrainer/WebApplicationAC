using Microsoft.EntityFrameworkCore;

namespace WebApplicationAC.Models
{
    public class Appdb : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // HDC3-L-94S8B54
            // virtual or Abstract
            optionsBuilder.UseSqlServer("Data Source=HDC3-L-94S8B54;Initial Catalog=db_cdacbatch;Integrated Security=true;TrustServerCertificate=true");
        }

       public DbSet<UsersModel> Users { get; set; }  // users as my table
        public DbSet<BooksModel> Books { get; set; }

       // DbContext  --> add to perform insert
    }
}
