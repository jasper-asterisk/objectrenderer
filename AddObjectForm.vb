Public Class AddObjectForm
    Private Sub AddObjectButton_Click(sender As Object, e As EventArgs) Handles AddObjectButton.Click
        Dim model = New Wavefront()
        Dim res = 0
        res = model.loadWaveFrontObj(FileNameTextBox.Text)

        If res <> 0 Then
            ObjectRendererForm.DebugTextBox.AppendText("Error loading file" + vbLf)
            Return
        End If

        Utilities.UpdateLoadedText(model)
        ObjectRendererForm.model = model

        ObjectRendererForm.displacement = New Numerics.Vector3(CSng(wpx.Value), CSng(-wpy.Value), CSng(wpz.Value))
        If RadianAnglesBox.Checked = True Then
            ObjectRendererForm.rotation = New Numerics.Vector3(CSng(wrx.Value), CSng(wry.Value), CSng(wrz.Value))
        Else
            ObjectRendererForm.rotation = New Numerics.Vector3(CSng(Single.DegreesToRadians(wrx.Value)), CSng(Single.DegreesToRadians(wry.Value)), CSng(Single.DegreesToRadians(wrz.Value)))
        End If

        ObjectRendererForm.scaling = New Numerics.Vector3(CSng(wsx.Value), CSng(wsy.Value), CSng(wsz.Value))

        ObjectRendererForm.Refresh()
        Cursor.Position = PointToScreen(New Point(CInt(800 / 2), CInt(540 / 2)))
        ObjectRendererForm.cursorLocked = True

        Me.Hide()
    End Sub

    Private Sub FileNameTextBox_Click(sender As Object, e As EventArgs) Handles FileNameTextBox.Click
        Dim res = OpenFileDialog.ShowDialog()
        FileNameTextBox.Text = OpenFileDialog.FileName
    End Sub
End Class