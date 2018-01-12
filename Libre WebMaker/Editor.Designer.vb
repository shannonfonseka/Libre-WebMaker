<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditorWindow
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EditorWindow))
        Me.Help1Button = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.TextEditor = New System.Windows.Forms.RichTextBox()
        Me.TextOpt = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddElements2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.CutButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopyButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.PasteButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.UndoButton2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.RedoButton2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.SelectAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.DeleteButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.Help = New System.Windows.Forms.ToolStripMenuItem()
        Me.OutPut = New System.Windows.Forms.WebBrowser()
        Me.WebBrowOpt = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.InspectElementButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenInNewWindowToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LibreWebBrowserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DefaultBrowserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.BackButton2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ForwardButton2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.RefreshButtonItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.HelpItemButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.RedoButton = New System.Windows.Forms.Button()
        Me.UndoButton = New System.Windows.Forms.Button()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.ForwardButton = New System.Windows.Forms.Button()
        Me.RefreshButton = New System.Windows.Forms.Button()
        Me.SiteLabel = New System.Windows.Forms.Label()
        Me.AddElementButton = New System.Windows.Forms.Button()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.RunCmdButton = New System.Windows.Forms.Button()
        Me.CmdPrompt = New System.Windows.Forms.RichTextBox()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.NewButton = New System.Windows.Forms.ToolStripMenuItem()
        Me.TextOpt.SuspendLayout()
        Me.WebBrowOpt.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Help1Button
        '
        Me.Help1Button.BackColor = System.Drawing.Color.Transparent
        Me.Help1Button.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Help1Button.FlatAppearance.BorderSize = 0
        Me.Help1Button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.Help1Button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.Help1Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Help1Button.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.Help1Button.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Help1Button.Location = New System.Drawing.Point(248, 0)
        Me.Help1Button.Name = "Help1Button"
        Me.Help1Button.Size = New System.Drawing.Size(80, 32)
        Me.Help1Button.TabIndex = 3
        Me.Help1Button.Text = "About"
        Me.Help1Button.UseVisualStyleBackColor = False
        '
        'SaveButton
        '
        Me.SaveButton.BackColor = System.Drawing.Color.Transparent
        Me.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SaveButton.FlatAppearance.BorderSize = 0
        Me.SaveButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.SaveButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SaveButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.SaveButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.SaveButton.Location = New System.Drawing.Point(968, 0)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(80, 32)
        Me.SaveButton.TabIndex = 6
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = False
        '
        'TextEditor
        '
        Me.TextEditor.AcceptsTab = True
        Me.TextEditor.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TextEditor.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextEditor.ContextMenuStrip = Me.TextOpt
        Me.TextEditor.Cursor = System.Windows.Forms.Cursors.Cross
        Me.TextEditor.EnableAutoDragDrop = True
        Me.TextEditor.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextEditor.ForeColor = System.Drawing.Color.DimGray
        Me.TextEditor.HideSelection = False
        Me.TextEditor.Location = New System.Drawing.Point(8, 32)
        Me.TextEditor.Name = "TextEditor"
        Me.TextEditor.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical
        Me.TextEditor.ShortcutsEnabled = False
        Me.TextEditor.ShowSelectionMargin = True
        Me.TextEditor.Size = New System.Drawing.Size(648, 464)
        Me.TextEditor.TabIndex = 10
        Me.TextEditor.Text = resources.GetString("TextEditor.Text")
        '
        'TextOpt
        '
        Me.TextOpt.BackColor = System.Drawing.Color.White
        Me.TextOpt.DropShadowEnabled = False
        Me.TextOpt.Font = New System.Drawing.Font("Helvetica Neue", 10.0!)
        Me.TextOpt.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddElements2, Me.ToolStripSeparator1, Me.NewButton, Me.ToolStripSeparator7, Me.CutButton, Me.CopyButton, Me.PasteButton, Me.ToolStripSeparator2, Me.UndoButton2, Me.RedoButton2, Me.SelectAllToolStripMenuItem, Me.ToolStripSeparator4, Me.DeleteButton, Me.ToolStripSeparator3, Me.Help})
        Me.TextOpt.Name = "TextOpt"
        Me.TextOpt.ShowImageMargin = False
        Me.TextOpt.Size = New System.Drawing.Size(272, 276)
        Me.TextOpt.Text = "Options"
        '
        'AddElements2
        '
        Me.AddElements2.BackColor = System.Drawing.Color.Plum
        Me.AddElements2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.AddElements2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.AddElements2.Name = "AddElements2"
        Me.AddElements2.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
                    Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.AddElements2.Size = New System.Drawing.Size(271, 22)
        Me.AddElements2.Text = "Add Elements to Site"
        Me.AddElements2.ToolTipText = "Add elements to site in just one click"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(268, 6)
        '
        'CutButton
        '
        Me.CutButton.Name = "CutButton"
        Me.CutButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.CutButton.Size = New System.Drawing.Size(271, 22)
        Me.CutButton.Text = "Cut"
        '
        'CopyButton
        '
        Me.CopyButton.Name = "CopyButton"
        Me.CopyButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.CopyButton.Size = New System.Drawing.Size(271, 22)
        Me.CopyButton.Text = "Copy"
        '
        'PasteButton
        '
        Me.PasteButton.Name = "PasteButton"
        Me.PasteButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V), System.Windows.Forms.Keys)
        Me.PasteButton.Size = New System.Drawing.Size(271, 22)
        Me.PasteButton.Text = "Paste"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(268, 6)
        '
        'UndoButton2
        '
        Me.UndoButton2.Name = "UndoButton2"
        Me.UndoButton2.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Z), System.Windows.Forms.Keys)
        Me.UndoButton2.Size = New System.Drawing.Size(271, 22)
        Me.UndoButton2.Text = "Undo"
        '
        'RedoButton2
        '
        Me.RedoButton2.Name = "RedoButton2"
        Me.RedoButton2.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Y), System.Windows.Forms.Keys)
        Me.RedoButton2.Size = New System.Drawing.Size(271, 22)
        Me.RedoButton2.Text = "Redo"
        '
        'SelectAllToolStripMenuItem
        '
        Me.SelectAllToolStripMenuItem.Name = "SelectAllToolStripMenuItem"
        Me.SelectAllToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.SelectAllToolStripMenuItem.Size = New System.Drawing.Size(271, 22)
        Me.SelectAllToolStripMenuItem.Text = "Select All"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(268, 6)
        '
        'DeleteButton
        '
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Shift Or System.Windows.Forms.Keys.Delete), System.Windows.Forms.Keys)
        Me.DeleteButton.Size = New System.Drawing.Size(271, 22)
        Me.DeleteButton.Text = "Delete"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(268, 6)
        '
        'Help
        '
        Me.Help.Name = "Help"
        Me.Help.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.Help.Size = New System.Drawing.Size(271, 22)
        Me.Help.Text = "Help"
        Me.Help.ToolTipText = "Need help?"
        '
        'OutPut
        '
        Me.OutPut.ContextMenuStrip = Me.WebBrowOpt
        Me.OutPut.IsWebBrowserContextMenuEnabled = False
        Me.OutPut.Location = New System.Drawing.Point(664, 32)
        Me.OutPut.MinimumSize = New System.Drawing.Size(20, 20)
        Me.OutPut.Name = "OutPut"
        Me.OutPut.ScriptErrorsSuppressed = True
        Me.OutPut.Size = New System.Drawing.Size(384, 480)
        Me.OutPut.TabIndex = 7
        Me.OutPut.TabStop = False
        Me.OutPut.WebBrowserShortcutsEnabled = False
        '
        'WebBrowOpt
        '
        Me.WebBrowOpt.DropShadowEnabled = False
        Me.WebBrowOpt.Font = New System.Drawing.Font("Helvetica Neue", 10.0!)
        Me.WebBrowOpt.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InspectElementButton, Me.OpenInNewWindowToolStripMenuItem, Me.ToolStripSeparator5, Me.BackButton2, Me.ForwardButton2, Me.RefreshButtonItem, Me.ToolStripSeparator6, Me.HelpItemButton})
        Me.WebBrowOpt.Name = "WebBrowOpt"
        Me.WebBrowOpt.ShowImageMargin = False
        Me.WebBrowOpt.Size = New System.Drawing.Size(209, 148)
        '
        'InspectElementButton
        '
        Me.InspectElementButton.Name = "InspectElementButton"
        Me.InspectElementButton.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
                    Or System.Windows.Forms.Keys.I), System.Windows.Forms.Keys)
        Me.InspectElementButton.Size = New System.Drawing.Size(208, 22)
        Me.InspectElementButton.Text = "Inspect Site"
        '
        'OpenInNewWindowToolStripMenuItem
        '
        Me.OpenInNewWindowToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LibreWebBrowserToolStripMenuItem, Me.DefaultBrowserToolStripMenuItem})
        Me.OpenInNewWindowToolStripMenuItem.Name = "OpenInNewWindowToolStripMenuItem"
        Me.OpenInNewWindowToolStripMenuItem.Size = New System.Drawing.Size(208, 22)
        Me.OpenInNewWindowToolStripMenuItem.Text = "Open in New Window"
        '
        'LibreWebBrowserToolStripMenuItem
        '
        Me.LibreWebBrowserToolStripMenuItem.Name = "LibreWebBrowserToolStripMenuItem"
        Me.LibreWebBrowserToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.LibreWebBrowserToolStripMenuItem.Text = "Libre WebBrowser"
        '
        'DefaultBrowserToolStripMenuItem
        '
        Me.DefaultBrowserToolStripMenuItem.Name = "DefaultBrowserToolStripMenuItem"
        Me.DefaultBrowserToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.DefaultBrowserToolStripMenuItem.Text = "Default Browser"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(205, 6)
        '
        'BackButton2
        '
        Me.BackButton2.Name = "BackButton2"
        Me.BackButton2.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.B), System.Windows.Forms.Keys)
        Me.BackButton2.Size = New System.Drawing.Size(208, 22)
        Me.BackButton2.Text = "Back"
        '
        'ForwardButton2
        '
        Me.ForwardButton2.Name = "ForwardButton2"
        Me.ForwardButton2.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.ForwardButton2.Size = New System.Drawing.Size(208, 22)
        Me.ForwardButton2.Text = "Forward"
        '
        'RefreshButtonItem
        '
        Me.RefreshButtonItem.Name = "RefreshButtonItem"
        Me.RefreshButtonItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.RefreshButtonItem.Size = New System.Drawing.Size(208, 22)
        Me.RefreshButtonItem.Text = "Refresh"
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(205, 6)
        '
        'HelpItemButton
        '
        Me.HelpItemButton.Name = "HelpItemButton"
        Me.HelpItemButton.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.HelpItemButton.Size = New System.Drawing.Size(208, 22)
        Me.HelpItemButton.Text = "Help"
        '
        'RedoButton
        '
        Me.RedoButton.BackColor = System.Drawing.Color.White
        Me.RedoButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RedoButton.FlatAppearance.BorderSize = 0
        Me.RedoButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.RedoButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.RedoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RedoButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.RedoButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.RedoButton.Location = New System.Drawing.Point(888, 0)
        Me.RedoButton.Name = "RedoButton"
        Me.RedoButton.Size = New System.Drawing.Size(80, 32)
        Me.RedoButton.TabIndex = 5
        Me.RedoButton.Text = "Redo"
        Me.RedoButton.UseVisualStyleBackColor = False
        '
        'UndoButton
        '
        Me.UndoButton.BackColor = System.Drawing.Color.White
        Me.UndoButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.UndoButton.FlatAppearance.BorderSize = 0
        Me.UndoButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.UndoButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.UndoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.UndoButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.UndoButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.UndoButton.Location = New System.Drawing.Point(808, 0)
        Me.UndoButton.Name = "UndoButton"
        Me.UndoButton.Size = New System.Drawing.Size(80, 32)
        Me.UndoButton.TabIndex = 4
        Me.UndoButton.Text = "Undo"
        Me.UndoButton.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Transparent
        Me.BackButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.BackButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.BackButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.BackButton.Location = New System.Drawing.Point(888, 512)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(80, 32)
        Me.BackButton.TabIndex = 7
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'ForwardButton
        '
        Me.ForwardButton.BackColor = System.Drawing.Color.Transparent
        Me.ForwardButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ForwardButton.FlatAppearance.BorderSize = 0
        Me.ForwardButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.ForwardButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.ForwardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ForwardButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.ForwardButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.ForwardButton.Location = New System.Drawing.Point(968, 512)
        Me.ForwardButton.Name = "ForwardButton"
        Me.ForwardButton.Size = New System.Drawing.Size(80, 32)
        Me.ForwardButton.TabIndex = 8
        Me.ForwardButton.Text = "Forward"
        Me.ForwardButton.UseVisualStyleBackColor = False
        '
        'RefreshButton
        '
        Me.RefreshButton.BackColor = System.Drawing.Color.Transparent
        Me.RefreshButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RefreshButton.FlatAppearance.BorderSize = 0
        Me.RefreshButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro
        Me.RefreshButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.RefreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RefreshButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.RefreshButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.RefreshButton.Location = New System.Drawing.Point(664, 512)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(80, 32)
        Me.RefreshButton.TabIndex = 9
        Me.RefreshButton.Text = "Refresh"
        Me.RefreshButton.UseVisualStyleBackColor = False
        '
        'SiteLabel
        '
        Me.SiteLabel.AutoSize = True
        Me.SiteLabel.BackColor = System.Drawing.Color.Transparent
        Me.SiteLabel.Font = New System.Drawing.Font("Helvetica Neue", 9.0!)
        Me.SiteLabel.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.SiteLabel.Location = New System.Drawing.Point(672, 8)
        Me.SiteLabel.Name = "SiteLabel"
        Me.SiteLabel.Size = New System.Drawing.Size(54, 14)
        Me.SiteLabel.TabIndex = 17
        Me.SiteLabel.Text = "Site Title"
        '
        'AddElementButton
        '
        Me.AddElementButton.BackColor = System.Drawing.Color.Transparent
        Me.AddElementButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.AddElementButton.FlatAppearance.BorderSize = 0
        Me.AddElementButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Violet
        Me.AddElementButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Plum
        Me.AddElementButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.AddElementButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.AddElementButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.AddElementButton.Location = New System.Drawing.Point(72, 0)
        Me.AddElementButton.Name = "AddElementButton"
        Me.AddElementButton.Size = New System.Drawing.Size(174, 32)
        Me.AddElementButton.TabIndex = 18
        Me.AddElementButton.TabStop = False
        Me.AddElementButton.Text = "Add Elements to Site"
        Me.AddElementButton.UseVisualStyleBackColor = False
        '
        'SaveFileDialog1
        '
        Me.SaveFileDialog1.DefaultExt = "html"
        Me.SaveFileDialog1.Filter = "Libre Web Document File | *.libwed;"
        Me.SaveFileDialog1.InitialDirectory = "C:\Documents\"
        Me.SaveFileDialog1.Title = "Save yous website as..."
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PictureBox1.Location = New System.Drawing.Point(11, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(52, 24)
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.Controls.Add(Me.RunCmdButton)
        Me.Panel1.Controls.Add(Me.CmdPrompt)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(8, 496)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(648, 48)
        Me.Panel1.TabIndex = 22
        '
        'RunCmdButton
        '
        Me.RunCmdButton.BackColor = System.Drawing.Color.White
        Me.RunCmdButton.Enabled = False
        Me.RunCmdButton.ForeColor = System.Drawing.Color.Black
        Me.RunCmdButton.Location = New System.Drawing.Point(600, 8)
        Me.RunCmdButton.Name = "RunCmdButton"
        Me.RunCmdButton.Size = New System.Drawing.Size(40, 32)
        Me.RunCmdButton.TabIndex = 1
        Me.RunCmdButton.Text = "&Run"
        Me.RunCmdButton.UseVisualStyleBackColor = False
        '
        'CmdPrompt
        '
        Me.CmdPrompt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CmdPrompt.DetectUrls = False
        Me.CmdPrompt.Font = New System.Drawing.Font("Complex", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdPrompt.HideSelection = False
        Me.CmdPrompt.Location = New System.Drawing.Point(8, 8)
        Me.CmdPrompt.Multiline = False
        Me.CmdPrompt.Name = "CmdPrompt"
        Me.CmdPrompt.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical
        Me.CmdPrompt.ShortcutsEnabled = False
        Me.CmdPrompt.Size = New System.Drawing.Size(584, 32)
        Me.CmdPrompt.TabIndex = 0
        Me.CmdPrompt.Text = "Command - <<<<<"
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(268, 6)
        '
        'NewButton
        '
        Me.NewButton.Name = "NewButton"
        Me.NewButton.Size = New System.Drawing.Size(271, 22)
        Me.NewButton.Text = "New Document"
        '
        'EditorWindow
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1056, 551)
        Me.Controls.Add(Me.SiteLabel)
        Me.Controls.Add(Me.OutPut)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.RefreshButton)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ForwardButton)
        Me.Controls.Add(Me.TextEditor)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.AddElementButton)
        Me.Controls.Add(Me.UndoButton)
        Me.Controls.Add(Me.RedoButton)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.Help1Button)
        Me.ForeColor = System.Drawing.SystemColors.Control
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "EditorWindow"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Libre® WebMaker™ - Webstite Editor Window"
        Me.TextOpt.ResumeLayout(False)
        Me.WebBrowOpt.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Help1Button As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents TextEditor As System.Windows.Forms.RichTextBox
    Friend WithEvents OutPut As System.Windows.Forms.WebBrowser
    Friend WithEvents RedoButton As System.Windows.Forms.Button
    Friend WithEvents UndoButton As System.Windows.Forms.Button
    Friend WithEvents BackButton As System.Windows.Forms.Button
    Friend WithEvents ForwardButton As System.Windows.Forms.Button
    Friend WithEvents RefreshButton As System.Windows.Forms.Button
    Friend WithEvents SiteLabel As System.Windows.Forms.Label
    Friend WithEvents AddElementButton As System.Windows.Forms.Button
    Friend WithEvents TextOpt As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddElements2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents CopyButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PasteButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents DeleteButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents Help As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UndoButton2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RedoButton2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SelectAllToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents CutButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CmdPrompt As System.Windows.Forms.RichTextBox
    Friend WithEvents WebBrowOpt As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents InspectElementButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OpenInNewWindowToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LibreWebBrowserToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DefaultBrowserToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BackButton2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ForwardButton2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RefreshButtonItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents HelpItemButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RunCmdButton As System.Windows.Forms.Button
    Friend WithEvents NewButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator

End Class
