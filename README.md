# FileAnalyzer

FileAnalyzer is a .NET 10 console application that analyzes `.txt`, `.docx` and `.pdf` documents in a configured folder and reports word and punctuation statistics. The analysis logic lives in a separate class library (`FileAnalyzer.Core`) so it can be reused by other front ends, such as a WinForms application or a worker service.

## Features

- **Documents folder from configuration.** The folder is read from `appsettings.json`. If it does not exist, the application creates it and asks you to add documents.
- **Numbered menus.** Choose a file type, pick a document from a list that shows name, size and last modified date, and return to the menu after each analysis. Invalid input never crashes the application; you are asked again.
- **Supported formats.** `.txt`, `.docx` and `.pdf`. The extension menu is generated from the registered readers, so a new reader appears in the menu automatically.
- **Word analysis.**
  - Total and distinct word counts
  - Repeated words sorted from the most to the least frequent (ties in Turkish alphabetical order)
  - Case-insensitive with Turkish rules (`Kitap` = `kitap`, `IRMAK` → `ırmak`)
  - Suffixes after an apostrophe are removed (`Bursa'ya` → `bursa`)
  - Numbers and conjunctions (`ve`, `ile`, `ama`, `ancak`, ...) are excluded; the conjunction list is configurable
- **Punctuation analysis.** Each punctuation mark and how many times it occurs.
- **Batch summary.** "Analyze all" analyzes every listed document and shows a per-file table, totals and the top 10 words across all documents. Invalid files are skipped and reported without stopping the batch.
- **Export.** After a single-document analysis the result can be exported as **JSON** or **CSV**.
- **Error handling and logging.** Inaccessible folders, empty, corrupt or deleted files show a clear message and the user returns to the menu. Important operations and errors are written to daily log files with Serilog.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (or any editor with `.slnx` support), or the `dotnet` CLI
- Git

## Getting Started

```bash
git clone https://github.com/ahmetkamac16/FileAnalyzer.git
cd FileAnalyzer
```

**Visual Studio**

1. Open `FileAnalyzer.slnx`.
2. Set `FileAnalyzer.ConsoleApp` as the startup project.
3. Press `Ctrl+F5`.

**Command line**

```bash
dotnet build FileAnalyzer.slnx
dotnet run --project src/FileAnalyzer.ConsoleApp
```

On the first run the application creates `C:\FileAnalyzer\Documents`. Copy the documents you want to analyze into that folder and choose a file type from the menu.

## Configuration

All settings are in `appsettings.json`:

```json
{
  "FileAnalyzer": {
    "DocumentsFolder": "C:\\FileAnalyzer\\Documents",
    "ExportFolder": "C:\\FileAnalyzer\\Exports",
    "StopWords": [ "ve", "ile", "ama", "ancak", "..." ]
  }
}
```

| Setting | Description |
| --- | --- |
| `DocumentsFolder` | Folder that contains the documents to analyze. Created on startup if missing. Required. |
| `ExportFolder` | Folder where exported JSON and CSV files are written. Created on first export if missing. Required. |
| `StopWords` | Conjunctions excluded from word counts. Matching is case-insensitive. If the list is missing or empty, the built-in list is used. |

**Changing a setting**

- When running from source, edit `src/FileAnalyzer.ConsoleApp/appsettings.json`. It is copied next to the executable on build.
- When running the built executable, edit the `appsettings.json` file in the same folder as `FileAnalyzer.ConsoleApp.exe`.
- Use absolute paths and escape backslashes in JSON (`\\`).
- If a required setting is empty, the application stops with a configuration error. If a folder cannot be accessed (for example, a missing drive), an error message is shown and the details are written to the log.

## Usage

Sample run. `ornek.txt` contains `Elma, elma ve armut! 123`:

```text
Select the file type you want to analyze:
1) .docx
2) .pdf
3) .txt
4) All
0) Exit
Your choice: abc
Invalid input. Please enter a number between 0 and 4.
Your choice: 9
Invalid input. Please enter a number between 0 and 4.
Your choice: 3

1) bos.txt        0 KB  2026-12-09 18:16
2) mesaj.txt      1 KB  2026-12-09 18:15
3) ornek.txt      1 KB  2026-12-03 13:54
4) Analyze all
0) Back
Your choice: 3

----------------------------------------
File: C:\FileAnalyzer\Documents\ornek.txt
----------------------------------------

Word Summary (numbers and conjunctions excluded)
  Analyzed words: 3
  Distinct words: 2

Repeated Words
  elma                     2

Punctuation Marks
  '!'     1
  ','     1

Export the result:
1) CSV
2) JSON
0) Skip
Your choice: 2
Result exported: C:\FileAnalyzer\Exports\ornek_20261209_183026.json

Select the file type you want to analyze:
1) .docx
2) .pdf
3) .txt
4) All
0) Exit
Your choice: 3

1) bos.txt        0 KB  2026-12-09 18:16
2) mesaj.txt      1 KB  2026-12-09 18:15
3) ornek.txt      1 KB  2026-12-03 13:54
4) Analyze all
0) Back
Your choice: 1

Error: The file is empty or contains no readable text: C:\FileAnalyzer\Documents\bos.txt
```

- **Back (`0`)** in the document list returns to the file type menu.
- **Exit (`0`)** in the file type menu closes the application.
- **All** lists documents of every supported type.
- **Analyze all** appears when the list contains at least two documents.

### Batch summary

Choosing **All** and then **Analyze all** with five documents in the folder, one of them empty:

```text
----------------------------------------
Batch Summary
----------------------------------------

Documents
  File                Words  Distinct    Punct.
  deneme.pdf              3         2         2
  docxdeneme.docx         3         2         2
  mesaj.txt               6         6         3
  ornek.txt               3         2         2

Totals
  Analyzed documents: 4
  Skipped documents:  1
  Total words:        15
  Distinct words:     8
  Punctuation marks:  9

Top 10 Words (all documents)
  elma                     6
  armut                    3
  ben                      1
  c                        1
  console                  1
  geliştiriyorum           1
  merhaba                  1
  projesi                  1

Skipped Documents
  bos.txt: The file is empty or contains no readable text: C:\FileAnalyzer\Documents\bos.txt
```

## Export

Exported files are named `<document>_<yyyyMMdd_HHmmss>.<json|csv>` and written to `ExportFolder`.

**JSON**

```json
{
  "fileName": "ornek.txt",
  "filePath": "C:\\FileAnalyzer\\Documents\\ornek.txt",
  "analyzedAt": "2026-12-09T18:30:26.2534266+03:00",
  "totalWordCount": 3,
  "distinctWordCount": 2,
  "totalPunctuationCount": 2,
  "words": [
    { "word": "elma", "count": 2 },
    { "word": "armut", "count": 1 }
  ],
  "punctuation": [
    { "mark": "!", "count": 1 },
    { "mark": ",", "count": 1 }
  ]
}
```

**CSV**

A single table with comma separators, saved as UTF-8 with BOM. Values that contain a comma or a quote are quoted.

```text
Type,Item,Count
Summary,TotalWords,3
Summary,DistinctWords,2
Summary,TotalPunctuation,2
Word,elma,2
Word,armut,1
Punctuation,!,1
Punctuation,",",1
```

> **Excel with Turkish regional settings** expects `;` as the separator, so double-clicking the file may show everything in one column. Use **Data → From Text/CSV** and choose comma as the delimiter.

## Logging

Logs are written by Serilog to `Logs/log_yyyyMMdd.txt` next to the executable (for example, `src/FileAnalyzer.ConsoleApp/bin/Debug/net10.0/Logs/`). A new file is created each day.

```text
[2026-12-09 18:28:56] INFO - Application started.
[2026-12-09 18:29:59] INFO - File selected: ornek.txt
[2026-12-09 18:29:59] INFO - File analyzed successfully: ornek.txt (3 words, 2 distinct, 2 punctuation marks)
[2026-12-09 18:30:26] INFO - Result exported as JSON: C:\FileAnalyzer\Exports\ornek_20261209_183026.json
[2026-12-09 18:32:14] INFO - File selected: bos.txt
[2026-12-09 18:32:14] ERROR - Failed to analyze file: bos.txt
FileAnalyzer.Core.Exceptions.EmptyDocumentException: The file is empty or contains no readable text: C:\FileAnalyzer\Documents\bos.txt
   at FileAnalyzer.Core.Analysis.DocumentAnalysisService.Analyze(String filePath) in ...\DocumentAnalysisService.cs:line 36
   at FileAnalyzer.ConsoleApp.FileAnalyzerApp.AnalyzeDocument(DocumentInfo document) in ...\FileAnalyzerApp.cs:line 153
[2026-12-09 18:32:37] INFO - Batch analysis started for 5 documents
[2026-12-09 18:32:38] WARN - Skipped in batch analysis: bos.txt
...
[2026-12-09 18:32:38] INFO - Batch analysis completed: 4 analyzed, 1 skipped, 15 words
```

Levels used: `INFO` (operations), `WARN` (files skipped in a batch), `ERROR` (failed operations, with stack trace), `FATAL` (configuration or startup errors).

## Error Handling

| Situation | What the user sees |
| --- | --- |
| Documents folder missing | Folder is created; the user is asked to add documents |
| Documents folder inaccessible on startup | Error message and reason, details in the log; the application exits because no document can be listed. Fix the path in `appsettings.json` and restart. |
| Documents folder removed while running | Folder is recreated; if that fails, an error is shown and the user returns to the menu |
| No documents of the selected type | Information message; back to the menu |
| Invalid menu input | Warning; the question is asked again |
| File deleted after listing | `The file no longer exists` message; back to the menu |
| Empty file | `The file is empty or contains no readable text` message |
| Corrupt or unreadable file | `The file could not be read` message and the reason |
| Export failure | Error message; the analysis result is still shown |
| Missing required setting | Configuration error on startup |
| Unexpected error | Generic message, full details in the log; back to the menu |

## Architecture

```text
FileAnalyzer.slnx
├── src/FileAnalyzer.Core          Class library: readers, analysis, models, exceptions, services, exporters
├── src/FileAnalyzer.ConsoleApp    Console UI: host setup, menus, console reporting, logging setup
└── tests/FileAnalyzer.Core.Tests  xUnit tests for Core
```

`FileAnalyzer.Core` has no dependency on the console or any UI. It returns data and throws meaningful exceptions; the UI decides how to show them. Dependencies point in one direction only: `ConsoleApp → Core` and `Tests → Core`.

### Main components

| Component | Project | Responsibility |
| --- | --- | --- |
| `DocumentFolderService` | Core | Creates the documents folder and lists files by extension |
| `DocumentAnalysisService` | Core | Reads, validates, normalizes and analyzes one document |
| `BatchAnalysisService` | Core | Analyzes several documents, skips invalid ones and merges word counts |
| `TextAnalyzer`, `PunctuationAnalyzer` | Core | Word and punctuation analysis rules |
| `IFileReader`, `FileReaderFactory` | Core | Text extraction per file type, reader selection by extension |
| `IResultExporter` (`JsonResultExporter`, `CsvResultExporter`) | Core | Writes a single-document result to a JSON or CSV file |
| `AddFileAnalyzerCore()` | Core | Registers Core services; discovers readers and exporters automatically |
| `Program` | ConsoleApp | Builds the generic host: configuration, dependency injection, Serilog |
| `FileAnalyzerApp` | ConsoleApp | Menu loop, user flow and error handling |
| `ExtensionMenu`, `DocumentSelectionMenu`, `ExportMenu`, `ConsoleInput` | ConsoleApp | Menus and safe input |
| `ConsoleReporter`, `BatchSummaryReporter` | ConsoleApp | Console output |

### Extending

- **New file type** (for example `.csv` or `.xlsx`): add a class that implements `IFileReader` in `FileAnalyzer.Core/Readers`. It is registered automatically and appears in the file type menu. No other code changes are needed.
- **New export format:** add a class that implements `IResultExporter` in `FileAnalyzer.Core/Export`. It is registered automatically and appears in the export menu. The existing `JsonResultExporter` and `CsvResultExporter` work this way: neither the menu nor the application flow refers to a specific format.

## Testing

```bash
dotnet test FileAnalyzer.slnx
```

60 xUnit tests cover the analysis rules (casing, Turkish letters, apostrophes, conjunctions, numbers, sorting), punctuation counting, file readers (including generated `.docx` and `.pdf` files), reader selection, the folder service, the analysis and batch services with their error cases, JSON and CSV export, and dependency injection registration.

## Project Structure

```text
FileAnalyzer/
├── src/
│   ├── FileAnalyzer.Core/
│   │   ├── Analysis/              BatchAnalysisService, DocumentAnalysisService, TextAnalyzer, PunctuationAnalyzer, StopWords
│   │   ├── DependencyInjection/   ServiceCollectionExtensions
│   │   ├── Documents/             DocumentFolderService
│   │   ├── Exceptions/            FileAnalyzerException and derived exceptions
│   │   ├── Export/                IResultExporter, JsonResultExporter, CsvResultExporter
│   │   ├── Models/                AnalysisResult, BatchAnalysisResult, DocumentInfo, WordFrequency, ...
│   │   ├── Options/               FileAnalyzerOptions
│   │   └── Readers/               IFileReader, TxtFileReader, DocxFileReader, PdfFileReader, FileReaderFactory
│   └── FileAnalyzer.ConsoleApp/
│       ├── Logging/               LoggingSetup, LevelNameEnricher
│       ├── Reporting/             ConsoleReporter, BatchSummaryReporter
│       ├── UI/                    ConsoleInput, ExtensionMenu, DocumentSelectionMenu, ExportMenu
│       ├── FileAnalyzerApp.cs
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   └── FileAnalyzer.Core.Tests/
├── CLAUDE.md
├── Directory.Build.props
├── FileAnalyzer.slnx
└── README.md
```

## Technologies

| Technology | Usage |
| --- | --- |
| C# / .NET 10 | Console application and class library |
| Microsoft.Extensions.Hosting | Generic host, configuration (`appsettings.json`), options, dependency injection |
| Serilog (`Serilog.Extensions.Hosting`, `Serilog.Sinks.File`) | Daily log files |
| DocumentFormat.OpenXml | Text extraction from `.docx` |
| PdfPig | Text extraction from `.pdf` |
| System.Text.Json | JSON export |
| System.Text (`StringBuilder`, `UTF8Encoding`) | CSV export, written without an external library (UTF-8 with BOM) |
| xUnit | Unit tests |

## Known Limitations

- **Turkish casing for all words.** Words are lowercased with Turkish rules, so uppercase English words containing `I` use a dotless `ı` (for example, `API` → `apı`).
- **Hyphenated words are split.** `e-ticaret` is counted as `e` and `ticaret`.
- **Symbols are not part of words.** `C#` is counted as `c`, and `.NET` as `net`.
- **Only apostrophe suffixes are removed.** `kitap`, `kitabı` and `kitaplar` are counted separately.
- **Context-free stop words.** Words such as `ne`, `gerek` and `ister` are always excluded, even when they are not used as conjunctions. The list can be changed in `appsettings.json`.
- **Text encoding.** `.txt` files are read as UTF-8. Files saved in a legacy encoding such as Windows-1254 may show incorrect Turkish characters.
- **Scanned PDFs.** PDFs that contain only images have no text layer and are reported as empty.
- **Word headers and footers.** Only the main body of `.docx` files is analyzed.

## AI Assistance

This project was developed with the help of an AI assistant. The working rules and project guide for AI tools are in [`CLAUDE.md`](CLAUDE.md) and are kept up to date with the project.