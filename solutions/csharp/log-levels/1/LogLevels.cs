static class LogLine
{
    public static string Message(string logLine)
    {
        if(logLine.Contains("[ERROR]: ")) {
            string newString = logLine.Replace("[ERROR]:", "");
            return(newString.Trim());
        }
        else if(logLine.Contains("[WARNING]: ")) {
            string newString = logLine.Replace("[WARNING]: ", "");
            return(newString.Trim());
        }
        else if(logLine.Contains("[INFO]: ")) {
            string newString = logLine.Replace("[INFO]: ", "");
            return(newString.Trim());
        }
        else {
            return logLine.Trim();
        }
    }

    public static string LogLevel(string logLine)
    {
        if(logLine.Contains("[ERROR]: ")) {
            return("error");
        }
        else if(logLine.Contains("[WARNING]: ")) {
            return("warning");
        }
        else if(logLine.Contains("[INFO]: ")) {
            return("info");
        }
        else {
            return logLine.Trim();
        }
    }

    public static string Reformat(string logLine)
    {
        return $"{Message(logLine)} ({LogLevel(logLine)})" ;

        
        throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
    }
}
