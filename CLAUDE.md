# NuclideViewer

MicroShield Nuclide Library Viewer — a .NET 8 WinForms application (VB.NET) for browsing and editing MicroShield binary nuclide library files.

## Project Structure

- `MainForm.Designer.vb` — UI layout, controls, column definitions
- `MainForm.vb` — Event handlers, business logic, export/import
- `NuclideDataReader.vb` — Binary file I/O (read/write), data structures (`NuclideRecord`, `EmissionRecord`, `BetaRecord`, `ProgenyRecord`), `LibraryConfig`
- `Program.vb` — Application entry point
- `NuclideViewer.vbproj` — Project file (targets `net8.0-windows`)
- `NuclideViewer.sln` — Solution file

## Supported Libraries

| Library  | Nuclide File    | Extension | Record Count |
|----------|-----------------|-----------|--------------|
| Grove    | Nuclides.rvb    | .rvb      | 497          |
| ICRP-38  | Isotopes.RIC    | .RIC      | 838          |
| ICRP-107 | Nuclides.107    | .107      | 1,252        |

Binary data files (`Nuclides.*`, `Alpha.*`, `Betas.*`, `Photons.*`, `Electron.*`, `Positron.*`, `Progeny.*`) must be in a parent directory of the exe. The app walks up from its exe location to find them.

## Binary Format

Each nuclide record is exactly **65 bytes** (field-by-field, no padding, matching VB6 random-access format):
- Name (String*8), AtomicWeight (Double), AtomicNumber (Int32), HalfLife (Double), Unit (String*1)
- Then 6 pairs of (Count As Int16, Pointer As Int32) for: Daughters, Alphas, Betas, Positrons, Electrons, Photons

Emission records: 16 bytes (Alpha/Photon/Electron/Positron), 24 bytes (Beta). Progeny uses the Alpha format with DaughterID as the first Double.

## Features Added

### Toolbar Actions
- **Export to CSV** — Saves filtered nuclide list as CSV via SaveFileDialog with column headers
- **View in Browser** — Generates styled HTML page for the selected nuclide with summary and emission tables, opens in default browser
- **Save Library As** — Writes all nuclides (full list, not filtered) to binary file using `NuclideDataReader.WriteAllNuclides`, producing exact 65-byte records
- **Undo / Redo** — Supports up to 10 cell edits across all grids; tracks old/new values, highlights edited cells yellow, clears on library change or sort

### Column Headers
- Abbreviated headers spelled out: Daughters, Alphas, Betas, Positrons, Electrons, Photons
- All column headers rendered in **bold**
- Column headers are **sortable** — click to sort ascending, click again for descending (sort glyph shown)
- Current column header highlighted in green to match row selection

### Danger Zone Edit Mode
- GroupBox with bold+italic title ("Danger Zone") in black text
- Checkbox ("Allow user to edit nuclide data") in red text
- Checkbox background turns yellow when checked
- When enabled: all columns in master grid become editable, all detail grids (energies, yields) become editable
- Edits to master grid sync back to the in-memory `_allNuclides` list (all 11 columns including counts)
- Edited cells are marked with yellow background; undo restores original color

### Selection and Clipboard
- Cell-select mode with multi-select enabled on all grids
- Full row highlighted in green when clicking any cell (current row)
- Ctrl+C copies selected cells to clipboard (with headers)
- Light green selection color (RGB 200,235,200) on all grids instead of default blue

### UI Polish
- Toolbar buttons have programmatically-drawn icons (CSV document, globe, floppy disk, undo/redo arrows) above text
- Form width set to 1200px on startup for comfortable column display
- Minimum size 800x500

## Build and Run

```bash
dotnet build
dotnet run
```

## Conventions

- VB.NET with .NET 8 WinForms
- Manual `InitializeComponent` in Designer.vb (no WinForms designer file generation)
- Helper methods `CreateTextColumn` and `ConfigureDetailGrid` for consistent grid setup
- `_suppressEvents` flag prevents cascading event handlers during programmatic changes
- `_suppressUndoTracking` flag prevents undo entries during undo/redo operations
- `_lastLoadedRow` guard prevents redundant emission data reloads
