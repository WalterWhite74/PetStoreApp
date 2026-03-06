using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace PetStoreApp.Models
{
    public class PetStoreDbContext : DbContext
    {
        public DbSet<Animal> Animals { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Замініть 'your_password' на ваш пароль від MySQL. 
            // База даних 'petstore_db' створиться автоматично.
            string connectionString = "Server=localhost;Database=petstore_db;User=root;Password=1488;";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}