using LMS.DAL.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class BookDTO : BaseEntityDTO
    {

        [Required(ErrorMessage = "title required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "author name required")]
        public string Author { get; set; }

        [Required(ErrorMessage = "rate required")]
        public int Rate { get; set; }
        public string? ImageName { get; set; }
        public IFormFile Image { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
