// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ProgramTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="Program" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Log4NetSample.Tests;

/// <summary>
/// A class to test the <see cref="Program"/> class.
/// </summary>
[TestClass]
public class ProgramTests
{
    /// <summary>
    /// Checks whether the main method logs the info and the error line of the sample. The messages are collected
    /// with a <see cref="MemoryAppender"/> in the default repository, because under the test host the application
    /// configuration of the sample is not the one of the entry assembly.
    /// </summary>
    [TestMethod]
    public void MainLogsAnInfoAndAnErrorLine()
    {
        var appender = new MemoryAppender();
        BasicConfigurator.Configure(LogManager.GetRepository(typeof(Program).Assembly), appender);

        Program.Main();

        var events = appender.GetEvents();
        Assert.AreEqual(2, events.Length);
        Assert.AreEqual(TestDataProvider.LoggerName, events[0].LoggerName);
        Assert.AreEqual(Level.Info, events[0].Level);
        Assert.AreEqual(TestDataProvider.InfoMessage, events[0].RenderedMessage);
        Assert.AreEqual(TestDataProvider.LoggerName, events[1].LoggerName);
        Assert.AreEqual(Level.Error, events[1].Level);
        Assert.AreEqual(TestDataProvider.ErrorMessage, events[1].RenderedMessage);
    }
}
