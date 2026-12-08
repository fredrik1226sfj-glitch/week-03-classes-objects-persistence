class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");

        // TODO: Kall også din tredje overload.
        PrintTransmission(DateTime.Now, "Foreign Ship", "Requesting docking");
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }

    // TODO: Lag tredje overload.

    static void PrintTransmission(DateTime dateTime, string sender, string message)
    {
        Console.WriteLine($"[{dateTime}][{sender}]: {message}");
    }
}