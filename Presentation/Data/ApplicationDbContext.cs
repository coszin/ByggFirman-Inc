using Domain.Entities;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Seeders;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
    {


        //Har inte laggt in Img
        public DbSet<Employee> employees { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Document> documents { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<For_Rent> for_Rents { get; set; }
        public DbSet<Info> infos { get; set; }
        public DbSet<LazyWorker> lazyWorkers { get; set; }
        public DbSet<Service> services { get; set; }
        public DbSet<Shift> shifts { get; set; }
        public DbSet<CustomerComplaints> customerComplaints { get; set; }
        public DbSet<CustomerDocuments> customerDocuments { get; set; }
        public DbSet<Img> imgs { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ServiceSeed.Seed(modelBuilder);
            For_RentSeed.Seed(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(employee => employee.AspNetUser_Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Customer>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(customer => customer.AspNetUser_Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CustomerDocuments>()
                .HasKey(x => new { x.CustomerId, x.DocumentId });

            modelBuilder.Entity<Employee>()
                .Property(e => e.HourlyWage)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Document>()
                .Property(d => d.HourlyRate)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Document>()
                .Property(d => d.Hours)
                .HasPrecision(10, 2);

            modelBuilder.Entity<For_Rent>()
                .Property(f => f.HourlyRate)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Info>()
                .Property(i => i.TaxBracket)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Service>()
                .Property(s => s.HourlyRate)
                .HasPrecision(8, 2);

            SeedDepartment.Seed(modelBuilder);
        }
    }
}
