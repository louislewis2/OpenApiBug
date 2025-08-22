namespace WebApplication1.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Person
    {
        public Person(string name)
        {
            Name = name;
        }

        [Required]
        public string Name { get; }
    }
}
