using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{
    public class BookGenre
    {
        [Key]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Tên thể loại không được để trống")]
        [MaxLength(100)]
        [Display(Name = "Tên thể loại")]
        public string Name { get; set; }

        [MaxLength(500)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        // Navigation property
        public virtual ICollection<Book> Books { get; set; }
    }
}
