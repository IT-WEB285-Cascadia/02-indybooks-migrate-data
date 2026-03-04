
using System.ComponentModel.DataAnnotations;

namespace IndyBooks.ViewModels;

public class CreateBookVM
{
    //DONE: Add Properties for all of the data shown in the CreateBook View (see Fig.3)
    // Be sure to add Data Annotations for Validation and Error Messages as shown
    public long BookId { get; set; }
    [Required(ErrorMessage = "* book title please")]
    public String Title { get; set; }

    [Required(ErrorMessage = "* author's name please")]
    public String Author { get; set; }

    [Required(ErrorMessage = "* just make it up")]
    public String Sku { get; set; }

    public Decimal Price { get; set; }

}