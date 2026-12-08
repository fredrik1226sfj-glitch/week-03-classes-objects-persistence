List<Artifact> artifacts = new List<Artifact>();

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.

artifacts.Add(new Artifact("Artifact1", "Earth", 3));
artifacts.Add(new Artifact("Artifact2", "Jupiter", 7));
artifacts.Add(new Artifact("Artifact3", "Mars", 5));
artifacts.Add(new Artifact("Artifact4", "Saturn", 8));
Console.WriteLine($"Initial search we found {artifacts.Count} artifacts");
artifacts.Add(new Artifact("Artifact5", "Sun", 4));
Console.WriteLine($"In total we have {artifacts.Count} artifacts after a more thorough search and they are:");
foreach (Artifact artifact in artifacts)
{
    Console.WriteLine($"Name: {artifact.Name} - Origin: {artifact.Origin} - Risk: {artifact.Risk}");
}