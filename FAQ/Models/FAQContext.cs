/*Virginia Villalobos
 * COP4813.0M1
 * FAQ Filtering App
 * 
 * *FAQContext.cs
 * *Interfaces with the database & the three tables (Questions, Topics, Categories)
 * *Seeds existing FAAQ data
 * */


//To import NuGet Packages:
//Tools > Nuget Package Manager > Manage NuGet Packages for Solution
//Microsoft.EntityFrameworkCore.SqlServer; v3.1.0- that's what this machine is on
//Microsoft.EntityFrameworkCore.Tools; v3.1.0

//To create the DB
//Tools > NuGet Package Manager > Package Manager Console Command
//Make sure connection string in appsettings.json
//"Add-Migration Initial"
//"Update-Database"

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FAQ.Models
{
    public class FAQContext : DbContext
    {
        //Defining DbContext info
        public FAQContext(DbContextOptions<FAQContext> options) : base(options) { }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Topic> Topics { get; set; }

        //Adding seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Topics
            modelBuilder.Entity<Topic>().HasData(
            new Topic { TopicId = "bootstrap", Name = "Bootstrap" },
            new Topic { TopicId = "csharp", Name = "C#" },
            new Topic { TopicId = "javascript", Name = "Javascript" }
            );

            //Category
            modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = "general", Name = "General" },
            new Category { CategoryId = "history", Name = "History" }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question
                {
                    QuestionId = 1,
                    TopicId = "bootstrap",
                    CategoryId = "general",
                    QuestionText = "What is Bootstrap?",
                    Answer = "A CSS framework for creating responsive web apps for multiple screen sizes."
                },
                new Question
                {
                    QuestionId = 2,
                    TopicId = "csharp",
                    CategoryId = "general",
                    QuestionText = "What is C#?",
                    Answer = "A general purpose object oriented language that uses a concise, Java-like syntax."
                },
                new Question
                {
                    QuestionId = 3,
                    TopicId = "javascript",
                    CategoryId = "general",
                    QuestionText = "What is JavaScript?",
                    Answer = "A general purpose scripting language that executes in a web browser."
                },
                new Question
                {
                    QuestionId = 4,
                    TopicId = "bootstrap",
                    CategoryId = "history",
                    QuestionText = "When was Bootstrap first released?",
                    Answer = "In 2011."
                },
                new Question
                {
                    QuestionId = 5,
                    TopicId = "csharp",
                    CategoryId = "history",
                    QuestionText = "When was C# first released?",
                    Answer = "In 2002."
                },
                new Question
                {
                    QuestionId = 6,
                    TopicId = "javascript",
                    CategoryId = "history",
                    QuestionText = "When was JavaScript first released?",
                    Answer = "In 1995."
                });
        }
    }
}
