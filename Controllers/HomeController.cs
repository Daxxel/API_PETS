using API_PETS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace API_PETS.Controllers
{
    public class Perro
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Race { get; set; }


    }
    public class HomeController : Controller
    {
        [HttpGet]
        public IEnumerable<Perro> Get()
        {
            var perro = new Perro
            {
                Name = "Logan",
                Age = 13,
                Race = "French Poodle"
            };
            var perro2 = new Perro
            {
                Name = "Jostar",
                Age = 5,
                Race = "Maltes"
            };
            var perro3 = new Perro
            {
                Name = "Timmy",
                Age = 15,
                Race = "French Poodle"
            };
            var perro4 = new Perro
            {
                Name = "Mia",
                Age = 6,
                Race = "yorki"
            };
            var perro5 = new Perro
            {
                Name = "Lucas",
                Age = 7,
                Race = "yorki"
            };
            List<Perro> perros = [perro, perro2, perro3, perro4, perro5];

            return perros;

        }
    }

}
