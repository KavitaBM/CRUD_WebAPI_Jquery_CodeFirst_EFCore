using System.ComponentModel.DataAnnotations;

namespace CRUD_WebAPI_Jquery_CodeFirst_EFCore.Models
{
    public class EmpModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string City  { get; set; }
        [Required]
        public string Address { get; set; }
    }
}
