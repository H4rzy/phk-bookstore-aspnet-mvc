using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{
    public class Author
    {
        [Key]
        public int AuthorID { get; set; }

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [MaxLength(120)]
        [Display(Name = "Tên tác giả")]
        public string Name { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Tiểu sử")]
        [DataType(DataType.MultilineText)]
        public string Biography { get; set; }

        [MaxLength(500)]
        [Display(Name = "Hình ảnh")]
        public string Image { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}