<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddObjectForm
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
        AddObjectButton = New Button()
        FileNameTextBox = New TextBox()
        OpenFileDialog = New OpenFileDialog()
        wpx = New NumericUpDown()
        wpy = New NumericUpDown()
        wpz = New NumericUpDown()
        wrz = New NumericUpDown()
        wry = New NumericUpDown()
        wrx = New NumericUpDown()
        wsz = New NumericUpDown()
        wsy = New NumericUpDown()
        wsx = New NumericUpDown()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        RadianAnglesBox = New CheckBox()
        CType(wpx, ComponentModel.ISupportInitialize).BeginInit()
        CType(wpy, ComponentModel.ISupportInitialize).BeginInit()
        CType(wpz, ComponentModel.ISupportInitialize).BeginInit()
        CType(wrz, ComponentModel.ISupportInitialize).BeginInit()
        CType(wry, ComponentModel.ISupportInitialize).BeginInit()
        CType(wrx, ComponentModel.ISupportInitialize).BeginInit()
        CType(wsz, ComponentModel.ISupportInitialize).BeginInit()
        CType(wsy, ComponentModel.ISupportInitialize).BeginInit()
        CType(wsx, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' AddObjectButton
        ' 
        AddObjectButton.BackColor = Color.White
        AddObjectButton.FlatStyle = FlatStyle.Popup
        AddObjectButton.Font = New Font("SimSun", 14F)
        AddObjectButton.ForeColor = Color.Black
        AddObjectButton.Location = New Point(14, 394)
        AddObjectButton.Name = "AddObjectButton"
        AddObjectButton.Size = New Size(369, 44)
        AddObjectButton.TabIndex = 0
        AddObjectButton.Text = "Load object"
        AddObjectButton.UseVisualStyleBackColor = False
        ' 
        ' FileNameTextBox
        ' 
        FileNameTextBox.BorderStyle = BorderStyle.FixedSingle
        FileNameTextBox.Font = New Font("SimSun", 11.25F)
        FileNameTextBox.Location = New Point(14, 35)
        FileNameTextBox.Name = "FileNameTextBox"
        FileNameTextBox.ReadOnly = True
        FileNameTextBox.RightToLeft = RightToLeft.No
        FileNameTextBox.Size = New Size(369, 25)
        FileNameTextBox.TabIndex = 2
        FileNameTextBox.Text = "S:/teapot.obj"
        ' 
        ' OpenFileDialog
        ' 
        OpenFileDialog.FileName = "S:/teapot.obj"
        ' 
        ' wpx
        ' 
        wpx.BorderStyle = BorderStyle.FixedSingle
        wpx.DecimalPlaces = 2
        wpx.Location = New Point(14, 106)
        wpx.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wpx.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wpx.Name = "wpx"
        wpx.Size = New Size(110, 24)
        wpx.TabIndex = 8
        ' 
        ' wpy
        ' 
        wpy.BorderStyle = BorderStyle.FixedSingle
        wpy.DecimalPlaces = 2
        wpy.Location = New Point(130, 106)
        wpy.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wpy.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wpy.Name = "wpy"
        wpy.Size = New Size(110, 24)
        wpy.TabIndex = 9
        ' 
        ' wpz
        ' 
        wpz.BorderStyle = BorderStyle.FixedSingle
        wpz.DecimalPlaces = 2
        wpz.Location = New Point(247, 106)
        wpz.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wpz.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wpz.Name = "wpz"
        wpz.Size = New Size(110, 24)
        wpz.TabIndex = 10
        ' 
        ' wrz
        ' 
        wrz.BorderStyle = BorderStyle.FixedSingle
        wrz.DecimalPlaces = 2
        wrz.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wrz.Location = New Point(247, 169)
        wrz.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wrz.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wrz.Name = "wrz"
        wrz.Size = New Size(110, 24)
        wrz.TabIndex = 13
        ' 
        ' wry
        ' 
        wry.BorderStyle = BorderStyle.FixedSingle
        wry.DecimalPlaces = 2
        wry.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wry.Location = New Point(130, 169)
        wry.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wry.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wry.Name = "wry"
        wry.Size = New Size(110, 24)
        wry.TabIndex = 12
        ' 
        ' wrx
        ' 
        wrx.BorderStyle = BorderStyle.FixedSingle
        wrx.DecimalPlaces = 2
        wrx.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wrx.Location = New Point(14, 169)
        wrx.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wrx.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wrx.Name = "wrx"
        wrx.Size = New Size(110, 24)
        wrx.TabIndex = 11
        ' 
        ' wsz
        ' 
        wsz.BorderStyle = BorderStyle.FixedSingle
        wsz.DecimalPlaces = 2
        wsz.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wsz.Location = New Point(247, 232)
        wsz.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wsz.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wsz.Name = "wsz"
        wsz.Size = New Size(110, 24)
        wsz.TabIndex = 16
        wsz.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' wsy
        ' 
        wsy.BorderStyle = BorderStyle.FixedSingle
        wsy.DecimalPlaces = 2
        wsy.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wsy.Location = New Point(130, 232)
        wsy.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wsy.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wsy.Name = "wsy"
        wsy.Size = New Size(110, 24)
        wsy.TabIndex = 15
        wsy.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' wsx
        ' 
        wsx.BorderStyle = BorderStyle.FixedSingle
        wsx.DecimalPlaces = 2
        wsx.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        wsx.Location = New Point(14, 232)
        wsx.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        wsx.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        wsx.Name = "wsx"
        wsx.Size = New Size(110, 24)
        wsx.TabIndex = 14
        wsx.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(14, 17)
        Label1.Name = "Label1"
        Label1.Size = New Size(223, 15)
        Label1.TabIndex = 17
        Label1.Text = "Click to select a .obj file"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 15)
        Label2.TabIndex = 18
        Label2.Text = "Model Position"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(14, 214)
        Label3.Name = "Label3"
        Label3.Size = New Size(111, 15)
        Label3.TabIndex = 19
        Label3.Text = "Model Scaling"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(14, 150)
        Label4.Name = "Label4"
        Label4.Size = New Size(119, 15)
        Label4.TabIndex = 19
        Label4.Text = "Model Rotation"
        ' 
        ' RadianAnglesBox
        ' 
        RadianAnglesBox.AutoSize = True
        RadianAnglesBox.Location = New Point(219, 150)
        RadianAnglesBox.Name = "RadianAnglesBox"
        RadianAnglesBox.Size = New Size(138, 19)
        RadianAnglesBox.TabIndex = 20
        RadianAnglesBox.Text = "Radian Angles?"
        RadianAnglesBox.UseVisualStyleBackColor = True
        ' 
        ' AddObjectForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(15), CByte(15), CByte(15))
        ClientSize = New Size(397, 450)
        Controls.Add(RadianAnglesBox)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(FileNameTextBox)
        Controls.Add(wsz)
        Controls.Add(wsy)
        Controls.Add(wsx)
        Controls.Add(wrz)
        Controls.Add(wry)
        Controls.Add(wrx)
        Controls.Add(wpz)
        Controls.Add(wpy)
        Controls.Add(wpx)
        Controls.Add(AddObjectButton)
        Font = New Font("SimSun", 11F)
        ForeColor = Color.White
        Name = "AddObjectForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Load object"
        CType(wpx, ComponentModel.ISupportInitialize).EndInit()
        CType(wpy, ComponentModel.ISupportInitialize).EndInit()
        CType(wpz, ComponentModel.ISupportInitialize).EndInit()
        CType(wrz, ComponentModel.ISupportInitialize).EndInit()
        CType(wry, ComponentModel.ISupportInitialize).EndInit()
        CType(wrx, ComponentModel.ISupportInitialize).EndInit()
        CType(wsz, ComponentModel.ISupportInitialize).EndInit()
        CType(wsy, ComponentModel.ISupportInitialize).EndInit()
        CType(wsx, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents AddObjectButton As Button
    Friend WithEvents FileNameTextBox As TextBox
    Friend WithEvents OpenFileDialog As OpenFileDialog
    Friend WithEvents wpx As NumericUpDown
    Friend WithEvents wpy As NumericUpDown
    Friend WithEvents wpz As NumericUpDown
    Friend WithEvents wrz As NumericUpDown
    Friend WithEvents wry As NumericUpDown
    Friend WithEvents wrx As NumericUpDown
    Friend WithEvents wsz As NumericUpDown
    Friend WithEvents wsy As NumericUpDown
    Friend WithEvents wsx As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents RadianAnglesBox As CheckBox
End Class
