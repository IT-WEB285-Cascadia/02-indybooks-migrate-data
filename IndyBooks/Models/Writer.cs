using System.Collections.ObjectModel;
using Microsoft.AspNetCore.SignalR;

namespace IndyBooks.Models;

public class Writer
{
    //DONE : Add the Writer Entity properties including the navigation property
    public long ID { get; set; }
    public String Name { get; set; }

    public Collection<Book> Books { get; set; }
}