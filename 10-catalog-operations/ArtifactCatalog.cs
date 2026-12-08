public class ArtifactCatalog
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        // TODO
        if (!artifacts.Contains(artifact))
        {
            artifacts.Add(artifact);
            Console.WriteLine($"Added: {artifact.Name}");
        }
        else
        {
            Console.WriteLine($"{artifact.Name} is already in the artifacts list.");
        }
    }

    public void PrintAll()
    {
        // TODO
        foreach (var artifact in artifacts)
        {
            Console.WriteLine(artifact.Name);
        }
    }

    public Artifact? FindByName(string name)
    {
        // TODO: Finn manuelt med løkke.
        foreach (Artifact artifact in artifacts)
        {
            if (artifact.Name == name)
            {
                return artifact;
            }
        }

        return null;
    }
}
