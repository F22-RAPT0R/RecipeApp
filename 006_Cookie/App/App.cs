public class App
{
    Recipes recipes;

    public App(Recipes recipes)
    {
        this.recipes=recipes;
    }

    public void run()
    {
        while (true)
        {
            recipes.display();
            recipes.add();
        }
    }
}
