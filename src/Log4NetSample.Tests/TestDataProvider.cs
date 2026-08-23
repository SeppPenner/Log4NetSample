// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Log4NetSample.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The configuration of the sample, copied to the output directory by the project file. The tests read the file
    /// of the sample project itself, a copy would not notice a change made there.
    /// </summary>
    public static readonly string ConfigFile = Path.Combine("TestData", "App.config");

    /// <summary>
    /// The name of the log file the sample writes.
    /// </summary>
    public const string LogFileName = "Errorlog.txt";

    /// <summary>
    /// The conversion pattern of the layout in the configuration.
    /// </summary>
    public const string ConversionPattern = "%date [%thread] %-5level %logger [%property{NDC}] - %message%newline";

    /// <summary>
    /// The name of the logger the sample uses. It is the full name of the <see cref="Program"/> type.
    /// </summary>
    public const string LoggerName = "Log4NetSample.Program";

    /// <summary>
    /// The info message the sample writes.
    /// </summary>
    public const string InfoMessage = "Application is working.";

    /// <summary>
    /// The error message the sample writes.
    /// </summary>
    public const string ErrorMessage = "New error.";

    /// <summary>
    /// Creates an own directory below <see cref="Path.GetTempPath"/> for a test, so that a test run leaves the
    /// working tree untouched.
    /// </summary>
    /// <returns>The path of the created directory.</returns>
    public static string CreateTestDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"Log4NetSampleTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    /// <summary>
    /// Loads the configuration of the sample and returns its log4net element with the file of the appender pointing
    /// at the given path.
    /// </summary>
    /// <param name="logFilePath">The path the appender shall write to.</param>
    /// <returns>The log4net element of the configuration.</returns>
    public static XmlElement GetConfigurationWithLogFile(string logFilePath)
    {
        var document = new XmlDocument();
        document.Load(ConfigFile);
        var fileElement = document.SelectSingleNode("/configuration/log4net/appender/file") as XmlElement
            ?? throw new InvalidOperationException("The configuration has no file element below the appender.");
        fileElement.SetAttribute("value", logFilePath);
        return document.SelectSingleNode("/configuration/log4net") as XmlElement
            ?? throw new InvalidOperationException("The configuration has no log4net element.");
    }

    /// <summary>
    /// Configures an own log4net repository from the configuration of the sample, so that a test does not touch the
    /// default repository and does not depend on the order of the tests.
    /// </summary>
    /// <param name="logFilePath">The path the appender shall write to.</param>
    /// <returns>The configured repository.</returns>
    public static ILoggerRepository ConfigureRepository(string logFilePath)
    {
        var repository = LogManager.CreateRepository($"TestRepository_{Guid.NewGuid():N}");
        XmlConfigurator.Configure(repository, GetConfigurationWithLogFile(logFilePath));
        return repository;
    }
}
