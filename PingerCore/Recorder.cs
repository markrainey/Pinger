namespace PingerCore;

public class Recorder
{
    private readonly string? _filename;
    private readonly List<string> _lines = [];
    private readonly bool _skip;

    public Recorder(string? filename)
    {
        if (string.IsNullOrEmpty(filename))
        {
            _skip = true;
            return;
        }
        try
        {
            _filename = filename;
            if (File.Exists(filename))
                _lines = File.ReadAllLines(filename).ToList();
        }
        catch (Exception)
        {
            _skip = true;
        }
        
    }

    public void Write(string line)
    {
        if (_skip)
            return;
        _lines.Add(line);
        File.WriteAllLines(_filename!, _lines);
    }
}