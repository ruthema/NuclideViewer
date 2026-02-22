Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Public Class MainForm

        Private _configs As LibraryConfig()
        Private _currentConfig As LibraryConfig
        Private _allNuclides As List(Of NuclideRecord)
        Private _filteredNuclides As List(Of NuclideRecord)
        Private _libraryBasePath As String
        Private _suppressEvents As Boolean
        Private _lastLoadedRow As Integer = -1
        Private _sortColumnIndex As Integer = -1
        Private _sortAscending As Boolean = True

        ' --- Undo/Redo ---
        Private Class UndoEntry
            Public Grid As DataGridView
            Public RowIndex As Integer
            Public ColumnIndex As Integer
            Public OldValue As Object
            Public NewValue As Object
        End Class

        Private _undoStack As New List(Of UndoEntry)
        Private _redoStack As New List(Of UndoEntry)
        Private _cellOldValue As Object
        Private _suppressUndoTracking As Boolean

        ' --- Half-life unit display mapping ---
        Private Shared ReadOnly HalfLifeUnits As New Dictionary(Of String, String) From {
            {"s", "sec"},
            {"m", "min"},
            {"h", "hrs"},
            {"d", "days"},
            {"y", "yrs"}
        }

        Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Create toolbar button icons
            CreateToolStripIcons()
            UpdateUndoRedoButtons()

            ' Resolve path to Library folder (parent of NuclideViewer project)
            _libraryBasePath = ResolveLibraryPath()

            If _libraryBasePath Is Nothing Then
                MessageBox.Show("Cannot find library data files. Please place this application in the Library folder.",
                                "MicroShield Nuclide Library Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()
                Return
            End If

            _configs = LibraryConfig.GetAllConfigs(_libraryBasePath)

            ' Default to ICRP-107 (index 2)
            _suppressEvents = True
            radICRP107.Checked = True
            _suppressEvents = False

            LoadLibrary(2)
        End Sub

        Private Sub CreateToolStripIcons()
            tsbExportCsv.Image = CreateIconBitmap(
                Sub(g, r)
                    ' Document with lines (CSV)
                    g.FillRectangle(Brushes.White, 1, 0, 12, 15)
                    g.DrawRectangle(Pens.DarkGreen, 1, 0, 12, 15)
                    Using p As New Pen(Color.FromArgb(0, 128, 0), 1)
                        g.DrawLine(p, 4, 4, 10, 4)
                        g.DrawLine(p, 4, 7, 10, 7)
                        g.DrawLine(p, 4, 10, 10, 10)
                    End Using
                End Sub)

            tsbExportHtml.Image = CreateIconBitmap(
                Sub(g, r)
                    ' Globe (browser)
                    Using p As New Pen(Color.FromArgb(0, 90, 180), 1.5F)
                        g.DrawEllipse(p, 1, 1, 13, 13)
                        g.DrawLine(p, 8, 1, 8, 14)
                        g.DrawLine(p, 1, 8, 14, 8)
                        g.DrawArc(p, 3, 1, 6, 13, 270, 180)
                    End Using
                End Sub)

            tsbSaveLibrary.Image = CreateIconBitmap(
                Sub(g, r)
                    ' Floppy disk
                    Using br As New SolidBrush(Color.FromArgb(80, 80, 160))
                        g.FillRectangle(br, 1, 1, 14, 14)
                    End Using
                    g.FillRectangle(Brushes.White, 3, 1, 8, 5)
                    g.FillRectangle(Brushes.LightGray, 3, 9, 10, 6)
                    g.DrawRectangle(Pens.DarkSlateBlue, 1, 1, 14, 14)
                End Sub)

            tsbUndo.Image = CreateIconBitmap(
                Sub(g, r)
                    ' Curved arrow left (undo)
                    Using p As New Pen(Color.FromArgb(70, 70, 70), 2.0F)
                        g.DrawArc(p, 3, 3, 10, 10, 180, 220)
                    End Using
                    ' Arrowhead
                    g.FillPolygon(Brushes.DimGray, {
                        New Point(3, 3), New Point(7, 1), New Point(6, 6)
                    })
                End Sub)

            tsbRedo.Image = CreateIconBitmap(
                Sub(g, r)
                    ' Curved arrow right (redo)
                    Using p As New Pen(Color.FromArgb(70, 70, 70), 2.0F)
                        g.DrawArc(p, 3, 3, 10, 10, 180, -220)
                    End Using
                    ' Arrowhead
                    g.FillPolygon(Brushes.DimGray, {
                        New Point(13, 3), New Point(9, 1), New Point(10, 6)
                    })
                End Sub)
        End Sub

        Private Shared Function CreateIconBitmap(draw As Action(Of Graphics, Rectangle)) As Bitmap
            Dim bmp As New Bitmap(16, 16)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                draw(g, New Rectangle(0, 0, 16, 16))
            End Using
            Return bmp
        End Function

        ''' <summary>
        ''' Resolves the Library folder path by searching upward from the exe location.
        ''' </summary>
        Private Function ResolveLibraryPath() As String
            ' Try the project's parent directory first (for dotnet run)
            Dim exeDir As String = AppContext.BaseDirectory
            Dim candidate As String = exeDir

            ' Walk up looking for a directory containing Nuclides.107
            For i As Integer = 0 To 7
                If File.Exists(Path.Combine(candidate, "Nuclides.107")) Then
                    Return candidate
                End If
                Dim parent As String = Path.GetDirectoryName(candidate)
                If parent Is Nothing OrElse parent = candidate Then Exit For
                candidate = parent
            Next

            Return Nothing
        End Function

        ''' <summary>
        ''' Loads nuclides for the given library index (0=Grove, 1=ICRP-38, 2=ICRP-107).
        ''' </summary>
        Private Sub LoadLibrary(libraryIndex As Integer)
            _currentConfig = _configs(libraryIndex)
            _allNuclides = NuclideDataReader.ReadAllNuclides(_currentConfig)
            _lastLoadedRow = -1

            ' Clear undo/redo on library change
            _undoStack.Clear()
            _redoStack.Clear()
            UpdateUndoRedoButtons()

            ' Rebuild element filter
            RebuildElementFilter()

            ' Apply current filters
            ApplyFilters()

            ' Clear emission tabs
            ClearEmissionTabs()

            ' Update status
            lblStatusLibrary.Text = "Library: " & _currentConfig.Name
            lblStatusSelected.Text = "No selection"
            lblStatusDetail.Text = ""
        End Sub

        ''' <summary>
        ''' Rebuilds the element ComboBox from the currently loaded nuclides.
        ''' </summary>
        Private Sub RebuildElementFilter()
            _suppressEvents = True

            cboElement.Items.Clear()
            cboElement.Items.Add("All")

            ' Get distinct elements sorted by atomic number
            Dim elements = _allNuclides.
                Select(Function(n) New With {n.AtomicNumber, .Element = GetElementSymbol(n.NuclideName)}).
                Distinct().
                OrderBy(Function(e) e.AtomicNumber).
                Select(Function(e) e.Element).
                Distinct()

            For Each elem In elements
                cboElement.Items.Add(elem)
            Next

            cboElement.SelectedIndex = 0

            _suppressEvents = False
        End Sub

        ''' <summary>
        ''' Extracts the element symbol from a nuclide name like "Co-60" -> "Co".
        ''' </summary>
        Private Shared Function GetElementSymbol(nuclideName As String) As String
            Dim dashPos As Integer = nuclideName.IndexOf("-"c)
            If dashPos > 0 Then
                Return nuclideName.Substring(0, dashPos)
            End If
            Return nuclideName
        End Function

        ''' <summary>
        ''' Applies search text and element filter to the nuclide grid.
        ''' </summary>
        Private Sub ApplyFilters()
            Dim searchText As String = txtSearch.Text.Trim().ToUpperInvariant()
            Dim elementFilter As String = If(cboElement.SelectedIndex > 0, CStr(cboElement.SelectedItem), Nothing)

            _filteredNuclides = _allNuclides.Where(Function(n)
                Dim passSearch = String.IsNullOrEmpty(searchText) OrElse
                                 n.NuclideName.ToUpperInvariant().Contains(searchText)
                Dim passElement = elementFilter Is Nothing OrElse
                                  GetElementSymbol(n.NuclideName).Equals(elementFilter, StringComparison.OrdinalIgnoreCase)
                Return passSearch AndAlso passElement
            End Function).ToList()

            _lastLoadedRow = -1
            PopulateNuclideGrid()

            lblCount.Text = $"{_filteredNuclides.Count} nuclides"
        End Sub

        ''' <summary>
        ''' Populates the master nuclide grid.
        ''' </summary>
        Private Sub PopulateNuclideGrid()
            dgvNuclides.Rows.Clear()

            For Each nuc In _filteredNuclides
                Dim unitDisplay As String = ""
                If HalfLifeUnits.ContainsKey(nuc.HalfLifeUnit) Then
                    unitDisplay = HalfLifeUnits(nuc.HalfLifeUnit)
                Else
                    unitDisplay = nuc.HalfLifeUnit
                End If

                dgvNuclides.Rows.Add(
                    nuc.NuclideName,
                    nuc.AtomicWeight,
                    nuc.AtomicNumber,
                    nuc.HalfLife,
                    unitDisplay,
                    nuc.Daughters,
                    nuc.Alphas,
                    nuc.Betas,
                    nuc.Positrons,
                    nuc.Electrons,
                    nuc.Photons
                )
            Next
        End Sub

        ''' <summary>
        ''' Clears all emission detail grids.
        ''' </summary>
        Private Sub ClearEmissionTabs()
            dgvAlphas.Rows.Clear()
            dgvBetas.Rows.Clear()
            dgvPhotons.Rows.Clear()
            dgvElectrons.Rows.Clear()
            dgvPositrons.Rows.Clear()
            dgvProgeny.Rows.Clear()
        End Sub

        ' --- Event handlers ---

        Private Sub radGrove_CheckedChanged(sender As Object, e As EventArgs) Handles radGrove.CheckedChanged
            If Not _suppressEvents AndAlso radGrove.Checked Then
                LoadLibrary(0)
            End If
        End Sub

        Private Sub radICRP38_CheckedChanged(sender As Object, e As EventArgs) Handles radICRP38.CheckedChanged
            If Not _suppressEvents AndAlso radICRP38.Checked Then
                LoadLibrary(1)
            End If
        End Sub

        Private Sub radICRP107_CheckedChanged(sender As Object, e As EventArgs) Handles radICRP107.CheckedChanged
            If Not _suppressEvents AndAlso radICRP107.Checked Then
                LoadLibrary(2)
            End If
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If Not _suppressEvents Then
                ApplyFilters()
            End If
        End Sub

        Private Sub cboElement_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboElement.SelectedIndexChanged
            If Not _suppressEvents Then
                ApplyFilters()
            End If
        End Sub

        Private Sub dgvNuclides_SelectionChanged(sender As Object, e As EventArgs) Handles dgvNuclides.SelectionChanged
            If dgvNuclides.CurrentCell Is Nothing OrElse _filteredNuclides Is Nothing Then
                Return
            End If

            Dim rowIndex As Integer = dgvNuclides.CurrentCell.RowIndex
            If rowIndex < 0 OrElse rowIndex >= _filteredNuclides.Count Then
                Return
            End If

            ' Only reload emissions when the row actually changes
            If rowIndex = _lastLoadedRow Then Return
            _lastLoadedRow = rowIndex

            Dim nuc As NuclideRecord = _filteredNuclides(rowIndex)
            LoadEmissionsForNuclide(nuc)

            ' Update status bar
            Dim unitDisplay As String = ""
            If HalfLifeUnits.ContainsKey(nuc.HalfLifeUnit) Then
                unitDisplay = HalfLifeUnits(nuc.HalfLifeUnit)
            End If
            lblStatusSelected.Text = $"Selected: {nuc.NuclideName} (Z={nuc.AtomicNumber}, T{ChrW(&HBD)}={nuc.HalfLife:G6} {unitDisplay})"

            ' Show counts for currently active tab
            UpdateDetailStatus(nuc)
        End Sub

        Private Sub dgvNuclides_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvNuclides.CurrentCellChanged
            If dgvNuclides.CurrentCell Is Nothing OrElse dgvNuclides.RowCount = 0 Then Return

            ' Highlight entire current row
            dgvNuclides.ClearSelection()
            For Each cell As DataGridViewCell In dgvNuclides.Rows(dgvNuclides.CurrentCell.RowIndex).Cells
                cell.Selected = True
            Next

            ' Highlight current column header in green, reset others
            For i As Integer = 0 To dgvNuclides.Columns.Count - 1
                dgvNuclides.Columns(i).HeaderCell.Style.BackColor = Color.Empty
            Next
            dgvNuclides.Columns(dgvNuclides.CurrentCell.ColumnIndex).HeaderCell.Style.BackColor = Color.FromArgb(200, 235, 200)
        End Sub

        Private Sub dgvNuclides_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvNuclides.ColumnHeaderMouseClick
            If _filteredNuclides Is Nothing OrElse _filteredNuclides.Count = 0 Then Return

            Dim colIndex As Integer = e.ColumnIndex

            ' Toggle direction if same column, otherwise default ascending
            If colIndex = _sortColumnIndex Then
                _sortAscending = Not _sortAscending
            Else
                _sortColumnIndex = colIndex
                _sortAscending = True
            End If

            ' Sort _filteredNuclides
            _filteredNuclides.Sort(Function(a, b)
                Dim result As Integer
                Select Case colIndex
                    Case 0 : result = String.Compare(a.NuclideName, b.NuclideName, StringComparison.OrdinalIgnoreCase)
                    Case 1 : result = a.AtomicWeight.CompareTo(b.AtomicWeight)
                    Case 2 : result = a.AtomicNumber.CompareTo(b.AtomicNumber)
                    Case 3 : result = a.HalfLife.CompareTo(b.HalfLife)
                    Case 4 : result = String.Compare(a.HalfLifeUnit, b.HalfLifeUnit, StringComparison.OrdinalIgnoreCase)
                    Case 5 : result = a.Daughters.CompareTo(b.Daughters)
                    Case 6 : result = a.Alphas.CompareTo(b.Alphas)
                    Case 7 : result = a.Betas.CompareTo(b.Betas)
                    Case 8 : result = a.Positrons.CompareTo(b.Positrons)
                    Case 9 : result = a.Electrons.CompareTo(b.Electrons)
                    Case 10 : result = a.Photons.CompareTo(b.Photons)
                    Case Else : result = 0
                End Select
                If Not _sortAscending Then result = -result
                Return result
            End Function)

            ' Clear undo/redo since row indices change
            _undoStack.Clear()
            _redoStack.Clear()
            UpdateUndoRedoButtons()

            ' Repopulate grid
            _lastLoadedRow = -1
            PopulateNuclideGrid()

            ' Set sort glyph on the clicked column, clear others
            For Each col As DataGridViewColumn In dgvNuclides.Columns
                col.HeaderCell.SortGlyphDirection = If(col.Index = colIndex,
                    If(_sortAscending, SortOrder.Ascending, SortOrder.Descending),
                    SortOrder.None)
            Next
        End Sub

        Private Sub tabEmissions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabEmissions.SelectedIndexChanged
            If dgvNuclides.CurrentCell IsNot Nothing AndAlso _filteredNuclides IsNot Nothing Then
                Dim rowIndex As Integer = dgvNuclides.CurrentCell.RowIndex
                If rowIndex >= 0 AndAlso rowIndex < _filteredNuclides.Count Then
                    UpdateDetailStatus(_filteredNuclides(rowIndex))
                End If
            End If
        End Sub

        ''' <summary>
        ''' Loads emission data for the selected nuclide (lazy/on-demand reads).
        ''' </summary>
        Private Sub LoadEmissionsForNuclide(nuc As NuclideRecord)
            ClearEmissionTabs()

            ' Alphas
            If nuc.Alphas > 0 Then
                Dim alphas = NuclideDataReader.ReadEmissions(_currentConfig.AlphaFile, nuc.AlphaPointer, nuc.Alphas)
                For Each a In alphas
                    dgvAlphas.Rows.Add(a.MeV, a.Yield * 100.0)
                Next
            End If

            ' Betas
            If nuc.Betas > 0 Then
                Dim betas = NuclideDataReader.ReadBetas(_currentConfig.BetaFile, nuc.BetaPointer, nuc.Betas)
                For Each b In betas
                    dgvBetas.Rows.Add(b.MaxMeV, b.AvgMeV, b.Yield * 100.0)
                Next
            End If

            ' Photons
            If nuc.Photons > 0 Then
                Dim photons = NuclideDataReader.ReadEmissions(_currentConfig.PhotonFile, nuc.PhotonPointer, nuc.Photons)
                For Each p In photons
                    dgvPhotons.Rows.Add(p.MeV, p.Yield * 100.0)
                Next
            End If

            ' Electrons
            If nuc.Electrons > 0 Then
                Dim electrons = NuclideDataReader.ReadEmissions(_currentConfig.ElectronFile, nuc.ElectronPointer, nuc.Electrons)
                For Each el In electrons
                    dgvElectrons.Rows.Add(el.MeV, el.Yield * 100.0)
                Next
            End If

            ' Positrons
            If nuc.Positrons > 0 Then
                Dim positrons = NuclideDataReader.ReadEmissions(_currentConfig.PositronFile, nuc.PositronPointer, nuc.Positrons)
                For Each pos In positrons
                    dgvPositrons.Rows.Add(pos.MeV, pos.Yield * 100.0)
                Next
            End If

            ' Progeny
            If nuc.Daughters > 0 Then
                Dim progeny = NuclideDataReader.ReadProgeny(_currentConfig.ProgenyFile, nuc.DaughterPointer, nuc.Daughters, _allNuclides)
                For Each pr In progeny
                    dgvProgeny.Rows.Add(pr.DaughterName, pr.BranchRatio)
                Next
            End If
        End Sub

        ''' <summary>
        ''' Updates the detail section of the status bar based on the active tab.
        ''' </summary>
        Private Sub UpdateDetailStatus(nuc As NuclideRecord)
            Select Case tabEmissions.SelectedIndex
                Case 0 : lblStatusDetail.Text = $"{nuc.Alphas} alphas"
                Case 1 : lblStatusDetail.Text = $"{nuc.Betas} betas"
                Case 2 : lblStatusDetail.Text = $"{nuc.Photons} photons"
                Case 3 : lblStatusDetail.Text = $"{nuc.Electrons} electrons"
                Case 4 : lblStatusDetail.Text = $"{nuc.Positrons} positrons"
                Case 5 : lblStatusDetail.Text = $"{nuc.Daughters} progeny"
                Case Else : lblStatusDetail.Text = ""
            End Select
        End Sub

        ' --- Export to CSV ---

        Private Sub tsbExportCsv_Click(sender As Object, e As EventArgs) Handles tsbExportCsv.Click
            Using dlg As New SaveFileDialog()
                dlg.Filter = "CSV files|*.csv"
                dlg.FileName = _currentConfig.Name.Replace(" ", "_") & "_nuclides.csv"
                If dlg.ShowDialog() <> DialogResult.OK Then Return

                Using sw As New StreamWriter(dlg.FileName, False, Encoding.UTF8)
                    sw.WriteLine("Nuclide,AtomicWeight,AtomicNumber,HalfLife,Unit,Daughters,Alphas,Betas,Positrons,Electrons,Photons")
                    For Each nuc In _filteredNuclides
                        Dim unitDisplay As String = ""
                        If HalfLifeUnits.ContainsKey(nuc.HalfLifeUnit) Then
                            unitDisplay = HalfLifeUnits(nuc.HalfLifeUnit)
                        Else
                            unitDisplay = nuc.HalfLifeUnit
                        End If
                        sw.WriteLine($"{nuc.NuclideName},{nuc.AtomicWeight:R},{nuc.AtomicNumber},{nuc.HalfLife:R},{unitDisplay},{nuc.Daughters},{nuc.Alphas},{nuc.Betas},{nuc.Positrons},{nuc.Electrons},{nuc.Photons}")
                    Next
                End Using

                MessageBox.Show($"Exported {_filteredNuclides.Count} nuclides to CSV.", "Export Complete",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        End Sub

        ' --- View in Browser ---

        Private Sub tsbExportHtml_Click(sender As Object, e As EventArgs) Handles tsbExportHtml.Click
            If dgvNuclides.CurrentCell Is Nothing OrElse _filteredNuclides Is Nothing Then
                MessageBox.Show("Please select a nuclide first.", "View in Browser",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim rowIndex As Integer = dgvNuclides.CurrentCell.RowIndex
            If rowIndex < 0 OrElse rowIndex >= _filteredNuclides.Count Then Return

            Dim nuc As NuclideRecord = _filteredNuclides(rowIndex)
            Dim unitDisplay As String = ""
            If HalfLifeUnits.ContainsKey(nuc.HalfLifeUnit) Then
                unitDisplay = HalfLifeUnits(nuc.HalfLifeUnit)
            Else
                unitDisplay = nuc.HalfLifeUnit
            End If

            Dim sb As New StringBuilder()
            sb.AppendLine("<!DOCTYPE html>")
            sb.AppendLine("<html><head><meta charset='utf-8'>")
            sb.AppendLine($"<title>{nuc.NuclideName} - {_currentConfig.Name}</title>")
            sb.AppendLine("<style>")
            sb.AppendLine("body { font-family: Segoe UI, Arial, sans-serif; margin: 20px; background: #f8f9fa; }")
            sb.AppendLine("h1 { color: #2c3e50; } h2 { color: #34495e; margin-top: 24px; }")
            sb.AppendLine("table { border-collapse: collapse; margin: 8px 0 16px 0; }")
            sb.AppendLine("th, td { border: 1px solid #bdc3c7; padding: 6px 12px; text-align: right; }")
            sb.AppendLine("th { background: #2c3e50; color: white; }")
            sb.AppendLine("tr:nth-child(even) { background: #ecf0f1; }")
            sb.AppendLine(".summary { background: white; border: 1px solid #bdc3c7; padding: 12px 20px; display: inline-block; margin-bottom: 16px; }")
            sb.AppendLine("</style></head><body>")
            sb.AppendLine($"<h1>{nuc.NuclideName}</h1>")
            sb.AppendLine($"<div class='summary'>")
            sb.AppendLine($"<b>Library:</b> {_currentConfig.Name}<br>")
            sb.AppendLine($"<b>Atomic Weight:</b> {nuc.AtomicWeight:N2}<br>")
            sb.AppendLine($"<b>Atomic Number:</b> {nuc.AtomicNumber}<br>")
            sb.AppendLine($"<b>Half-Life:</b> {nuc.HalfLife:G6} {unitDisplay}")
            sb.AppendLine("</div>")

            ' Alphas
            If nuc.Alphas > 0 Then
                Dim alphas = NuclideDataReader.ReadEmissions(_currentConfig.AlphaFile, nuc.AlphaPointer, nuc.Alphas)
                sb.AppendLine($"<h2>Alphas ({nuc.Alphas})</h2>")
                sb.AppendLine("<table><tr><th>Energy (MeV)</th><th>Yield (%)</th></tr>")
                For Each a In alphas
                    sb.AppendLine($"<tr><td>{a.MeV:N4}</td><td>{a.Yield * 100.0:N4}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            ' Betas
            If nuc.Betas > 0 Then
                Dim betas = NuclideDataReader.ReadBetas(_currentConfig.BetaFile, nuc.BetaPointer, nuc.Betas)
                sb.AppendLine($"<h2>Betas ({nuc.Betas})</h2>")
                sb.AppendLine("<table><tr><th>Max Energy (MeV)</th><th>Avg Energy (MeV)</th><th>Yield (%)</th></tr>")
                For Each b In betas
                    sb.AppendLine($"<tr><td>{b.MaxMeV:N4}</td><td>{b.AvgMeV:N4}</td><td>{b.Yield * 100.0:N4}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            ' Photons
            If nuc.Photons > 0 Then
                Dim photons = NuclideDataReader.ReadEmissions(_currentConfig.PhotonFile, nuc.PhotonPointer, nuc.Photons)
                sb.AppendLine($"<h2>Photons ({nuc.Photons})</h2>")
                sb.AppendLine("<table><tr><th>Energy (MeV)</th><th>Yield (%)</th></tr>")
                For Each p In photons
                    sb.AppendLine($"<tr><td>{p.MeV:N4}</td><td>{p.Yield * 100.0:N4}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            ' Electrons
            If nuc.Electrons > 0 Then
                Dim electrons = NuclideDataReader.ReadEmissions(_currentConfig.ElectronFile, nuc.ElectronPointer, nuc.Electrons)
                sb.AppendLine($"<h2>Electrons ({nuc.Electrons})</h2>")
                sb.AppendLine("<table><tr><th>Energy (MeV)</th><th>Yield (%)</th></tr>")
                For Each el In electrons
                    sb.AppendLine($"<tr><td>{el.MeV:N4}</td><td>{el.Yield * 100.0:N4}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            ' Positrons
            If nuc.Positrons > 0 Then
                Dim positrons = NuclideDataReader.ReadEmissions(_currentConfig.PositronFile, nuc.PositronPointer, nuc.Positrons)
                sb.AppendLine($"<h2>Positrons ({nuc.Positrons})</h2>")
                sb.AppendLine("<table><tr><th>Energy (MeV)</th><th>Yield (%)</th></tr>")
                For Each pos In positrons
                    sb.AppendLine($"<tr><td>{pos.MeV:N4}</td><td>{pos.Yield * 100.0:N4}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            ' Progeny
            If nuc.Daughters > 0 Then
                Dim progeny = NuclideDataReader.ReadProgeny(_currentConfig.ProgenyFile, nuc.DaughterPointer, nuc.Daughters, _allNuclides)
                sb.AppendLine($"<h2>Progeny ({nuc.Daughters})</h2>")
                sb.AppendLine("<table><tr><th>Daughter</th><th>Branch Ratio</th></tr>")
                For Each pr In progeny
                    sb.AppendLine($"<tr><td style='text-align:left'>{pr.DaughterName}</td><td>{pr.BranchRatio:N6}</td></tr>")
                Next
                sb.AppendLine("</table>")
            End If

            sb.AppendLine("</body></html>")

            Dim tempFile As String = Path.Combine(Path.GetTempPath(), $"{nuc.NuclideName.Replace(" ", "_")}_{_currentConfig.Name}.html")
            File.WriteAllText(tempFile, sb.ToString(), Encoding.UTF8)

            Dim psi As New ProcessStartInfo()
            psi.FileName = tempFile
            psi.UseShellExecute = True
            Process.Start(psi)
        End Sub

        ' --- Danger Zone: Edit mode ---

        Private Sub chkAllowEdit_CheckedChanged(sender As Object, e As EventArgs) Handles chkAllowEdit.CheckedChanged
            If chkAllowEdit.Checked Then
                dgvNuclides.ReadOnly = False
                ' Enable detail grid editing
                dgvAlphas.ReadOnly = False
                dgvBetas.ReadOnly = False
                dgvPhotons.ReadOnly = False
                dgvElectrons.ReadOnly = False
                dgvPositrons.ReadOnly = False
                dgvProgeny.ReadOnly = False
                ' Yellow background on checkbox only
                chkAllowEdit.BackColor = Color.Yellow
                chkAllowEdit.UseVisualStyleBackColor = False
            Else
                dgvNuclides.ReadOnly = True
                dgvAlphas.ReadOnly = True
                dgvBetas.ReadOnly = True
                dgvPhotons.ReadOnly = True
                dgvElectrons.ReadOnly = True
                dgvPositrons.ReadOnly = True
                dgvProgeny.ReadOnly = True
                chkAllowEdit.BackColor = Color.Empty
                chkAllowEdit.UseVisualStyleBackColor = True
            End If
        End Sub

        ' --- Generic undo-tracked cell editing for all grids ---

        Private Sub AnyGrid_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) _
            Handles dgvNuclides.CellBeginEdit, dgvAlphas.CellBeginEdit, dgvBetas.CellBeginEdit,
                    dgvPhotons.CellBeginEdit, dgvElectrons.CellBeginEdit, dgvPositrons.CellBeginEdit,
                    dgvProgeny.CellBeginEdit
            Dim dgv = DirectCast(sender, DataGridView)
            _cellOldValue = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
        End Sub

        Private Sub AnyGrid_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) _
            Handles dgvNuclides.CellValueChanged, dgvAlphas.CellValueChanged, dgvBetas.CellValueChanged,
                    dgvPhotons.CellValueChanged, dgvElectrons.CellValueChanged, dgvPositrons.CellValueChanged,
                    dgvProgeny.CellValueChanged
            If _suppressUndoTracking OrElse e.RowIndex < 0 Then Return

            Dim dgv = DirectCast(sender, DataGridView)
            Dim newValue As Object = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value

            ' Push to undo stack
            Dim entry As New UndoEntry()
            entry.Grid = dgv
            entry.RowIndex = e.RowIndex
            entry.ColumnIndex = e.ColumnIndex
            entry.OldValue = _cellOldValue
            entry.NewValue = newValue
            _undoStack.Add(entry)
            If _undoStack.Count > 10 Then _undoStack.RemoveAt(0)
            _redoStack.Clear()

            ' Mark edited cell yellow
            dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.Yellow

            ' Sync to _allNuclides if master grid
            If dgv Is dgvNuclides Then
                SyncNuclideEdit(e.RowIndex, e.ColumnIndex, newValue)
            End If

            UpdateUndoRedoButtons()
        End Sub

        Private Sub SyncNuclideEdit(rowIndex As Integer, columnIndex As Integer, cellValue As Object)
            If _filteredNuclides Is Nothing OrElse rowIndex >= _filteredNuclides.Count Then Return

            Dim nuc As NuclideRecord = _filteredNuclides(rowIndex)
            Dim allIndex As Integer = _allNuclides.IndexOf(nuc)
            If allIndex < 0 Then Return

            Dim updatedNuc As NuclideRecord = _allNuclides(allIndex)

            Select Case columnIndex
                Case 0 ' Name
                    updatedNuc.NuclideName = CStr(cellValue)
                Case 1 ' Atomic Weight
                    Dim dblVal As Double
                    If Double.TryParse(CStr(cellValue), dblVal) Then updatedNuc.AtomicWeight = dblVal
                Case 2 ' Atomic Number
                    Dim intVal As Integer
                    If Integer.TryParse(CStr(cellValue), intVal) Then updatedNuc.AtomicNumber = intVal
                Case 3 ' Half-Life
                    Dim dblVal As Double
                    If Double.TryParse(CStr(cellValue), dblVal) Then updatedNuc.HalfLife = dblVal
                Case 4 ' Unit
                    updatedNuc.HalfLifeUnit = CStr(cellValue)
                Case 5 ' Daughters
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Daughters = shortVal
                Case 6 ' Alphas
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Alphas = shortVal
                Case 7 ' Betas
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Betas = shortVal
                Case 8 ' Positrons
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Positrons = shortVal
                Case 9 ' Electrons
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Electrons = shortVal
                Case 10 ' Photons
                    Dim shortVal As Short
                    If Short.TryParse(CStr(cellValue), shortVal) Then updatedNuc.Photons = shortVal
            End Select

            _allNuclides(allIndex) = updatedNuc
            _filteredNuclides(rowIndex) = updatedNuc
        End Sub

        ' --- Undo / Redo ---

        Private Sub tsbUndo_Click(sender As Object, e As EventArgs) Handles tsbUndo.Click
            If _undoStack.Count = 0 Then Return

            Dim entry = _undoStack(_undoStack.Count - 1)
            _undoStack.RemoveAt(_undoStack.Count - 1)

            _suppressUndoTracking = True
            entry.Grid.Rows(entry.RowIndex).Cells(entry.ColumnIndex).Value = entry.OldValue

            ' Remove yellow if no more edits for this cell in the undo stack
            Dim stillEdited = _undoStack.Any(Function(u) u.Grid Is entry.Grid AndAlso
                                                          u.RowIndex = entry.RowIndex AndAlso
                                                          u.ColumnIndex = entry.ColumnIndex)
            If Not stillEdited Then
                entry.Grid.Rows(entry.RowIndex).Cells(entry.ColumnIndex).Style.BackColor = Color.Empty
            End If

            ' Sync to _allNuclides if master grid
            If entry.Grid Is dgvNuclides Then
                SyncNuclideEdit(entry.RowIndex, entry.ColumnIndex, entry.OldValue)
            End If

            _suppressUndoTracking = False

            _redoStack.Add(entry)
            If _redoStack.Count > 10 Then _redoStack.RemoveAt(0)

            UpdateUndoRedoButtons()
        End Sub

        Private Sub tsbRedo_Click(sender As Object, e As EventArgs) Handles tsbRedo.Click
            If _redoStack.Count = 0 Then Return

            Dim entry = _redoStack(_redoStack.Count - 1)
            _redoStack.RemoveAt(_redoStack.Count - 1)

            _suppressUndoTracking = True
            entry.Grid.Rows(entry.RowIndex).Cells(entry.ColumnIndex).Value = entry.NewValue
            entry.Grid.Rows(entry.RowIndex).Cells(entry.ColumnIndex).Style.BackColor = Color.Yellow

            ' Sync to _allNuclides if master grid
            If entry.Grid Is dgvNuclides Then
                SyncNuclideEdit(entry.RowIndex, entry.ColumnIndex, entry.NewValue)
            End If

            _suppressUndoTracking = False

            _undoStack.Add(entry)
            If _undoStack.Count > 10 Then _undoStack.RemoveAt(0)

            UpdateUndoRedoButtons()
        End Sub

        Private Sub UpdateUndoRedoButtons()
            tsbUndo.Enabled = _undoStack.Count > 0
            tsbRedo.Enabled = _redoStack.Count > 0
        End Sub

        ' --- Save Library As binary ---

        Private Sub tsbSaveLibrary_Click(sender As Object, e As EventArgs) Handles tsbSaveLibrary.Click
            Dim ext As String = Path.GetExtension(_currentConfig.NuclideFile)
            Using dlg As New SaveFileDialog()
                dlg.Filter = $"Library files|*{ext}"
                dlg.FileName = Path.GetFileName(_currentConfig.NuclideFile)
                If dlg.ShowDialog() <> DialogResult.OK Then Return

                Try
                    NuclideDataReader.WriteAllNuclides(dlg.FileName, _allNuclides)
                    MessageBox.Show($"Saved {_allNuclides.Count} nuclides ({_allNuclides.Count * 65} bytes).",
                                    "Save Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show($"Error saving library: {ex.Message}", "Save Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Sub

    End Class
