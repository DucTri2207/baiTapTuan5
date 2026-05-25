namespace baiTapTuan5.Models;

public class BookListViewModel
{
    public IReadOnlyList<Book> Books { get; set; } = [];

    public IReadOnlyList<CategoryBookCountViewModel> Categories { get; set; } = [];

    public int? SelectedCategoryId { get; set; }
}
