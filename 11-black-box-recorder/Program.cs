string path = "blackbox.txt";

// TODO: Hvis filen ikke finnes, skriv eksempeldata.
// TODO: Les så alle linjene og skriv dem ut.

List<String> lines = new List<string>
{
    "Example",
    "Text",
    "Here"
};

if (!File.Exists(path))
{
    File.WriteAllLines(path, lines);
}

Console.WriteLine(File.ReadAllLines(path));