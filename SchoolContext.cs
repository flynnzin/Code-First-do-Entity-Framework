using Microsoft.EntityFrameworkCore;

namespace StudentApp
{
    public class SchoolContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configura o banco de dados para usar o SQL Server LocalDB (padrão do Visual Studio)
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=SchoolDB;Trusted_Connection=True;");
        }
    }
}