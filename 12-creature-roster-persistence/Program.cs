string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

// TODO: Konverter objektene til linjer og skriv dem til fil.
// TODO: Les filen.
// TODO: Rekonstruer gyldige Creature-objekter i en ny liste.
// TODO: Skriv resultatet.

Console.WriteLine($"Creature list: {creatures.Count}");

List<String> linesToSave = new List<string>();
foreach (Creature creature in creatures)
{
    linesToSave.Add(creature.ToFileLine());
}

File.WriteAllLines(path, linesToSave);

Console.WriteLine($"Saved creatures: {creatures.Count}");

string[] lines = File.ReadAllLines(path);

List<Creature> reconstructedCreatures = new List<Creature>();
foreach (string line in lines)
{
    string[] parts = line.Split('|');
    string creatureName = parts[0];
    string creatureSpecies = parts[1];
    int? creatureEnergy = Creature.TryParse(parts[2]);

    if (creatureEnergy != null)
    {
        Creature creature = new Creature(creatureName, creatureSpecies, creatureEnergy.Value);
        reconstructedCreatures.Add(creature);
    }
    else continue;
}

Console.WriteLine($"Reconstructed creatures: {reconstructedCreatures.Count}");
foreach (Creature reconstructedCreature in reconstructedCreatures)
{
    Console.WriteLine(reconstructedCreature.ToFileLine());
}
