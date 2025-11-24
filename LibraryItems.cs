public class LibraryItem {
    protected static int IDStart = 0;
    private static int _totalItems = 0;
    static LibraryItem() {
        IDStart = 5000;
    }
    public LibraryItem() {
        ID = IDStart++;
        LibraryItem._totalItems++;
    }

    public static int TotalItems { get => _totalItems; }
    public int ID { get; init; }
    public required string Title { get; set; }
    public required int Year { get; set; }  

    public virtual decimal CalculateLateFee(decimal lateDays) { 
        return 0.50m;
    }
}
public class Book : LibraryItem {
    public Book() {}
    public int PageCount { get; set; }

    public override decimal CalculateLateFee(decimal lateDays) { 
        return lateDays * 0.25m;
    }
}
public class AudioBook : LibraryItem {
    public AudioBook() {}
    public int DurationMinutes { get; set; }

    public override decimal CalculateLateFee(decimal lateDays) { 
        return lateDays * 1.00m;
    }
}