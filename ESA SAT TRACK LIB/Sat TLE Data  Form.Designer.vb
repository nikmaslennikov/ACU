<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Satellite_Robotracker_TLE_Data_Selection_Form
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
        grpTLEDataSelect = New GroupBox()
        btnBrowse = New Button()
        txtTLEDataSource = New TextBox()
        lblTLEDataSelect = New Label()
        grpTLEDataSelect.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpTLEDataSelect
        ' 
        grpTLEDataSelect.Controls.Add(btnBrowse)
        grpTLEDataSelect.Controls.Add(txtTLEDataSource)
        grpTLEDataSelect.Controls.Add(lblTLEDataSelect)
        grpTLEDataSelect.Dock = DockStyle.Top
        grpTLEDataSelect.Location = New Point(0, 0)
        grpTLEDataSelect.Name = "grpTLEDataSelect"
        grpTLEDataSelect.Size = New Size(395, 103)
        grpTLEDataSelect.TabIndex = 0
        grpTLEDataSelect.TabStop = False
        grpTLEDataSelect.Text = "Select TLE Data Source : "
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Location = New Point(145, 75)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(104, 23)
        btnBrowse.TabIndex = 2
        btnBrowse.Text = "Browse To Path"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' txtTLEDataSource
        ' 
        txtTLEDataSource.Location = New Point(6, 47)
        txtTLEDataSource.Name = "txtTLEDataSource"
        txtTLEDataSource.Size = New Size(383, 23)
        txtTLEDataSource.TabIndex = 1
        ' 
        ' lblTLEDataSelect
        ' 
        lblTLEDataSelect.BackColor = Color.Transparent
        lblTLEDataSelect.Location = New Point(11, 8)
        lblTLEDataSelect.Name = "lblTLEDataSelect"
        lblTLEDataSelect.Size = New Size(372, 42)
        lblTLEDataSelect.TabIndex = 0
        lblTLEDataSelect.Text = "Please enter the TLE Data URL, or the path to TLE Data File, or browse to the TLE data file and select it using the button!"
        lblTLEDataSelect.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Satellite_Robotracker_TLE_Data_Selection_Form
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(395, 106)
        Controls.Add(grpTLEDataSelect)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "Satellite_Robotracker_TLE_Data_Selection_Form"
        ShowIcon = False
        ShowInTaskbar = False
        SizeGripStyle = SizeGripStyle.Hide
        StartPosition = FormStartPosition.CenterScreen
        Text = "TLE Data Selection Configuration"
        TopMost = True
        grpTLEDataSelect.ResumeLayout(False)
        grpTLEDataSelect.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpTLEDataSelect As GroupBox
    Friend WithEvents txtTLEDataSource As TextBox
    Friend WithEvents lblTLEDataSelect As Label
    Friend WithEvents btnBrowse As Button
End Class
