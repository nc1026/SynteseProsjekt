public class Log
{
    public string Level {get; set;}
    public string Source {get; set;}
    public string Message {get; set;}

    public Log(string level, string source, string message)
    {
        Level = level;
        Source = source;
        Message = message;
    }
}