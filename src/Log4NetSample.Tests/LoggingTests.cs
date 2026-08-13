// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoggingTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test that the configuration of the sample really writes the log file it promises.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Log4NetSample.Tests;

/// <summary>
/// A class to test that the configuration of the sample really writes the log file it promises. Every test uses an
/// own log4net repository and an own directory below the temporary path, so that the tests neither influence each
/// other nor the working tree.
/// </summary>
[TestClass]
public class LoggingTests
{
    /// <summary>
    /// The directory of the current test.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    /// Creates the directory of the current test.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = TestDataProvider.CreateTestDirectory();
    }

    /// <summary>
    /// Deletes the directory of the current test.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    /// Checks whether the configuration of the sample writes the two messages of the sample into the log file.
    /// </summary>
    [TestMethod]
    public void ConfigurationWritesTheMessagesOfTheSampleIntoTheLogFile()
    {
        var lines = this.LogAndReadBack(logger =>
        {
            logger.Info(TestDataProvider.InfoMessage);
            logger.Error(TestDataProvider.ErrorMessage);
        });

        Assert.AreEqual(2, lines.Length);
        StringAssert.Contains(lines[0], $"INFO  {TestDataProvider.LoggerName} [(null)] - {TestDataProvider.InfoMessage}");
        StringAssert.Contains(lines[1], $"ERROR {TestDataProvider.LoggerName} [(null)] - {TestDataProvider.ErrorMessage}");
    }

    /// <summary>
    /// Checks whether the written lines follow the conversion pattern of the layout, date first, then the thread in
    /// brackets, then the level padded to five characters, then the logger, then the nested diagnostic context.
    /// </summary>
    [TestMethod]
    public void WrittenLinesFollowTheConversionPattern()
    {
        var lines = this.LogAndReadBack(logger => logger.Info(TestDataProvider.InfoMessage));

        Assert.AreEqual(1, lines.Length);
        Assert.IsTrue(
            Regex.IsMatch(lines[0], @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2},\d{3} \[\d+\] INFO  Log4NetSample\.Program \[\(null\)\] - Application is working\.$"),
            $"The line does not follow the conversion pattern: {lines[0]}");
    }

    /// <summary>
    /// Checks whether the root level ALL lets a debug message pass, which is the lowest level of the sample.
    /// </summary>
    [TestMethod]
    public void RootLevelAllLetsADebugMessagePass()
    {
        var lines = this.LogAndReadBack(logger => logger.Debug("Debug message."));

        Assert.AreEqual(1, lines.Length);
        StringAssert.Contains(lines[0], "DEBUG");
    }

    /// <summary>
    /// Checks whether a second run appends to the existing log file instead of replacing it, which is what
    /// appendToFile is set for.
    /// </summary>
    [TestMethod]
    public void SecondRunAppendsToTheExistingLogFile()
    {
        this.LogAndReadBack(logger => logger.Info("First run."));
        var lines = this.LogAndReadBack(logger => logger.Info("Second run."));

        Assert.AreEqual(2, lines.Length);
        StringAssert.Contains(lines[0], "First run.");
        StringAssert.Contains(lines[1], "Second run.");
    }

    /// <summary>
    /// Configures an own repository from the configuration of the sample, runs the given logging and returns the
    /// lines of the written log file.
    /// </summary>
    /// <param name="log">The logging to run.</param>
    /// <returns>The lines of the log file.</returns>
    private string[] LogAndReadBack(Action<ILog> log)
    {
        var logFilePath = Path.Combine(this.testDirectory, TestDataProvider.LogFileName);
        var repository = TestDataProvider.ConfigureRepository(logFilePath);

        try
        {
            log(LogManager.GetLogger(repository.Name, TestDataProvider.LoggerName));
        }
        finally
        {
            // Closes the appender and releases the lock on the log file, otherwise the next run of the helper
            // cannot open it and the cleanup cannot delete the directory.
            repository.Shutdown();
        }

        Assert.IsTrue(File.Exists(logFilePath), $"No log file was written to {logFilePath}.");
        return File.ReadAllLines(logFilePath);
    }
}
