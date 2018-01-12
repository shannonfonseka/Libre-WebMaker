Public Class ElementProperties

    Private Sub TextEditor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CodeEditor.TextChanged
        Me.OutPut.DocumentText = CodeEditor.Text()
    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click
        EditorWindow.TextEditor.Text += (Environment.NewLine + Me.CodeEditor.Text + Environment.NewLine)
        Me.Close()
        AddElements.Close()
    End Sub

    Private Sub CancelElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelElement.Click
        AddElements.Show()
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        CodeEditor.Undo()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        CodeEditor.Redo()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.CodeEditor.SelectAll()
    End Sub
End Class