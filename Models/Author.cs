using System.ComponentModel.DataAnnotations;

namespace Oniga_Cristi_Ana_Rut_lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            { return FirstName + " " + LastName; }
        }
        public ICollection<Book>? Books { get; set; }
    }
}
