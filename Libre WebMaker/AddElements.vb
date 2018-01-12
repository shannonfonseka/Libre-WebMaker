Public Class AddElements

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    Private Sub ButtonElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = ButtonElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<input name='Button1' style='width: 50px; height: 30px; font-family: Arial; font-size: small; color: White; background-color: Black' type='button' value='Button'>"
        Me.Hide()
    End Sub

    Private Sub CheckboxElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckboxElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = CheckboxElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<input name='Checkbox1' style='width: 20px; height: 20px' type='checkbox'><font face= Arial>Enter Custom Text</font></checkbox>"
        Me.Hide()
    End Sub

    Private Sub FileElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = FileElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form><font face = Arial>Enter a file</font></form><input name='File1' style='width: 250px; height: 30px' type='file'>"
        Me.Hide()
    End Sub

    Private Sub ImageElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImageElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = ImageElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<img src='' alt='' height='10' width='10' />"
        Me.Hide()
    End Sub

    Private Sub PasswordElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = PasswordElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form><font face = Arial>Enter password here</font></form><input name='Password1' type='password' style='width: 200px; height: 20px'/>"
        Me.Hide()
    End Sub

    Private Sub RadioElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = RadioElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<input checked='true' name='Radio1' style='width: 30px; height: 20px' type='radio'><font face= Arial>Select option</font>"
        Me.Hide()
    End Sub

    Private Sub ResetElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = ResetElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<input name='Reset1' style='width: 50px; height: 30px' type='reset' value='reset'>"
        Me.Hide()
    End Sub

    Private Sub SubmitElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SubmitElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = SubmitElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<input name='Submit1' style='width: 50px; height: 30px' type='submit' value='submit'>"
        Me.Hide()
    End Sub

    Private Sub TextboxElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextboxElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = TextboxElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form><font face= Arial>Enter you name</font></form><input name='Text1' style='width: 140px; height: 20px; font-family: Courier New; color: Gray; font-style: normal; font-size: 15' type='text'>"
        Me.Hide()
    End Sub

    Private Sub DropdownElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DropdownElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = DropdownElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<select name='Select1' style='width: 100px; height: 10px; font-family: Times New Roman'><option>Selection 1</option>'><option>Selection 2</option><option>Selection 3</option><option>Selection 4</option></select>"
        Me.Hide()
    End Sub

    Private Sub FormElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FormElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = FormElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form method='post' action=''></form>"
        Me.Hide()
    End Sub

    Private Sub GroupboxElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupboxElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = GroupboxElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form method='post' style='font-family: Arial; font-size: small; font-style: normal; color: #000000'><fieldset name='Group1' style='width: 100px; height: 100px'><legend>Group box</legend></fieldset></form>"
        Me.Hide()
    End Sub

    Private Sub LabelElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = LabelElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<label id='Label1' style='font-family: Arial; font-size: small; font-style: normal; color: #000000; text-decoration: none; background-color: #FFFFFF'>Enter custom label</label>"
        Me.Hide()
    End Sub

    Private Sub TxtAreaElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtAreaElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = TxtAreaElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<form method='post'><textarea cols='30' name='TextArea1' rows='2' style='font-family: Arial; font-size: small; font-style: normal; color: #000000; text-decoration: none'>Enter text here</textarea></form>"
        Me.Hide()
    End Sub

    Private Sub DivElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DivElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = DivElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<div></div>"
        Me.Hide()
    End Sub

    Private Sub SpanElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpanElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = SpanElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<span></span>"
        Me.Hide()
    End Sub

    Private Sub PageBElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PageBElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = PageBElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<br />"
        Me.Hide()
    End Sub

    Private Sub HorizLineElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HorizLineElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = HorizLineElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<hr/>"
        Me.Hide()
    End Sub

    Private Sub ParagElement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ParagElement.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = ParagElement.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<p></p>"
        Me.Hide()
    End Sub

    Private Sub HButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HButton.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = HButton.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<h1><font face= Arial>Enter Title here</font></h1>"
        Me.Hide()
    End Sub

    Private Sub FontButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FontButton.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = FontButton.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<font face= Arial>Enter Custom Text</font>"
        Me.Hide()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BGCol.Click
        ElementProperties.Show()
        ElementProperties.Focus()
        ElementProperties.Text = BGCol.Text & " Properties"
        ElementProperties.CodeEditor.Text = "<body bgcolor ='black'></body>"
        Me.Hide()
    End Sub

    Private Sub Button1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.MouseHover
        Me.BackColor = Color.DodgerBlue()
        Me.InputPanel.Show()
        Me.FormControl.Hide()
        Me.HTMLPanel.Hide()
        Me.BasicTagsPanel.Hide()
        Me.Label1.Text = Button1.Text()
    End Sub

    Private Sub Button2_MouseHover1(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.MouseHover
        Me.BackColor = Color.Orange()
        Me.InputPanel.Hide()
        Me.FormControl.Show()
        Me.HTMLPanel.Hide()
        Me.BasicTagsPanel.Hide()
        Me.Label1.Text = Button2.Text()
    End Sub

    Private Sub Button3_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button3.MouseHover
        Me.BackColor = Color.DarkMagenta()
        Me.InputPanel.Hide()
        Me.FormControl.Hide()
        Me.HTMLPanel.Show()
        Me.BasicTagsPanel.Hide()
        Me.Label1.Text = Button3.Text()
    End Sub

    Private Sub Button4_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button4.MouseHover
        Me.BackColor = Color.Green()
        Me.InputPanel.Hide()
        Me.FormControl.Hide()
        Me.HTMLPanel.Hide()
        Me.BasicTagsPanel.Show()
        Me.Label1.Text = Button4.Text()
    End Sub
End Class
