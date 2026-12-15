# Log Analyzer — C# Basic Project Plan

## 1. Project Goal

Create a C# console application that reads the `events.txt` file,
converts valid lines into objects, allows users to view and analyze log
entries, and saves a statistical report to `report.txt`.

Run the application with:

```bash
dotnet run
```

> Important: This plan is based on the official Kodehode assignment for
> option I — “Analyse av hendelseslogg” (Analyze Event Log). It takes
> priority over the original idea of an application that scans the `Logs`
> folder and displays file dates.

---

## 2. Input File Format

The application must read the text file `events.txt`.

Each valid line has the following format:

```text
LEVEL|SOURCE|MESSAGE
```

Example:

```text
INFO|Checkout|Application started
WARNING|Inventory|Only 3 products remaining
ERROR|Payments|Payment request failed
```

Field descriptions:

- `LEVEL` — the event level, for example `INFO`, `WARNING`, or `ERROR`.
- `SOURCE` — the source of the event.
- `MESSAGE` — a description of the event.

Each valid line must be converted into a separate object.

Invalid lines must either be skipped or reported. The application must
not crash because of an incorrectly formatted line.

---

## 3. Required Features

### 3.1. Reading the Log

- Open and read `events.txt`.
- Split each line using the `|` delimiter.
- Create an object for each valid entry.
- Store the objects in a collection.
- Skip invalid lines or track them separately.

### 3.2. Viewing and Searching Entries

The user must be able to:

- View all entries.
- Filter entries by level (`ERROR`, `WARNING`, `INFO`).
- Filter entries by source (`Checkout`, `Payments`, etc.).
- Search for text within messages.
- Sort entries alphabetically by source name.

### 3.3. Statistics

The application must display:

- The total number of entries.
- The number of `INFO` entries.
- The number of `WARNING` entries.
- The number of `ERROR` entries.
- Whether the log contains at least one `ERROR` entry.

### 3.4. Generating a Report

The application must write a report to `report.txt`.

The report must contain at least:

- The total number of entries.
- The number of `INFO` entries.
- The number of `WARNING` entries.
- The number of `ERROR` entries.
- Whether errors (`ERROR`) are present.

---

## 4. Architecture Requirements

### Program

The application's entry point.

Main responsibilities:

- Start the application.
- Display the menu.
- Get the user's selection.
- Call methods from other classes.

### LogEntry

A class representing a single log entry.

Each `LogEntry` object must contain the data from one line:

- Event level.
- Source.
- Message.

### LogManager

A class responsible for working with log entries.

Possible responsibilities:

- Store log entries.
- Add entries.
- Provide entries for viewing.
- Filter and search entries.
- Sort entries.
- Retrieve statistics.

### Additional Class — If Needed

A separate class for reading and writing files can be added if it helps
separate responsibilities.

For example:

- `LogFileHandler` — reads `events.txt` and writes `report.txt`.

These are possible class names and a suggested structure, not mandatory
requirements.

---

## 5. Mandatory Technical Requirements

### OOP and Classes

- At least two custom classes, in addition to `Program`.
- Each class must have clearly defined responsibilities.
- Methods should accept parameters and return values where necessary.
- At least one method must return information that another part of the
  program uses to make a decision.

### Encapsulation

At least one class must own a private, mutable collection.

For example, the list of log entries should be kept as the class's
private internal state.

Other parts of the program must not modify this collection directly.
Public class methods should be used to manage the data.

### Collections

At least one collection must be used:

- `List`
- `Array`
- `Dictionary`

The collection must store actual application data.

### File Handling

The application must implement:

- Reading a text file.
- Writing a text file.

File operations must be synchronous. A database is not required.

### LINQ

At least three operations from the following list must be used:

- `Where`
- `Select`
- `Any`
- `Count`
- `OrderBy`

At least one operation must use a lambda expression.

LINQ must be used to solve actual application tasks, such as filtering,
searching, counting, or sorting.

### User Input Validation

The application must handle invalid input correctly.

For example:

- The user enters a menu option that does not exist.
- The user enters text instead of a number.
- The user enters an invalid value for a filter.

The application must not crash because of common user input errors.

`int.TryParse` can be used to convert text into a number.

---

## 6. Suggested Application Menu

This is an example of a convenient menu structure. The assignment does
not require these exact names or this exact order.

### Main Menu

```text
LOG ANALYZER

1. View All Logs
2. Filter Logs
3. Search Messages
4. Sort Logs
5. Log Statistics
6. Generate Report
0. Exit
```

### Filter Logs

```text
1. Filter by Level
2. Filter by Source
0. Back
```

### Log Statistics

```text
Total entries: ...
INFO: ...
WARNING: ...
ERROR: ...
Contains errors: ...
```

---

## 7. Development Order

It is recommended to develop the project in stages, testing each stage
before moving on to the next one.

- [x] **Stage 1.** Create the console project.
- [x] **Stage 2.** Prepare the file and class structure.
- [x] **Stage 3.** Create the `LogEntry` class.
- [x] **Stage 4.** Create the `LogManager` class.
- [x] **Stage 5.** Prepare the test file `events.txt`.
- [x] **Stage 6.** Implement file reading.
- [x] **Stage 7.** Convert valid lines into objects.
- [x] **Stage 8.** Store objects in a collection.
- [x] **Stage 9.** Implement viewing all entries.
- [x] **Stage 10.** Implement filtering by level and source.
- [x] **Stage 11.** Implement searching within message text.
- [ ] **Stage 12.** Implement sorting by source.
- [ ] **Stage 13.** Implement statistics using LINQ.
- [x] **Stage 14.** Implement writing the report to `report.txt`.
- [x] **Stage 15.** Test handling of invalid input and incorrectly
      formatted lines.
- [x] **Stage 16.** Prepare the README and reflection.
- [x] **Stage 17.** Make meaningful Git commits and publish the
      repository on GitHub.

---

## 8. Submission Requirements

According to the assignment, the project must include:

- A public GitHub repository.
- `README.md` with a project description and instructions for running it.
- Several meaningful Git commits.
- A project planning sketch in the `docs` folder.
- `reflection.md` with reflections on the development process and the
  use of AI.

---

## 9. Additional Features

Additional features should only be implemented after completing the
mandatory requirements.

Possible extensions:

- Combining multiple filters.
- Counting the number of invalid lines.
- Allowing the user to choose the report file name.
- Creating separate reports for errors and warnings.

---

## 10. Completion Criteria

The basic version of the project is complete when the user can use the
console application to:

1. Load entries from `events.txt`.
2. View all valid entries.
3. Filter entries by level and source.
4. Search for text in messages.
5. Sort entries by source.
6. View the required statistics.
7. Generate `report.txt`.

Valid data must be processed correctly, and common input errors or
incorrectly formatted lines must not cause the application to crash.

---

## Source

Official Kodehode assignment — C# Basic, option I: “Analyse av
hendelseslogg” (the assignment text was provided by the user in the chat).

**Source assessment:** 5/5 — primary source for the project requirements.
