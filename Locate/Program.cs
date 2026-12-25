namespace Locate;
internal class Program
{
    static void Main(string[] args)
    {
        // Argument parsing.
        if (args.Length == 0) return;
        string root = Environment.CurrentDirectory;
        List<string> result = [];
        string[] patterns = args[0].Split(",");
        if (args.Length > 1)
        {
            if (Path.Exists(args[1])) root = args[1];
        }
        

        // Locate work.
        var options = new EnumerationOptions
        {
            // Skip links, I just don't like the explorer search.
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
        };
        foreach (var path in Directory.EnumerateFileSystemEntries(root, "*", options))
        {
            if (ContainsAll(patterns, path)) result.Add(path);
        }

        
        // Deliver results.
        foreach (var candidate in result)
        {
            Console.WriteLine(candidate);
        }
    }
    static bool ContainsAll(string[] patterns, string path)
    {
        foreach (var pattern in patterns)
            if (!Path.GetFileName(path).Contains(pattern))
                return false;
        return true;
    }
}
