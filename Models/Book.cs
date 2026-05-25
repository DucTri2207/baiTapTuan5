using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace baiTapTuan5.Models;

public class Book
{
    public int Id { get; set; }

    [Display(Name = "Tên sách")]
    [Required(ErrorMessage = "Vui lòng nhập tên sách.")]
    [StringLength(150, ErrorMessage = "Tên sách không được vượt quá 150 ký tự.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Tác giả")]
    [Required(ErrorMessage = "Vui lòng nhập tác giả.")]
    [StringLength(150, ErrorMessage = "Tên tác giả không được vượt quá 150 ký tự.")]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "Giá bán")]
    [Column(TypeName = "decimal(18,0)")]
    [Range(typeof(decimal), "1000", "10000000", ErrorMessage = "Giá bán phải từ 1.000 đến 10.000.000 VND.")]
    public decimal Price { get; set; }

    [Display(Name = "Mô tả")]
    [Required(ErrorMessage = "Vui lòng nhập mô tả.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Mô tả phải từ 10 đến 4000 ký tự.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Hình ảnh")]
    [Required(ErrorMessage = "Vui lòng nhập tên file ảnh.")]
    [StringLength(100, ErrorMessage = "Tên file ảnh không được vượt quá 100 ký tự.")]
    [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9_.-]*\.(svg|png|jpg|jpeg|webp)$", ErrorMessage = "Chỉ nhập tên file ảnh hợp lệ trong Content/ImageBooks.")]
    public string Image { get; set; } = string.Empty;

    [Display(Name = "Chủ đề")]
    [Required(ErrorMessage = "Vui lòng chọn chủ đề.")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
