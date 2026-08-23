# Project rules for Claude

## What this is

Log4NetSample is a minimal example that shows how to configure [log4net](https://www.nuget.org/packages/log4net/)
from an XML configuration and write an info and an error line into a rolling log file `Errorlog.txt`.
The whole sample is one class with one method. The repository is a code example, it is **not**
published as a NuGet package: no `GeneratePackageOnBuild`, no push script, no installer. Consumers
copy the two relevant files or read them on GitHub.

One solution `src/Log4NetSample.sln` with exactly two projects:

- `src/Log4NetSample/Log4NetSample.csproj`, `OutputType` `Exe`, the sample itself.
- `src/Log4NetSample.Tests/Log4NetSample.Tests.csproj`, MSTest, added in version 1.0.10.0.

Layout inside `src/Log4NetSample`:

- `Program.cs`: the whole sample. A static class `Program` with a `private static readonly ILog Logger`
  built from `MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(Program)` and a `Main` that calls
  `XmlConfigurator.Configure()` and then logs one info and one error line.
- `App.config`: the log4net configuration, copied to the output as `Log4NetSample.dll.config`. A
  `RollingFileAppender` writing `Errorlog.txt`, rolling by size at 250MB with 10 backups,
  `staticLogFileName` true, a `PatternLayout` with the conversion pattern
  `%date [%thread] %-5level %logger [%property{NDC}] - %message%newline`, root level `ALL`.
- `GlobalUsings.cs`: all usings of the project.

Layout inside `src/Log4NetSample.Tests`:

- `AppConfigTests.cs`: the shipped `App.config` read as XML. The position of `<configSections>`, the
  absence of `<startup>`, the section handler registration, the appender and its settings, the layout
  and the root logger.
- `LoggingTests.cs`: the same configuration used for real. The two messages of the sample, the
  conversion pattern of a written line, a debug message passing the root level `ALL` and a second run
  appending instead of replacing.
- `ProgramTests.cs`: `Program.Main` checked with a `MemoryAppender`.
- `TestDataProvider.cs`: the file name of the configuration, the expected messages and the two helpers
  that create a test directory and configure an own log4net repository from the configuration.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation, badges plus a link to the changelog, note
the upper case name, sibling repositories call it `Readme.md`), `Changelog.md`, `License.txt` (MIT),
`.gitattributes` and `.gitignore`. `src/.editorconfig` holds the code style, `src/Log4NetSample.sln.DotSettings`
is a ReSharper user dictionary with the single word `H_00E4mmer`. There is no `Updating.md`, no
`HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/Log4NetSample.sln
```

```powershell
dotnet test src/Log4NetSample.sln
```

- Single target framework `net10.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  Nothing in the code is Windows specific.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. It is
  needed because a plain HTTP feed is configured globally on this machine. Fix warnings instead of
  extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a vulnerable transitive
  package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.10-1` for the first
  commit after tag `1.0.9`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. Several private feeds are configured globally on this machine. If one of
  them answers 404 for public packages, restore fails with `NU1301`. Then build with an explicit
  source: `dotnet build src/Log4NetSample.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/Log4NetSample.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 11 tests,
  they need no network and no fixture outside the repository. Each test of `LoggingTests` writes into
  its own directory below `Path.GetTempPath()` and deletes it afterwards, so a test run leaves the
  working tree untouched.
- Beyond the tests, a behaviour change is verified by running
  `src/Log4NetSample/bin/Release/net10.0/Log4NetSample.exe` and checking that `Errorlog.txt` appears
  next to it with both expected lines and that the run prints nothing to stderr. The tests cannot
  cover that last part, they configure log4net directly and never go through `ConfigurationManager`.
  Never claim a run happened without running it.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable IDE0065`
  block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). The sample itself is static, so the
  test project is the only place that shows it.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- No file in this repository has a byte order mark, and every file uses CRLF. Keep it that way when
  writing files with a script.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Three things have to hold together for the sample to log at all**, and up to version 1.0.9.0 none
  of them did. `Main` has to call `XmlConfigurator.Configure()`, because without that call, and
  without an `[assembly: XmlConfigurator]` attribute, the log4net repository stays unconfigured and
  every `Logger` call goes nowhere. `<configSections>` has to be the first child of `<configuration>`
  in `App.config`, otherwise `ConfigurationManager` refuses the whole file with
  `Only one <configSections> element allowed per config file and if present must be the first child of the root <configuration> element`
  and log4net prints that stack trace seven times to stderr. And the project has to stay `Exe`,
  because a `.dll.config` is only read as the application configuration when its assembly is the
  entry assembly. Change any one of the three and the sample silently stops writing its log file.
- **No `<startup><supportedRuntime/></startup>` block in `App.config`.** It was a leftover of the
  .NET Framework days, it means nothing for a .NET 5 or newer project, and it was what pushed
  `<configSections>` out of first position. Visual Studio does not put it back, editors that
  regenerate an `App.config` from a template might.
- **`Errorlog.txt` is written next to the binary** and `appendToFile` is `true`, so repeated runs
  keep appending to the same file instead of replacing it.
- **The test project links the `App.config` of the sample**, it does not own a copy. The link puts it
  into the output as `TestData\App.config`, out of the way of the app config detection of the SDK.
  A copy would pass the tests while the shipped file rots, that is the whole point of the link.
- **Every test that logs creates an own log4net repository** with a unique name and shuts it down
  afterwards. The default repository is global process state, and the `RollingFileAppender` holds a
  lock on its file, so tests that share either of them start failing in the order they happen to run.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`.gitattributes` sets `* text=auto`**, every other rule of the Visual Studio template below it is
  commented out. Any binary file added later needs its own rule.
- **`Changelog.md` has no entry for versions 1.0.2 and 1.0.3**, although the tags exist. Leave the
  gap alone, it is history.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.10.0 (2026-08-13)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.9`, `1.0.8`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.10.0`), the tag has three (`1.0.10`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.10-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
