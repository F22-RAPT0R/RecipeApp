public class Program
{
    public static void Main(string[] args)
    {
        Recipes recipes = new();
        App app=new App(recipes);
        app.run();
    }
}
