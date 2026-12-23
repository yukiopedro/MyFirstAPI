using System;

namespace FirstAPI.Models;

public class Book
{

    public int ID {get; set;}
    public string Title {get; set;} = null!;
    public string Author {get; set;} = null!;
    public DateTime YearPublished {get;set;}
    
}
