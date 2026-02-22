Imports System.IO
Imports System.Text

''' <summary>
''' Matches VB6 Nuclide_Type (65 bytes per record).
''' </summary>
Public Structure NuclideRecord
    Public NuclideName As String        ' String*8
    Public AtomicWeight As Double       ' 8 bytes
    Public AtomicNumber As Integer      ' VB6 Long = 4 bytes
    Public HalfLife As Double           ' 8 bytes
    Public HalfLifeUnit As String       ' String*1
    Public Daughters As Short           ' VB6 Integer = 2 bytes
    Public DaughterPointer As Integer   ' VB6 Long = 4 bytes
    Public Alphas As Short
    Public AlphaPointer As Integer
    Public Betas As Short
    Public BetaPointer As Integer
    Public Positrons As Short
    Public PositronPointer As Integer
    Public Electrons As Short
    Public ElectronPointer As Integer
    Public Photons As Short
    Public PhotonPointer As Integer
End Structure

''' <summary>
''' Matches VB6 Alpha_Type (16 bytes). Used for alphas, photons, electrons, positrons.
''' </summary>
Public Structure EmissionRecord
    Public MeV As Double
    Public Yield As Double          ' DecayChance in VB6
End Structure

''' <summary>
''' Matches VB6 Beta_Type (24 bytes).
''' </summary>
Public Structure BetaRecord
    Public MaxMeV As Double
    Public AvgMeV As Double         ' AverageMeV in VB6
    Public Yield As Double          ' DecayChance in VB6
End Structure

''' <summary>
''' Resolved progeny record with daughter name.
''' </summary>
Public Structure ProgenyRecord
    Public DaughterIndex As Integer
    Public DaughterName As String
    Public BranchRatio As Double
End Structure

''' <summary>
''' Maps a library index to its data file paths.
''' </summary>
Public Class LibraryConfig
    Public ReadOnly Property Name As String
    Public ReadOnly Property NuclideFile As String
    Public ReadOnly Property AlphaFile As String
    Public ReadOnly Property BetaFile As String
    Public ReadOnly Property PhotonFile As String
    Public ReadOnly Property ElectronFile As String
    Public ReadOnly Property PositronFile As String
    Public ReadOnly Property ProgenyFile As String
    Public ReadOnly Property ExpectedCount As Integer

    Public Sub New(name As String, basePath As String, ext As String, nuclideFileName As String, expectedCount As Integer)
        Me.Name = name
        Me.NuclideFile = Path.Combine(basePath, nuclideFileName)
        Me.AlphaFile = Path.Combine(basePath, "Alpha" & ext)
        Me.BetaFile = Path.Combine(basePath, "Betas" & ext)
        Me.PhotonFile = Path.Combine(basePath, "Photons" & ext)
        Me.ElectronFile = Path.Combine(basePath, "Electron" & ext)
        Me.PositronFile = Path.Combine(basePath, "Positron" & ext)
        Me.ProgenyFile = Path.Combine(basePath, "Progeny" & ext)
        Me.ExpectedCount = expectedCount
    End Sub

    Public Shared Function GetAllConfigs(basePath As String) As LibraryConfig()
        Return {
            New LibraryConfig("Grove", basePath, ".rvb", "Nuclides.rvb", 497),
            New LibraryConfig("ICRP-38", basePath, ".RIC", "Isotopes.RIC", 838),
            New LibraryConfig("ICRP-107", basePath, ".107", "Nuclides.107", 1252)
        }
    End Function
End Class

''' <summary>
''' Reads MicroShield binary nuclide library files.
''' VB6 random-access format: field-by-field, no padding.
''' </summary>
Public Class NuclideDataReader

    Private Const NuclideRecordSize As Integer = 65
    Private Const EmissionRecordSize As Integer = 16
    Private Const BetaRecordSize As Integer = 24

    Public Shared Function ReadAllNuclides(config As LibraryConfig) As List(Of NuclideRecord)
        Dim nuclides As New List(Of NuclideRecord)

        If Not File.Exists(config.NuclideFile) Then
            Return nuclides
        End If

        Using fs As New FileStream(config.NuclideFile, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs, Encoding.ASCII)
                Dim recordCount As Integer = CInt(fs.Length \ NuclideRecordSize)
                If config.ExpectedCount > 0 Then
                    recordCount = Math.Min(recordCount, config.ExpectedCount)
                End If

                For i As Integer = 0 To recordCount - 1
                    fs.Position = CLng(i) * NuclideRecordSize
                    Dim rec As New NuclideRecord()

                    rec.NuclideName = ReadFixedString(br, 8)
                    rec.AtomicWeight = br.ReadDouble()
                    rec.AtomicNumber = br.ReadInt32()
                    rec.HalfLife = br.ReadDouble()
                    rec.HalfLifeUnit = ReadFixedString(br, 1)
                    rec.Daughters = br.ReadInt16()
                    rec.DaughterPointer = br.ReadInt32()
                    rec.Alphas = br.ReadInt16()
                    rec.AlphaPointer = br.ReadInt32()
                    rec.Betas = br.ReadInt16()
                    rec.BetaPointer = br.ReadInt32()
                    rec.Positrons = br.ReadInt16()
                    rec.PositronPointer = br.ReadInt32()
                    rec.Electrons = br.ReadInt16()
                    rec.ElectronPointer = br.ReadInt32()
                    rec.Photons = br.ReadInt16()
                    rec.PhotonPointer = br.ReadInt32()

                    ' Convert sub-second units to seconds (matching VB6 NuclideLibs.cls)
                    Select Case rec.HalfLifeUnit
                        Case "i" ' milliseconds
                            rec.HalfLife = rec.HalfLife / 1000.0
                            rec.HalfLifeUnit = "s"
                        Case "u" ' microseconds
                            rec.HalfLife = rec.HalfLife / 1000000.0
                            rec.HalfLifeUnit = "s"
                    End Select

                    nuclides.Add(rec)
                Next
            End Using
        End Using

        Return nuclides
    End Function

    ''' <summary>
    ''' Reads emission records (alpha, photon, electron, positron) on demand.
    ''' Uses 1-based pointer from the nuclide record.
    ''' </summary>
    Public Shared Function ReadEmissions(filePath As String, pointer As Integer, count As Short) As List(Of EmissionRecord)
        Dim emissions As New List(Of EmissionRecord)

        If count <= 0 OrElse pointer <= 0 OrElse Not File.Exists(filePath) Then
            Return emissions
        End If

        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs, Encoding.ASCII)
                For i As Integer = 0 To count - 1
                    Dim pos As Long = CLng(pointer - 1 + i) * EmissionRecordSize
                    If pos + EmissionRecordSize > fs.Length Then Exit For
                    fs.Position = pos

                    Dim rec As New EmissionRecord()
                    rec.MeV = br.ReadDouble()
                    rec.Yield = br.ReadDouble()
                    emissions.Add(rec)
                Next
            End Using
        End Using

        Return emissions
    End Function

    Public Shared Function ReadBetas(filePath As String, pointer As Integer, count As Short) As List(Of BetaRecord)
        Dim betas As New List(Of BetaRecord)

        If count <= 0 OrElse pointer <= 0 OrElse Not File.Exists(filePath) Then
            Return betas
        End If

        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs, Encoding.ASCII)
                For i As Integer = 0 To count - 1
                    Dim pos As Long = CLng(pointer - 1 + i) * BetaRecordSize
                    If pos + BetaRecordSize > fs.Length Then Exit For
                    fs.Position = pos

                    Dim rec As New BetaRecord()
                    rec.MaxMeV = br.ReadDouble()
                    rec.AvgMeV = br.ReadDouble()
                    rec.Yield = br.ReadDouble()
                    betas.Add(rec)
                Next
            End Using
        End Using

        Return betas
    End Function

    ''' <summary>
    ''' Reads progeny records on demand, resolving DaughterID to nuclide name.
    ''' VB6 Progeny.bas reads these as Alpha_Type (16 bytes), where MeV = DaughterID index.
    ''' </summary>
    Public Shared Function ReadProgeny(filePath As String, pointer As Integer, count As Short,
                                       allNuclides As List(Of NuclideRecord)) As List(Of ProgenyRecord)
        Dim progeny As New List(Of ProgenyRecord)

        If count <= 0 OrElse pointer <= 0 OrElse Not File.Exists(filePath) Then
            Return progeny
        End If

        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs, Encoding.ASCII)
                For i As Integer = 0 To count - 1
                    Dim pos As Long = CLng(pointer - 1 + i) * EmissionRecordSize
                    If pos + EmissionRecordSize > fs.Length Then Exit For
                    fs.Position = pos

                    Dim rec As New ProgenyRecord()
                    Dim daughterId As Double = br.ReadDouble()
                    rec.DaughterIndex = CInt(daughterId)
                    rec.BranchRatio = br.ReadDouble()

                    ' Resolve daughter name from 1-based nuclide index
                    If rec.DaughterIndex >= 1 AndAlso rec.DaughterIndex <= allNuclides.Count Then
                        rec.DaughterName = allNuclides(rec.DaughterIndex - 1).NuclideName
                    Else
                        rec.DaughterName = "Unknown"
                    End If

                    progeny.Add(rec)
                Next
            End Using
        End Using

        Return progeny
    End Function

    ''' <summary>
    ''' Writes all nuclide records to a binary file (65 bytes per record).
    ''' </summary>
    Public Shared Sub WriteAllNuclides(filePath As String, nuclides As List(Of NuclideRecord))
        Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write)
            Using bw As New BinaryWriter(fs, Encoding.ASCII)
                For Each nuc In nuclides
                    WriteFixedString(bw, nuc.NuclideName, 8)
                    bw.Write(nuc.AtomicWeight)
                    bw.Write(nuc.AtomicNumber)
                    bw.Write(nuc.HalfLife)
                    WriteFixedString(bw, nuc.HalfLifeUnit, 1)
                    bw.Write(nuc.Daughters)
                    bw.Write(nuc.DaughterPointer)
                    bw.Write(nuc.Alphas)
                    bw.Write(nuc.AlphaPointer)
                    bw.Write(nuc.Betas)
                    bw.Write(nuc.BetaPointer)
                    bw.Write(nuc.Positrons)
                    bw.Write(nuc.PositronPointer)
                    bw.Write(nuc.Electrons)
                    bw.Write(nuc.ElectronPointer)
                    bw.Write(nuc.Photons)
                    bw.Write(nuc.PhotonPointer)
                Next
            End Using
        End Using
    End Sub

    Private Shared Function ReadFixedString(br As BinaryReader, length As Integer) As String
        Dim bytes() As Byte = br.ReadBytes(length)
        Return Encoding.ASCII.GetString(bytes).TrimEnd(ChrW(0), " "c)
    End Function

    Private Shared Sub WriteFixedString(bw As BinaryWriter, value As String, length As Integer)
        If value Is Nothing Then value = ""
        Dim bytes(length - 1) As Byte
        Dim src() As Byte = Encoding.ASCII.GetBytes(value)
        Dim copyLen As Integer = Math.Min(src.Length, length)
        Array.Copy(src, bytes, copyLen)
        ' Pad remaining bytes with spaces
        For i As Integer = copyLen To length - 1
            bytes(i) = CByte(Asc(" "c))
        Next
        bw.Write(bytes)
    End Sub

End Class
