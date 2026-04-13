using Microsoft.AspNetCore.Identity;
using PeopleListMultiples.Data;

namespace PeopleListMultiples.web.Models
{
    public class PeopleViewModel
    {
        public List<Person> People { get; set; }
        public string Message { get; set; }
    }

    public class AddPeopleViewModel
    {
        public int Count { get; set; }
    }
}
