using L1P33.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace L1P33.Pages
{
    public class InfoModel : PageModel
    {
        public Person Person { get; set; }

        public void OnGet()
        {
            Person = new Person
            {
                Id = 1,
                Name = "Dmytrenko Andrey",
                Description = "Web developer",
                Email = "test@test.com",
                Birthday = new DateTime(1990, 1, 1),
                Skills = new List<Skill>
                {
                    new Skill { Id = 1, Title = "C#", Level = 30 },
                    new Skill { Id = 2, Title = "ASP.NET Core", Level = 5 },
                    new Skill { Id = 3, Title = "JavaScript", Level = 80 },
                    new Skill { Id = 4, Title = "React", Level = 35 },
                    new Skill { Id = 5, Title = "HTML/CSS", Level = 80 },
                       new Skill { Id = 6, Title = "C++", Level = 60 },
                }
            };
        }
    }

}
