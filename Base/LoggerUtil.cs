using Serilog;
using Serilog.Core;

namespace Base
{
    public static class LoggerUtil
    {
        public static Logger CreateLogger()
        {
            return new LoggerConfiguration()
                .ReadFrom.AppSettings()
                //.MinimumLevel.Information()
                //.WriteTo.File("../../Logs/log.txt",
                //rollOnFileSizeLimit: true,
                //buffered: true)
                .CreateLogger();
        }
        public static Logger GetLogger()
        {
            if (Log.Logger == null || Log.Logger.GetType() != typeof(Logger))
            {
                Log.Logger = CreateLogger();
            }
            return (Logger)Log.Logger;
        }
    }
}
