using Serilog;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public class LoggerUtil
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
