Public Class EditorWindow
    Private Sub EditorWindow_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

Private Sub RichTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextEditor.TextChanged
    Me.SiteLabel.Text = Me.OutPut.DocumentTitle()
        Me.OutPut.DocumentText = Me.TextEditor.Text
        Me.Text = "Libre® WebMaker™ - Webstite Editor Window - " + Me.OutPut.DocumentTitle()
    End Sub

    Private Sub UndoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoButton.Click
        Me.TextEditor.Undo()
    End Sub

    Private Sub RedoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoButton.Click
        Me.TextEditor.Redo()
    End Sub

    Private Sub BackButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackButton.Click
        Me.OutPut.GoBack()
    End Sub

    Private Sub ForwardButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ForwardButton.Click
        Me.OutPut.GoForward()
    End Sub

    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click
        Me.OutPut.DocumentText = Me.TextEditor.Text
        Me.SiteLabel.Text = Me.OutPut.DocumentTitle()
        Me.Text = "Libre® WebMaker™ - Webstite Editor Window - " + Me.OutPut.DocumentTitle()
    End Sub

    Private Sub ToolBar_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddElementButton.Click
        AddElements.Show()
        AddElements.Focus()
        ElementProperties.Hide()
    End Sub

    Private Sub AddElementsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddElements2.Click
        AddElements.Show()
        AddElements.Focus()
        ElementProperties.Hide()
    End Sub

    Private Sub CopyButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyButton.Click
        TextEditor.Copy()
    End Sub

    Private Sub PasteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteButton.Click
        TextEditor.Paste()
    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click
        TextEditor.Clear()
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllToolStripMenuItem.Click
        TextEditor.SelectAll()
    End Sub

    Private Sub UndoButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoButton2.Click
        TextEditor.Undo()
    End Sub

    Private Sub RedoButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoButton2.Click
        TextEditor.Redo()
    End Sub

    Private Sub CutButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutButton.Click
        TextEditor.Cut()
    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        If TextEditor.Text.Length > 0 Then
            SaveFileDialog1.ShowDialog()
        End If
    End Sub

    Private Sub SaveFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SaveFileDialog1.FileOk
        My.Computer.FileSystem.WriteAllText(SaveFileDialog1.FileName, TextEditor.Text, False)
        MsgBox("File Saved")
    End Sub

    Private Sub Help1Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Help1Button.Click
        AboutBox.Show()
        AboutBox.Focus()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RunCmdButton.Click
        If CmdPrompt.Text = "Command - <<<<<button>" Then
            TextEditor.Text += (Environment.NewLine + "<input name='Button1' style='width: 50px; height: 30px; font-family: Arial; font-size: small; color: White; background-color: Black' type='button' value='Button'>" + Environment.NewLine)
        Else
            MessageBox.Show("Invalid COMMAND INPUT Entered! Please Re-enter")
        End If
    End Sub

    Private Sub CmdPrompt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPrompt.TextChanged
        If CmdPrompt.Text = "Command - <<<<<" Or CmdPrompt.TextLength <= 15 Then
            RunCmdButton.Enabled = False
        Else
            RunCmdButton.Enabled = True
        End If
    End Sub

    Private Sub BackButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackButton2.Click
        OutPut.GoBack()
    End Sub

    Private Sub ForwardButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ForwardButton2.Click
        OutPut.GoForward()
    End Sub

    Private Sub RefreshButtonItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButtonItem.Click
        OutPut.Refresh()
    End Sub

    Private Sub NewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewButton.Click
        Dim f As New EditorWindow
        f.Show()
    End Sub
End Class