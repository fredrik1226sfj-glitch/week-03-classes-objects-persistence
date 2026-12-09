public class Creature
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Energy { get; set; }

    public Creature(string name, string species, int energy)
    {
        Name = name;
        Species = species;
        Energy = energy;
    }

    // TODO: Det er valgfritt om konvertering/parsing legges her
    // eller i egne metoder/klasser.
    
    public string ToFileLine()
    {
        return $"{Name}|{Species}|{Energy}";
    }

    public static int? TryParse(string text)
    {
        if (int.TryParse(text, out int result))
        {
            return result;
        }
        return null;
    }
}
