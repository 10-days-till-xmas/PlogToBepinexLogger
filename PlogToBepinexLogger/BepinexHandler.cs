using System;
using BepInEx.Logging;
using plog.Handlers;
using plog.Models;
using Logger = plog.Logger;

namespace PlogToBepinexLogger.Patchers;

public sealed class BepinexHandler(ManualLogSource logger) : ILogHandler
{

    public Log HandleRecord(Logger source, Log log)
    {
        var message = log.Message;
        switch (log.Level)
        {
            case Level.Debug:
                logger.LogDebug(message);
                break;
            case Level.Info:
                logger.LogInfo(message);
                break;
            case Level.Warning:
                logger.LogWarning(message);
                break;
            case Level.Error:
                logger.LogError(message);
                break;
            case Level.Exception:
                logger.LogFatal(message);
                break;
            case Level.Off:
                logger.Log(LogLevel.None, message);
                break;
            case Level.Fine:
                logger.LogDebug("Level.Fine: " + message);
                break;
            case Level.CommandLine:
                logger.LogDebug("Level.CommandLine: " + message);
                break;
            case Level.Config:
                logger.LogDebug("Level.Config: " + message);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        return log;
    }
}