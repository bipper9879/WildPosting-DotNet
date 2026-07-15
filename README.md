# WildPosting-DotNet

A C# / .NET 8 port of the PowerShell WildPosting photo-sorting toolkit.

> ⚠️ **Status: Scaffold only — core logic not yet implemented.**
> The working production version lives in the
> [WildPosting](https://github.com/bipper9879/WildPosting) repo (PowerShell + Python).
> This repo is the planned .NET port for future Linux/Azure/cross-platform hosting.

---

## Local machine paths (bipper9879)

| Purpose | Path |
|---|---|
| Repo clone | `C:\Users\bippe\OneDrive\Workspace\Projects\WildPosting-DotNet` |
| Working production version | `C:\Users\bippe\OneDrive\Workspace\Projects\WildPosting` |
| Posters root | `C:\Users\bippe\OneDrive\Documents\posters` |

---

## Why this exists

The PowerShell version (`WildPosting`) works but is **Windows-only** because it
uses Excel COM automation. The goal of this port is:

- run on **Linux / Azure** without Excel installed
- use `ClosedXML` for workbook read/write instead of Excel COM
- use `MetadataExtractor` for EXIF GPS instead of `System.Drawing`
- expose core logic as a service/API for future SharePoint/Power Automate integration

---

## Current status

**Shell complete — all core classes stubbed, no logic implemented yet.**

All 5 core classes throw `NotImplementedException`. The UI is a placeholder.
`dotnet build` succeeds with zero errors.

| Class | Status |
|---|---|
| `GpsExifReader` | Stub only |
| `DistanceCalculator` | Stub only |
| `AnchorLoader` | Stub only |
| `PhotoSorter` | Stub only |
| `ExcelWorkbookHandler` | Stub only |
| `Logger` | Implemented |
| `MainWindow` UI | Placeholder dialog |

---

## Architecture

### WildPosting.Core (Class Library)

Core business logic with no UI dependency:

- **GpsExifReader**: Extracts GPS coordinates and timestamps from JPEG EXIF data.
- **DistanceCalculator**: Haversine-based distance calculations (all in feet).
- **AnchorLoader**: Loads GPS anchors from Master folders, applies per-street `.radius` overrides.
- **PhotoSorter**: Main matching engine—GPS distance matching + timestamp cluster fallback.
- **ExcelWorkbookHandler**: Read/write Excel workbooks (filter rows, create dated sheets, add Street View links).
- **Logger**: Mimic PowerShell log format for diagnostics.

### WildPosting.Desktop (WPF Application)

User interface:

- **MainWindow**: City code input, date picker, 4-stage progress bar (Filter Rows → Write Sheet → Load Anchors → Sort Photos).
- Status messages and log viewer (placeholder for future).

## Project Structure

```
WildPosting-DotNet/
├── WildPosting.Core/
│   ├── GpsExifReader.cs
│   ├── DistanceCalculator.cs
│   ├── AnchorLoader.cs
│   ├── PhotoSorter.cs
│   ├── ExcelWorkbookHandler.cs
│   ├── Logger.cs
│   └── WildPosting.Core.csproj
├── WildPosting.Desktop/
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   └── WildPosting.Desktop.csproj
├── WildPosting-DotNet.sln
├── .gitignore
└── README.md
```

## Build & Run

### Prerequisites

- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download))
- Visual Studio 2022 or VS Code with C# extension

### Build

```bash
cd WildPosting-DotNet
dotnet build
```

### Run

```bash
dotnet run --project WildPosting.Desktop
```

Or open `WildPosting-DotNet.sln` in Visual Studio and press F5.

## NuGet Dependencies

- **MetadataExtractor** (2.8.1): EXIF GPS extraction
- **ClosedXML** (0.102.2): Excel XLSX read/write

Install via:

```bash
dotnet restore
```

## Current Status

**MVP Phase**: Shell complete, core logic stubs in place.

### Next Steps

1. **Port GpsExifReader** — Implement EXIF GPS extraction using MetadataExtractor.
2. **Port DistanceCalculator** — Haversine formula in C#.
3. **Port PhotoSorter** — Main matching algorithm.
4. **Wire up UI** — Connect MainWindow to core pipeline; show real progress.
5. **Excel Integration** — Implement workbook filtering + dated sheet generation.
6. **Testing** — Unit tests for distance calc, matching logic, edge cases.

## References

- Original PowerShell working notes: [Poster_Scripts_Working_Notes.md](../WildPosting/docs/Poster_Scripts_Working_Notes.md)
- Session notes: [_session_notes.md](../WildPosting/docs/_session_notes.md)

## License

Same as WildPosting (original repo).
