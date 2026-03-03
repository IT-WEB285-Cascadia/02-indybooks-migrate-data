
using System.ComponentModel.DataAnnotations;

namespace IndyBooks.ViewModels;
public class CreateBookVM
{
    //TODO: Add Properties for all of the data shown in the CreateBook View (see Fig.3) (done)
    // Be sure to add Data Annotations for Validation and Error Messages as shown
    public long BookId { get; set; }
    [Required(ErrorMessage = "Please enter a Title for the Book")]
    public string Title { get; set; }
    [Required(ErrorMessage = "Please enter the Author for the Book")]
    public string Author { get; set; }
    [Required(ErrorMessage = "Please enter a Price for the Book")]
    public decimal Price { get; set; }  
    [Required(ErrorMessage = "Please enter a valid SKU for the Book")]
    public string SKU { get; set; }
}