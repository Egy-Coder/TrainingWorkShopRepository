using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class CategoryDTO : BaseEntityDTO
    {
        [StringLength(50 , ErrorMessage = "max length 50")]
        [MinLength(3 , ErrorMessage = "min length 3")]
        [Required(ErrorMessage = "category name required")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "max length 300")]
        [Required(ErrorMessage = "category description required")]
        [MinLength(3, ErrorMessage = "min length 3")]
        public string Description { get; set; }
    }
}
