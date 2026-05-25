using System.ComponentModel.DataAnnotations;

namespace baiTapTuan5.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Display(Name = "Tên chủ đề")]
    [Required(ErrorMessage = "Vui lòng nhập tên chủ đề.")]
    [StringLength(100, ErrorMessage = "Tên chủ đề không được vượt quá 100 ký tự.")]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
