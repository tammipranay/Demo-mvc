// adding Data annotations for validations purpose

using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models
{
    public class Product
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Name is Required")]
        public string Name { get; set; }


        [Range(0.01,10000.00, ErrorMessage = "Price must be 0.01-10000")]
        public decimal Price { get; set; }
    }
}
