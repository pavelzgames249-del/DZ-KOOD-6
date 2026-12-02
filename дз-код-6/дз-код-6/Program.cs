Movie m1 = new Movie();
m1.PrintInfo();
Movie m2 = new Movie("ляпота");
m2.PrintInfo();
Movie m3 = new Movie("лабиринт", "хорорр", 9);
m3.PrintInfo();

Kettle div1 = new Kettle();
div1.Name = "Чайник";
div1.Boil();

Toaster div2 = new Toaster();
div2.Name = "Тостер";
div2.Tost();



class Movie
{
    public string Title { get; set; }
    public string Genre { get; set; }
    private int rating;
    public int Rating
    {
        get { return rating; }
        set
        {
            if (value < 0) { rating = 0; Console.WriteLine("ээ ты че у тебя рейтинг твоей жизни меньше чем ты сюда написат можешь"); }
            else if (value > 10) { rating = 10; Console.WriteLine("ну ты и щедрый "); }
            else { rating = value; }
        }
    }
    public Movie() : this("без названия ", "не известен ", 0) { }
    public Movie(string title) : this(title, "Неизвестен", 0)
    {
        Title = title;
    }
    public Movie(string title, string genre, int rating)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"название: {Title}\nжанр: {Genre}\nретинг: {Rating}\n");
    }
}

class Divice
{
    public string Name { get; set; }
    public void Turnon()
    {
        Console.WriteLine($"{Name} включено");
    }
    public virtual void Beep()
    {
        Console.WriteLine("устройство подает сигнал");
    }
}
class Kettle : Divice
{
    public override void Beep()
    {
        Console.WriteLine("чайник пикнул: пип-пип");
    }
    public void Boil()
    {
        Turnon();
        Beep();
        Console.WriteLine("чайник кипятит воду\n");
    }
}
class Toaster : Divice
{
    public override void Beep()
    {
        Console.WriteLine("тостер пикнул: динь!");
    }
    public void Tost()
    {
        Turnon();
        Beep();
        Console.WriteLine("тостер поджаривает хлеб\n");
    }
}