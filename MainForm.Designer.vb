<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer

        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()

            ' --- Top panel controls ---
            Me.pnlTop = New System.Windows.Forms.Panel()
            Me.grpLibrary = New System.Windows.Forms.GroupBox()
            Me.radGrove = New System.Windows.Forms.RadioButton()
            Me.radICRP38 = New System.Windows.Forms.RadioButton()
            Me.radICRP107 = New System.Windows.Forms.RadioButton()
            Me.lblSearch = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.lblElement = New System.Windows.Forms.Label()
            Me.cboElement = New System.Windows.Forms.ComboBox()
            Me.lblCount = New System.Windows.Forms.Label()

            ' --- Main content ---
            Me.splitMain = New System.Windows.Forms.SplitContainer()
            Me.dgvNuclides = New System.Windows.Forms.DataGridView()
            Me.tabEmissions = New System.Windows.Forms.TabControl()

            ' --- Tabs ---
            Me.tabAlphas = New System.Windows.Forms.TabPage()
            Me.tabBetas = New System.Windows.Forms.TabPage()
            Me.tabPhotons = New System.Windows.Forms.TabPage()
            Me.tabElectrons = New System.Windows.Forms.TabPage()
            Me.tabPositrons = New System.Windows.Forms.TabPage()
            Me.tabProgeny = New System.Windows.Forms.TabPage()

            ' --- Detail grids ---
            Me.dgvAlphas = New System.Windows.Forms.DataGridView()
            Me.dgvBetas = New System.Windows.Forms.DataGridView()
            Me.dgvPhotons = New System.Windows.Forms.DataGridView()
            Me.dgvElectrons = New System.Windows.Forms.DataGridView()
            Me.dgvPositrons = New System.Windows.Forms.DataGridView()
            Me.dgvProgeny = New System.Windows.Forms.DataGridView()

            ' --- ToolStrip ---
            Me.toolStrip = New System.Windows.Forms.ToolStrip()
            Me.tsbExportCsv = New System.Windows.Forms.ToolStripButton()
            Me.tsbExportHtml = New System.Windows.Forms.ToolStripButton()
            Me.tsbSaveLibrary = New System.Windows.Forms.ToolStripButton()
            Me.tsbSeparator1 = New System.Windows.Forms.ToolStripSeparator()
            Me.tsbUndo = New System.Windows.Forms.ToolStripButton()
            Me.tsbRedo = New System.Windows.Forms.ToolStripButton()

            ' --- Danger Zone ---
            Me.grpDangerZone = New System.Windows.Forms.GroupBox()
            Me.chkAllowEdit = New System.Windows.Forms.CheckBox()

            ' --- Status bar ---
            Me.statusStrip = New System.Windows.Forms.StatusStrip()
            Me.lblStatusLibrary = New System.Windows.Forms.ToolStripStatusLabel()
            Me.lblStatusSelected = New System.Windows.Forms.ToolStripStatusLabel()
            Me.lblStatusDetail = New System.Windows.Forms.ToolStripStatusLabel()

            ' Begin init
            Me.toolStrip.SuspendLayout()
            Me.pnlTop.SuspendLayout()
            Me.grpLibrary.SuspendLayout()
            Me.grpDangerZone.SuspendLayout()
            CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.splitMain.Panel1.SuspendLayout()
            Me.splitMain.Panel2.SuspendLayout()
            Me.splitMain.SuspendLayout()
            CType(Me.dgvNuclides, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabEmissions.SuspendLayout()
            Me.tabAlphas.SuspendLayout()
            Me.tabBetas.SuspendLayout()
            Me.tabPhotons.SuspendLayout()
            Me.tabElectrons.SuspendLayout()
            Me.tabPositrons.SuspendLayout()
            Me.tabProgeny.SuspendLayout()
            CType(Me.dgvAlphas, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvBetas, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvPhotons, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvElectrons, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvPositrons, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvProgeny, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.statusStrip.SuspendLayout()
            Me.SuspendLayout()

            ' ===== pnlTop =====
            Me.pnlTop.Controls.Add(Me.grpDangerZone)
            Me.pnlTop.Controls.Add(Me.lblCount)
            Me.pnlTop.Controls.Add(Me.cboElement)
            Me.pnlTop.Controls.Add(Me.lblElement)
            Me.pnlTop.Controls.Add(Me.txtSearch)
            Me.pnlTop.Controls.Add(Me.lblSearch)
            Me.pnlTop.Controls.Add(Me.grpLibrary)
            Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTop.Location = New System.Drawing.Point(0, 0)
            Me.pnlTop.Name = "pnlTop"
            Me.pnlTop.Size = New System.Drawing.Size(1084, 60)

            ' ===== grpLibrary =====
            Me.grpLibrary.Controls.Add(Me.radGrove)
            Me.grpLibrary.Controls.Add(Me.radICRP38)
            Me.grpLibrary.Controls.Add(Me.radICRP107)
            Me.grpLibrary.Location = New System.Drawing.Point(8, 4)
            Me.grpLibrary.Name = "grpLibrary"
            Me.grpLibrary.Size = New System.Drawing.Size(310, 50)
            Me.grpLibrary.TabStop = False
            Me.grpLibrary.Text = "Library"

            ' radGrove
            Me.radGrove.AutoSize = True
            Me.radGrove.Location = New System.Drawing.Point(12, 22)
            Me.radGrove.Name = "radGrove"
            Me.radGrove.Size = New System.Drawing.Size(60, 19)
            Me.radGrove.Text = "Grove"
            Me.radGrove.UseVisualStyleBackColor = True

            ' radICRP38
            Me.radICRP38.AutoSize = True
            Me.radICRP38.Location = New System.Drawing.Point(90, 22)
            Me.radICRP38.Name = "radICRP38"
            Me.radICRP38.Size = New System.Drawing.Size(70, 19)
            Me.radICRP38.Text = "ICRP-38"
            Me.radICRP38.UseVisualStyleBackColor = True

            ' radICRP107
            Me.radICRP107.AutoSize = True
            Me.radICRP107.Location = New System.Drawing.Point(180, 22)
            Me.radICRP107.Name = "radICRP107"
            Me.radICRP107.Size = New System.Drawing.Size(80, 19)
            Me.radICRP107.Text = "ICRP-107"
            Me.radICRP107.UseVisualStyleBackColor = True

            ' lblSearch
            Me.lblSearch.AutoSize = True
            Me.lblSearch.Location = New System.Drawing.Point(330, 24)
            Me.lblSearch.Name = "lblSearch"
            Me.lblSearch.Text = "Search:"

            ' txtSearch
            Me.txtSearch.Location = New System.Drawing.Point(384, 21)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(160, 23)

            ' lblElement
            Me.lblElement.AutoSize = True
            Me.lblElement.Location = New System.Drawing.Point(560, 24)
            Me.lblElement.Name = "lblElement"
            Me.lblElement.Text = "Element:"

            ' cboElement
            Me.cboElement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboElement.Location = New System.Drawing.Point(622, 21)
            Me.cboElement.Name = "cboElement"
            Me.cboElement.Size = New System.Drawing.Size(140, 23)

            ' lblCount
            Me.lblCount.AutoSize = True
            Me.lblCount.Location = New System.Drawing.Point(780, 24)
            Me.lblCount.Name = "lblCount"
            Me.lblCount.Text = "0 nuclides"
            Me.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left

            ' ===== grpDangerZone =====
            Me.grpDangerZone.Controls.Add(Me.chkAllowEdit)
            Me.grpDangerZone.Location = New System.Drawing.Point(880, 4)
            Me.grpDangerZone.Name = "grpDangerZone"
            Me.grpDangerZone.Size = New System.Drawing.Size(220, 50)
            Me.grpDangerZone.TabStop = False
            Me.grpDangerZone.Text = "Danger Zone"
            Me.grpDangerZone.ForeColor = System.Drawing.Color.Black
            Me.grpDangerZone.Font = New System.Drawing.Font(Me.Font.FontFamily, Me.Font.Size, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic)

            ' chkAllowEdit
            Me.chkAllowEdit.AutoSize = True
            Me.chkAllowEdit.Location = New System.Drawing.Point(12, 22)
            Me.chkAllowEdit.Name = "chkAllowEdit"
            Me.chkAllowEdit.Size = New System.Drawing.Size(170, 19)
            Me.chkAllowEdit.Text = "Allow user to edit nuclide data"
            Me.chkAllowEdit.ForeColor = System.Drawing.Color.Red

            ' ===== ToolStrip =====
            Me.toolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {
                Me.tsbExportCsv, Me.tsbExportHtml, Me.tsbSaveLibrary,
                Me.tsbSeparator1, Me.tsbUndo, Me.tsbRedo
            })
            Me.toolStrip.Name = "toolStrip"
            Me.toolStrip.Dock = System.Windows.Forms.DockStyle.Top

            ' tsbExportCsv
            Me.tsbExportCsv.Name = "tsbExportCsv"
            Me.tsbExportCsv.Text = "Export to CSV"
            Me.tsbExportCsv.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText
            Me.tsbExportCsv.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText

            ' tsbExportHtml
            Me.tsbExportHtml.Name = "tsbExportHtml"
            Me.tsbExportHtml.Text = "View in Browser"
            Me.tsbExportHtml.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText
            Me.tsbExportHtml.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText

            ' tsbSaveLibrary
            Me.tsbSaveLibrary.Name = "tsbSaveLibrary"
            Me.tsbSaveLibrary.Text = "Save Library As..."
            Me.tsbSaveLibrary.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText
            Me.tsbSaveLibrary.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText

            ' tsbSeparator1
            Me.tsbSeparator1.Name = "tsbSeparator1"

            ' tsbUndo
            Me.tsbUndo.Name = "tsbUndo"
            Me.tsbUndo.Text = "Undo"
            Me.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText
            Me.tsbUndo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
            Me.tsbUndo.Enabled = False

            ' tsbRedo
            Me.tsbRedo.Name = "tsbRedo"
            Me.tsbRedo.Text = "Redo"
            Me.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText
            Me.tsbRedo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
            Me.tsbRedo.Enabled = False

            ' ===== splitMain =====
            Me.splitMain.Dock = System.Windows.Forms.DockStyle.Fill
            Me.splitMain.Location = New System.Drawing.Point(0, 60)
            Me.splitMain.Name = "splitMain"
            Me.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal
            Me.splitMain.SplitterDistance = 350
            Me.splitMain.Size = New System.Drawing.Size(1084, 630)

            ' ===== dgvNuclides (master grid) =====
            Me.dgvNuclides.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvNuclides.Name = "dgvNuclides"
            Me.dgvNuclides.AllowUserToAddRows = False
            Me.dgvNuclides.AllowUserToDeleteRows = False
            Me.dgvNuclides.AllowUserToResizeRows = False
            Me.dgvNuclides.ReadOnly = True
            Me.dgvNuclides.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
            Me.dgvNuclides.MultiSelect = True
            Me.dgvNuclides.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
            Me.dgvNuclides.RowHeadersVisible = False
            Me.dgvNuclides.AutoGenerateColumns = False
            Me.dgvNuclides.BackgroundColor = System.Drawing.SystemColors.Window
            Me.dgvNuclides.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.dgvNuclides.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font(Me.Font.FontFamily, Me.Font.Size, System.Drawing.FontStyle.Bold)
            Me.dgvNuclides.EnableHeadersVisualStyles = False
            Me.dgvNuclides.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 235, 200)
            Me.dgvNuclides.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black
            Me.dgvNuclides.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 235, 200)
            Me.dgvNuclides.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black

            ' Master grid columns
            Me.dgvNuclides.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colName", "Nuclide", 80),
                CreateTextColumn("colWeight", "At.Wt", 70, "N2"),
                CreateTextColumn("colZ", "Z", 40),
                CreateTextColumn("colHalfLife", "Half-Life", 100, "G6"),
                CreateTextColumn("colUnit", "Unit", 50),
                CreateTextColumn("colDaughters", "Daughters", 70),
                CreateTextColumn("colAlphas", "Alphas", 56),
                CreateTextColumn("colBetas", "Betas", 52),
                CreateTextColumn("colPositrons", "Positrons", 70),
                CreateTextColumn("colElectrons", "Electrons", 68),
                CreateTextColumn("colPhotons", "Photons", 62)
            })

            Me.splitMain.Panel1.Controls.Add(Me.dgvNuclides)

            ' ===== TabControl =====
            Me.tabEmissions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabEmissions.Name = "tabEmissions"

            Me.tabAlphas.Text = "Alphas"
            Me.tabAlphas.Name = "tabAlphas"
            Me.tabBetas.Text = "Betas"
            Me.tabBetas.Name = "tabBetas"
            Me.tabPhotons.Text = "Photons"
            Me.tabPhotons.Name = "tabPhotons"
            Me.tabElectrons.Text = "Electrons"
            Me.tabElectrons.Name = "tabElectrons"
            Me.tabPositrons.Text = "Positrons"
            Me.tabPositrons.Name = "tabPositrons"
            Me.tabProgeny.Text = "Progeny"
            Me.tabProgeny.Name = "tabProgeny"

            Me.tabEmissions.TabPages.AddRange(New System.Windows.Forms.TabPage() {
                Me.tabAlphas, Me.tabBetas, Me.tabPhotons, Me.tabElectrons, Me.tabPositrons, Me.tabProgeny
            })

            Me.splitMain.Panel2.Controls.Add(Me.tabEmissions)

            ' ===== Detail grids =====
            ConfigureDetailGrid(Me.dgvAlphas, "dgvAlphas")
            Me.dgvAlphas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colAlphaEnergy", "Energy (MeV)", 140, "N4"),
                CreateTextColumn("colAlphaYield", "Yield (%)", 140, "N4")
            })
            Me.tabAlphas.Controls.Add(Me.dgvAlphas)

            ConfigureDetailGrid(Me.dgvBetas, "dgvBetas")
            Me.dgvBetas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colBetaMax", "Max Energy (MeV)", 140, "N4"),
                CreateTextColumn("colBetaAvg", "Avg Energy (MeV)", 140, "N4"),
                CreateTextColumn("colBetaYield", "Yield (%)", 140, "N4")
            })
            Me.tabBetas.Controls.Add(Me.dgvBetas)

            ConfigureDetailGrid(Me.dgvPhotons, "dgvPhotons")
            Me.dgvPhotons.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colPhotonEnergy", "Energy (MeV)", 140, "N4"),
                CreateTextColumn("colPhotonYield", "Yield (%)", 140, "N4")
            })
            Me.tabPhotons.Controls.Add(Me.dgvPhotons)

            ConfigureDetailGrid(Me.dgvElectrons, "dgvElectrons")
            Me.dgvElectrons.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colElectronEnergy", "Energy (MeV)", 140, "N4"),
                CreateTextColumn("colElectronYield", "Yield (%)", 140, "N4")
            })
            Me.tabElectrons.Controls.Add(Me.dgvElectrons)

            ConfigureDetailGrid(Me.dgvPositrons, "dgvPositrons")
            Me.dgvPositrons.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colPositronEnergy", "Energy (MeV)", 140, "N4"),
                CreateTextColumn("colPositronYield", "Yield (%)", 140, "N4")
            })
            Me.tabPositrons.Controls.Add(Me.dgvPositrons)

            ConfigureDetailGrid(Me.dgvProgeny, "dgvProgeny")
            Me.dgvProgeny.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
                CreateTextColumn("colProgenyName", "Daughter", 120),
                CreateTextColumn("colProgenyBranch", "Branch Ratio", 140, "N6")
            })
            Me.tabProgeny.Controls.Add(Me.dgvProgeny)

            ' ===== StatusStrip =====
            Me.statusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {
                Me.lblStatusLibrary, Me.lblStatusSelected, Me.lblStatusDetail
            })
            Me.statusStrip.Name = "statusStrip"

            Me.lblStatusLibrary.Name = "lblStatusLibrary"
            Me.lblStatusLibrary.Text = "Library: ICRP-107"
            Me.lblStatusLibrary.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right
            Me.lblStatusLibrary.AutoSize = True

            Me.lblStatusSelected.Name = "lblStatusSelected"
            Me.lblStatusSelected.Text = "No selection"
            Me.lblStatusSelected.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right
            Me.lblStatusSelected.Spring = True
            Me.lblStatusSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft

            Me.lblStatusDetail.Name = "lblStatusDetail"
            Me.lblStatusDetail.Text = ""
            Me.lblStatusDetail.AutoSize = True

            ' ===== MainForm =====
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0F, 15.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(1200, 711)
            Me.Controls.Add(Me.splitMain)
            Me.Controls.Add(Me.pnlTop)
            Me.Controls.Add(Me.toolStrip)
            Me.Controls.Add(Me.statusStrip)
            Me.MinimumSize = New System.Drawing.Size(800, 500)
            Me.Name = "MainForm"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "MicroShield Nuclide Library Viewer"

            ' Resume layout
            Me.toolStrip.ResumeLayout(False)
            Me.toolStrip.PerformLayout()
            Me.grpDangerZone.ResumeLayout(False)
            Me.grpDangerZone.PerformLayout()
            Me.pnlTop.ResumeLayout(False)
            Me.pnlTop.PerformLayout()
            Me.grpLibrary.ResumeLayout(False)
            Me.grpLibrary.PerformLayout()
            Me.splitMain.Panel1.ResumeLayout(False)
            Me.splitMain.Panel2.ResumeLayout(False)
            CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
            Me.splitMain.ResumeLayout(False)
            CType(Me.dgvNuclides, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabEmissions.ResumeLayout(False)
            Me.tabAlphas.ResumeLayout(False)
            Me.tabBetas.ResumeLayout(False)
            Me.tabPhotons.ResumeLayout(False)
            Me.tabElectrons.ResumeLayout(False)
            Me.tabPositrons.ResumeLayout(False)
            Me.tabProgeny.ResumeLayout(False)
            CType(Me.dgvAlphas, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvBetas, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvPhotons, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvElectrons, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvPositrons, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvProgeny, System.ComponentModel.ISupportInitialize).EndInit()
            Me.statusStrip.ResumeLayout(False)
            Me.statusStrip.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        ''' <summary>
        ''' Helper to create a text column with consistent settings.
        ''' </summary>
        Private Function CreateTextColumn(name As String, header As String, width As Integer,
                                           Optional format As String = Nothing) As System.Windows.Forms.DataGridViewTextBoxColumn
            Dim col As New System.Windows.Forms.DataGridViewTextBoxColumn()
            col.Name = name
            col.HeaderText = header
            col.Width = width
            col.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
            If format IsNot Nothing Then
                col.DefaultCellStyle.Format = format
            End If
            Return col
        End Function

        ''' <summary>
        ''' Configures common properties for detail DataGridViews.
        ''' </summary>
        Private Sub ConfigureDetailGrid(dgv As System.Windows.Forms.DataGridView, name As String)
            dgv.Dock = System.Windows.Forms.DockStyle.Fill
            dgv.Name = name
            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False
            dgv.AllowUserToResizeRows = False
            dgv.ReadOnly = True
            dgv.RowHeadersVisible = False
            dgv.AutoGenerateColumns = False
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
            dgv.MultiSelect = True
            dgv.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
            dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 235, 200)
            dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black
            dgv.BackgroundColor = System.Drawing.SystemColors.Window
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.None
        End Sub

        ' --- Control declarations ---
        Friend WithEvents pnlTop As System.Windows.Forms.Panel
        Friend WithEvents grpLibrary As System.Windows.Forms.GroupBox
        Friend WithEvents radGrove As System.Windows.Forms.RadioButton
        Friend WithEvents radICRP38 As System.Windows.Forms.RadioButton
        Friend WithEvents radICRP107 As System.Windows.Forms.RadioButton
        Friend WithEvents lblSearch As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents lblElement As System.Windows.Forms.Label
        Friend WithEvents cboElement As System.Windows.Forms.ComboBox
        Friend WithEvents lblCount As System.Windows.Forms.Label
        Friend WithEvents grpDangerZone As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllowEdit As System.Windows.Forms.CheckBox
        Friend WithEvents toolStrip As System.Windows.Forms.ToolStrip
        Friend WithEvents tsbExportCsv As System.Windows.Forms.ToolStripButton
        Friend WithEvents tsbExportHtml As System.Windows.Forms.ToolStripButton
        Friend WithEvents tsbSaveLibrary As System.Windows.Forms.ToolStripButton
        Friend WithEvents tsbSeparator1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents tsbUndo As System.Windows.Forms.ToolStripButton
        Friend WithEvents tsbRedo As System.Windows.Forms.ToolStripButton
        Friend WithEvents splitMain As System.Windows.Forms.SplitContainer
        Friend WithEvents dgvNuclides As System.Windows.Forms.DataGridView
        Friend WithEvents tabEmissions As System.Windows.Forms.TabControl
        Friend WithEvents tabAlphas As System.Windows.Forms.TabPage
        Friend WithEvents tabBetas As System.Windows.Forms.TabPage
        Friend WithEvents tabPhotons As System.Windows.Forms.TabPage
        Friend WithEvents tabElectrons As System.Windows.Forms.TabPage
        Friend WithEvents tabPositrons As System.Windows.Forms.TabPage
        Friend WithEvents tabProgeny As System.Windows.Forms.TabPage
        Friend WithEvents dgvAlphas As System.Windows.Forms.DataGridView
        Friend WithEvents dgvBetas As System.Windows.Forms.DataGridView
        Friend WithEvents dgvPhotons As System.Windows.Forms.DataGridView
        Friend WithEvents dgvElectrons As System.Windows.Forms.DataGridView
        Friend WithEvents dgvPositrons As System.Windows.Forms.DataGridView
        Friend WithEvents dgvProgeny As System.Windows.Forms.DataGridView
        Friend WithEvents statusStrip As System.Windows.Forms.StatusStrip
        Friend WithEvents lblStatusLibrary As System.Windows.Forms.ToolStripStatusLabel
        Friend WithEvents lblStatusSelected As System.Windows.Forms.ToolStripStatusLabel
        Friend WithEvents lblStatusDetail As System.Windows.Forms.ToolStripStatusLabel
    End Class
