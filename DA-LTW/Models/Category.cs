using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{

    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên thể loại không được để trống")]
        [Display(Name = "Tên thể loại")]
        public string Name { get; set; }

        [Display(Name = "Thể loại sách")]
        public int? GenreId { get; set; }

        // Navigation properties
        public virtual ICollection<Book> Books { get; set; }
        public virtual BookGenre Genre { get; set; }
    }

}