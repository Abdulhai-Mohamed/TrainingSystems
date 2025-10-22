using Entities.Configurations;
using Entities.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Entities
{
    public class RepositoryContext : /*DbContext*/ IdentityDbContext<ApplicationUser>
    {
        public RepositoryContext(DbContextOptions options) : base(options)
        {
        }

        //notw you maybe wonder why we have only 3 dbset although we have 5 wmtites[company,employee,refreshtokens,updateinfo]
        //simply because the others we set them as list inside user entity, whihc mean navaiogtion collection proprety (one to many) that automatically
        //create tables for taht entties
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<UploadedFiles> UploadedFiles { get; set; }
        public DbSet<NlogDBLog> NlogDBLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //sedding
            //internal:
            //modelBuilder.Entity<Employee>().HasData(
            //                  new Employee
            //                  {
            //                      Id = new Guid("67adda78-4608-42e7-9463-3773e0ffa4db"),
            //                      Name = "Ahmed",
            //                      Age = 30,
            //                      Position = "SE Engineer",
            //                  });

            //External
            modelBuilder.ApplyConfiguration(new CompanyConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UploadedFilesConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());

            // // ALTER TABLE [Employees] ADD CONSTRAINT [FK_Employees_Companies_CompanyOfTheEmployeeId] FOREIGN KEY ([CompanyOfTheEmployeeId]) REFERENCES [Companies] ([ComapnyId]) ON DELETE NO ACTION;
            //default=>
            //      ALTER TABLE [Employees] ADD CONSTRAINT [FK_Employees_Companies_CompanyOfTheEmployeeId] FOREIGN KEY ([CompanyOfTheEmployeeId]) REFERENCES [Companies] ([ComapnyId]) ON DELETE CASCADE;

            IEnumerable<IMutableForeignKey> ForeignKeys =
           modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys());

            foreach (IMutableForeignKey FK in ForeignKeys)
            {
                FK.DeleteBehavior = DeleteBehavior.Cascade;
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}