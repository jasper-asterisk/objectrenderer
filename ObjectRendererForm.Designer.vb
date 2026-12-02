<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ObjectRendererForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim ReturnLabel As Label
        MovementTimer = New Timer(components)
        RenderClock = New Timer(components)
        RenderModeSelector = New NumericUpDown()
        RenderModeLabel = New Label()
        CameraPosLabel = New Label()
        Label2 = New Label()
        CamPX = New TextBox()
        CamPY = New TextBox()
        CamPZ = New TextBox()
        CamRX = New TextBox()
        CamRY = New TextBox()
        CamRZ = New TextBox()
        AddModelButton = New Button()
        AccelerationSlider = New TrackBar()
        MaxSpeedBar = New TrackBar()
        Label1 = New Label()
        Label3 = New Label()
        DebugTextBox = New RichTextBox()
        ReturnLabel = New Label()
        CType(RenderModeSelector, ComponentModel.ISupportInitialize).BeginInit()
        CType(AccelerationSlider, ComponentModel.ISupportInitialize).BeginInit()
        CType(MaxSpeedBar, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ReturnLabel
        ' 
        ReturnLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ReturnLabel.AutoSize = True
        ReturnLabel.Font = New Font("SimSun", 10F)
        ReturnLabel.ForeColor = Color.White
        ReturnLabel.Location = New Point(850, 579)
        ReturnLabel.Name = "ReturnLabel"
        ReturnLabel.Size = New Size(182, 14)
        ReturnLabel.TabIndex = 20
        ReturnLabel.Text = "To toggle mouse, Press f1" & vbCrLf
        ' 
        ' MovementTimer
        ' 
        MovementTimer.Interval = 10
        ' 
        ' RenderClock
        ' 
        RenderClock.Interval = 16
        ' 
        ' RenderModeSelector
        ' 
        RenderModeSelector.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        RenderModeSelector.BorderStyle = BorderStyle.FixedSingle
        RenderModeSelector.Font = New Font("SimSun", 10F)
        RenderModeSelector.Location = New Point(118, 570)
        RenderModeSelector.Name = "RenderModeSelector"
        RenderModeSelector.Size = New Size(103, 23)
        RenderModeSelector.TabIndex = 0
        RenderModeSelector.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' RenderModeLabel
        ' 
        RenderModeLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        RenderModeLabel.AutoSize = True
        RenderModeLabel.Font = New Font("SimSun", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RenderModeLabel.ForeColor = Color.White
        RenderModeLabel.Location = New Point(118, 551)
        RenderModeLabel.Name = "RenderModeLabel"
        RenderModeLabel.Size = New Size(103, 16)
        RenderModeLabel.TabIndex = 2
        RenderModeLabel.Text = "Render mode:"
        ' 
        ' CameraPosLabel
        ' 
        CameraPosLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CameraPosLabel.AutoSize = True
        CameraPosLabel.BackColor = Color.Transparent
        CameraPosLabel.Font = New Font("SimSun", 11F)
        CameraPosLabel.ForeColor = Color.White
        CameraPosLabel.Location = New Point(290, 552)
        CameraPosLabel.Name = "CameraPosLabel"
        CameraPosLabel.Size = New Size(135, 15)
        CameraPosLabel.TabIndex = 12
        CameraPosLabel.Text = "Camera position:"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("SimSun", 11F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(575, 551)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 15)
        Label2.TabIndex = 13
        Label2.Text = "Camera rotation:"
        ' 
        ' CamPX
        ' 
        CamPX.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamPX.BorderStyle = BorderStyle.FixedSingle
        CamPX.Font = New Font("SimSun", 10F)
        CamPX.Location = New Point(229, 571)
        CamPX.Name = "CamPX"
        CamPX.ReadOnly = True
        CamPX.Size = New Size(78, 23)
        CamPX.TabIndex = 14
        CamPX.TabStop = False
        CamPX.Text = "0"
        ' 
        ' CamPY
        ' 
        CamPY.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamPY.BorderStyle = BorderStyle.FixedSingle
        CamPY.Font = New Font("SimSun", 10F)
        CamPY.Location = New Point(313, 571)
        CamPY.Name = "CamPY"
        CamPY.ReadOnly = True
        CamPY.Size = New Size(78, 23)
        CamPY.TabIndex = 15
        CamPY.TabStop = False
        CamPY.Text = "0"
        ' 
        ' CamPZ
        ' 
        CamPZ.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamPZ.BorderStyle = BorderStyle.FixedSingle
        CamPZ.Font = New Font("SimSun", 10F)
        CamPZ.Location = New Point(397, 571)
        CamPZ.Name = "CamPZ"
        CamPZ.ReadOnly = True
        CamPZ.Size = New Size(90, 23)
        CamPZ.TabIndex = 16
        CamPZ.TabStop = False
        CamPZ.Text = "0"
        ' 
        ' CamRX
        ' 
        CamRX.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamRX.BorderStyle = BorderStyle.FixedSingle
        CamRX.Font = New Font("SimSun", 10F)
        CamRX.Location = New Point(493, 571)
        CamRX.Name = "CamRX"
        CamRX.ReadOnly = True
        CamRX.Size = New Size(90, 23)
        CamRX.TabIndex = 17
        CamRX.TabStop = False
        CamRX.Text = "0"
        ' 
        ' CamRY
        ' 
        CamRY.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamRY.BorderStyle = BorderStyle.FixedSingle
        CamRY.Font = New Font("SimSun", 10F)
        CamRY.Location = New Point(589, 571)
        CamRY.Name = "CamRY"
        CamRY.ReadOnly = True
        CamRY.Size = New Size(90, 23)
        CamRY.TabIndex = 18
        CamRY.TabStop = False
        CamRY.Text = "0"
        ' 
        ' CamRZ
        ' 
        CamRZ.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        CamRZ.BorderStyle = BorderStyle.FixedSingle
        CamRZ.Font = New Font("SimSun", 10F)
        CamRZ.Location = New Point(685, 571)
        CamRZ.Name = "CamRZ"
        CamRZ.ReadOnly = True
        CamRZ.Size = New Size(90, 23)
        CamRZ.TabIndex = 19
        CamRZ.TabStop = False
        CamRZ.Text = "0"
        ' 
        ' AddModelButton
        ' 
        AddModelButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddModelButton.Font = New Font("SimSun", 10F)
        AddModelButton.Location = New Point(12, 551)
        AddModelButton.Name = "AddModelButton"
        AddModelButton.Size = New Size(100, 45)
        AddModelButton.TabIndex = 21
        AddModelButton.TabStop = False
        AddModelButton.Text = "Change Model"
        AddModelButton.UseMnemonic = False
        AddModelButton.UseVisualStyleBackColor = True
        ' 
        ' AccelerationSlider
        ' 
        AccelerationSlider.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AccelerationSlider.Location = New Point(807, 246)
        AccelerationSlider.Maximum = 100
        AccelerationSlider.Name = "AccelerationSlider"
        AccelerationSlider.Size = New Size(225, 45)
        AccelerationSlider.TabIndex = 23
        AccelerationSlider.TabStop = False
        AccelerationSlider.TickFrequency = 10
        ' 
        ' MaxSpeedBar
        ' 
        MaxSpeedBar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        MaxSpeedBar.Location = New Point(807, 176)
        MaxSpeedBar.Maximum = 100
        MaxSpeedBar.Name = "MaxSpeedBar"
        MaxSpeedBar.Size = New Size(225, 45)
        MaxSpeedBar.TabIndex = 24
        MaxSpeedBar.TabStop = False
        MaxSpeedBar.TickFrequency = 10
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("SimSun", 10F)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(941, 159)
        Label1.Name = "Label1"
        Label1.Size = New Size(91, 14)
        Label1.TabIndex = 25
        Label1.Text = "Acceleration"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("SimSun", 10F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(962, 229)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 14)
        Label3.TabIndex = 26
        Label3.Text = "Max speed"
        ' 
        ' DebugTextBox
        ' 
        DebugTextBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        DebugTextBox.BackColor = SystemColors.Control
        DebugTextBox.DetectUrls = False
        DebugTextBox.Font = New Font("SimSun", 11.25F)
        DebugTextBox.Location = New Point(807, 297)
        DebugTextBox.Name = "DebugTextBox"
        DebugTextBox.ReadOnly = True
        DebugTextBox.ScrollBars = RichTextBoxScrollBars.Vertical
        DebugTextBox.Size = New Size(225, 221)
        DebugTextBox.TabIndex = 22
        DebugTextBox.TabStop = False
        DebugTextBox.Text = ""
        ' 
        ' ObjectRendererForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = Color.FromArgb(CByte(14), CByte(14), CByte(14))
        ClientSize = New Size(1044, 611)
        Controls.Add(Label3)
        Controls.Add(DebugTextBox)
        Controls.Add(Label1)
        Controls.Add(MaxSpeedBar)
        Controls.Add(AddModelButton)
        Controls.Add(AccelerationSlider)
        Controls.Add(RenderModeLabel)
        Controls.Add(RenderModeSelector)
        Controls.Add(CamPX)
        Controls.Add(ReturnLabel)
        Controls.Add(CamPY)
        Controls.Add(Label2)
        Controls.Add(CamRZ)
        Controls.Add(CamPZ)
        Controls.Add(CamRY)
        Controls.Add(CameraPosLabel)
        Controls.Add(CamRX)
        DoubleBuffered = True
        ForeColor = SystemColors.ControlText
        KeyPreview = True
        MaximumSize = New Size(10000, 10000)
        Name = "ObjectRendererForm"
        RightToLeft = RightToLeft.No
        SizeGripStyle = SizeGripStyle.Show
        Text = "Object Renderer"
        CType(RenderModeSelector, ComponentModel.ISupportInitialize).EndInit()
        CType(AccelerationSlider, ComponentModel.ISupportInitialize).EndInit()
        CType(MaxSpeedBar, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents MovementTimer As Timer
    Friend WithEvents RenderClock As Timer
    Friend WithEvents RenderModeSelector As NumericUpDown
    Friend WithEvents RenderModeLabel As Label
    Friend WithEvents CameraPosLabel As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CamPX As TextBox
    Friend WithEvents CamPY As TextBox
    Friend WithEvents CamPZ As TextBox
    Friend WithEvents CamRX As TextBox
    Friend WithEvents CamRY As TextBox
    Friend WithEvents CamRZ As TextBox
    Friend WithEvents AddModelButton As Button
    Friend WithEvents AccelerationSlider As TrackBar
    Friend WithEvents MaxSpeedBar As TrackBar
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents DebugTextBox As RichTextBox

End Class
