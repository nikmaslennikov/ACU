<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmeTuner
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
        components = New ComponentModel.Container()
        Dim AsciiEncoding1 As System.Text.ASCIIEncoding = New Text.ASCIIEncoding()
        Dim DecoderReplacementFallback1 As System.Text.DecoderReplacementFallback = New Text.DecoderReplacementFallback()
        Dim EncoderReplacementFallback1 As System.Text.EncoderReplacementFallback = New Text.EncoderReplacementFallback()
        GroupBox3 = New GroupBox()
        tbMsgID = New TextBox()
        GroupBox1 = New GroupBox()
        lblCommSts = New Label()
        btnCommOpen = New Button()
        Label5 = New Label()
        cb_Port = New ComboBox()
        GB_Tuner = New GroupBox()
        GroupBox11 = New GroupBox()
        btnSignal = New Button()
        btnCN = New Button()
        GroupBox10 = New GroupBox()
        btnLNB_18V = New Button()
        btnLNB_13V = New Button()
        GroupBox9 = New GroupBox()
        btnLNB_Off = New Button()
        btnLNB_On = New Button()
        GroupBox8 = New GroupBox()
        btnAGC_Off = New Button()
        btnAGC_On = New Button()
        GroupBox7 = New GroupBox()
        btn22K_Off = New Button()
        btn22K_On = New Button()
        GroupBox6 = New GroupBox()
        Label15 = New Label()
        TextBox5 = New TextBox()
        Label14 = New Label()
        TextBox4 = New TextBox()
        Label10 = New Label()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label8 = New Label()
        TextBox2 = New TextBox()
        btnReadData = New Button()
        Label9 = New Label()
        TextBox3 = New TextBox()
        GroupBox2 = New GroupBox()
        btnParamRead = New Button()
        Label3 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        tbModeRead = New TextBox()
        tbRateRead = New TextBox()
        tbFreqRead = New TextBox()
        GroupBox5 = New GroupBox()
        btnReportOff = New Button()
        btnReportOn = New Button()
        Label99 = New Label()
        tbSNR = New TextBox()
        Label95 = New Label()
        tbCNR = New TextBox()
        Label96 = New Label()
        tb_Lock = New TextBox()
        GroupBox4 = New GroupBox()
        Label4 = New Label()
        Label105 = New Label()
        Label104 = New Label()
        btnParamSet = New Button()
        Label103 = New Label()
        tbTuneMode = New TextBox()
        tbRate = New TextBox()
        tbFreq = New TextBox()
        btnExit = New Button()
        serCom = New System.IO.Ports.SerialPort(components)
        GroupBox3.SuspendLayout()
        GroupBox1.SuspendLayout()
        GB_Tuner.SuspendLayout()
        GroupBox11.SuspendLayout()
        GroupBox10.SuspendLayout()
        GroupBox9.SuspendLayout()
        GroupBox8.SuspendLayout()
        GroupBox7.SuspendLayout()
        GroupBox6.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox5.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = SystemColors.ActiveCaption
        GroupBox3.Controls.Add(tbMsgID)
        GroupBox3.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(607, 4)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(677, 62)
        GroupBox3.TabIndex = 378
        GroupBox3.TabStop = False
        GroupBox3.Text = "MSG"
        ' 
        ' tbMsgID
        ' 
        tbMsgID.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbMsgID.Location = New Point(27, 23)
        tbMsgID.Margin = New Padding(4, 3, 4, 3)
        tbMsgID.Multiline = True
        tbMsgID.Name = "tbMsgID"
        tbMsgID.Size = New Size(610, 28)
        tbMsgID.TabIndex = 354
        tbMsgID.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveCaption
        GroupBox1.Controls.Add(lblCommSts)
        GroupBox1.Controls.Add(btnCommOpen)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(cb_Port)
        GroupBox1.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(3, 4)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(600, 62)
        GroupBox1.TabIndex = 377
        GroupBox1.TabStop = False
        GroupBox1.Text = "SERIAL COMM PORT"
        ' 
        ' lblCommSts
        ' 
        lblCommSts.BackColor = SystemColors.ButtonHighlight
        lblCommSts.BorderStyle = BorderStyle.Fixed3D
        lblCommSts.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCommSts.ForeColor = SystemColors.ActiveCaptionText
        lblCommSts.Location = New Point(180, 25)
        lblCommSts.Margin = New Padding(2, 0, 2, 0)
        lblCommSts.Name = "lblCommSts"
        lblCommSts.Size = New Size(168, 27)
        lblCommSts.TabIndex = 151
        lblCommSts.Text = "CLOSED"
        lblCommSts.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnCommOpen
        ' 
        btnCommOpen.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCommOpen.ForeColor = SystemColors.ControlText
        btnCommOpen.Location = New Point(354, 23)
        btnCommOpen.Margin = New Padding(2)
        btnCommOpen.Name = "btnCommOpen"
        btnCommOpen.Size = New Size(219, 31)
        btnCommOpen.TabIndex = 6
        btnCommOpen.Text = "OPEN PORT"
        btnCommOpen.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(4, 24)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(46, 15)
        Label5.TabIndex = 1
        Label5.Text = "PORT#"
        ' 
        ' cb_Port
        ' 
        cb_Port.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cb_Port.FormattingEnabled = True
        cb_Port.Location = New Point(86, 23)
        cb_Port.Margin = New Padding(2)
        cb_Port.Name = "cb_Port"
        cb_Port.Size = New Size(76, 23)
        cb_Port.TabIndex = 0
        ' 
        ' GB_Tuner
        ' 
        GB_Tuner.BackColor = SystemColors.ActiveCaption
        GB_Tuner.Controls.Add(GroupBox11)
        GB_Tuner.Controls.Add(GroupBox10)
        GB_Tuner.Controls.Add(GroupBox9)
        GB_Tuner.Controls.Add(GroupBox8)
        GB_Tuner.Controls.Add(GroupBox7)
        GB_Tuner.Controls.Add(GroupBox6)
        GB_Tuner.Controls.Add(GroupBox2)
        GB_Tuner.Controls.Add(GroupBox5)
        GB_Tuner.Controls.Add(GroupBox4)
        GB_Tuner.Controls.Add(btnExit)
        GB_Tuner.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GB_Tuner.Location = New Point(3, 72)
        GB_Tuner.Margin = New Padding(2)
        GB_Tuner.Name = "GB_Tuner"
        GB_Tuner.Padding = New Padding(2)
        GB_Tuner.Size = New Size(1281, 480)
        GB_Tuner.TabIndex = 376
        GB_Tuner.TabStop = False
        GB_Tuner.Text = "TUNER DATA"
        ' 
        ' GroupBox11
        ' 
        GroupBox11.BackgroundImageLayout = ImageLayout.None
        GroupBox11.Controls.Add(btnSignal)
        GroupBox11.Controls.Add(btnCN)
        GroupBox11.Location = New Point(1032, 318)
        GroupBox11.Margin = New Padding(4, 3, 4, 3)
        GroupBox11.Name = "GroupBox11"
        GroupBox11.Padding = New Padding(4, 3, 4, 3)
        GroupBox11.Size = New Size(237, 85)
        GroupBox11.TabIndex = 361
        GroupBox11.TabStop = False
        GroupBox11.Text = "DVB CN/Signal"
        ' 
        ' btnSignal
        ' 
        btnSignal.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSignal.Location = New Point(132, 25)
        btnSignal.Margin = New Padding(4, 3, 4, 3)
        btnSignal.Name = "btnSignal"
        btnSignal.Size = New Size(98, 40)
        btnSignal.TabIndex = 192
        btnSignal.Text = "SIGNAL"
        btnSignal.UseVisualStyleBackColor = True
        ' 
        ' btnCN
        ' 
        btnCN.Enabled = False
        btnCN.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCN.Location = New Point(15, 25)
        btnCN.Margin = New Padding(4, 3, 4, 3)
        btnCN.Name = "btnCN"
        btnCN.Size = New Size(98, 40)
        btnCN.TabIndex = 191
        btnCN.Text = "CN"
        btnCN.UseVisualStyleBackColor = True
        ' 
        ' GroupBox10
        ' 
        GroupBox10.BackgroundImageLayout = ImageLayout.None
        GroupBox10.Controls.Add(btnLNB_18V)
        GroupBox10.Controls.Add(btnLNB_13V)
        GroupBox10.Location = New Point(776, 318)
        GroupBox10.Margin = New Padding(4, 3, 4, 3)
        GroupBox10.Name = "GroupBox10"
        GroupBox10.Padding = New Padding(4, 3, 4, 3)
        GroupBox10.Size = New Size(223, 85)
        GroupBox10.TabIndex = 360
        GroupBox10.TabStop = False
        GroupBox10.Text = "LNB 13V/18V"
        ' 
        ' btnLNB_18V
        ' 
        btnLNB_18V.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLNB_18V.Location = New Point(133, 25)
        btnLNB_18V.Margin = New Padding(4, 3, 4, 3)
        btnLNB_18V.Name = "btnLNB_18V"
        btnLNB_18V.Size = New Size(78, 40)
        btnLNB_18V.TabIndex = 192
        btnLNB_18V.Text = "18V"
        btnLNB_18V.UseVisualStyleBackColor = True
        ' 
        ' btnLNB_13V
        ' 
        btnLNB_13V.Enabled = False
        btnLNB_13V.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLNB_13V.Location = New Point(15, 25)
        btnLNB_13V.Margin = New Padding(4, 3, 4, 3)
        btnLNB_13V.Name = "btnLNB_13V"
        btnLNB_13V.Size = New Size(78, 40)
        btnLNB_13V.TabIndex = 191
        btnLNB_13V.Text = "13V"
        btnLNB_13V.UseVisualStyleBackColor = True
        ' 
        ' GroupBox9
        ' 
        GroupBox9.BackgroundImageLayout = ImageLayout.None
        GroupBox9.Controls.Add(btnLNB_Off)
        GroupBox9.Controls.Add(btnLNB_On)
        GroupBox9.Location = New Point(523, 318)
        GroupBox9.Margin = New Padding(4, 3, 4, 3)
        GroupBox9.Name = "GroupBox9"
        GroupBox9.Padding = New Padding(4, 3, 4, 3)
        GroupBox9.Size = New Size(223, 85)
        GroupBox9.TabIndex = 359
        GroupBox9.TabStop = False
        GroupBox9.Text = "LNB"
        ' 
        ' btnLNB_Off
        ' 
        btnLNB_Off.Enabled = False
        btnLNB_Off.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLNB_Off.Location = New Point(132, 28)
        btnLNB_Off.Margin = New Padding(4, 3, 4, 3)
        btnLNB_Off.Name = "btnLNB_Off"
        btnLNB_Off.Size = New Size(78, 40)
        btnLNB_Off.TabIndex = 192
        btnLNB_Off.Text = "OFF"
        btnLNB_Off.UseVisualStyleBackColor = True
        ' 
        ' btnLNB_On
        ' 
        btnLNB_On.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLNB_On.Location = New Point(15, 25)
        btnLNB_On.Margin = New Padding(4, 3, 4, 3)
        btnLNB_On.Name = "btnLNB_On"
        btnLNB_On.Size = New Size(78, 40)
        btnLNB_On.TabIndex = 191
        btnLNB_On.Text = "ON"
        btnLNB_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox8
        ' 
        GroupBox8.BackgroundImageLayout = ImageLayout.None
        GroupBox8.Controls.Add(btnAGC_Off)
        GroupBox8.Controls.Add(btnAGC_On)
        GroupBox8.Location = New Point(270, 318)
        GroupBox8.Margin = New Padding(4, 3, 4, 3)
        GroupBox8.Name = "GroupBox8"
        GroupBox8.Padding = New Padding(4, 3, 4, 3)
        GroupBox8.Size = New Size(223, 85)
        GroupBox8.TabIndex = 358
        GroupBox8.TabStop = False
        GroupBox8.Text = "AGC"
        ' 
        ' btnAGC_Off
        ' 
        btnAGC_Off.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAGC_Off.Location = New Point(124, 25)
        btnAGC_Off.Margin = New Padding(4, 3, 4, 3)
        btnAGC_Off.Name = "btnAGC_Off"
        btnAGC_Off.Size = New Size(78, 40)
        btnAGC_Off.TabIndex = 192
        btnAGC_Off.Text = "OFF"
        btnAGC_Off.UseVisualStyleBackColor = True
        ' 
        ' btnAGC_On
        ' 
        btnAGC_On.Enabled = False
        btnAGC_On.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAGC_On.Location = New Point(15, 25)
        btnAGC_On.Margin = New Padding(4, 3, 4, 3)
        btnAGC_On.Name = "btnAGC_On"
        btnAGC_On.Size = New Size(78, 40)
        btnAGC_On.TabIndex = 191
        btnAGC_On.Text = "ON"
        btnAGC_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox7
        ' 
        GroupBox7.BackgroundImageLayout = ImageLayout.None
        GroupBox7.Controls.Add(btn22K_Off)
        GroupBox7.Controls.Add(btn22K_On)
        GroupBox7.Location = New Point(16, 318)
        GroupBox7.Margin = New Padding(4, 3, 4, 3)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Padding = New Padding(4, 3, 4, 3)
        GroupBox7.Size = New Size(223, 85)
        GroupBox7.TabIndex = 357
        GroupBox7.TabStop = False
        GroupBox7.Text = "22K"
        ' 
        ' btn22K_Off
        ' 
        btn22K_Off.Enabled = False
        btn22K_Off.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn22K_Off.Location = New Point(130, 28)
        btn22K_Off.Margin = New Padding(4, 3, 4, 3)
        btn22K_Off.Name = "btn22K_Off"
        btn22K_Off.Size = New Size(78, 40)
        btn22K_Off.TabIndex = 192
        btn22K_Off.Text = "OFF"
        btn22K_Off.UseVisualStyleBackColor = True
        ' 
        ' btn22K_On
        ' 
        btn22K_On.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn22K_On.Location = New Point(15, 25)
        btn22K_On.Margin = New Padding(4, 3, 4, 3)
        btn22K_On.Name = "btn22K_On"
        btn22K_On.Size = New Size(78, 40)
        btn22K_On.TabIndex = 191
        btn22K_On.Text = "ON"
        btn22K_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox6
        ' 
        GroupBox6.BackgroundImageLayout = ImageLayout.None
        GroupBox6.Controls.Add(Label15)
        GroupBox6.Controls.Add(TextBox5)
        GroupBox6.Controls.Add(Label14)
        GroupBox6.Controls.Add(TextBox4)
        GroupBox6.Controls.Add(Label10)
        GroupBox6.Controls.Add(Label1)
        GroupBox6.Controls.Add(TextBox1)
        GroupBox6.Controls.Add(Label8)
        GroupBox6.Controls.Add(TextBox2)
        GroupBox6.Controls.Add(btnReadData)
        GroupBox6.Controls.Add(Label9)
        GroupBox6.Controls.Add(TextBox3)
        GroupBox6.Location = New Point(705, 33)
        GroupBox6.Margin = New Padding(4, 3, 4, 3)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Padding = New Padding(4, 3, 4, 3)
        GroupBox6.Size = New Size(321, 278)
        GroupBox6.TabIndex = 356
        GroupBox6.TabStop = False
        GroupBox6.Text = "TUNER DATA (0xAFA3)"
        ' 
        ' Label15
        ' 
        Label15.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(9, 189)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(132, 38)
        Label15.TabIndex = 195
        Label15.Text = "Symbol Rate(simb/sec)"
        ' 
        ' TextBox5
        ' 
        TextBox5.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox5.Location = New Point(173, 189)
        TextBox5.Margin = New Padding(4, 3, 4, 3)
        TextBox5.Multiline = True
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(140, 28)
        TextBox5.TabIndex = 194
        TextBox5.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label14
        ' 
        Label14.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(9, 157)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(132, 29)
        Label14.TabIndex = 193
        Label14.Text = "Frequency KHz"
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox4.Location = New Point(173, 151)
        TextBox4.Margin = New Padding(4, 3, 4, 3)
        TextBox4.Multiline = True
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(140, 28)
        TextBox4.TabIndex = 192
        TextBox4.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label10
        ' 
        Label10.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(9, 92)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(145, 24)
        Label10.TabIndex = 191
        Label10.Text = "/Beacon Pwr dBm"
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(9, 70)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 24)
        Label1.TabIndex = 190
        Label1.Text = "DVR CNR dB"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(173, 74)
        TextBox1.Margin = New Padding(4, 3, 4, 3)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(140, 28)
        TextBox1.TabIndex = 189
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label8
        ' 
        Label8.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(9, 113)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(113, 38)
        Label8.TabIndex = 188
        Label8.Text = "Signal DVB/Beacon"
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(173, 113)
        TextBox2.Margin = New Padding(4, 3, 4, 3)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(140, 28)
        TextBox2.TabIndex = 169
        TextBox2.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnReadData
        ' 
        btnReadData.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReadData.Location = New Point(173, 225)
        btnReadData.Margin = New Padding(4, 3, 4, 3)
        btnReadData.Name = "btnReadData"
        btnReadData.Size = New Size(139, 40)
        btnReadData.TabIndex = 187
        btnReadData.Text = "READ DATA"
        btnReadData.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(10, 42)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(74, 16)
        Label9.TabIndex = 161
        Label9.Text = "Lock State"
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox3.Location = New Point(173, 35)
        TextBox3.Margin = New Padding(4, 3, 4, 3)
        TextBox3.Multiline = True
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(140, 28)
        TextBox3.TabIndex = 168
        TextBox3.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackgroundImageLayout = ImageLayout.None
        GroupBox2.Controls.Add(btnParamRead)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(tbModeRead)
        GroupBox2.Controls.Add(tbRateRead)
        GroupBox2.Controls.Add(tbFreqRead)
        GroupBox2.Location = New Point(413, 33)
        GroupBox2.Margin = New Padding(4, 3, 4, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(4, 3, 4, 3)
        GroupBox2.Size = New Size(285, 278)
        GroupBox2.TabIndex = 355
        GroupBox2.TabStop = False
        GroupBox2.Text = "PARAMETERS READ (0xAFA1)"
        ' 
        ' btnParamRead
        ' 
        btnParamRead.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnParamRead.Location = New Point(48, 225)
        btnParamRead.Margin = New Padding(4, 3, 4, 3)
        btnParamRead.Name = "btnParamRead"
        btnParamRead.Size = New Size(184, 40)
        btnParamRead.TabIndex = 173
        btnParamRead.Text = "READ PARAM"
        btnParamRead.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(14, 42)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(122, 36)
        Label3.TabIndex = 161
        Label3.Text = "Tracking Mode"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(15, 82)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(105, 16)
        Label6.TabIndex = 162
        Label6.Text = "Frequency MHz"
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(13, 114)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(108, 44)
        Label7.TabIndex = 164
        Label7.Text = "Symbol Rate (Symb/Sec)"
        ' 
        ' tbModeRead
        ' 
        tbModeRead.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbModeRead.Location = New Point(141, 40)
        tbModeRead.Margin = New Padding(4, 3, 4, 3)
        tbModeRead.Multiline = True
        tbModeRead.Name = "tbModeRead"
        tbModeRead.Size = New Size(136, 28)
        tbModeRead.TabIndex = 168
        tbModeRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbRateRead
        ' 
        tbRateRead.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbRateRead.Location = New Point(110, 120)
        tbRateRead.Margin = New Padding(4, 3, 4, 3)
        tbRateRead.Multiline = True
        tbRateRead.Name = "tbRateRead"
        tbRateRead.Size = New Size(167, 28)
        tbRateRead.TabIndex = 170
        tbRateRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbFreqRead
        ' 
        tbFreqRead.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbFreqRead.Location = New Point(142, 80)
        tbFreqRead.Margin = New Padding(4, 3, 4, 3)
        tbFreqRead.Multiline = True
        tbFreqRead.Name = "tbFreqRead"
        tbFreqRead.Size = New Size(135, 28)
        tbFreqRead.TabIndex = 169
        tbFreqRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox5
        ' 
        GroupBox5.BackgroundImageLayout = ImageLayout.None
        GroupBox5.Controls.Add(btnReportOff)
        GroupBox5.Controls.Add(btnReportOn)
        GroupBox5.Controls.Add(Label99)
        GroupBox5.Controls.Add(tbSNR)
        GroupBox5.Controls.Add(Label95)
        GroupBox5.Controls.Add(tbCNR)
        GroupBox5.Controls.Add(Label96)
        GroupBox5.Controls.Add(tb_Lock)
        GroupBox5.Location = New Point(1032, 33)
        GroupBox5.Margin = New Padding(4, 3, 4, 3)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Padding = New Padding(4, 3, 4, 3)
        GroupBox5.Size = New Size(237, 278)
        GroupBox5.TabIndex = 188
        GroupBox5.TabStop = False
        GroupBox5.Text = "AUTO REPORT (0xAFB1)"
        ' 
        ' btnReportOff
        ' 
        btnReportOff.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReportOff.Location = New Point(132, 225)
        btnReportOff.Margin = New Padding(4, 3, 4, 3)
        btnReportOff.Name = "btnReportOff"
        btnReportOff.Size = New Size(98, 40)
        btnReportOff.TabIndex = 192
        btnReportOff.Text = "OFF"
        btnReportOff.UseVisualStyleBackColor = True
        ' 
        ' btnReportOn
        ' 
        btnReportOn.Enabled = False
        btnReportOn.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReportOn.Location = New Point(15, 225)
        btnReportOn.Margin = New Padding(4, 3, 4, 3)
        btnReportOn.Name = "btnReportOn"
        btnReportOn.Size = New Size(98, 40)
        btnReportOn.TabIndex = 191
        btnReportOn.Text = "ON"
        btnReportOn.UseVisualStyleBackColor = True
        ' 
        ' Label99
        ' 
        Label99.AutoSize = True
        Label99.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label99.Location = New Point(10, 85)
        Label99.Margin = New Padding(2, 0, 2, 0)
        Label99.Name = "Label99"
        Label99.Size = New Size(89, 16)
        Label99.TabIndex = 190
        Label99.Text = "Signal (dBm)"
        ' 
        ' tbSNR
        ' 
        tbSNR.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbSNR.Location = New Point(119, 80)
        tbSNR.Margin = New Padding(4, 3, 4, 3)
        tbSNR.Multiline = True
        tbSNR.Name = "tbSNR"
        tbSNR.Size = New Size(110, 28)
        tbSNR.TabIndex = 189
        tbSNR.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label95
        ' 
        Label95.AutoSize = True
        Label95.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label95.Location = New Point(11, 136)
        Label95.Margin = New Padding(2, 0, 2, 0)
        Label95.Name = "Label95"
        Label95.Size = New Size(63, 16)
        Label95.TabIndex = 188
        Label95.Text = "CNR (dB)"
        ' 
        ' tbCNR
        ' 
        tbCNR.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbCNR.Location = New Point(119, 125)
        tbCNR.Margin = New Padding(4, 3, 4, 3)
        tbCNR.Multiline = True
        tbCNR.Name = "tbCNR"
        tbCNR.Size = New Size(110, 28)
        tbCNR.TabIndex = 169
        tbCNR.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label96
        ' 
        Label96.AutoSize = True
        Label96.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label96.Location = New Point(13, 42)
        Label96.Margin = New Padding(2, 0, 2, 0)
        Label96.Name = "Label96"
        Label96.Size = New Size(74, 16)
        Label96.TabIndex = 161
        Label96.Text = "Lock State"
        ' 
        ' tb_Lock
        ' 
        tb_Lock.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tb_Lock.Location = New Point(119, 36)
        tb_Lock.Margin = New Padding(4, 3, 4, 3)
        tb_Lock.Multiline = True
        tb_Lock.Name = "tb_Lock"
        tb_Lock.Size = New Size(110, 28)
        tb_Lock.TabIndex = 168
        tb_Lock.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackgroundImageLayout = ImageLayout.None
        GroupBox4.Controls.Add(Label4)
        GroupBox4.Controls.Add(Label105)
        GroupBox4.Controls.Add(Label104)
        GroupBox4.Controls.Add(btnParamSet)
        GroupBox4.Controls.Add(Label103)
        GroupBox4.Controls.Add(tbTuneMode)
        GroupBox4.Controls.Add(tbRate)
        GroupBox4.Controls.Add(tbFreq)
        GroupBox4.Location = New Point(16, 33)
        GroupBox4.Margin = New Padding(4, 3, 4, 3)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(4, 3, 4, 3)
        GroupBox4.Size = New Size(390, 278)
        GroupBox4.TabIndex = 186
        GroupBox4.TabStop = False
        GroupBox4.Text = "PARAMETERS SET (0xAFA0)"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(14, 104)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(137, 16)
        Label4.TabIndex = 172
        Label4.Text = "Frequency = RF - LO"
        ' 
        ' Label105
        ' 
        Label105.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label105.Location = New Point(14, 40)
        Label105.Margin = New Padding(2, 0, 2, 0)
        Label105.Name = "Label105"
        Label105.Size = New Size(261, 45)
        Label105.TabIndex = 161
        Label105.Text = "Tracking Mode (0=DVB S/S2/S2X, " & vbCrLf & "1 = Beacon)"
        ' 
        ' Label104
        ' 
        Label104.AutoSize = True
        Label104.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label104.Location = New Point(15, 85)
        Label104.Margin = New Padding(2, 0, 2, 0)
        Label104.Name = "Label104"
        Label104.Size = New Size(166, 16)
        Label104.TabIndex = 162
        Label104.Text = "Frequency (950-2150)MHz"
        ' 
        ' btnParamSet
        ' 
        btnParamSet.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnParamSet.Location = New Point(107, 225)
        btnParamSet.Margin = New Padding(4, 3, 4, 3)
        btnParamSet.Name = "btnParamSet"
        btnParamSet.Size = New Size(184, 40)
        btnParamSet.TabIndex = 160
        btnParamSet.Text = "SEND PARAM"
        btnParamSet.UseVisualStyleBackColor = True
        ' 
        ' Label103
        ' 
        Label103.FlatStyle = FlatStyle.Flat
        Label103.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label103.Location = New Point(13, 130)
        Label103.Margin = New Padding(2, 0, 2, 0)
        Label103.Name = "Label103"
        Label103.Size = New Size(210, 44)
        Label103.TabIndex = 164
        Label103.Text = "Symbol Rate (100-500000 KiloSymb/Sec)"
        ' 
        ' tbTuneMode
        ' 
        tbTuneMode.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbTuneMode.Location = New Point(281, 40)
        tbTuneMode.Margin = New Padding(4, 3, 4, 3)
        tbTuneMode.Multiline = True
        tbTuneMode.Name = "tbTuneMode"
        tbTuneMode.Size = New Size(94, 28)
        tbTuneMode.TabIndex = 168
        tbTuneMode.Text = "0"
        tbTuneMode.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbRate
        ' 
        tbRate.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbRate.Location = New Point(281, 120)
        tbRate.Margin = New Padding(4, 3, 4, 3)
        tbRate.Multiline = True
        tbRate.Name = "tbRate"
        tbRate.Size = New Size(94, 28)
        tbRate.TabIndex = 170
        tbRate.Text = "30000000"
        tbRate.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbFreq
        ' 
        tbFreq.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbFreq.Location = New Point(281, 80)
        tbFreq.Margin = New Padding(4, 3, 4, 3)
        tbFreq.Multiline = True
        tbFreq.Name = "tbFreq"
        tbFreq.Size = New Size(93, 28)
        tbFreq.TabIndex = 169
        tbFreq.Text = "1600000"
        tbFreq.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(559, 425)
        btnExit.Margin = New Padding(4, 2, 4, 2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(187, 40)
        btnExit.TabIndex = 353
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' serCom
        ' 
        serCom.BaudRate = 115200
        serCom.DataBits = 8
        serCom.DiscardNull = False
        serCom.DtrEnable = False
        AsciiEncoding1.DecoderFallback = DecoderReplacementFallback1
        AsciiEncoding1.EncoderFallback = EncoderReplacementFallback1
        serCom.Encoding = AsciiEncoding1
        serCom.Handshake = IO.Ports.Handshake.None
        serCom.NewLine = vbLf
        serCom.Parity = IO.Ports.Parity.None
        serCom.ParityReplace = CByte(63)
        serCom.PortName = "COM1"
        serCom.ReadBufferSize = 4096
        serCom.ReadTimeout = -1
        serCom.ReceivedBytesThreshold = 1
        serCom.RtsEnable = False
        serCom.StopBits = IO.Ports.StopBits.One
        serCom.WriteBufferSize = 2048
        serCom.WriteTimeout = -1
        ' 
        ' frmeTuner
        ' 
        AutoScaleDimensions = New SizeF(21F, 40F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(1279, 547)
        ControlBox = False
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox1)
        Controls.Add(GB_Tuner)
        Font = New Font("Arial", 26.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ForeColor = Color.Red
        FormBorderStyle = FormBorderStyle.Fixed3D
        Margin = New Padding(9, 8, 9, 8)
        MaximizeBox = False
        MdiChildrenMinimizedAnchorBottom = False
        MinimizeBox = False
        Name = "frmeTuner"
        ShowIcon = False
        ShowInTaskbar = False
        SizeGripStyle = SizeGripStyle.Hide
        StartPosition = FormStartPosition.CenterScreen
        Text = "ESA-Y  TUNER HF-4138 GUI"
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GB_Tuner.ResumeLayout(False)
        GroupBox11.ResumeLayout(False)
        GroupBox10.ResumeLayout(False)
        GroupBox9.ResumeLayout(False)
        GroupBox8.ResumeLayout(False)
        GroupBox7.ResumeLayout(False)
        GroupBox6.ResumeLayout(False)
        GroupBox6.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox5.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents tbMsgID As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblCommSts As Label
    Friend WithEvents btnCommOpen As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents cb_Port As ComboBox
    Friend WithEvents GB_Tuner As GroupBox
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents btnSignal As Button
    Friend WithEvents btnCN As Button
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents btnLNB_18V As Button
    Friend WithEvents btnLNB_13V As Button
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents btnLNB_Off As Button
    Friend WithEvents btnLNB_On As Button
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents btnAGC_Off As Button
    Friend WithEvents btnAGC_On As Button
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents btn22K_Off As Button
    Friend WithEvents btn22K_On As Button
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents Label15 As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents btnReadData As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnParamRead As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents tbModeRead As TextBox
    Friend WithEvents tbRateRead As TextBox
    Friend WithEvents tbFreqRead As TextBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents btnReportOff As Button
    Friend WithEvents btnReportOn As Button
    Friend WithEvents Label99 As Label
    Friend WithEvents tbSNR As TextBox
    Friend WithEvents Label95 As Label
    Friend WithEvents tbCNR As TextBox
    Friend WithEvents Label96 As Label
    Friend WithEvents tb_Lock As TextBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label105 As Label
    Friend WithEvents Label104 As Label
    Friend WithEvents btnParamSet As Button
    Friend WithEvents Label103 As Label
    Friend WithEvents tbTuneMode As TextBox
    Friend WithEvents tbRate As TextBox
    Friend WithEvents tbFreq As TextBox
    Friend WithEvents btnExit As Button
    Friend WithEvents serCom As IO.Ports.SerialPort
End Class
