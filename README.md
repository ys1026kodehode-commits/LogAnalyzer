<div align="center">

# 📋 Log Analyzer

**A small C# console app for reading, filtering, searching and analyzing log files.**

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Console%20App-239120?logo=csharp&logoColor=white)
![LINQ](https://img.shields.io/badge/LINQ-used-blue)
![Course](https://img.shields.io/badge/Kodehode-C%23%20Basic-orange)

[Features](#-features) ·
[Quick start](#-quick-start) ·
[Statistics menu](#-statistics-menu) ·
[Report menu](#-report-menu) ·
[Testing menu](#-testing-menu) ·
[Log format](#-log-file-format) ·
[Structure](#-project-structure) ·
[Known limitations](#-known-limitations)

</div>

---

## 📖 Overview

Log Analyzer loads log entries from a plain-text file (`TestLog.log`) once at startup and lets you work with them through an interactive console menu: browse, filter by level, search by keyword, view statistics, and save a report to `LogReport.txt`. A built-in testing menu can generate random log data.

```text
-------------------- Log Analyzer -------------------
Please select an option/If you are unsure or log file is empty, select 7 for Testing Menu:
1. View All Logs
2. Filter Logs
3. Search Messages
4. Log Statistics
5. Report Menu
6. Testing Menu
7. Exit
```

> [!NOTE]
> The hint line in the program says "select 7 for Testing Menu", but the Testing Menu is option **6**; option 7 is Exit.

## ✨ Features

| # | Menu option | What it does |
|:-:|---|---|
| 1 | **View All Logs** | Prints every loaded entry with its timestamp, log level and message. |
| 2 | **Filter Logs** | Asks for a log level and prints only entries of that level. Shows a message if nothing matches. |
| 3 | **Search Messages** | Asks for a keyword and prints entries whose message contains it. Shows a message if nothing matches. |
| 4 | **Log Statistics** | Opens the [statistics sub-menu](#-statistics-menu): total count, counts per level, most popular level, percentages per level, latest timestamp. |
| 5 | **Report Menu** | Opens the [report sub-menu](#-report-menu): generate a report (console summary + `LogReport.txt`) or clear the report file. |
| 6 | **Testing Menu** | Opens the [testing sub-menu](#-testing-menu): generate random logs or clear `TestLog.log`. |
| 7 | **Exit** | Prints a goodbye message and closes the application. |

Any other input prints `Invalid choice. Please try again.` and shows the menu again. The same applies to every sub-menu.

### Output format of View / Filter / Search

All three print one line per entry:

```text
Timestamp: 12.12.2026 14:27:00, Log Level: DEBUG, Message: Random log message 1
```

Date formatting follows the machine's regional settings.

### Details worth knowing

- **Filter** compares the level with exact text, so it is **case-sensitive** (`ERROR` works, `error` does not). The prompt suggests `INFO`, `WARNING`, `ERROR`, `DEBUG`; any other level that appears in the file works too.
- **Search** is also **case-sensitive** and matches anywhere inside the message. An empty keyword matches every entry.
- When there is no match, Filter prints `No logs found for Log Level: <level>` and Search prints `No logs found containing the keyword: <keyword>`.
- Search prints the heading `Logs containing the keyword '<keyword>':` before the results; Filter prints the entries without a heading.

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
### ⚠️ How to use 

[Analyzer Demo](https://app.jottacloud.com/s/4999a765e3b3e4644b092f08a784cddb32f)

https://github.com/user-attachments/assets/898d20a4-a500-4049-89e0-a48d2aa29952





> [!IMPORTANT]
> `TestLog.log` and `LogReport.txt` are opened by **relative path**, so the app must be started from the project folder (the one containing `LogAnolyzer.csproj`). Running the compiled binary from `bin/Debug/net10.0/` will fail because the files are not there.
> `TestLog.log` must exist at startup. `LogReport.txt` must exist before **Clear Report Logs** is used (it is created by **Generate Report**; the repository already contains one).

## 📊 Statistics menu

Option 4 opens a sub-menu that calculates statistics over the loaded entries:

```text
Statistics Menu:
1. Total Logs
2. Log Level Counts
3. Most Popular Log Level
4. Log Level Percentages
5. Latest Log Timestamp
6. Back to Main Menu
```

| Option | What it prints | Example |
|---|---|---|
| **Total Logs** | Number of loaded entries. | `Total number of logs: 24` |
| **Log Level Counts** | Number of entries per level, in order of first appearance in the file. | `Log Level: WARNING, Count: 5` |
| **Most Popular Log Level** | The level with the most entries and its count. With no entries: `No logs available to determine the most popular log level.` | `Most popular log level: DEBUG with 12 occurrences.` |
| **Log Level Percentages** | Share of each level out of all entries, two decimals, in order of first appearance. | `Log Level: ERROR, Percentage: 4.17%` |
| **Latest Log Timestamp** | The newest timestamp among the entries (by time, not by position in the file). With no entries: `No logs available to determine the latest timestamp.` | `Latest log timestamp: 16.12.2026 04:56:00` |

If two levels have the same count, *Most Popular Log Level* shows only the one that appears first in the file; the tie is not reported.

## 🧪 Report menu

Option 5 opens a sub-menu for creating and clearing the report file:

```text
Report Menu:
1. Generate Report
2. Clear Report Logs
3. Back to Main Menu
```

| Option | What it does |
|---|---|
| **Generate Report** | Prints entry counts per log level to the console and **overwrites `LogReport.txt`** with the full report (see below). |
| **Clear Report Logs** | If `LogReport.txt` is empty or whitespace only, prints `Log file is already empty.`; otherwise empties it and prints `Log file cleared successfully.` |
| **Back to Main Menu** | Returns to the main menu. |

### 📝 Report output

**Console** — number of entries per log level, in order of first appearance in the file:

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
Total logs: 24
Report generated: <current date and time>

Error Logs:
Timestamp: <timestamp>, Message: Random log message 23


Warning Logs:
Timestamp: <timestamp>, Message: Random log message 3
...


Debug Logs:
Timestamp: <timestamp>, Message: Random log message 1
...
```

If a level has no entries, the file says `No error logs found.` / `No warning logs found.` / `No debug logs found.` instead. `INFO` entries are counted in the console summary and in the total, but are not listed in the file. The per-level counts are not written to the file.

## 🛠 Testing menu

Option 6 opens a sub-menu meant for testing only:

```text
Testing Menu:
1. Generate Random Logs
2. Clear Test Log File
3. Back to Main Menu
```

| Option | What it does |
|---|---|
| **Generate Random Logs** | Asks for a number and **overwrites `TestLog.log`** with that many random entries. Each entry gets a random level (`INFO`, `WARNING`, `ERROR` or `DEBUG`), a random timestamp from roughly the last 7 days and the message `Random log message N`. A value that is not a number is rejected with `Invalid input. Please enter a valid number.` |
| **Clear Test Log File** | Empties `TestLog.log`. |
| **Back to Main Menu** | Returns to the main menu. |

> [!NOTE]
> The log file is read only once, at startup. After generating or clearing logs in the testing menu, **restart the app** to work with the new data (the options in menus 1–5 keep using the entries loaded at startup).

## 🧾 Log file format

The app reads `TestLog.log`, one entry per line:

```text
Timestamp|LogLevel|Message
```

Example (this is the format the random generator writes, and the bundled `TestLog.log` uses it):

```text
2026-12-12 14:27:00|DEBUG|Random log message 1
2026-12-14 00:15:00|INFO|Random log message 2
2026-12-14 21:01:00|WARNING|Random log message 3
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
    ├── LogManager.cs        # Loading, viewing, filtering, searching
    ├── LogStat.cs           # Statistics menu and calculations
    ├── ReportMenu.cs        # Report menu, report generation and clearing
    ├── LogTester.cs         # Testing menu and random log generator
    ├── TestLog.log          # Input log
    ├── LogReport.txt        # Generated report
    └── LogAnolyzer.csproj   # Project file (net10.0)
```

`bin/` and `obj/` inside the project folder are build output, not source.

## 🧩 Classes

### `LogMainMenu` — `Program.cs`

Entry point (`Main`). Creates `LogManager`, `LogTester`, `ReportMenu` and `LogStat` (the last two receive the same list of entries that `LogManager` holds), calls `LoadLog()` once, then shows the main menu in a loop and calls the method matching the user's choice.

### `LogEntry` — `LogEntry.cs`

Model of a single entry. The properties are read-only; values are set once through the constructor `LogEntry(DateTime, string, string)`.

| Property | Type |
|---|---|
| `Timestamp` | `DateTime` |
| `LogLevel` | `string` |
| `Message` | `string` |

### `LogManager` — `LogManager.cs`

Holds the entries in a private `List<LogEntry>` and handles loading, viewing, filtering and searching.

| Method | Description |
|---|---|
| `GetLogs()` | Returns the list of entries (shared with `ReportMenu` and `LogStat`). |
| `LoadLog()` | Clears the list, then reads `TestLog.log` and adds valid lines. |
| `ViewAllLogs()` | Prints all loaded entries. |
| `FilterLogs()` | Prompts for a log level and prints matching entries. |
| `SearchMessages()` | Prompts for a keyword and prints matching entries. |
| `GenerateReport()`, `ClearReportLogs()`, `IsEmptyLogReportFile()` | Older copies of the report logic. They are **not called** from the menu any more; the active versions live in `ReportMenu`. |

### `LogStat` — `LogStat.cs`

Statistics over the shared list of entries.

| Method | Description |
|---|---|
| `StatisticMenu()` | Shows the statistics sub-menu and handles input. |
| `StatisticsTotalLogs()` | Prints the number of entries. |
| `StatisticsLogLevelCounts()` | Groups by level and prints the count of each. |
| `StatisticsMostPopularLogLevel()` | Prints the most frequent level and its count. |
| `StatisticsLogLevelPercentages()` | Prints each level's share of all entries (`F2`). |
| `StatisticsLatestLogTimestamp()` | Prints the newest timestamp. |

### `ReportMenu` — `ReportMenu.cs`

| Method | Description |
|---|---|
| `ReportMenu1()` | Shows the report sub-menu and handles input. |
| `GenerateReport()` | Prints counts per level and writes the report (total, date, ERROR/WARNING/DEBUG entries) to `LogReport.txt`. |
| `ClearReportLogs()` | Empties `LogReport.txt`, or reports that it is already empty. |
| `IsEmptyLogReportFile()` | Returns `true` if `LogReport.txt` is empty or whitespace only. |

### `LogTester` — `LogTester.cs`

Helper for testing only (the methods are marked that way in the code).

| Method | Description |
|---|---|
| `TestingMenu()` | Shows the testing sub-menu and handles input. |
| `RandomLogGenerator(int)` | Overwrites `TestLog.log` with the given number of random entries. |
| `ClearLogFile()` | Empties `TestLog.log`. |

## 🧰 Technologies

- C# / .NET 10 (`net10.0`, nullable reference types enabled)
- Object-oriented programming and encapsulation (private list, read-only entry properties)
- LINQ (`Where`, `GroupBy`, `Select`, `OrderByDescending`, `FirstOrDefault`, `Count`)
- Collections (`List<T>`)
- File handling (`File.ReadAllLines`, `File.ReadAllText`, `File.WriteAllText`, `StreamWriter`)
- `Random` for test data

## ⚠️ Known limitations

- **Logs are loaded once.** Changes to `TestLog.log` while the app is running, including those made from the testing menu, show up only after a restart.
- **Missing `TestLog.log`** at startup ends the app with an unhandled file-not-found error.
- **Missing `LogReport.txt`** makes *Clear Report Logs* end the app with an unhandled file-not-found error. Run *Generate Report* first.
- **Case-sensitive** filter and search.
- **Ties** in *Most Popular Log Level* are not reported.
- **Random log generation overwrites** `TestLog.log` without asking, and entering `0` or a negative number leaves it empty.
- **Silent skipping** of malformed lines.
- **The report lists only ERROR, WARNING and DEBUG** entries; INFO entries and other levels appear only in the counts.
- **The main-menu hint** mentions option 7 for the Testing Menu, but it is option 6.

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
