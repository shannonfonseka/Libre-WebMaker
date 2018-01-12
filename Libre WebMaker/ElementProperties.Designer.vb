<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ElementProperties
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ElementProperties))
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CodeEditor = New System.Windows.Forms.RichTextBox()
        Me.OutPut = New System.Windows.Forms.WebBrowser()
        Me.CancelElement = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'AddButton
        '
        Me.AddButton.BackColor = System.Drawing.Color.DarkMagenta
        Me.AddButton.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.AddButton.FlatAppearance.BorderColor = System.Drawing.Color.DarkMagenta
        Me.AddButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Indigo
        Me.AddButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Purple
        Me.AddButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.AddButton.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.AddButton.ForeColor = System.Drawing.Color.White
        Me.AddButton.Location = New System.Drawing.Point(584, 424)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(96, 32)
        Me.AddButton.TabIndex = 29
        Me.AddButton.TabStop = False
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = False
        '
        'CodeEditor
        '
        Me.CodeEditor.AcceptsTab = True
        Me.CodeEditor.EnableAutoDragDrop = True
        Me.CodeEditor.Font = New System.Drawing.Font("Courier New", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CodeEditor.ForeColor = System.Drawing.Color.Gray
        Me.CodeEditor.Location = New System.Drawing.Point(8, 40)
        Me.CodeEditor.Name = "CodeEditor"
        Me.CodeEditor.Size = New System.Drawing.Size(416, 416)
        Me.CodeEditor.TabIndex = 30
        Me.CodeEditor.Text = ""
        '
        'OutPut
        '
        Me.OutPut.Location = New System.Drawing.Point(440, 40)
        Me.OutPut.MinimumSize = New System.Drawing.Size(20, 20)
        Me.OutPut.Name = "OutPut"
        Me.OutPut.Size = New System.Drawing.Size(328, 376)
        Me.OutPut.TabIndex = 31
        '
        'CancelElement
        '
        Me.CancelElement.BackColor = System.Drawing.Color.Transparent
        Me.CancelElement.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.CancelElement.FlatAppearance.BorderSize = 0
        Me.CancelElement.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray
        Me.CancelElement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke
        Me.CancelElement.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CancelElement.Font = New System.Drawing.Font("Helvetica Neue", 11.25!)
        Me.CancelElement.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.CancelElement.Location = New System.Drawing.Point(680, 424)
        Me.CancelElement.Name = "CancelElement"
        Me.CancelElement.Size = New System.Drawing.Size(80, 32)
        Me.CancelElement.TabIndex = 32
        Me.CancelElement.TabStop = False
        Me.CancelElement.Text = "Cancel"
        Me.CancelElement.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(8, 8)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(56, 24)
        Me.Button1.TabIndex = 33
        Me.Button1.Text = "Undo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(64, 8)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(64, 24)
        Me.Button2.TabIndex = 34
        Me.Button2.Text = "Redo"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(352, 8)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(72, 24)
        Me.Button3.TabIndex = 35
        Me.Button3.Text = "Select All"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'ElementProperties
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(780, 467)
        Me.ControlBox = False
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.CancelElement)
        Me.Controls.Add(Me.OutPut)
        Me.Controls.Add(Me.CodeEditor)
        Me.Controls.Add(Me.AddButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ElementProperties"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " Properties"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents CodeEditor As System.Windows.Forms.RichTextBox
    Friend WithEvents OutPut As System.Windows.Forms.WebBrowser
    Friend WithEvents CancelElement As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
End Class
