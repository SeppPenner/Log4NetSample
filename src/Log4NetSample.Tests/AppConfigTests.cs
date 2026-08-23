// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AppConfigTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the App.config file of the sample.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Log4NetSample.Tests;

/// <summary>
/// A class to test the App.config file of the sample.
/// </summary>
[TestClass]
public class AppConfigTests
{
    /// <summary>
    /// The configuration element of the App.config file under test.
    /// </summary>
    private readonly XElement configuration = LoadConfiguration();

    /// <summary>
    /// Checks whether the configSections element is the first child of the configuration element. Everything in
    /// front of it, the startup element of the .NET Framework days for example, makes ConfigurationManager reject
    /// the whole file, and then the sample writes no log file at all.
    /// </summary>
    [TestMethod]
    public void ConfigSectionsIsTheFirstChildOfConfiguration()
    {
        var firstChild = this.configuration.Elements().First();

        Assert.AreEqual("configSections", firstChild.Name.LocalName);
    }

    /// <summary>
    /// Checks whether the startup element is gone. It only described the .NET Framework version to load and has no
    /// meaning for a .NET 5 or newer project.
    /// </summary>
    [TestMethod]
    public void ConfigurationHasNoStartupElement()
    {
        Assert.IsFalse(this.configuration.Descendants("startup").Any());
    }

    /// <summary>
    /// Checks whether the log4net section is registered with the section handler of log4net, because without that
    /// registration the section is unknown to ConfigurationManager.
    /// </summary>
    [TestMethod]
    public void ConfigurationRegistersTheLog4NetSectionHandler()
    {
        var section = this.configuration.Element("configSections")?.Element("section");

        Assert.IsNotNull(section);
        Assert.AreEqual("log4net", section.Attribute("name")?.Value);
        Assert.AreEqual("log4net.Config.Log4NetConfigurationSectionHandler, log4net", section.Attribute("type")?.Value);
    }

    /// <summary>
    /// Checks whether the one appender of the configuration is the rolling file appender with the settings the
    /// readme describes.
    /// </summary>
    [TestMethod]
    public void ConfigurationHasOneRollingFileAppender()
    {
        var appenders = this.GetLog4NetElement().Elements("appender").ToList();

        Assert.AreEqual(1, appenders.Count);
        Assert.AreEqual("RollingFileAppender", appenders[0].Attribute("name")?.Value);
        Assert.AreEqual("log4net.Appender.RollingFileAppender", appenders[0].Attribute("type")?.Value);
        Assert.AreEqual(TestDataProvider.LogFileName, GetValue(appenders[0], "file"));
        Assert.AreEqual("true", GetValue(appenders[0], "appendToFile"));
        Assert.AreEqual("Size", GetValue(appenders[0], "rollingStyle"));
        Assert.AreEqual("10", GetValue(appenders[0], "maxSizeRollBackups"));
        Assert.AreEqual("250MB", GetValue(appenders[0], "maximumFileSize"));
        Assert.AreEqual("true", GetValue(appenders[0], "staticLogFileName"));
    }

    /// <summary>
    /// Checks whether the layout of the appender is the pattern layout with the conversion pattern of the sample.
    /// </summary>
    [TestMethod]
    public void AppenderUsesThePatternLayoutOfTheSample()
    {
        var layout = this.GetLog4NetElement().Element("appender")?.Element("layout");

        Assert.IsNotNull(layout);
        Assert.AreEqual("log4net.Layout.PatternLayout", layout.Attribute("type")?.Value);
        Assert.AreEqual(TestDataProvider.ConversionPattern, GetValue(layout, "conversionPattern"));
    }

    /// <summary>
    /// Checks whether the root logger logs every level into the one appender.
    /// </summary>
    [TestMethod]
    public void RootLoggerLogsEveryLevelIntoTheAppender()
    {
        var root = this.GetLog4NetElement().Element("root");

        Assert.IsNotNull(root);
        Assert.AreEqual("ALL", GetValue(root, "level"));
        Assert.AreEqual("RollingFileAppender", root.Element("appender-ref")?.Attribute("ref")?.Value);
    }

    /// <summary>
    /// Loads the configuration element of the App.config file of the sample.
    /// </summary>
    /// <returns>The configuration element.</returns>
    private static XElement LoadConfiguration()
    {
        return XDocument.Load(TestDataProvider.ConfigFile).Root
            ?? throw new InvalidOperationException("The configuration file is empty.");
    }

    /// <summary>
    /// Gets the value attribute of the child element with the given name, the way log4net reads its settings.
    /// </summary>
    /// <param name="parent">The element to read the child element from.</param>
    /// <param name="name">The name of the child element.</param>
    /// <returns>The value attribute of the child element or null if there is no such element.</returns>
    private static string? GetValue(XElement parent, string name)
    {
        return parent.Element(name)?.Attribute("value")?.Value;
    }

    /// <summary>
    /// Gets the log4net element of the configuration.
    /// </summary>
    /// <returns>The log4net element.</returns>
    private XElement GetLog4NetElement()
    {
        return this.configuration.Element("log4net")
            ?? throw new InvalidOperationException("The configuration has no log4net element.");
    }
}
