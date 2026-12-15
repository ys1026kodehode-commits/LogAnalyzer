<div align="center">

# 📋 Log Analyzer

**A small C# console app for reading, filtering, searching and summarizing log files.**

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Console%20App-239120?logo=csharp&logoColor=white)
![LINQ](https://img.shields.io/badge/LINQ-used-blue)
![Course](https://img.shields.io/badge/Kodehode-C%23%20Basic-orange)

[Features](#-features) ·
[Quick start](#-quick-start) ·
[Log format](#-log-file-format) ·
[Report](#-report-output) ·
[Structure](#-project-structure) ·
[Known limitations](#-known-limitations)

</div>

---

## 📖 Overview

Log Analyzer loads log entries from a plain-text file (`TestLog.log`), lets you browse them through an interactive menu, and can write a summary report to `LogReport.txt`.

```text
Please select an option:
1. View All Logs
2. Filter Logs
3. Search Messages
4. Generate Report
5. Clear Report Logs
6. Exit
```

## ✨ Features

| # | Menu option | What it does |
|:-:|---|---|
| 1 | **View All Logs** | Prints every loaded entry with its timestamp, log level and message. |
| 2 | **Filter Logs** | Asks for a log level and prints only entries of that level. Shows a message if nothing matches. |
| 3 | **Search Messages** | Asks for a keyword and prints entries whose message contains it. Shows a message if nothing matches. |
| 4 | **Generate Report** | Prints entry counts per log level to the console and saves a report file to `LogReport.txt`. |
| 5 | **Clear Report Logs** | Checks whether `LogReport.txt` is empty; if not, clears it. |
| 6 | **Exit** | Closes the application. |

Any other input prints `Invalid choice. Please try again.` and shows the menu again.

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
> Both files must exist: `TestLog.log` is needed by every option that loads logs, and `LogReport.txt` is needed by option 5 (it is not created automatically).

## 🧾 Log file format

The app reads `TestLog.log`, one entry per line:

```text
Timestamp|LogLevel|Message
```

Example (this is the bundled `TestLog.log`):

```text
2026-12-10 |INFO| Application started
2026-12-11 |WARNING| Memory usage is above 75%
2026-12-12 |ERROR| Database connection failed
2026-12-13 |INFO| User logged in
2026-12-14 |ERROR| File not found
2026-12-15 |DEBUG| Checking system status
2026-12-16 |WARNING| Disk space running low
```

Parsing rules:

- A line is split on the first two `|` characters, so the message itself may contain `|`.
- The timestamp is parsed with `DateTime.TryParse` (a date alone is fine, a time is optional).
- The log level is stored exactly as written; spaces around it are **not** trimmed.
- The message is stored as written, including any leading space.
- Lines that do not have three parts or have an unparsable timestamp are **silently skipped**.

## 📝 Report output

Choosing **Generate Report** produces two things.

**Console** — number of entries per log level, in order of first appearance in the file:

```text
Generating report...
Log Level Report:
Log Level: INFO, Count: 2
Log Level: WARNING, Count: 2
Log Level: ERROR, Count: 2
Log Level: DEBUG, Count: 1
Report saved to LogReport.txt
```

**`LogReport.txt`** — total count, generation date and time, then the ERROR, WARNING and DEBUG entries:

```text
LOG REPORT
Total logs: 7
Report generated: <current date and time>

Error Logs:
Timestamp: <timestamp>, Message:  Database connection failed
Timestamp: <timestamp>, Message:  File not found


Warning Logs:
Timestamp: <timestamp>, Message:  Memory usage is above 75%
Timestamp: <timestamp>, Message:  Disk space running low


Debug Logs:
Timestamp: <timestamp>, Message:  Checking system status
```

If a level has no entries, the file says `No error logs found.` / `No warning logs found.` / `No debug logs found.` instead. `INFO` entries are counted in the console summary and in the total, but are not listed in the file. Date formatting follows the machine's regional settings.

## 🗂 Project structure

```text
LogAnolyzer/
├── Program.cs          # Entry point and menu loop
├── LogEntry.cs         # Log entry model
├── LogManager.cs       # Loading, filtering, searching, reporting
├── TestLog.log         # Sample input log
├── LogReport.txt       # Generated report (empty by default)
├── LogAnolyzer.csproj  # Project file (net10.0)
└── README.md
```

`bin/` and `obj/` are created by the build and are not part of the source.

## 🧩 Classes

### `LogMainMenu` — `Program.cs`

Entry point (`Main`). Shows the menu in a loop, reads the user's choice and calls `LogManager`. For options 1–5 it calls `LoadLog()` first, then the matching method.

### `LogEntry` — `LogEntry.cs`

Model of a single entry.

| Property | Type |
|---|---|
| `Timestamp` | `DateTime` |
| `LogLevel` | `string` |
| `Message` | `string` |

Values are set through the constructor `LogEntry(DateTime, string, string)`.

### `LogManager` — `LogManager.cs`

Holds the entries in a private `List<LogEntry>` and does all file work.

| Method | Description |
|---|---|
| `LoadLog()` | Reads `TestLog.log` and adds valid lines to the list. |
| `ViewAllLogs()` | Prints all loaded entries. |
| `FilterLogs()` | Prompts for a log level and prints matching entries. |
| `SearchMessages()` | Prompts for a keyword and prints matching entries. |
| `GenerateReport()` | Prints per-level counts and writes `LogReport.txt`. |
| `ClearLogs()` | Empties `LogReport.txt`, or reports that it is already empty. |
| `IsEmptyLogReportFile()` | Returns `true` if `LogReport.txt` is empty or whitespace only. |

## 🛠 Technologies

- C# / .NET 10 (`net10.0`, nullable reference types enabled)
- Object-oriented programming
- LINQ (`Where`, `GroupBy`, `Select`)
- Collections (`List<T>`)
- File handling (`File.ReadAllLines`, `File.ReadAllText`, `File.WriteAllText`)

## ⚠️ Known limitations

- **Duplicate entries.** `LoadLog()` runs before every menu action and never clears the list, so entries pile up during one session. After using several options, *View*, *Search* and the report counts show repeated entries. Restart the app to reset.
- **Case-sensitive** filter and search.
- **Relative file paths** — the app has to be started from the project folder.
- **`LogReport.txt` must already exist** for option 5, otherwise the app crashes with a file-not-found error.
- **Silent skipping** of malformed lines.

## 🎓 Learning objectives

Developed as part of the Kodehode C# Basic course. Topics practiced:

- Classes, objects and encapsulation
- Working with collections
- Reading and writing text files
- Using LINQ for filtering, grouping and selecting data
- Methods and return values
- Handling user input in a console interface
