Imports System.Numerics
Public Class ObjectRendererForm
    Dim cameraPos As New Vector3(0, 0, 0)
    Dim cameraRot As New Vector3(0, 0, 0)
    Dim fov As Double = MathF.PI / 2

    Dim moveVector As New Vector3(0, 0, 0)
    Dim targetMoveVector As New Vector3(0, 0, 0)
    Dim acceleration As Single = 0.1F
    Dim maxSpeed As Single = 1.0F

    Dim commonClock As Integer = CInt(1000 / 120.0F)

    Public cursorLocked As Boolean = False
    Public renderMode As UShort = 4
    Dim clearSky As Boolean = True

    Public model As New Wavefront()
    Public displacement As New Vector3(0)
    Public rotation As New Vector3(0)
    Public scaling As New Vector3(1)

    Public graphics As BufferedGraphics
    Public rendererWindowSize As New Size(Me.Width - 260, Me.Height - 110)

    Shadows Sub Load() Handles MyBase.Shown
        graphics = BufferedGraphicsManager.Current.Allocate(CreateGraphics, New Rectangle(New Point(0, 0), New Size(rendererWindowSize.Width, rendererWindowSize.Height)))
        MovementTimer.Interval = commonClock
        RenderClock.Interval = commonClock

        MovementTimer.Start()
        RenderClock.Start()

        AddObjectForm.Show()
    End Sub

    Shadows Sub Resize() Handles MyBase.Resize
        rendererWindowSize = New Size(Me.Width - 260, Me.Height - 110)
        graphics = BufferedGraphicsManager.Current.Allocate(CreateGraphics, New Rectangle(New Point(0, 0), New Size(rendererWindowSize.Width, rendererWindowSize.Height)))
    End Sub

    Sub inputKeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                Me.cursorLocked = Not Me.cursorLocked
            Case Keys.F2
                Me.clearSky = Not clearSky
            Case Keys.Space
                targetMoveVector.Y = -maxSpeed
            Case Keys.C
                targetMoveVector.Y = maxSpeed
            Case Keys.A
                targetMoveVector.X = maxSpeed
            Case Keys.D
                targetMoveVector.X = -maxSpeed
            Case Keys.W
                targetMoveVector.Z = maxSpeed
            Case Keys.S
                targetMoveVector.Z = -maxSpeed

            Case Keys.Up
                renderMode += 1US : RenderModeSelector.Value = renderMode
            Case Keys.Down
                If renderMode > 1 Then
                    renderMode -= 1US : RenderModeSelector.Value = renderMode
                End If
        End Select

        e.Handled = True
        e.SuppressKeyPress = True
    End Sub
    Sub inputKeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.A
                targetMoveVector.X = 0
            Case Keys.D
                targetMoveVector.X = 0
            Case Keys.W
                targetMoveVector.Z = 0
            Case Keys.S
                targetMoveVector.Z = 0
            Case Keys.Space
                targetMoveVector.Y = 0
            Case Keys.C
                targetMoveVector.Y = 0
        End Select
    End Sub
    Sub UpdateMouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove
        If Me.cursorLocked = True Then
            cameraRot.X -= CSng((e.X - CInt(rendererWindowSize.Width / 2)) / 300)
            cameraRot.Y -= CSng((e.Y - CInt(rendererWindowSize.Height / 2)) / 300)

            cameraRot.X = CSng(cameraRot.X Mod Math.PI * 2)
            cameraRot.Y = CSng(Math.Clamp(cameraRot.Y, -Math.PI / 2, Math.PI / 2))
            Cursor.Position = PointToScreen(New Point(CInt(rendererWindowSize.Width / 2), CInt(rendererWindowSize.Height / 2)))

            CamRX.Text = CStr(Double.RadiansToDegrees(cameraRot.X))
            CamRY.Text = CStr(Double.RadiansToDegrees(cameraRot.Y))
        End If
    End Sub
    Private Sub RenderModeSelector_ValueChanged(sender As Object, e As EventArgs) Handles RenderModeSelector.ValueChanged
        renderMode = CUShort(RenderModeSelector.Value)
    End Sub
    Sub ChangeFov(sender As Object, e As MouseEventArgs) Handles MyBase.MouseWheel
        Me.fov = Math.Clamp(Me.fov - (e.Delta / 1000), 0.05, Math.PI - 0.05)
    End Sub
    Sub showCameraPositions()
        CamPX.Text = CStr(cameraPos.X)
        CamPY.Text = CStr(-cameraPos.Y)
        CamPZ.Text = CStr(cameraPos.Z)
    End Sub
    Private Sub AddModelButton_Click(sender As Object, e As EventArgs) Handles AddModelButton.Click
        Me.ActiveControl = RenderModeSelector.ActiveControl
        Me.cursorLocked = False
        AddObjectForm.Show()
    End Sub
    Private Sub MovementTimer_Tick(sender As Object, e As EventArgs) Handles MovementTimer.Tick
        moveVector = Vector3.Lerp(moveVector, targetMoveVector, acceleration)
        cameraPos += Utilities.MoveRelativeToCamera(moveVector, cameraRot)
        showCameraPositions()
    End Sub
    Private Sub AccelerationSlider_Scroll(sender As Object, e As EventArgs) Handles AccelerationSlider.Scroll
        acceleration = CSng(AccelerationSlider.Value / 100)
    End Sub
    Private Sub MaxSpeedBar_Scroll(sender As Object, e As EventArgs) Handles MaxSpeedBar.Scroll
        maxSpeed = CSng(MaxSpeedBar.Value / 20)
    End Sub
    Private Sub RenderClock_Tick(sender As Object, e As EventArgs) Handles RenderClock.Tick
        Utilities.RenderModel(model, graphics.Graphics, renderMode, cameraRot, cameraPos, fov, displacement, rotation, scaling)
        graphics.Render()
        If clearSky = True Then
            graphics.Graphics.Clear(Color.Black)
        End If
    End Sub

End Class
