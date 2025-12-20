interface IFileReader
{
    List<string[]> Read(string path);
}

class CSVFileAdapter : IFileReader
{
    public List<string[]> Read(string path)
    {
        List<string[]> rows = new List<string[]>();

        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            string[] values = line.Split(',');
            rows.Add(values);
        }

        return rows;
    }
}
