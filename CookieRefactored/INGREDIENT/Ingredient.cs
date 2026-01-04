using CookieRefactored.INTERFACES;

namespace CookieRefactored.INGREDIENT;

public class Ingredient : IStringifiable//, IIdentifiable
{
    // public int Id { get; set; }
    public string Name { get; set; }
    public string Instruction{ get; set; }

    public override string ToString()
        => $"Name: {Name}, Instruction: {Instruction}";
    
}
