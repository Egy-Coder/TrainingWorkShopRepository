using LMS.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Database
{
    public class DbInitializer
    {

        private readonly ModelBuilder modelBuilder;

        public DbInitializer(ModelBuilder modelBuilder)
        {
            this.modelBuilder = modelBuilder;
        }

        public void Seed()
        {

            #region Test

            modelBuilder.Entity<Category>().ToTable("BookCategories")
            .HasData(
                   new Category { Id = 1, Name = "Category A", Description = "aaaa" },
                   new Category { Id = 2, Name = "Category B", Description = "bbbb" },
                   new Category { Id = 3, Name = "Category C", Description = "cccc" },
                   new Category { Id = 4, Name = "Category D", Description = "ddddd" }
            );

            #endregion
        }
    }
}
