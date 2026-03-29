using InventoryApp.Views;

class Program
{
    static void Main(string[] args)
    {
        var view = new ConsoleView();
        view.Run();
    }
}