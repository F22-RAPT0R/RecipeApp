public class Ingredient
{
    public int id;
    public string name, instruction;

    public Ingredient(int id, string name, string instruction)
    {
        this.id = id;
        this.name = name;
        this.instruction = instruction;
    }

    public void display()
    {
        WriteLine($"{this.id}. {this.name}: {this.instruction}");
    }
}
