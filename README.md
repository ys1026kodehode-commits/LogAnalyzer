<div align="center">

# 📋 Log Analyzer

**A small C# console app for reading, filtering, searching and analyzing log files.**

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Console%20App-239120?logo=csharp&logoColor=white)
![LINQ](https://img.shields.io/badge/LINQ-used-blue)
![Course](https://img.shields.io/badge/Kodehode-C%23%20Basic-orange)

[Features](#-features) ·
[Quick start](#-quick-start) ·
[Testing menu](#-testing-menu) ·
[Log format](#-log-file-format) ·
[Report](#-report-output) ·
[Structure](#-project-structure) ·
[Known limitations](#-known-limitations)

</div>

---

## 📖 Overview

Log Analyzer loads log entries from a plain-text file (`TestLog.log`) once at startup, lets you browse and analyze them through an interactive menu, and can write a summary report to `LogReport.txt`. A built-in testing menu can generate random log data.

```text
Please select an option/If you are unsure or log file is empty, select 7 for Testing Menu:
1. View All Logs
2. Filter Logs
3. Search Messages
4. Popular Log Level
5. Report Menu
6. Testing Menu
7. Exit
```

## ✨ Features

| # | Menu option | What it does |
|:-:|---|---|
| 1 | **View All Logs** | Prints every loaded entry with its timestamp, log level and message. |
| 2 | **Filter Logs** | Asks for a log level and prints only entries of that level. Shows a message if nothing matches. |
| 3 | **Search Messages** | Asks for a keyword and prints entries whose message contains it. Shows a message if nothing matches. |
| 4 | **Popular Log Level** 🆕 | Prints the log level that occurs most often and how many times. |
| 5 | **Report Menu** | Opens a sub-menu for prints entry counts per log level to the console and saves a report to `LogReport.txt`/ Checks whether `LogReport.txt` is empty; if not, clears it. |
| 6 | **Testing Menu** 🆕 | Opens a sub-menu for generating random test logs (see [Testing menu](#-testing-menu)). |
| 7| **Exit** | Closes the application. |

Any other input prints `Invalid choice. Please try again.` and shows the menu again.

### Popular Log Level

Groups the loaded entries by log level and shows the one with the most entries:

```text
Most popular log level: WARNING with 5 occurrences.
```

If there are no entries it prints `No logs available to determine the most popular log level.`
If two levels have the same count, only the one that appears first in the file is shown; the tie is not reported.

### Details worth knowing

- **Filter** compares the level with exact text, so it is **case-sensitive** (`ERROR` works, `error` does not). The prompt suggests `INFO`, `WARNING`, `ERROR`; `DEBUG` and any other level that appears in the file work too.
- **Search** is also **case-sensitive** and matches anywhere inside the message.
- **Report** is split between two places (see [Report output](#-report-output)): per-level counts go to the console only, everything else goes to the file.
- The report file is **overwritten** on every run, not appended to.

## 🚀 Quick start

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio Code or any other C# editor (optional)

### Run

```bash
git clone https://github.com/ys1026kodehode-commits/LogAnolyzer.git
cd LogAnolyzer/LogAnolyzer
dotnet run
```

> [!IMPORTANT]
> `TestLog.log` and `LogReport.txt` are opened by **relative path**, so the app must be started from the project folder (the one containing `LogAnolyzer.csproj`). Running the compiled binary from `bin/Debug/net10.0/` will fail because the files are not there.
> `TestLog.log` must exist at startup. `LogReport.txt` is created by option 5 (Generate Report) and must exist before option 6 (Clear Report Logs) is used; the repository already contains an empty one.

## 🧪 Report menu

Option 5 opens a sub-menu for prints entry counts per log level to the console and saves a report to `LogReport.txt`/ Checks whether `LogReport.txt` is empty; if not, clears it.

```text
Report Menu:
1. Generate Report
2. Clear Report Logs
3. Back to Main Menu
```
## 📝 Report output

Choosing **Generate Report** produces two things.

**Console** — number of entries per log level, in order of first appearance in the file (example for the bundled `TestLog.log`):

```text
Generating report...
Log Level Report:
Log Level: WARNING, Count: 5
Log Level: INFO, Count: 1
Log Level: ERROR, Count: 3
Log Level: DEBUG, Count: 5
Report saved to LogReport.txt
```

**`LogReport.txt`** — total count, generation date and time, then the ERROR, WARNING and DEBUG entries (shortened example):

```text
LOG REPORT
Total logs: 14
Report generated: <current date and time>

Error Logs:
Timestamp: <timestamp>, Message: Random log message 4
Timestamp: <timestamp>, Message: Random log message 8
Timestamp: <timestamp>, Message: Random log message 10


Warning Logs:
Timestamp: <timestamp>, Message: Random log message 1
...


Debug Logs:
Timestamp: <timestamp>, Message: Random log message 6
...
```

If a level has no entries, the file says `No error logs found.` / `No warning logs found.` / `No debug logs found.` instead. `INFO` entries are counted in the console summary and in the total, but are not listed in the file. The per-level counts are not written to the file. Date formatting follows the machine's regional settings.


## 🧪 Testing menu

Option 6 opens a sub-menu meant for testing only:

```text
Testing Menu:
1. Generate Random Logs
2. Clear Test Log File
3. Back to Main Menu
```

| Option | What it does |
|---|---|
| **Generate Random Logs** | Asks for a number and **overwrites `TestLog.log`** with that many random entries. Each entry gets a random level (`INFO`, `WARNING`, `ERROR` or `DEBUG`), a random timestamp from roughly the last 7 days and the message `Random log message N`. A value that is not a number is rejected with a message. |
| **Clear Test Log File** | Empties `TestLog.log`. |
| **Back to Main Menu** | Returns to the main menu. |

> [!NOTE]
> The main menu loads `TestLog.log` only once, at startup. After generating or clearing logs in the testing menu, **restart the app** to work with the new data.

## 🧾 Log file format

The app reads `TestLog.log`, one entry per line:

```text
Timestamp|LogLevel|Message
```

Example (this is the format the random generator writes, and the bundled `TestLog.log` uses it):

```text
2026-12-11 19:57:21|WARNING|Random log message 1
2026-12-13 03:07:21|INFO|Random log message 2
2026-12-14 20:21:21|ERROR|Random log message 4
2026-12-08 17:31:21|DEBUG|Random log message 6
```

Parsing rules:

- A line is split on the first two `|` characters, so the message itself may contain `|`.
- The timestamp is parsed with `DateTime.TryParse` (a date alone is fine, a time is optional).
- The log level and the message are stored exactly as written; spaces are **not** trimmed.
- Lines that do not have three parts or have an unparsable timestamp are **silently skipped**.
- Entries are kept in file order; they are not sorted by time.


## 🗂 Project structure

```text
LogAnolyzer/                 # repository root
├── README.md
├── docs/
│   ├── planproj.md          # project plan / assignment checklist
│   └── reflection.md        # reflection on the development process and AI
└── LogAnolyzer/             # project folder (run dotnet from here)
    ├── Program.cs           # Entry point and main menu loop
    ├── LogEntry.cs          # Log entry model
    ├── LogManager.cs        # Loading, filtering, searching, reporting
    ├── LogTester.cs         # Testing menu and random log generator
    ├── TestLog.log          # Input log
    ├── ReportMenu.cs        # Report manager
    ├── LogReport.txt        # Generated report (empty by default)
    └── LogAnolyzer.csproj   # Project file (net10.0)
```

`bin/` and `obj/` inside the project folder are build output, not source.

## 🧩 Classes

### `LogMainMenu` — `Program.cs`

Entry point (`Main`). Creates a `LogManager` and a `LogTester`, calls `LoadLog()` once, then shows the menu in a loop, reads the user's choice and calls the matching method.

### `LogEntry` — `LogEntry.cs`

Model of a single entry. The properties are read-only; values are set once through the constructor `LogEntry(DateTime, string, string)`.

| Property | Type |
|---|---|
| `Timestamp` | `DateTime` |
| `LogLevel` | `string` |
| `Message` | `string` |

### `Report Menu` — `ReportMenu.cs`

| Method | Description |
|---|---|
| `ReportMenu1()`| Displays the Report Menu and handles user navigation through the available options.| 
| `GenerateReport()`| Groups logs by log level, calculates counts, and generates a report containing total logs, generation date, and detailed ERROR, WARNING, and DEBUG entries. Saves the report to LogReport.txt.| 
| `ClearReportLogs()`| Checks whether LogReport.txt is empty. If not, clears its contents.| 
| `IsEmptyLogReportFile()`| Reads LogReport.txt and returns true if the file is empty or contains only whitespace. Otherwise, returns false.| 

### `LogManager` — `LogManager.cs`

Holds the entries in a private `List<LogEntry>` and does the file work for the log and report files.

| Method | Description |
|---|---|
| `LoadLog()` | Clears the list, then reads `TestLog.log` and adds valid lines. |
| `ViewAllLogs()` | Prints all loaded entries. |
| `FilterLogs()` | Prompts for a log level and prints matching entries. |
| `SearchMessages()` | Prompts for a keyword and prints matching entries. |
| `mostpopularLogLevel()` | Prints the most frequent log level and its count. |
| `GenerateReport()` | Prints per-level counts and writes `LogReport.txt`. |
| `ClearLogs()` | Empties `LogReport.txt`, or reports that it is already empty. |
| `IsEmptyLogReportFile()` | Returns `true` if `LogReport.txt` is empty or whitespace only. |

### `LogTester` — `LogTester.cs`

Helper for testing only (the methods are marked that way in the code).

| Method | Description |
|---|---|
| `TestingMenu()` | Shows the testing sub-menu and handles input. |
| `RandomLogGenerator(int)` | Overwrites `TestLog.log` with the given number of random entries. |
| `ClearLogFile()` | Empties `TestLog.log`. |

## 🛠 Technologies

- C# / .NET 10 (`net10.0`, nullable reference types enabled)
- Object-oriented programming and encapsulation (private list, read-only entry properties)
- LINQ (`Where`, `GroupBy`, `Select`, `OrderByDescending`, `FirstOrDefault`, `Count`)
- Collections (`List<T>`)
- File handling (`File.ReadAllLines`, `File.ReadAllText`, `File.WriteAllText`, `StreamWriter`)
- `Random` for test data

## ⚠️ Known limitations

- **Logs are loaded once.** Changes to `TestLog.log` while the app is running, including those made from the testing menu, show up only after a restart.
- **Missing `TestLog.log`** at startup ends the app with an unhandled file-not-found error.
- **Missing `LogReport.txt`** makes option 6 end the app with an unhandled file-not-found error. Run option 5 first.
- **Case-sensitive** filter and search.
- **Ties** in *Popular Log Level* are not reported.
- **Random log generation overwrites** `TestLog.log` without asking, and entering `0` or a negative number leaves it empty.
- **Silent skipping** of malformed lines.

## 📚 Documentation

- [`docs/planproj.md`](docs/planproj.md) — project plan and assignment requirements
- [`docs/reflection.md`](docs/reflection.md) — reflection on the development process

## 🎓 Learning objectives

Developed as part of the Kodehode C# Basic course. Topics practiced:

- Classes, objects and encapsulation
- Working with collections
- Reading and writing text files
- Using LINQ for filtering, grouping and selecting data
- Methods and return values
- Handling user input in a console interface
