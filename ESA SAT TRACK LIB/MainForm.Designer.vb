<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        grpSatTelemetry = New GroupBox()
        grpSatInfo = New GroupBox()
        btnStopTrackingSat = New Button()
        btnStartTrackingSat = New Button()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        lblSatName = New Label()
        lblSatID = New Label()
        lblTopEpoc = New Label()
        lblSatRA = New Label()
        lblSatDec = New Label()
        lblSatVar = New Label()
        lblSatRange = New Label()
        lblSatVel = New Label()
        lblSatAOS = New Label()
        lblSatLOS = New Label()
        dispAOSLOSTime = New Label()
        GB_ACU_Cmds = New GroupBox()
        TxtSatEl = New TextBox()
        Label32 = New Label()
        tbSkew = New TextBox()
        TxtSatAz = New TextBox()
        Label14 = New Label()
        Label34 = New Label()
        tb_ElTrgt = New TextBox()
        tb_Y_Vel = New TextBox()
        Label13 = New Label()
        Label15 = New Label()
        tb_Y_Trgt = New TextBox()
        tb_AzTrgt = New TextBox()
        Label9 = New Label()
        Label12 = New Label()
        tb_X_Vel = New TextBox()
        Label8 = New Label()
        tb_X_Trgt = New TextBox()
        Label11 = New Label()
        GroupBox2 = New GroupBox()
        Label62 = New Label()
        tbY_Off = New TextBox()
        Label63 = New Label()
        tbX_Off = New TextBox()
        Label54 = New Label()
        Label6 = New Label()
        Label53 = New Label()
        tbElOff = New TextBox()
        Label5 = New Label()
        tbYvel = New TextBox()
        tbAzOff = New TextBox()
        tbXvel = New TextBox()
        GroupBox7 = New GroupBox()
        cb_SoftStop = New CheckBox()
        cb_SMLC = New CheckBox()
        cb_XFault = New CheckBox()
        cb_Cmd = New CheckBox()
        cb_YFault = New CheckBox()
        tb_X_Vel_Err = New TextBox()
        GroupBox8 = New GroupBox()
        cb_Stow = New CheckBox()
        cb_Manual = New CheckBox()
        cb_Stop = New CheckBox()
        cb_Demo = New CheckBox()
        cb_Track = New CheckBox()
        Label1 = New Label()
        tb_X_Pos_Err = New TextBox()
        Label2 = New Label()
        GroupBox1 = New GroupBox()
        cbSoftLoad = New CheckBox()
        cbSystemReady = New CheckBox()
        cb_YVel = New CheckBox()
        cb_Move = New CheckBox()
        cb_XVel = New CheckBox()
        tb_Y_Vel_Err = New TextBox()
        Label3 = New Label()
        tb_Y_Pos_Err = New TextBox()
        Label4 = New Label()
        tb_XVel = New TextBox()
        Label33 = New Label()
        tb_XPos = New TextBox()
        Label37 = New Label()
        tb_YVel = New TextBox()
        Label38 = New Label()
        tb_YPos = New TextBox()
        Label39 = New Label()
        lblLine2 = New Label()
        lblLine1 = New Label()
        tabSatPassPred = New TabPage()
        lstSatPassPred = New DoubleBufferedListView()
        ColumnHeader9 = New ColumnHeader()
        ColumnHeader10 = New ColumnHeader()
        ColumnHeader11 = New ColumnHeader()
        ColumnHeader12 = New ColumnHeader()
        ColumnHeader13 = New ColumnHeader()
        ColumnHeader14 = New ColumnHeader()
        ColumnHeader15 = New ColumnHeader()
        ColumnHeader16 = New ColumnHeader()
        tabSatCurrentUpcoming = New TabPage()
        lstSatCurrentUpcoming = New DoubleBufferedListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        ColumnHeader8 = New ColumnHeader()
        tabSatVisible = New TabPage()
        lstSatVisible = New DoubleBufferedListView()
        lstSatVisibleNames = New ColumnHeader()
        lstSatVisibleNORADID = New ColumnHeader()
        lstSatVisibleAOSLOSCountdown = New ColumnHeader()
        lstSatVisibleAOSTime = New ColumnHeader()
        lstSatVisibleLOSTime = New ColumnHeader()
        lstSatVisibleElevation = New ColumnHeader()
        lstSatVisibleMax = New ColumnHeader()
        lstSatVisibleMin = New ColumnHeader()
        tabCtrlLists = New TabControl()
        tabSatLibrary = New TabPage()
        lstSatLibrary = New DoubleBufferedListView()
        ColumnHeader17 = New ColumnHeader()
        ColumnHeader18 = New ColumnHeader()
        ColumnHeader19 = New ColumnHeader()
        ColumnHeader20 = New ColumnHeader()
        ColumnHeader21 = New ColumnHeader()
        ColumnHeader22 = New ColumnHeader()
        ColumnHeader23 = New ColumnHeader()
        ColumnHeader24 = New ColumnHeader()
        tmrRun = New Timer(components)
        lblEthSts = New Label()
        txtIpAddress = New TextBox()
        txtPort = New TextBox()
        BTN_Connect = New Button()
        GroupBox3 = New GroupBox()
        btnDisconnect = New Button()
        GroupBox5 = New GroupBox()
        GroupBox26 = New GroupBox()
        tbLocDate = New TextBox()
        tbUTC = New TextBox()
        Label36 = New Label()
        Label45 = New Label()
        tbTimeZone = New TextBox()
        Label46 = New Label()
        GroupBox25 = New GroupBox()
        TxtYaw = New TextBox()
        Label31 = New Label()
        TxtPitch = New TextBox()
        TxtRoll = New TextBox()
        Label30 = New Label()
        Label29 = New Label()
        GroupBox24 = New GroupBox()
        TextBox1 = New TextBox()
        Label64 = New Label()
        TxtSatLon = New TextBox()
        TxtSatLat = New TextBox()
        Label22 = New Label()
        Label21 = New Label()
        GroupBox23 = New GroupBox()
        Label18 = New Label()
        TxtLocLat = New TextBox()
        tbGrndSpeed = New TextBox()
        TxtLocAlt = New TextBox()
        Label47 = New Label()
        Label16 = New Label()
        Label10 = New Label()
        TxtLocLon = New TextBox()
        tbGrndCourse = New TextBox()
        Label28 = New Label()
        Label41 = New Label()
        tbGpsValid = New TextBox()
        Label42 = New Label()
        tbGpsSats = New TextBox()
        txtTimeCmd = New TextBox()
        tbYear = New TextBox()
        tbHour = New TextBox()
        tbDay = New TextBox()
        lbTimeZones = New ListBox()
        btnComOpen = New Button()
        Label35 = New Label()
        tbCommStatus = New TextBox()
        GroupBox6 = New GroupBox()
        Label77 = New Label()
        TB3 = New TextBox()
        Label65 = New Label()
        TB2 = New TextBox()
        NAV_TIMER = New Timer(components)
        GroupBox9 = New GroupBox()
        txtServerSts = New Label()
        txtBytes = New TextBox()
        Label40 = New Label()
        smlcTmr = New Timer(components)
        GroupBox4 = New GroupBox()
        btnAnt0 = New Button()
        btnSys0 = New Button()
        btnAntDn = New Button()
        btnSysDn = New Button()
        btnAntUp = New Button()
        btnSysUp = New Button()
        tbSysError = New TextBox()
        Label7 = New Label()
        tbAntError = New TextBox()
        Label49 = New Label()
        gbSMLC_Point = New GroupBox()
        btnMyPoint = New Button()
        TextBox4 = New TextBox()
        tbY_Vel = New TextBox()
        Label43 = New Label()
        Label44 = New Label()
        tbYPos = New TextBox()
        TextBox7 = New TextBox()
        Label48 = New Label()
        Label50 = New Label()
        tbX_Vel = New TextBox()
        Label51 = New Label()
        tbXPos = New TextBox()
        Label52 = New Label()
        tbMonth = New TextBox()
        lblName = New Label()
        GroupBox10 = New GroupBox()
        Label27 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        btnCalcSun = New Button()
        tbSunEl = New TextBox()
        Label17 = New Label()
        tbSunAz = New TextBox()
        Label23 = New Label()
        GroupBox11 = New GroupBox()
        EndBtn = New Button()
        btnTuner = New Button()
        tbAzB2 = New TextBox()
        tbAzB = New TextBox()
        tbAzA = New TextBox()
        Label24 = New Label()
        Label55 = New Label()
        Label56 = New Label()
        Label57 = New Label()
        Label58 = New Label()
        Label59 = New Label()
        tbElB2 = New TextBox()
        tbElB = New TextBox()
        tbElA = New TextBox()
        tbElB2_A = New TextBox()
        tbElB_A = New TextBox()
        tbELA_A = New TextBox()
        tbAzB2_A = New TextBox()
        tbAzB_A = New TextBox()
        tbAzA_A = New TextBox()
        Label60 = New Label()
        Label61 = New Label()
        TunerTmr = New Timer(components)
        Label25 = New Label()
        Label26 = New Label()
        gbTuner = New GroupBox()
        btnExit = New Button()
        GroupBox22 = New GroupBox()
        btnSignal = New Button()
        btnCN = New Button()
        GroupBox21 = New GroupBox()
        btnLNB_18V = New Button()
        btnLNB_13V = New Button()
        GroupBox20 = New GroupBox()
        btnLNB_Off = New Button()
        btnLNB_On = New Button()
        GroupBox19 = New GroupBox()
        btnAGC_Off = New Button()
        btnAGC_On = New Button()
        GroupBox18 = New GroupBox()
        btn22K_Off = New Button()
        btn22K_On = New Button()
        GroupBox17 = New GroupBox()
        btnReportOff = New Button()
        btnReportOn = New Button()
        Label99 = New Label()
        tbSNR = New TextBox()
        Label95 = New Label()
        tbCNR = New TextBox()
        Label96 = New Label()
        tb_Lock = New TextBox()
        GroupBox16 = New GroupBox()
        tbBeacon = New TextBox()
        Label71 = New Label()
        tbSymbolRate = New TextBox()
        Label72 = New Label()
        tbFreqKHz = New TextBox()
        Label73 = New Label()
        Label74 = New Label()
        tbDVB = New TextBox()
        Label75 = New Label()
        tbSignal = New TextBox()
        btnReadData = New Button()
        Label76 = New Label()
        tbLockState = New TextBox()
        GroupBox15 = New GroupBox()
        btnParamRead = New Button()
        Label68 = New Label()
        Label69 = New Label()
        Label70 = New Label()
        tbModeRead = New TextBox()
        tbRateRead = New TextBox()
        tbFreqRead = New TextBox()
        GroupBox12 = New GroupBox()
        lblCommSts = New Label()
        btnCommOpen = New Button()
        Label67 = New Label()
        cb_Port = New ComboBox()
        GroupBox14 = New GroupBox()
        tbBytes = New TextBox()
        tbMsgID = New TextBox()
        GroupBox13 = New GroupBox()
        Label66 = New Label()
        Label105 = New Label()
        Label104 = New Label()
        btnParamSet = New Button()
        Label103 = New Label()
        tbTuneMode = New TextBox()
        tbRate = New TextBox()
        tbFreq = New TextBox()
        tbAzB3 = New TextBox()
        tbElB3 = New TextBox()
        Label78 = New Label()
        Label79 = New Label()
        tbUtcTimt = New TextBox()
        grpSatTelemetry.SuspendLayout()
        grpSatInfo.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        GB_ACU_Cmds.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox7.SuspendLayout()
        GroupBox8.SuspendLayout()
        GroupBox1.SuspendLayout()
        tabSatPassPred.SuspendLayout()
        tabSatCurrentUpcoming.SuspendLayout()
        tabSatVisible.SuspendLayout()
        tabCtrlLists.SuspendLayout()
        tabSatLibrary.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox5.SuspendLayout()
        GroupBox26.SuspendLayout()
        GroupBox25.SuspendLayout()
        GroupBox24.SuspendLayout()
        GroupBox23.SuspendLayout()
        GroupBox6.SuspendLayout()
        GroupBox9.SuspendLayout()
        GroupBox4.SuspendLayout()
        gbSMLC_Point.SuspendLayout()
        GroupBox10.SuspendLayout()
        GroupBox11.SuspendLayout()
        gbTuner.SuspendLayout()
        GroupBox22.SuspendLayout()
        GroupBox21.SuspendLayout()
        GroupBox20.SuspendLayout()
        GroupBox19.SuspendLayout()
        GroupBox18.SuspendLayout()
        GroupBox17.SuspendLayout()
        GroupBox16.SuspendLayout()
        GroupBox15.SuspendLayout()
        GroupBox12.SuspendLayout()
        GroupBox14.SuspendLayout()
        GroupBox13.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpSatTelemetry
        ' 
        grpSatTelemetry.Controls.Add(grpSatInfo)
        grpSatTelemetry.Location = New Point(2000, 24)
        grpSatTelemetry.Name = "grpSatTelemetry"
        grpSatTelemetry.Size = New Size(179, 772)
        grpSatTelemetry.TabIndex = 8
        grpSatTelemetry.TabStop = False
        grpSatTelemetry.Text = "Satellite Telemetry : "
        ' 
        ' grpSatInfo
        ' 
        grpSatInfo.Controls.Add(btnStopTrackingSat)
        grpSatInfo.Controls.Add(btnStartTrackingSat)
        grpSatInfo.Controls.Add(FlowLayoutPanel1)
        grpSatInfo.Font = New Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grpSatInfo.Location = New Point(3000, 15)
        grpSatInfo.Name = "grpSatInfo"
        grpSatInfo.Size = New Size(173, 249)
        grpSatInfo.TabIndex = 5
        grpSatInfo.TabStop = False
        grpSatInfo.Text = "Satellite Info : "
        ' 
        ' btnStopTrackingSat
        ' 
        btnStopTrackingSat.Enabled = False
        btnStopTrackingSat.Location = New Point(88, 206)
        btnStopTrackingSat.Name = "btnStopTrackingSat"
        btnStopTrackingSat.Size = New Size(88, 37)
        btnStopTrackingSat.TabIndex = 2
        btnStopTrackingSat.Text = "Stop Tracking Satellite"
        btnStopTrackingSat.UseVisualStyleBackColor = True
        ' 
        ' btnStartTrackingSat
        ' 
        btnStartTrackingSat.Location = New Point(2, 206)
        btnStartTrackingSat.Name = "btnStartTrackingSat"
        btnStartTrackingSat.Size = New Size(88, 37)
        btnStartTrackingSat.TabIndex = 1
        btnStartTrackingSat.Text = "Track Selected Satellite"
        btnStartTrackingSat.UseVisualStyleBackColor = True
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Controls.Add(lblSatName)
        FlowLayoutPanel1.Controls.Add(lblSatID)
        FlowLayoutPanel1.Controls.Add(lblTopEpoc)
        FlowLayoutPanel1.Controls.Add(lblSatRA)
        FlowLayoutPanel1.Controls.Add(lblSatDec)
        FlowLayoutPanel1.Controls.Add(lblSatVar)
        FlowLayoutPanel1.Controls.Add(lblSatRange)
        FlowLayoutPanel1.Controls.Add(lblSatVel)
        FlowLayoutPanel1.Controls.Add(lblSatAOS)
        FlowLayoutPanel1.Controls.Add(lblSatLOS)
        FlowLayoutPanel1.Controls.Add(dispAOSLOSTime)
        FlowLayoutPanel1.Dock = DockStyle.Top
        FlowLayoutPanel1.FlowDirection = FlowDirection.TopDown
        FlowLayoutPanel1.Font = New Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FlowLayoutPanel1.Location = New Point(3, 16)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(167, 184)
        FlowLayoutPanel1.TabIndex = 0
        ' 
        ' lblSatName
        ' 
        lblSatName.AutoSize = True
        lblSatName.ImeMode = ImeMode.NoControl
        lblSatName.Location = New Point(3, 0)
        lblSatName.Name = "lblSatName"
        lblSatName.Size = New Size(83, 14)
        lblSatName.TabIndex = 11
        lblSatName.Text = "Satellite Name : "
        ' 
        ' lblSatID
        ' 
        lblSatID.AutoSize = True
        lblSatID.ImeMode = ImeMode.NoControl
        lblSatID.Location = New Point(3, 14)
        lblSatID.Name = "lblSatID"
        lblSatID.Size = New Size(65, 14)
        lblSatID.TabIndex = 13
        lblSatID.Text = "NORAD ID : "
        ' 
        ' lblTopEpoc
        ' 
        lblTopEpoc.AutoSize = True
        lblTopEpoc.ImeMode = ImeMode.NoControl
        lblTopEpoc.Location = New Point(3, 28)
        lblTopEpoc.Name = "lblTopEpoc"
        lblTopEpoc.Size = New Size(61, 14)
        lblTopEpoc.TabIndex = 12
        lblTopEpoc.Text = "T +Epoch : "
        ' 
        ' lblSatRA
        ' 
        lblSatRA.AutoSize = True
        lblSatRA.ImeMode = ImeMode.NoControl
        lblSatRA.Location = New Point(3, 42)
        lblSatRA.Name = "lblSatRA"
        lblSatRA.Size = New Size(30, 14)
        lblSatRA.TabIndex = 10
        lblSatRA.Text = "RA : "
        ' 
        ' lblSatDec
        ' 
        lblSatDec.AutoSize = True
        lblSatDec.ImeMode = ImeMode.NoControl
        lblSatDec.Location = New Point(3, 56)
        lblSatDec.Name = "lblSatDec"
        lblSatDec.Size = New Size(36, 14)
        lblSatDec.TabIndex = 9
        lblSatDec.Text = "DEC : "
        ' 
        ' lblSatVar
        ' 
        lblSatVar.AutoSize = True
        lblSatVar.ImeMode = ImeMode.NoControl
        lblSatVar.Location = New Point(3, 70)
        lblSatVar.Name = "lblSatVar"
        lblSatVar.Size = New Size(59, 14)
        lblSatVar.TabIndex = 15
        lblSatVar.Text = "Variance : "
        ' 
        ' lblSatRange
        ' 
        lblSatRange.AutoSize = True
        lblSatRange.ImeMode = ImeMode.NoControl
        lblSatRange.Location = New Point(3, 84)
        lblSatRange.Name = "lblSatRange"
        lblSatRange.Size = New Size(47, 14)
        lblSatRange.TabIndex = 5
        lblSatRange.Text = "Range : "
        ' 
        ' lblSatVel
        ' 
        lblSatVel.AutoSize = True
        lblSatVel.ImeMode = ImeMode.NoControl
        lblSatVel.Location = New Point(3, 98)
        lblSatVel.Name = "lblSatVel"
        lblSatVel.Size = New Size(54, 14)
        lblSatVel.TabIndex = 4
        lblSatVel.Text = "Velocity : "
        ' 
        ' lblSatAOS
        ' 
        lblSatAOS.AutoSize = True
        lblSatAOS.ImeMode = ImeMode.NoControl
        lblSatAOS.Location = New Point(3, 112)
        lblSatAOS.Name = "lblSatAOS"
        lblSatAOS.Size = New Size(39, 14)
        lblSatAOS.TabIndex = 3
        lblSatAOS.Text = "AOS : "
        ' 
        ' lblSatLOS
        ' 
        lblSatLOS.AutoSize = True
        lblSatLOS.ImeMode = ImeMode.NoControl
        lblSatLOS.Location = New Point(3, 126)
        lblSatLOS.Name = "lblSatLOS"
        lblSatLOS.Size = New Size(37, 14)
        lblSatLOS.TabIndex = 2
        lblSatLOS.Text = "LOS : "
        ' 
        ' dispAOSLOSTime
        ' 
        dispAOSLOSTime.AutoSize = True
        dispAOSLOSTime.ImeMode = ImeMode.NoControl
        dispAOSLOSTime.Location = New Point(3, 140)
        dispAOSLOSTime.Name = "dispAOSLOSTime"
        dispAOSLOSTime.Size = New Size(88, 14)
        dispAOSLOSTime.TabIndex = 14
        dispAOSLOSTime.Text = "Until AOS : 00:00"
        ' 
        ' GB_ACU_Cmds
        ' 
        GB_ACU_Cmds.BackColor = SystemColors.Desktop
        GB_ACU_Cmds.Controls.Add(TxtSatEl)
        GB_ACU_Cmds.Controls.Add(Label32)
        GB_ACU_Cmds.Controls.Add(tbSkew)
        GB_ACU_Cmds.Controls.Add(TxtSatAz)
        GB_ACU_Cmds.Controls.Add(Label14)
        GB_ACU_Cmds.Controls.Add(Label34)
        GB_ACU_Cmds.Controls.Add(tb_ElTrgt)
        GB_ACU_Cmds.Controls.Add(tb_Y_Vel)
        GB_ACU_Cmds.Controls.Add(Label13)
        GB_ACU_Cmds.Controls.Add(Label15)
        GB_ACU_Cmds.Controls.Add(tb_Y_Trgt)
        GB_ACU_Cmds.Controls.Add(tb_AzTrgt)
        GB_ACU_Cmds.Controls.Add(Label9)
        GB_ACU_Cmds.Controls.Add(Label12)
        GB_ACU_Cmds.Controls.Add(tb_X_Vel)
        GB_ACU_Cmds.Controls.Add(Label8)
        GB_ACU_Cmds.Controls.Add(tb_X_Trgt)
        GB_ACU_Cmds.Controls.Add(Label11)
        GB_ACU_Cmds.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GB_ACU_Cmds.ForeColor = SystemColors.HighlightText
        GB_ACU_Cmds.Location = New Point(9, 326)
        GB_ACU_Cmds.Name = "GB_ACU_Cmds"
        GB_ACU_Cmds.Size = New Size(469, 129)
        GB_ACU_Cmds.TabIndex = 61
        GB_ACU_Cmds.TabStop = False
        GB_ACU_Cmds.Text = "ACU TO SMLC COMMAND"
        ' 
        ' TxtSatEl
        ' 
        TxtSatEl.Enabled = False
        TxtSatEl.Location = New Point(230, 24)
        TxtSatEl.Name = "TxtSatEl"
        TxtSatEl.Size = New Size(75, 26)
        TxtSatEl.TabIndex = 57
        TxtSatEl.Text = "0.0"
        TxtSatEl.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Location = New Point(173, 26)
        Label32.Name = "Label32"
        Label32.Size = New Size(53, 19)
        Label32.TabIndex = 56
        Label32.Text = "Sat El"
        ' 
        ' tbSkew
        ' 
        tbSkew.Enabled = False
        tbSkew.Location = New Point(387, 23)
        tbSkew.Name = "tbSkew"
        tbSkew.Size = New Size(70, 26)
        tbSkew.TabIndex = 30
        tbSkew.Text = "0.0"
        tbSkew.TextAlign = HorizontalAlignment.Center
        ' 
        ' TxtSatAz
        ' 
        TxtSatAz.Enabled = False
        TxtSatAz.Location = New Point(80, 23)
        TxtSatAz.Name = "TxtSatAz"
        TxtSatAz.Size = New Size(89, 26)
        TxtSatAz.TabIndex = 55
        TxtSatAz.Text = "0.0"
        TxtSatAz.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(322, 26)
        Label14.Name = "Label14"
        Label14.Size = New Size(58, 19)
        Label14.TabIndex = 29
        Label14.Text = "Sat Sk"
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.Location = New Point(4, 24)
        Label34.Name = "Label34"
        Label34.Size = New Size(57, 19)
        Label34.TabIndex = 54
        Label34.Text = "Sat Az"
        ' 
        ' tb_ElTrgt
        ' 
        tb_ElTrgt.Location = New Point(80, 89)
        tb_ElTrgt.Name = "tb_ElTrgt"
        tb_ElTrgt.Size = New Size(89, 26)
        tb_ElTrgt.TabIndex = 24
        tb_ElTrgt.Text = "0.0"
        tb_ElTrgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' tb_Y_Vel
        ' 
        tb_Y_Vel.Location = New Point(386, 89)
        tb_Y_Vel.Name = "tb_Y_Vel"
        tb_Y_Vel.Size = New Size(70, 26)
        tb_Y_Vel.TabIndex = 20
        tb_Y_Vel.Text = "0.0"
        tb_Y_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(8, 92)
        Label13.Name = "Label13"
        Label13.Size = New Size(54, 19)
        Label13.TabIndex = 23
        Label13.Text = "Ant El"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(334, 92)
        Label15.Name = "Label15"
        Label15.Size = New Size(46, 19)
        Label15.TabIndex = 19
        Label15.Text = "Vel Y"
        ' 
        ' tb_Y_Trgt
        ' 
        tb_Y_Trgt.Location = New Point(230, 89)
        tb_Y_Trgt.Name = "tb_Y_Trgt"
        tb_Y_Trgt.Size = New Size(75, 26)
        tb_Y_Trgt.TabIndex = 18
        tb_Y_Trgt.Text = "0.0"
        tb_Y_Trgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' tb_AzTrgt
        ' 
        tb_AzTrgt.Location = New Point(80, 55)
        tb_AzTrgt.Name = "tb_AzTrgt"
        tb_AzTrgt.Size = New Size(89, 26)
        tb_AzTrgt.TabIndex = 22
        tb_AzTrgt.Text = "0.0"
        tb_AzTrgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(179, 92)
        Label9.Name = "Label9"
        Label9.Size = New Size(49, 19)
        Label9.TabIndex = 17
        Label9.Text = "Ant Y"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(5, 58)
        Label12.Name = "Label12"
        Label12.Size = New Size(58, 19)
        Label12.TabIndex = 21
        Label12.Text = "Ant Az"
        ' 
        ' tb_X_Vel
        ' 
        tb_X_Vel.Location = New Point(386, 55)
        tb_X_Vel.Name = "tb_X_Vel"
        tb_X_Vel.Size = New Size(70, 26)
        tb_X_Vel.TabIndex = 16
        tb_X_Vel.Text = "0.0"
        tb_X_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(332, 58)
        Label8.Name = "Label8"
        Label8.Size = New Size(47, 19)
        Label8.TabIndex = 15
        Label8.Text = "Vel X"
        ' 
        ' tb_X_Trgt
        ' 
        tb_X_Trgt.Location = New Point(230, 55)
        tb_X_Trgt.Name = "tb_X_Trgt"
        tb_X_Trgt.Size = New Size(75, 26)
        tb_X_Trgt.TabIndex = 9
        tb_X_Trgt.Text = "0.0"
        tb_X_Trgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(177, 61)
        Label11.Name = "Label11"
        Label11.Size = New Size(50, 19)
        Label11.TabIndex = 8
        Label11.Text = "Ant X"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = SystemColors.ButtonShadow
        GroupBox2.Controls.Add(Label62)
        GroupBox2.Controls.Add(tbY_Off)
        GroupBox2.Controls.Add(Label63)
        GroupBox2.Controls.Add(tbX_Off)
        GroupBox2.Controls.Add(Label54)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label53)
        GroupBox2.Controls.Add(tbElOff)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(tbYvel)
        GroupBox2.Controls.Add(tbAzOff)
        GroupBox2.Controls.Add(tbXvel)
        GroupBox2.Controls.Add(GroupBox7)
        GroupBox2.Controls.Add(GB_ACU_Cmds)
        GroupBox2.Controls.Add(tb_X_Vel_Err)
        GroupBox2.Controls.Add(GroupBox8)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(tb_X_Pos_Err)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(GroupBox1)
        GroupBox2.Controls.Add(tb_Y_Vel_Err)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(tb_Y_Pos_Err)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(tb_XVel)
        GroupBox2.Controls.Add(Label33)
        GroupBox2.Controls.Add(tb_XPos)
        GroupBox2.Controls.Add(Label37)
        GroupBox2.Controls.Add(tb_YVel)
        GroupBox2.Controls.Add(Label38)
        GroupBox2.Controls.Add(tb_YPos)
        GroupBox2.Controls.Add(Label39)
        GroupBox2.Font = New Font("Arial", 12F, FontStyle.Bold)
        GroupBox2.Location = New Point(12, 27)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(484, 532)
        GroupBox2.TabIndex = 60
        GroupBox2.TabStop = False
        GroupBox2.Text = "SMLC STATUS"
        ' 
        ' Label62
        ' 
        Label62.AutoSize = True
        Label62.Location = New Point(319, 501)
        Label62.Name = "Label62"
        Label62.Size = New Size(68, 19)
        Label62.TabIndex = 92
        Label62.Text = "Y Offset"
        ' 
        ' tbY_Off
        ' 
        tbY_Off.Location = New Point(395, 498)
        tbY_Off.Name = "tbY_Off"
        tbY_Off.Size = New Size(70, 26)
        tbY_Off.TabIndex = 93
        tbY_Off.Text = "0.0"
        tbY_Off.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label63
        ' 
        Label63.AutoSize = True
        Label63.Location = New Point(321, 465)
        Label63.Name = "Label63"
        Label63.Size = New Size(69, 19)
        Label63.TabIndex = 90
        Label63.Text = "X Offset"
        ' 
        ' tbX_Off
        ' 
        tbX_Off.Location = New Point(395, 462)
        tbX_Off.Name = "tbX_Off"
        tbX_Off.Size = New Size(70, 26)
        tbX_Off.TabIndex = 91
        tbX_Off.Text = "0.0"
        tbX_Off.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label54
        ' 
        Label54.AutoSize = True
        Label54.Location = New Point(13, 498)
        Label54.Name = "Label54"
        Label54.Size = New Size(75, 19)
        Label54.TabIndex = 89
        Label54.Text = "Sat Y Vel"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(158, 501)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 19)
        Label6.TabIndex = 42
        Label6.Text = "El Offset"
        ' 
        ' Label53
        ' 
        Label53.AutoSize = True
        Label53.Location = New Point(13, 465)
        Label53.Name = "Label53"
        Label53.Size = New Size(76, 19)
        Label53.TabIndex = 88
        Label53.Text = "Sat X Vel"
        ' 
        ' tbElOff
        ' 
        tbElOff.Location = New Point(240, 498)
        tbElOff.Name = "tbElOff"
        tbElOff.Size = New Size(74, 26)
        tbElOff.TabIndex = 43
        tbElOff.Text = "0.0"
        tbElOff.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(160, 465)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 19)
        Label5.TabIndex = 40
        Label5.Text = "Az Offset"
        ' 
        ' tbYvel
        ' 
        tbYvel.Location = New Point(89, 498)
        tbYvel.Name = "tbYvel"
        tbYvel.Size = New Size(47, 26)
        tbYvel.TabIndex = 65
        tbYvel.Text = "0.0"
        tbYvel.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzOff
        ' 
        tbAzOff.Location = New Point(240, 462)
        tbAzOff.Name = "tbAzOff"
        tbAzOff.Size = New Size(74, 26)
        tbAzOff.TabIndex = 41
        tbAzOff.Text = "0.0"
        tbAzOff.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbXvel
        ' 
        tbXvel.Location = New Point(89, 462)
        tbXvel.Name = "tbXvel"
        tbXvel.Size = New Size(47, 26)
        tbXvel.TabIndex = 64
        tbXvel.Text = "0.0"
        tbXvel.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox7
        ' 
        GroupBox7.BackColor = SystemColors.Desktop
        GroupBox7.Controls.Add(cb_SoftStop)
        GroupBox7.Controls.Add(cb_SMLC)
        GroupBox7.Controls.Add(cb_XFault)
        GroupBox7.Controls.Add(cb_Cmd)
        GroupBox7.Controls.Add(cb_YFault)
        GroupBox7.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox7.ForeColor = SystemColors.HighlightText
        GroupBox7.Location = New Point(324, 157)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Size = New Size(152, 163)
        GroupBox7.TabIndex = 59
        GroupBox7.TabStop = False
        GroupBox7.Text = "Errors"
        ' 
        ' cb_SoftStop
        ' 
        cb_SoftStop.BackColor = SystemColors.ControlLight
        cb_SoftStop.CheckAlign = ContentAlignment.MiddleRight
        cb_SoftStop.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_SoftStop.ForeColor = SystemColors.ActiveCaptionText
        cb_SoftStop.Location = New Point(14, 132)
        cb_SoftStop.Name = "cb_SoftStop"
        cb_SoftStop.Size = New Size(117, 22)
        cb_SoftStop.TabIndex = 41
        cb_SoftStop.Text = "Soft Stop"
        cb_SoftStop.TextAlign = ContentAlignment.MiddleCenter
        cb_SoftStop.UseVisualStyleBackColor = False
        ' 
        ' cb_SMLC
        ' 
        cb_SMLC.BackColor = SystemColors.ControlLight
        cb_SMLC.CheckAlign = ContentAlignment.MiddleRight
        cb_SMLC.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_SMLC.ForeColor = SystemColors.ActiveCaptionText
        cb_SMLC.Location = New Point(14, 22)
        cb_SMLC.Name = "cb_SMLC"
        cb_SMLC.Size = New Size(117, 22)
        cb_SMLC.TabIndex = 40
        cb_SMLC.Text = "SMLC Err"
        cb_SMLC.TextAlign = ContentAlignment.MiddleCenter
        cb_SMLC.UseVisualStyleBackColor = False
        ' 
        ' cb_XFault
        ' 
        cb_XFault.BackColor = SystemColors.ControlLight
        cb_XFault.CheckAlign = ContentAlignment.MiddleRight
        cb_XFault.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_XFault.ForeColor = SystemColors.ActiveCaptionText
        cb_XFault.Location = New Point(14, 76)
        cb_XFault.Name = "cb_XFault"
        cb_XFault.Size = New Size(117, 22)
        cb_XFault.TabIndex = 30
        cb_XFault.Text = "X Axis Fault"
        cb_XFault.TextAlign = ContentAlignment.MiddleCenter
        cb_XFault.UseVisualStyleBackColor = False
        ' 
        ' cb_Cmd
        ' 
        cb_Cmd.BackColor = SystemColors.ControlLight
        cb_Cmd.CheckAlign = ContentAlignment.MiddleRight
        cb_Cmd.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Cmd.ForeColor = SystemColors.ActiveCaptionText
        cb_Cmd.Location = New Point(14, 49)
        cb_Cmd.Name = "cb_Cmd"
        cb_Cmd.Size = New Size(117, 22)
        cb_Cmd.TabIndex = 33
        cb_Cmd.Text = "Cmd Err"
        cb_Cmd.TextAlign = ContentAlignment.MiddleCenter
        cb_Cmd.UseVisualStyleBackColor = False
        ' 
        ' cb_YFault
        ' 
        cb_YFault.BackColor = SystemColors.ControlLight
        cb_YFault.CheckAlign = ContentAlignment.MiddleRight
        cb_YFault.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_YFault.ForeColor = SystemColors.ActiveCaptionText
        cb_YFault.Location = New Point(14, 104)
        cb_YFault.Name = "cb_YFault"
        cb_YFault.Size = New Size(117, 22)
        cb_YFault.TabIndex = 36
        cb_YFault.Text = "Y Axis Fault"
        cb_YFault.TextAlign = ContentAlignment.MiddleCenter
        cb_YFault.UseVisualStyleBackColor = False
        ' 
        ' tb_X_Vel_Err
        ' 
        tb_X_Vel_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_X_Vel_Err.Location = New Point(373, 58)
        tb_X_Vel_Err.Name = "tb_X_Vel_Err"
        tb_X_Vel_Err.Size = New Size(61, 26)
        tb_X_Vel_Err.TabIndex = 32
        tb_X_Vel_Err.Text = "0.0"
        tb_X_Vel_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox8
        ' 
        GroupBox8.BackColor = SystemColors.Desktop
        GroupBox8.Controls.Add(cb_Stow)
        GroupBox8.Controls.Add(cb_Manual)
        GroupBox8.Controls.Add(cb_Stop)
        GroupBox8.Controls.Add(cb_Demo)
        GroupBox8.Controls.Add(cb_Track)
        GroupBox8.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox8.ForeColor = SystemColors.HighlightText
        GroupBox8.Location = New Point(168, 157)
        GroupBox8.Name = "GroupBox8"
        GroupBox8.Size = New Size(140, 163)
        GroupBox8.TabIndex = 59
        GroupBox8.TabStop = False
        GroupBox8.Text = "Active Mode"
        ' 
        ' cb_Stow
        ' 
        cb_Stow.BackColor = SystemColors.ControlLight
        cb_Stow.CheckAlign = ContentAlignment.MiddleRight
        cb_Stow.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Stow.ForeColor = SystemColors.ActiveCaptionText
        cb_Stow.Location = New Point(15, 132)
        cb_Stow.Name = "cb_Stow"
        cb_Stow.Size = New Size(102, 22)
        cb_Stow.TabIndex = 44
        cb_Stow.Text = "Stow"
        cb_Stow.TextAlign = ContentAlignment.MiddleCenter
        cb_Stow.UseVisualStyleBackColor = False
        ' 
        ' cb_Manual
        ' 
        cb_Manual.BackColor = SystemColors.ControlLight
        cb_Manual.CheckAlign = ContentAlignment.MiddleRight
        cb_Manual.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Manual.ForeColor = SystemColors.ActiveCaptionText
        cb_Manual.Location = New Point(14, 21)
        cb_Manual.Name = "cb_Manual"
        cb_Manual.Size = New Size(103, 22)
        cb_Manual.TabIndex = 34
        cb_Manual.Text = "Man Point"
        cb_Manual.TextAlign = ContentAlignment.MiddleCenter
        cb_Manual.UseVisualStyleBackColor = False
        ' 
        ' cb_Stop
        ' 
        cb_Stop.BackColor = SystemColors.ControlLight
        cb_Stop.CheckAlign = ContentAlignment.MiddleRight
        cb_Stop.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Stop.ForeColor = SystemColors.ActiveCaptionText
        cb_Stop.Location = New Point(14, 75)
        cb_Stop.Name = "cb_Stop"
        cb_Stop.Size = New Size(102, 22)
        cb_Stop.TabIndex = 41
        cb_Stop.Text = "Standby"
        cb_Stop.TextAlign = ContentAlignment.MiddleCenter
        cb_Stop.UseVisualStyleBackColor = False
        ' 
        ' cb_Demo
        ' 
        cb_Demo.BackColor = SystemColors.ControlLight
        cb_Demo.CheckAlign = ContentAlignment.MiddleRight
        cb_Demo.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Demo.ForeColor = SystemColors.ActiveCaptionText
        cb_Demo.Location = New Point(14, 103)
        cb_Demo.Name = "cb_Demo"
        cb_Demo.Size = New Size(102, 22)
        cb_Demo.TabIndex = 43
        cb_Demo.Text = "Demo"
        cb_Demo.TextAlign = ContentAlignment.MiddleCenter
        cb_Demo.UseVisualStyleBackColor = False
        ' 
        ' cb_Track
        ' 
        cb_Track.BackColor = SystemColors.ControlLight
        cb_Track.CheckAlign = ContentAlignment.MiddleRight
        cb_Track.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Track.ForeColor = SystemColors.ActiveCaptionText
        cb_Track.Location = New Point(14, 48)
        cb_Track.Name = "cb_Track"
        cb_Track.Size = New Size(102, 22)
        cb_Track.TabIndex = 42
        cb_Track.Text = "Tracking"
        cb_Track.TextAlign = ContentAlignment.MiddleCenter
        cb_Track.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label1.Location = New Point(287, 59)
        Label1.Name = "Label1"
        Label1.Size = New Size(78, 19)
        Label1.TabIndex = 31
        Label1.Text = "X Vel  Err"
        ' 
        ' tb_X_Pos_Err
        ' 
        tb_X_Pos_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_X_Pos_Err.Location = New Point(373, 27)
        tb_X_Pos_Err.Name = "tb_X_Pos_Err"
        tb_X_Pos_Err.Size = New Size(61, 26)
        tb_X_Pos_Err.TabIndex = 30
        tb_X_Pos_Err.Text = "0.0"
        tb_X_Pos_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label2.Location = New Point(284, 31)
        Label2.Name = "Label2"
        Label2.Size = New Size(81, 19)
        Label2.TabIndex = 29
        Label2.Text = "X Pos Err"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.Desktop
        GroupBox1.Controls.Add(cbSoftLoad)
        GroupBox1.Controls.Add(cbSystemReady)
        GroupBox1.Controls.Add(cb_YVel)
        GroupBox1.Controls.Add(cb_Move)
        GroupBox1.Controls.Add(cb_XVel)
        GroupBox1.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = SystemColors.HighlightText
        GroupBox1.Location = New Point(6, 157)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(147, 163)
        GroupBox1.TabIndex = 58
        GroupBox1.TabStop = False
        GroupBox1.Text = "System Status"
        ' 
        ' cbSoftLoad
        ' 
        cbSoftLoad.BackColor = SystemColors.ControlLight
        cbSoftLoad.CheckAlign = ContentAlignment.MiddleRight
        cbSoftLoad.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cbSoftLoad.ForeColor = SystemColors.ActiveCaptionText
        cbSoftLoad.Location = New Point(23, 131)
        cbSoftLoad.Name = "cbSoftLoad"
        cbSoftLoad.Size = New Size(107, 22)
        cbSoftLoad.TabIndex = 36
        cbSoftLoad.Text = "Soft Load"
        cbSoftLoad.TextAlign = ContentAlignment.MiddleCenter
        cbSoftLoad.UseVisualStyleBackColor = False
        ' 
        ' cbSystemReady
        ' 
        cbSystemReady.BackColor = SystemColors.ControlLight
        cbSystemReady.CheckAlign = ContentAlignment.MiddleRight
        cbSystemReady.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cbSystemReady.ForeColor = SystemColors.ActiveCaptionText
        cbSystemReady.Location = New Point(23, 21)
        cbSystemReady.Name = "cbSystemReady"
        cbSystemReady.Size = New Size(107, 22)
        cbSystemReady.TabIndex = 29
        cbSystemReady.Text = "Ready"
        cbSystemReady.TextAlign = ContentAlignment.MiddleCenter
        cbSystemReady.UseVisualStyleBackColor = False
        ' 
        ' cb_YVel
        ' 
        cb_YVel.BackColor = SystemColors.ControlLight
        cb_YVel.CheckAlign = ContentAlignment.MiddleRight
        cb_YVel.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_YVel.ForeColor = SystemColors.ActiveCaptionText
        cb_YVel.Location = New Point(23, 103)
        cb_YVel.Name = "cb_YVel"
        cb_YVel.Size = New Size(107, 22)
        cb_YVel.TabIndex = 31
        cb_YVel.Text = "Y Moving"
        cb_YVel.TextAlign = ContentAlignment.MiddleCenter
        cb_YVel.UseVisualStyleBackColor = False
        ' 
        ' cb_Move
        ' 
        cb_Move.BackColor = SystemColors.ControlLight
        cb_Move.CheckAlign = ContentAlignment.MiddleRight
        cb_Move.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_Move.ForeColor = SystemColors.ActiveCaptionText
        cb_Move.Location = New Point(23, 48)
        cb_Move.Name = "cb_Move"
        cb_Move.Size = New Size(107, 22)
        cb_Move.TabIndex = 32
        cb_Move.Text = "Stopped"
        cb_Move.TextAlign = ContentAlignment.MiddleCenter
        cb_Move.UseVisualStyleBackColor = False
        ' 
        ' cb_XVel
        ' 
        cb_XVel.BackColor = SystemColors.ControlLight
        cb_XVel.CheckAlign = ContentAlignment.MiddleRight
        cb_XVel.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        cb_XVel.ForeColor = SystemColors.ActiveCaptionText
        cb_XVel.Location = New Point(23, 75)
        cb_XVel.Name = "cb_XVel"
        cb_XVel.Size = New Size(107, 22)
        cb_XVel.TabIndex = 35
        cb_XVel.Text = "X Moving"
        cb_XVel.TextAlign = ContentAlignment.MiddleCenter
        cb_XVel.UseVisualStyleBackColor = False
        ' 
        ' tb_Y_Vel_Err
        ' 
        tb_Y_Vel_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_Y_Vel_Err.Location = New Point(373, 123)
        tb_Y_Vel_Err.Name = "tb_Y_Vel_Err"
        tb_Y_Vel_Err.Size = New Size(61, 26)
        tb_Y_Vel_Err.TabIndex = 28
        tb_Y_Vel_Err.Text = "0.0"
        tb_Y_Vel_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label3.Location = New Point(292, 124)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 19)
        Label3.TabIndex = 27
        Label3.Text = "Y Vel Err"
        ' 
        ' tb_Y_Pos_Err
        ' 
        tb_Y_Pos_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_Y_Pos_Err.Location = New Point(373, 90)
        tb_Y_Pos_Err.Name = "tb_Y_Pos_Err"
        tb_Y_Pos_Err.Size = New Size(61, 26)
        tb_Y_Pos_Err.TabIndex = 26
        tb_Y_Pos_Err.Text = "0.0"
        tb_Y_Pos_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label4.Location = New Point(285, 91)
        Label4.Name = "Label4"
        Label4.Size = New Size(80, 19)
        Label4.TabIndex = 25
        Label4.Text = "Y Pos Err"
        ' 
        ' tb_XVel
        ' 
        tb_XVel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_XVel.Location = New Point(133, 58)
        tb_XVel.Name = "tb_XVel"
        tb_XVel.Size = New Size(66, 26)
        tb_XVel.TabIndex = 24
        tb_XVel.Text = "0.0"
        tb_XVel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label33.Location = New Point(24, 61)
        Label33.Name = "Label33"
        Label33.Size = New Size(105, 19)
        Label33.TabIndex = 23
        Label33.Text = "rXActualSpd"
        ' 
        ' tb_XPos
        ' 
        tb_XPos.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_XPos.Location = New Point(133, 27)
        tb_XPos.Name = "tb_XPos"
        tb_XPos.Size = New Size(66, 26)
        tb_XPos.TabIndex = 22
        tb_XPos.Text = "0.0"
        tb_XPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label37.Location = New Point(25, 29)
        Label37.Name = "Label37"
        Label37.Size = New Size(104, 19)
        Label37.TabIndex = 21
        Label37.Text = "rXActualPos"
        ' 
        ' tb_YVel
        ' 
        tb_YVel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_YVel.Location = New Point(133, 123)
        tb_YVel.Name = "tb_YVel"
        tb_YVel.Size = New Size(66, 26)
        tb_YVel.TabIndex = 16
        tb_YVel.Text = "0.0"
        tb_YVel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label38
        ' 
        Label38.AutoSize = True
        Label38.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label38.Location = New Point(26, 126)
        Label38.Name = "Label38"
        Label38.Size = New Size(103, 19)
        Label38.TabIndex = 15
        Label38.Text = "rYActualSpd"
        ' 
        ' tb_YPos
        ' 
        tb_YPos.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_YPos.Location = New Point(133, 90)
        tb_YPos.Name = "tb_YPos"
        tb_YPos.Size = New Size(66, 26)
        tb_YPos.TabIndex = 9
        tb_YPos.Text = "0.0"
        tb_YPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label39
        ' 
        Label39.AutoSize = True
        Label39.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label39.Location = New Point(27, 93)
        Label39.Name = "Label39"
        Label39.Size = New Size(102, 19)
        Label39.TabIndex = 8
        Label39.Text = "rYActualPos"
        ' 
        ' lblLine2
        ' 
        lblLine2.BackColor = SystemColors.ButtonHighlight
        lblLine2.Font = New Font("Arial Narrow", 9.75F)
        lblLine2.Location = New Point(66, 90)
        lblLine2.Name = "lblLine2"
        lblLine2.Size = New Size(396, 28)
        lblLine2.TabIndex = 92
        lblLine2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLine1
        ' 
        lblLine1.BackColor = SystemColors.ButtonHighlight
        lblLine1.Font = New Font("Arial Narrow", 9.75F)
        lblLine1.Location = New Point(66, 56)
        lblLine1.Name = "lblLine1"
        lblLine1.Size = New Size(396, 28)
        lblLine1.TabIndex = 91
        lblLine1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tabSatPassPred
        ' 
        tabSatPassPred.Controls.Add(lstSatPassPred)
        tabSatPassPred.Location = New Point(4, 24)
        tabSatPassPred.Margin = New Padding(2, 3, 2, 3)
        tabSatPassPred.Name = "tabSatPassPred"
        tabSatPassPred.Padding = New Padding(2, 3, 2, 3)
        tabSatPassPred.Size = New Size(1680, 204)
        tabSatPassPred.TabIndex = 2
        tabSatPassPred.Text = "Satellite Pass Predictions"
        tabSatPassPred.UseVisualStyleBackColor = True
        ' 
        ' lstSatPassPred
        ' 
        lstSatPassPred.Columns.AddRange(New ColumnHeader() {ColumnHeader9, ColumnHeader10, ColumnHeader11, ColumnHeader12, ColumnHeader13, ColumnHeader14, ColumnHeader15, ColumnHeader16})
        lstSatPassPred.Dock = DockStyle.Fill
        lstSatPassPred.FullRowSelect = True
        lstSatPassPred.Location = New Point(2, 3)
        lstSatPassPred.Margin = New Padding(2, 3, 2, 3)
        lstSatPassPred.MultiSelect = False
        lstSatPassPred.Name = "lstSatPassPred"
        lstSatPassPred.Size = New Size(1676, 198)
        lstSatPassPred.TabIndex = 3
        lstSatPassPred.UseCompatibleStateImageBehavior = False
        lstSatPassPred.View = View.Details
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "Name"
        ColumnHeader9.Width = 74
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "NORAD ID"
        ColumnHeader10.Width = 65
        ' 
        ' ColumnHeader11
        ' 
        ColumnHeader11.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader12
        ' 
        ColumnHeader12.Text = "AOS Time :"
        ColumnHeader12.Width = 76
        ' 
        ' ColumnHeader13
        ' 
        ColumnHeader13.Text = "LOS Time : "
        ColumnHeader13.Width = 76
        ' 
        ' ColumnHeader14
        ' 
        ColumnHeader14.Text = "Elevation"
        ColumnHeader14.Width = 59
        ' 
        ' ColumnHeader15
        ' 
        ColumnHeader15.Text = "Max"
        ColumnHeader15.Width = 33
        ' 
        ' ColumnHeader16
        ' 
        ColumnHeader16.Text = "Min"
        ColumnHeader16.Width = 32
        ' 
        ' tabSatCurrentUpcoming
        ' 
        tabSatCurrentUpcoming.Controls.Add(lstSatCurrentUpcoming)
        tabSatCurrentUpcoming.Location = New Point(4, 24)
        tabSatCurrentUpcoming.Margin = New Padding(2, 3, 2, 3)
        tabSatCurrentUpcoming.Name = "tabSatCurrentUpcoming"
        tabSatCurrentUpcoming.Padding = New Padding(2, 3, 2, 3)
        tabSatCurrentUpcoming.Size = New Size(1680, 204)
        tabSatCurrentUpcoming.TabIndex = 1
        tabSatCurrentUpcoming.Text = "Current and Upcoming Satellites"
        tabSatCurrentUpcoming.UseVisualStyleBackColor = True
        ' 
        ' lstSatCurrentUpcoming
        ' 
        lstSatCurrentUpcoming.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5, ColumnHeader6, ColumnHeader7, ColumnHeader8})
        lstSatCurrentUpcoming.Dock = DockStyle.Fill
        lstSatCurrentUpcoming.FullRowSelect = True
        lstSatCurrentUpcoming.Location = New Point(2, 3)
        lstSatCurrentUpcoming.Margin = New Padding(2, 3, 2, 3)
        lstSatCurrentUpcoming.MultiSelect = False
        lstSatCurrentUpcoming.Name = "lstSatCurrentUpcoming"
        lstSatCurrentUpcoming.Size = New Size(1676, 198)
        lstSatCurrentUpcoming.TabIndex = 3
        lstSatCurrentUpcoming.UseCompatibleStateImageBehavior = False
        lstSatCurrentUpcoming.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "Name"
        ColumnHeader1.Width = 74
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "NORAD ID"
        ColumnHeader2.Width = 65
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "AOS Time :"
        ColumnHeader4.Width = 76
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "LOS Time : "
        ColumnHeader5.Width = 76
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "Elevation"
        ColumnHeader6.Width = 59
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "Max"
        ColumnHeader7.Width = 33
        ' 
        ' ColumnHeader8
        ' 
        ColumnHeader8.Text = "Min"
        ColumnHeader8.Width = 32
        ' 
        ' tabSatVisible
        ' 
        tabSatVisible.Controls.Add(lstSatVisible)
        tabSatVisible.Location = New Point(4, 24)
        tabSatVisible.Margin = New Padding(2, 3, 2, 3)
        tabSatVisible.Name = "tabSatVisible"
        tabSatVisible.Padding = New Padding(2, 3, 2, 3)
        tabSatVisible.Size = New Size(1680, 204)
        tabSatVisible.TabIndex = 0
        tabSatVisible.Text = "Current Visible Satellites"
        tabSatVisible.UseVisualStyleBackColor = True
        ' 
        ' lstSatVisible
        ' 
        lstSatVisible.Columns.AddRange(New ColumnHeader() {lstSatVisibleNames, lstSatVisibleNORADID, lstSatVisibleAOSLOSCountdown, lstSatVisibleAOSTime, lstSatVisibleLOSTime, lstSatVisibleElevation, lstSatVisibleMax, lstSatVisibleMin})
        lstSatVisible.Dock = DockStyle.Fill
        lstSatVisible.FullRowSelect = True
        lstSatVisible.Location = New Point(2, 3)
        lstSatVisible.Margin = New Padding(2, 3, 2, 3)
        lstSatVisible.MultiSelect = False
        lstSatVisible.Name = "lstSatVisible"
        lstSatVisible.Size = New Size(1676, 198)
        lstSatVisible.TabIndex = 2
        lstSatVisible.UseCompatibleStateImageBehavior = False
        lstSatVisible.View = View.Details
        ' 
        ' lstSatVisibleNames
        ' 
        lstSatVisibleNames.Text = "Name"
        lstSatVisibleNames.Width = 74
        ' 
        ' lstSatVisibleNORADID
        ' 
        lstSatVisibleNORADID.Text = "NORAD ID"
        lstSatVisibleNORADID.Width = 65
        ' 
        ' lstSatVisibleAOSLOSCountdown
        ' 
        lstSatVisibleAOSLOSCountdown.Text = "AOS/LOS Countdown"
        ' 
        ' lstSatVisibleAOSTime
        ' 
        lstSatVisibleAOSTime.Text = "AOS Time :"
        lstSatVisibleAOSTime.Width = 76
        ' 
        ' lstSatVisibleLOSTime
        ' 
        lstSatVisibleLOSTime.Text = "LOS Time : "
        lstSatVisibleLOSTime.Width = 76
        ' 
        ' lstSatVisibleElevation
        ' 
        lstSatVisibleElevation.Text = "Elevation"
        lstSatVisibleElevation.Width = 59
        ' 
        ' lstSatVisibleMax
        ' 
        lstSatVisibleMax.Text = "Max"
        lstSatVisibleMax.Width = 33
        ' 
        ' lstSatVisibleMin
        ' 
        lstSatVisibleMin.Text = "Min"
        lstSatVisibleMin.Width = 32
        ' 
        ' tabCtrlLists
        ' 
        tabCtrlLists.Controls.Add(tabSatLibrary)
        tabCtrlLists.Controls.Add(tabSatVisible)
        tabCtrlLists.Controls.Add(tabSatCurrentUpcoming)
        tabCtrlLists.Controls.Add(tabSatPassPred)
        tabCtrlLists.Location = New Point(17900, 24)
        tabCtrlLists.Margin = New Padding(2, 3, 2, 3)
        tabCtrlLists.Name = "tabCtrlLists"
        tabCtrlLists.SelectedIndex = 0
        tabCtrlLists.Size = New Size(1688, 232)
        tabCtrlLists.TabIndex = 11
        ' 
        ' tabSatLibrary
        ' 
        tabSatLibrary.Controls.Add(lstSatLibrary)
        tabSatLibrary.Location = New Point(4, 21)
        tabSatLibrary.Margin = New Padding(2, 3, 2, 3)
        tabSatLibrary.Name = "tabSatLibrary"
        tabSatLibrary.Padding = New Padding(2, 3, 2, 3)
        tabSatLibrary.Size = New Size(1680, 207)
        tabSatLibrary.TabIndex = 3
        tabSatLibrary.Text = "Constellation Library"
        tabSatLibrary.UseVisualStyleBackColor = True
        ' 
        ' lstSatLibrary
        ' 
        lstSatLibrary.Columns.AddRange(New ColumnHeader() {ColumnHeader17, ColumnHeader18, ColumnHeader19, ColumnHeader20, ColumnHeader21, ColumnHeader22, ColumnHeader23, ColumnHeader24})
        lstSatLibrary.Dock = DockStyle.Fill
        lstSatLibrary.Font = New Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstSatLibrary.FullRowSelect = True
        lstSatLibrary.Location = New Point(2, 3)
        lstSatLibrary.Margin = New Padding(2, 3, 2, 3)
        lstSatLibrary.MultiSelect = False
        lstSatLibrary.Name = "lstSatLibrary"
        lstSatLibrary.Size = New Size(1676, 201)
        lstSatLibrary.TabIndex = 3
        lstSatLibrary.UseCompatibleStateImageBehavior = False
        lstSatLibrary.View = View.Details
        ' 
        ' ColumnHeader17
        ' 
        ColumnHeader17.Text = "Name"
        ColumnHeader17.Width = 74
        ' 
        ' ColumnHeader18
        ' 
        ColumnHeader18.Text = "NORAD ID"
        ColumnHeader18.Width = 65
        ' 
        ' ColumnHeader19
        ' 
        ColumnHeader19.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader20
        ' 
        ColumnHeader20.Text = "AOS Time :"
        ColumnHeader20.Width = 76
        ' 
        ' ColumnHeader21
        ' 
        ColumnHeader21.Text = "LOS Time : "
        ColumnHeader21.Width = 76
        ' 
        ' ColumnHeader22
        ' 
        ColumnHeader22.Text = "Elevation"
        ColumnHeader22.Width = 59
        ' 
        ' ColumnHeader23
        ' 
        ColumnHeader23.Text = "Max"
        ColumnHeader23.Width = 33
        ' 
        ' ColumnHeader24
        ' 
        ColumnHeader24.Text = "Min"
        ColumnHeader24.Width = 32
        ' 
        ' tmrRun
        ' 
        tmrRun.Enabled = True
        ' 
        ' lblEthSts
        ' 
        lblEthSts.BackColor = SystemColors.ButtonHighlight
        lblEthSts.Location = New Point(213, 22)
        lblEthSts.Name = "lblEthSts"
        lblEthSts.Size = New Size(288, 28)
        lblEthSts.TabIndex = 27
        lblEthSts.Text = "NOT CONNECTED"
        lblEthSts.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtIpAddress
        ' 
        txtIpAddress.Location = New Point(8, 24)
        txtIpAddress.Name = "txtIpAddress"
        txtIpAddress.Size = New Size(122, 25)
        txtIpAddress.TabIndex = 25
        txtIpAddress.Text = "192.168.0.253"
        txtIpAddress.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtPort
        ' 
        txtPort.Location = New Point(136, 24)
        txtPort.Name = "txtPort"
        txtPort.Size = New Size(60, 25)
        txtPort.TabIndex = 26
        txtPort.Text = "502"
        txtPort.TextAlign = HorizontalAlignment.Center
        ' 
        ' BTN_Connect
        ' 
        BTN_Connect.BackColor = SystemColors.ActiveCaptionText
        BTN_Connect.ForeColor = SystemColors.ButtonHighlight
        BTN_Connect.Location = New Point(213, 58)
        BTN_Connect.Name = "BTN_Connect"
        BTN_Connect.Size = New Size(288, 35)
        BTN_Connect.TabIndex = 14
        BTN_Connect.Text = "CONNECT"
        BTN_Connect.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = SystemColors.ControlDark
        GroupBox3.Controls.Add(btnDisconnect)
        GroupBox3.Controls.Add(lblEthSts)
        GroupBox3.Controls.Add(txtIpAddress)
        GroupBox3.Controls.Add(txtPort)
        GroupBox3.Controls.Add(BTN_Connect)
        GroupBox3.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(502, 27)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(524, 96)
        GroupBox3.TabIndex = 31
        GroupBox3.TabStop = False
        GroupBox3.Text = "ACU CONNECTION"
        ' 
        ' btnDisconnect
        ' 
        btnDisconnect.BackColor = SystemColors.ActiveCaptionText
        btnDisconnect.Enabled = False
        btnDisconnect.ForeColor = SystemColors.ButtonHighlight
        btnDisconnect.Location = New Point(8, 58)
        btnDisconnect.Name = "btnDisconnect"
        btnDisconnect.Size = New Size(188, 32)
        btnDisconnect.TabIndex = 29
        btnDisconnect.Text = "DISCONNECT"
        btnDisconnect.UseVisualStyleBackColor = False
        ' 
        ' GroupBox5
        ' 
        GroupBox5.BackColor = SystemColors.ControlDark
        GroupBox5.Controls.Add(GroupBox26)
        GroupBox5.Controls.Add(GroupBox25)
        GroupBox5.Controls.Add(GroupBox24)
        GroupBox5.Controls.Add(GroupBox23)
        GroupBox5.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox5.Location = New Point(502, 322)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Size = New Size(524, 237)
        GroupBox5.TabIndex = 62
        GroupBox5.TabStop = False
        ' 
        ' GroupBox26
        ' 
        GroupBox26.Controls.Add(tbLocDate)
        GroupBox26.Controls.Add(tbUTC)
        GroupBox26.Controls.Add(Label36)
        GroupBox26.Controls.Add(Label45)
        GroupBox26.Controls.Add(tbTimeZone)
        GroupBox26.Controls.Add(Label46)
        GroupBox26.Location = New Point(10, 123)
        GroupBox26.Name = "GroupBox26"
        GroupBox26.Size = New Size(302, 108)
        GroupBox26.TabIndex = 143
        GroupBox26.TabStop = False
        GroupBox26.Text = "Time"
        ' 
        ' tbLocDate
        ' 
        tbLocDate.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbLocDate.Location = New Point(91, 18)
        tbLocDate.Name = "tbLocDate"
        tbLocDate.Size = New Size(185, 22)
        tbLocDate.TabIndex = 35
        tbLocDate.Text = "01/12/2025"
        tbLocDate.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbUTC
        ' 
        tbUTC.Enabled = False
        tbUTC.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbUTC.Location = New Point(91, 44)
        tbUTC.Name = "tbUTC"
        tbUTC.Size = New Size(185, 22)
        tbUTC.TabIndex = 24
        tbUTC.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Location = New Point(26, 48)
        Label36.Name = "Label36"
        Label36.Size = New Size(40, 18)
        Label36.TabIndex = 23
        Label36.Text = "UTC"
        ' 
        ' Label45
        ' 
        Label45.AutoSize = True
        Label45.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label45.Location = New Point(26, 20)
        Label45.Name = "Label45"
        Label45.Size = New Size(50, 18)
        Label45.TabIndex = 34
        Label45.Text = "Local "
        ' 
        ' tbTimeZone
        ' 
        tbTimeZone.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbTimeZone.Location = New Point(91, 74)
        tbTimeZone.Multiline = True
        tbTimeZone.Name = "tbTimeZone"
        tbTimeZone.Size = New Size(185, 23)
        tbTimeZone.TabIndex = 36
        tbTimeZone.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label46
        ' 
        Label46.AutoSize = True
        Label46.Location = New Point(23, 76)
        Label46.Name = "Label46"
        Label46.Size = New Size(53, 18)
        Label46.TabIndex = 37
        Label46.Text = "TZone"
        ' 
        ' GroupBox25
        ' 
        GroupBox25.Controls.Add(TxtYaw)
        GroupBox25.Controls.Add(Label31)
        GroupBox25.Controls.Add(TxtPitch)
        GroupBox25.Controls.Add(TxtRoll)
        GroupBox25.Controls.Add(Label30)
        GroupBox25.Controls.Add(Label29)
        GroupBox25.Location = New Point(164, 13)
        GroupBox25.Name = "GroupBox25"
        GroupBox25.Size = New Size(148, 108)
        GroupBox25.TabIndex = 143
        GroupBox25.TabStop = False
        GroupBox25.Text = "IRU"
        ' 
        ' TxtYaw
        ' 
        TxtYaw.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtYaw.Location = New Point(60, 18)
        TxtYaw.Name = "TxtYaw"
        TxtYaw.Size = New Size(62, 22)
        TxtYaw.TabIndex = 15
        TxtYaw.Text = "0.0"
        TxtYaw.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Location = New Point(19, 49)
        Label31.Name = "Label31"
        Label31.Size = New Size(36, 18)
        Label31.TabIndex = 18
        Label31.Text = "Roll"
        ' 
        ' TxtPitch
        ' 
        TxtPitch.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtPitch.Location = New Point(60, 74)
        TxtPitch.Name = "TxtPitch"
        TxtPitch.Size = New Size(62, 22)
        TxtPitch.TabIndex = 17
        TxtPitch.Text = "0.0"
        TxtPitch.TextAlign = HorizontalAlignment.Center
        ' 
        ' TxtRoll
        ' 
        TxtRoll.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtRoll.Location = New Point(60, 46)
        TxtRoll.Name = "TxtRoll"
        TxtRoll.Size = New Size(62, 22)
        TxtRoll.TabIndex = 19
        TxtRoll.Text = "0.0"
        TxtRoll.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Location = New Point(11, 76)
        Label30.Name = "Label30"
        Label30.Size = New Size(44, 18)
        Label30.TabIndex = 16
        Label30.Text = "Pitch"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Location = New Point(18, 21)
        Label29.Name = "Label29"
        Label29.Size = New Size(36, 18)
        Label29.TabIndex = 14
        Label29.Text = "Yaw"
        ' 
        ' GroupBox24
        ' 
        GroupBox24.Controls.Add(TextBox1)
        GroupBox24.Controls.Add(Label64)
        GroupBox24.Controls.Add(TxtSatLon)
        GroupBox24.Controls.Add(TxtSatLat)
        GroupBox24.Controls.Add(Label22)
        GroupBox24.Controls.Add(Label21)
        GroupBox24.Location = New Point(10, 13)
        GroupBox24.Name = "GroupBox24"
        GroupBox24.Size = New Size(148, 108)
        GroupBox24.TabIndex = 142
        GroupBox24.TabStop = False
        GroupBox24.Text = "Satellite"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TextBox1.Location = New Point(70, 79)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(65, 22)
        TextBox1.TabIndex = 13
        TextBox1.Text = "0.0"
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label64
        ' 
        Label64.AutoSize = True
        Label64.Location = New Point(12, 83)
        Label64.Name = "Label64"
        Label64.Size = New Size(26, 18)
        Label64.TabIndex = 12
        Label64.Text = "Alt"
        ' 
        ' TxtSatLon
        ' 
        TxtSatLon.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtSatLon.Location = New Point(71, 23)
        TxtSatLon.Name = "TxtSatLon"
        TxtSatLon.Size = New Size(62, 22)
        TxtSatLon.TabIndex = 9
        TxtSatLon.Text = "-119.0"
        TxtSatLon.TextAlign = HorizontalAlignment.Center
        ' 
        ' TxtSatLat
        ' 
        TxtSatLat.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtSatLat.Location = New Point(70, 51)
        TxtSatLat.Name = "TxtSatLat"
        TxtSatLat.Size = New Size(65, 22)
        TxtSatLat.TabIndex = 11
        TxtSatLat.Text = "0.0"
        TxtSatLat.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(12, 55)
        Label22.Name = "Label22"
        Label22.Size = New Size(30, 18)
        Label22.TabIndex = 10
        Label22.Text = "Lat"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(11, 27)
        Label21.Name = "Label21"
        Label21.Size = New Size(35, 18)
        Label21.TabIndex = 8
        Label21.Text = "Lon"
        ' 
        ' GroupBox23
        ' 
        GroupBox23.Controls.Add(Label18)
        GroupBox23.Controls.Add(TxtLocLat)
        GroupBox23.Controls.Add(tbGrndSpeed)
        GroupBox23.Controls.Add(TxtLocAlt)
        GroupBox23.Controls.Add(Label47)
        GroupBox23.Controls.Add(Label16)
        GroupBox23.Controls.Add(Label10)
        GroupBox23.Controls.Add(TxtLocLon)
        GroupBox23.Controls.Add(tbGrndCourse)
        GroupBox23.Controls.Add(Label28)
        GroupBox23.Controls.Add(Label41)
        GroupBox23.Controls.Add(tbGpsValid)
        GroupBox23.Controls.Add(Label42)
        GroupBox23.Controls.Add(tbGpsSats)
        GroupBox23.Location = New Point(325, 13)
        GroupBox23.Name = "GroupBox23"
        GroupBox23.Size = New Size(193, 218)
        GroupBox23.TabIndex = 148
        GroupBox23.TabStop = False
        GroupBox23.Text = "GPS Data"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(56, 105)
        Label18.Name = "Label18"
        Label18.Size = New Size(56, 18)
        Label18.TabIndex = 6
        Label18.Text = "Alt(km)"
        ' 
        ' TxtLocLat
        ' 
        TxtLocLat.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtLocLat.Location = New Point(124, 45)
        TxtLocLat.Name = "TxtLocLat"
        TxtLocLat.Size = New Size(60, 22)
        TxtLocLat.TabIndex = 4
        TxtLocLat.Text = "34.28"
        TxtLocLat.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbGrndSpeed
        ' 
        tbGrndSpeed.Enabled = False
        tbGrndSpeed.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbGrndSpeed.Location = New Point(124, 126)
        tbGrndSpeed.Name = "tbGrndSpeed"
        tbGrndSpeed.Size = New Size(60, 22)
        tbGrndSpeed.TabIndex = 145
        tbGrndSpeed.TextAlign = HorizontalAlignment.Center
        ' 
        ' TxtLocAlt
        ' 
        TxtLocAlt.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtLocAlt.Location = New Point(124, 99)
        TxtLocAlt.Name = "TxtLocAlt"
        TxtLocAlt.Size = New Size(60, 22)
        TxtLocAlt.TabIndex = 7
        TxtLocAlt.Text = "0.220"
        TxtLocAlt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label47
        ' 
        Label47.AutoSize = True
        Label47.Location = New Point(9, 132)
        Label47.Name = "Label47"
        Label47.Size = New Size(103, 18)
        Label47.TabIndex = 144
        Label47.Text = "Speed(knots)"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(45, 52)
        Label16.Name = "Label16"
        Label16.Size = New Size(67, 18)
        Label16.TabIndex = 3
        Label16.Text = "Lat(deg)"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(40, 79)
        Label10.Name = "Label10"
        Label10.Size = New Size(72, 18)
        Label10.TabIndex = 1
        Label10.Text = "Lon(deg)"
        ' 
        ' TxtLocLon
        ' 
        TxtLocLon.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TxtLocLon.Location = New Point(124, 72)
        TxtLocLon.Name = "TxtLocLon"
        TxtLocLon.Size = New Size(60, 22)
        TxtLocLon.TabIndex = 2
        TxtLocLon.Text = "-118.497"
        TxtLocLon.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbGrndCourse
        ' 
        tbGrndCourse.Enabled = False
        tbGrndCourse.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbGrndCourse.Location = New Point(124, 153)
        tbGrndCourse.Name = "tbGrndCourse"
        tbGrndCourse.Size = New Size(60, 22)
        tbGrndCourse.TabIndex = 143
        tbGrndCourse.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Location = New Point(15, 158)
        Label28.Name = "Label28"
        Label28.Size = New Size(97, 18)
        Label28.TabIndex = 142
        Label28.Text = "Course(deg)"
        ' 
        ' Label41
        ' 
        Label41.AutoSize = True
        Label41.Location = New Point(36, 24)
        Label41.Name = "Label41"
        Label41.Size = New Size(76, 18)
        Label41.TabIndex = 25
        Label41.Text = "GPS Data"
        ' 
        ' tbGpsValid
        ' 
        tbGpsValid.Enabled = False
        tbGpsValid.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbGpsValid.Location = New Point(124, 18)
        tbGpsValid.Name = "tbGpsValid"
        tbGpsValid.Size = New Size(60, 22)
        tbGpsValid.TabIndex = 26
        tbGpsValid.Text = "Invalid"
        tbGpsValid.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label42
        ' 
        Label42.AutoSize = True
        Label42.Location = New Point(73, 184)
        Label42.Name = "Label42"
        Label42.Size = New Size(39, 18)
        Label42.TabIndex = 27
        Label42.Text = "Sats"
        ' 
        ' tbGpsSats
        ' 
        tbGpsSats.Enabled = False
        tbGpsSats.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbGpsSats.Location = New Point(124, 180)
        tbGpsSats.Name = "tbGpsSats"
        tbGpsSats.Size = New Size(60, 22)
        tbGpsSats.TabIndex = 28
        tbGpsSats.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtTimeCmd
        ' 
        txtTimeCmd.Location = New Point(12, 732)
        txtTimeCmd.Multiline = True
        txtTimeCmd.Name = "txtTimeCmd"
        txtTimeCmd.Size = New Size(478, 25)
        txtTimeCmd.TabIndex = 38
        txtTimeCmd.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbYear
        ' 
        tbYear.Font = New Font("Arial", 9.75F)
        tbYear.Location = New Point(13190, 625)
        tbYear.Multiline = True
        tbYear.Name = "tbYear"
        tbYear.Size = New Size(114, 25)
        tbYear.TabIndex = 70
        tbYear.Text = "2024"
        tbYear.TextAlign = HorizontalAlignment.Center
        tbYear.Visible = False
        ' 
        ' tbHour
        ' 
        tbHour.Font = New Font("Arial", 9.75F)
        tbHour.Location = New Point(13190, 656)
        tbHour.Multiline = True
        tbHour.Name = "tbHour"
        tbHour.Size = New Size(114, 25)
        tbHour.TabIndex = 72
        tbHour.Text = "4"
        tbHour.TextAlign = HorizontalAlignment.Center
        tbHour.Visible = False
        ' 
        ' tbDay
        ' 
        tbDay.Font = New Font("Arial", 9.75F)
        tbDay.Location = New Point(13190, 591)
        tbDay.Multiline = True
        tbDay.Name = "tbDay"
        tbDay.Size = New Size(114, 25)
        tbDay.TabIndex = 68
        tbDay.Text = "28"
        tbDay.TextAlign = HorizontalAlignment.Center
        tbDay.Visible = False
        ' 
        ' lbTimeZones
        ' 
        lbTimeZones.FormattingEnabled = True
        lbTimeZones.ItemHeight = 12
        lbTimeZones.Location = New Point(1541, 695)
        lbTimeZones.Name = "lbTimeZones"
        lbTimeZones.Size = New Size(437, 412)
        lbTimeZones.TabIndex = 52
        ' 
        ' btnComOpen
        ' 
        btnComOpen.BackColor = SystemColors.Desktop
        btnComOpen.ForeColor = SystemColors.HighlightText
        btnComOpen.Location = New Point(375, 44)
        btnComOpen.Name = "btnComOpen"
        btnComOpen.Size = New Size(131, 30)
        btnComOpen.TabIndex = 80
        btnComOpen.Text = "OPEN"
        btnComOpen.UseVisualStyleBackColor = False
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Location = New Point(13, 50)
        Label35.Name = "Label35"
        Label35.Size = New Size(82, 18)
        Label35.TabIndex = 81
        Label35.Text = "CommPort"
        ' 
        ' tbCommStatus
        ' 
        tbCommStatus.Location = New Point(127, 47)
        tbCommStatus.Name = "tbCommStatus"
        tbCommStatus.Size = New Size(229, 25)
        tbCommStatus.TabIndex = 84
        tbCommStatus.Text = "CLOSED"
        tbCommStatus.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox6
        ' 
        GroupBox6.BackColor = SystemColors.ControlDark
        GroupBox6.Controls.Add(Label77)
        GroupBox6.Controls.Add(TB3)
        GroupBox6.Controls.Add(Label65)
        GroupBox6.Controls.Add(TB2)
        GroupBox6.Controls.Add(tbCommStatus)
        GroupBox6.Controls.Add(btnComOpen)
        GroupBox6.Controls.Add(Label35)
        GroupBox6.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox6.Location = New Point(502, 129)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Size = New Size(524, 112)
        GroupBox6.TabIndex = 86
        GroupBox6.TabStop = False
        GroupBox6.Text = "GPS CONNECTION"
        ' 
        ' Label77
        ' 
        Label77.AutoSize = True
        Label77.Location = New Point(243, 86)
        Label77.Name = "Label77"
        Label77.Size = New Size(116, 18)
        Label77.TabIndex = 88
        Label77.Text = "ACU_Watchdog"
        ' 
        ' TB3
        ' 
        TB3.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TB3.Location = New Point(378, 84)
        TB3.Name = "TB3"
        TB3.Size = New Size(146, 22)
        TB3.TabIndex = 87
        TB3.Text = "0.0"
        TB3.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label65
        ' 
        Label65.AutoSize = True
        Label65.Location = New Point(22, 86)
        Label65.Name = "Label65"
        Label65.Size = New Size(128, 18)
        Label65.TabIndex = 86
        Label65.Text = "SMLC_Watchdog"
        ' 
        ' TB2
        ' 
        TB2.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        TB2.Location = New Point(164, 84)
        TB2.Name = "TB2"
        TB2.Size = New Size(62, 22)
        TB2.TabIndex = 85
        TB2.Text = "0.0"
        TB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' NAV_TIMER
        ' 
        NAV_TIMER.Enabled = True
        NAV_TIMER.Interval = 1000
        ' 
        ' GroupBox9
        ' 
        GroupBox9.BackColor = SystemColors.ControlDark
        GroupBox9.Controls.Add(txtServerSts)
        GroupBox9.Controls.Add(txtBytes)
        GroupBox9.Controls.Add(Label40)
        GroupBox9.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox9.Location = New Point(502, 251)
        GroupBox9.Name = "GroupBox9"
        GroupBox9.Size = New Size(524, 65)
        GroupBox9.TabIndex = 88
        GroupBox9.TabStop = False
        GroupBox9.Text = "GUI CONNECTION"
        ' 
        ' txtServerSts
        ' 
        txtServerSts.BackColor = SystemColors.ButtonHighlight
        txtServerSts.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtServerSts.Location = New Point(122, 25)
        txtServerSts.Name = "txtServerSts"
        txtServerSts.Size = New Size(229, 25)
        txtServerSts.TabIndex = 85
        txtServerSts.Text = "NOT CONNECTED"
        txtServerSts.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtBytes
        ' 
        txtBytes.Location = New Point(370, 27)
        txtBytes.Name = "txtBytes"
        txtBytes.Size = New Size(131, 25)
        txtBytes.TabIndex = 84
        txtBytes.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label40
        ' 
        Label40.AutoSize = True
        Label40.Location = New Point(28, 31)
        Label40.Name = "Label40"
        Label40.Size = New Size(53, 18)
        Label40.TabIndex = 81
        Label40.Text = "Status"
        ' 
        ' smlcTmr
        ' 
        smlcTmr.Enabled = True
        smlcTmr.Interval = 500
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = SystemColors.Desktop
        GroupBox4.Controls.Add(btnAnt0)
        GroupBox4.Controls.Add(btnSys0)
        GroupBox4.Controls.Add(btnAntDn)
        GroupBox4.Controls.Add(btnSysDn)
        GroupBox4.Controls.Add(btnAntUp)
        GroupBox4.Controls.Add(btnSysUp)
        GroupBox4.Controls.Add(tbSysError)
        GroupBox4.Controls.Add(Label7)
        GroupBox4.Controls.Add(tbAntError)
        GroupBox4.Controls.Add(Label49)
        GroupBox4.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox4.ForeColor = SystemColors.HighlightText
        GroupBox4.Location = New Point(10480, 38)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(370, 105)
        GroupBox4.TabIndex = 90
        GroupBox4.TabStop = False
        GroupBox4.Text = "Error Simulator"
        ' 
        ' btnAnt0
        ' 
        btnAnt0.BackColor = SystemColors.Desktop
        btnAnt0.ForeColor = SystemColors.HighlightText
        btnAnt0.Location = New Point(315, 59)
        btnAnt0.Name = "btnAnt0"
        btnAnt0.Size = New Size(38, 30)
        btnAnt0.TabIndex = 86
        btnAnt0.Text = "0"
        btnAnt0.UseVisualStyleBackColor = False
        ' 
        ' btnSys0
        ' 
        btnSys0.BackColor = SystemColors.Desktop
        btnSys0.ForeColor = SystemColors.HighlightText
        btnSys0.Location = New Point(315, 21)
        btnSys0.Name = "btnSys0"
        btnSys0.Size = New Size(38, 30)
        btnSys0.TabIndex = 85
        btnSys0.Text = "0"
        btnSys0.UseVisualStyleBackColor = False
        ' 
        ' btnAntDn
        ' 
        btnAntDn.BackColor = SystemColors.Desktop
        btnAntDn.ForeColor = SystemColors.HighlightText
        btnAntDn.Location = New Point(271, 59)
        btnAntDn.Name = "btnAntDn"
        btnAntDn.Size = New Size(38, 30)
        btnAntDn.TabIndex = 84
        btnAntDn.Text = "-"
        btnAntDn.UseVisualStyleBackColor = False
        ' 
        ' btnSysDn
        ' 
        btnSysDn.BackColor = SystemColors.Desktop
        btnSysDn.ForeColor = SystemColors.HighlightText
        btnSysDn.Location = New Point(271, 21)
        btnSysDn.Name = "btnSysDn"
        btnSysDn.Size = New Size(38, 30)
        btnSysDn.TabIndex = 83
        btnSysDn.Text = "-"
        btnSysDn.UseVisualStyleBackColor = False
        ' 
        ' btnAntUp
        ' 
        btnAntUp.BackColor = SystemColors.Desktop
        btnAntUp.ForeColor = SystemColors.HighlightText
        btnAntUp.Location = New Point(227, 59)
        btnAntUp.Name = "btnAntUp"
        btnAntUp.Size = New Size(38, 30)
        btnAntUp.TabIndex = 82
        btnAntUp.Text = "+"
        btnAntUp.UseVisualStyleBackColor = False
        ' 
        ' btnSysUp
        ' 
        btnSysUp.BackColor = SystemColors.Desktop
        btnSysUp.ForeColor = SystemColors.HighlightText
        btnSysUp.Location = New Point(227, 21)
        btnSysUp.Name = "btnSysUp"
        btnSysUp.Size = New Size(38, 30)
        btnSysUp.TabIndex = 81
        btnSysUp.Text = "+"
        btnSysUp.UseVisualStyleBackColor = False
        ' 
        ' tbSysError
        ' 
        tbSysError.Enabled = False
        tbSysError.Location = New Point(127, 24)
        tbSysError.Name = "tbSysError"
        tbSysError.Size = New Size(94, 26)
        tbSysError.TabIndex = 55
        tbSysError.Text = "0.0"
        tbSysError.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(4, 28)
        Label7.Name = "Label7"
        Label7.Size = New Size(105, 19)
        Label7.TabIndex = 54
        Label7.Text = "Ststem Error"
        ' 
        ' tbAntError
        ' 
        tbAntError.Location = New Point(127, 62)
        tbAntError.Name = "tbAntError"
        tbAntError.Size = New Size(94, 26)
        tbAntError.TabIndex = 22
        tbAntError.Text = "0.0"
        tbAntError.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label49
        ' 
        Label49.AutoSize = True
        Label49.Location = New Point(5, 65)
        Label49.Name = "Label49"
        Label49.Size = New Size(116, 19)
        Label49.TabIndex = 21
        Label49.Text = "Antenna Error"
        ' 
        ' gbSMLC_Point
        ' 
        gbSMLC_Point.BackColor = SystemColors.Desktop
        gbSMLC_Point.Controls.Add(btnMyPoint)
        gbSMLC_Point.Controls.Add(TextBox4)
        gbSMLC_Point.Controls.Add(tbY_Vel)
        gbSMLC_Point.Controls.Add(Label43)
        gbSMLC_Point.Controls.Add(Label44)
        gbSMLC_Point.Controls.Add(tbYPos)
        gbSMLC_Point.Controls.Add(TextBox7)
        gbSMLC_Point.Controls.Add(Label48)
        gbSMLC_Point.Controls.Add(Label50)
        gbSMLC_Point.Controls.Add(tbX_Vel)
        gbSMLC_Point.Controls.Add(Label51)
        gbSMLC_Point.Controls.Add(tbXPos)
        gbSMLC_Point.Controls.Add(Label52)
        gbSMLC_Point.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbSMLC_Point.ForeColor = SystemColors.HighlightText
        gbSMLC_Point.Location = New Point(12000, 589)
        gbSMLC_Point.Name = "gbSMLC_Point"
        gbSMLC_Point.Size = New Size(469, 194)
        gbSMLC_Point.TabIndex = 95
        gbSMLC_Point.TabStop = False
        gbSMLC_Point.Text = "ACU TO SMLC COMMAND"
        ' 
        ' btnMyPoint
        ' 
        btnMyPoint.BackColor = SystemColors.Desktop
        btnMyPoint.ForeColor = SystemColors.HighlightText
        btnMyPoint.Location = New Point(183, 135)
        btnMyPoint.Name = "btnMyPoint"
        btnMyPoint.Size = New Size(131, 30)
        btnMyPoint.TabIndex = 81
        btnMyPoint.Text = "POINT"
        btnMyPoint.UseVisualStyleBackColor = False
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(89, 59)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(89, 26)
        TextBox4.TabIndex = 24
        TextBox4.Text = "0.0"
        TextBox4.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbY_Vel
        ' 
        tbY_Vel.Location = New Point(391, 59)
        tbY_Vel.Name = "tbY_Vel"
        tbY_Vel.Size = New Size(70, 26)
        tbY_Vel.TabIndex = 20
        tbY_Vel.Text = "5.0"
        tbY_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label43
        ' 
        Label43.AutoSize = True
        Label43.Location = New Point(17, 62)
        Label43.Name = "Label43"
        Label43.Size = New Size(54, 19)
        Label43.TabIndex = 23
        Label43.Text = "Ant El"
        ' 
        ' Label44
        ' 
        Label44.AutoSize = True
        Label44.Location = New Point(343, 62)
        Label44.Name = "Label44"
        Label44.Size = New Size(46, 19)
        Label44.TabIndex = 19
        Label44.Text = "Vel Y"
        ' 
        ' tbYPos
        ' 
        tbYPos.Location = New Point(239, 59)
        tbYPos.Name = "tbYPos"
        tbYPos.Size = New Size(75, 26)
        tbYPos.TabIndex = 18
        tbYPos.Text = "0.0"
        tbYPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(89, 25)
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(89, 26)
        TextBox7.TabIndex = 22
        TextBox7.Text = "0.0"
        TextBox7.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label48
        ' 
        Label48.AutoSize = True
        Label48.Location = New Point(193, 62)
        Label48.Name = "Label48"
        Label48.Size = New Size(49, 19)
        Label48.TabIndex = 17
        Label48.Text = "Ant Y"
        ' 
        ' Label50
        ' 
        Label50.AutoSize = True
        Label50.Location = New Point(14, 28)
        Label50.Name = "Label50"
        Label50.Size = New Size(58, 19)
        Label50.TabIndex = 21
        Label50.Text = "Ant Az"
        ' 
        ' tbX_Vel
        ' 
        tbX_Vel.Location = New Point(391, 25)
        tbX_Vel.Name = "tbX_Vel"
        tbX_Vel.Size = New Size(70, 26)
        tbX_Vel.TabIndex = 16
        tbX_Vel.Text = "5.0"
        tbX_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label51
        ' 
        Label51.AutoSize = True
        Label51.Location = New Point(341, 28)
        Label51.Name = "Label51"
        Label51.Size = New Size(47, 19)
        Label51.TabIndex = 15
        Label51.Text = "Vel X"
        ' 
        ' tbXPos
        ' 
        tbXPos.Location = New Point(239, 25)
        tbXPos.Name = "tbXPos"
        tbXPos.Size = New Size(75, 26)
        tbXPos.TabIndex = 9
        tbXPos.Text = "0.0"
        tbXPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label52
        ' 
        Label52.AutoSize = True
        Label52.Location = New Point(191, 31)
        Label52.Name = "Label52"
        Label52.Size = New Size(50, 19)
        Label52.TabIndex = 8
        Label52.Text = "Ant X"
        ' 
        ' tbMonth
        ' 
        tbMonth.Location = New Point(12280, 492)
        tbMonth.Name = "tbMonth"
        tbMonth.Size = New Size(70, 19)
        tbMonth.TabIndex = 96
        tbMonth.Text = "0.0"
        tbMonth.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblName
        ' 
        lblName.BackColor = SystemColors.ButtonHighlight
        lblName.Font = New Font("Arial Narrow", 9.75F)
        lblName.Location = New Point(66, 22)
        lblName.Name = "lblName"
        lblName.Size = New Size(395, 28)
        lblName.TabIndex = 97
        lblName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' GroupBox10
        ' 
        GroupBox10.BackColor = SystemColors.ControlDark
        GroupBox10.Controls.Add(Label27)
        GroupBox10.Controls.Add(Label20)
        GroupBox10.Controls.Add(Label19)
        GroupBox10.Controls.Add(lblName)
        GroupBox10.Controls.Add(lblLine1)
        GroupBox10.Controls.Add(lblLine2)
        GroupBox10.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox10.Location = New Point(12, 565)
        GroupBox10.Name = "GroupBox10"
        GroupBox10.Size = New Size(484, 134)
        GroupBox10.TabIndex = 98
        GroupBox10.TabStop = False
        GroupBox10.Text = "SATELLITE TLE"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(12, 96)
        Label27.Name = "Label27"
        Label27.Size = New Size(51, 18)
        Label27.TabIndex = 100
        Label27.Text = "Line 2"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(12, 62)
        Label20.Name = "Label20"
        Label20.Size = New Size(51, 18)
        Label20.TabIndex = 99
        Label20.Text = "Line 1"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(12, 25)
        Label19.Name = "Label19"
        Label19.Size = New Size(48, 18)
        Label19.TabIndex = 98
        Label19.Text = "Name"
        ' 
        ' btnCalcSun
        ' 
        btnCalcSun.BackColor = SystemColors.Desktop
        btnCalcSun.Font = New Font("Arial Narrow", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCalcSun.ForeColor = SystemColors.HighlightText
        btnCalcSun.Location = New Point(122, 88)
        btnCalcSun.Name = "btnCalcSun"
        btnCalcSun.Size = New Size(141, 30)
        btnCalcSun.TabIndex = 99
        btnCalcSun.Text = "CALC SUN POS"
        btnCalcSun.UseVisualStyleBackColor = False
        ' 
        ' tbSunEl
        ' 
        tbSunEl.Font = New Font("Arial", 12F, FontStyle.Bold)
        tbSunEl.Location = New Point(262, 33)
        tbSunEl.Name = "tbSunEl"
        tbSunEl.Size = New Size(89, 26)
        tbSunEl.TabIndex = 103
        tbSunEl.Text = "0.0"
        tbSunEl.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label17.Location = New Point(178, 36)
        Label17.Name = "Label17"
        Label17.Size = New Size(59, 19)
        Label17.TabIndex = 102
        Label17.Text = "Sun El"
        ' 
        ' tbSunAz
        ' 
        tbSunAz.Font = New Font("Arial", 12F, FontStyle.Bold)
        tbSunAz.Location = New Point(80, 33)
        tbSunAz.Name = "tbSunAz"
        tbSunAz.Size = New Size(89, 26)
        tbSunAz.TabIndex = 101
        tbSunAz.Text = "0.0"
        tbSunAz.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label23.Location = New Point(9, 36)
        Label23.Name = "Label23"
        Label23.Size = New Size(63, 19)
        Label23.TabIndex = 100
        Label23.Text = "Sun Az"
        ' 
        ' GroupBox11
        ' 
        GroupBox11.BackColor = SystemColors.ControlDark
        GroupBox11.Controls.Add(btnCalcSun)
        GroupBox11.Controls.Add(tbSunEl)
        GroupBox11.Controls.Add(Label23)
        GroupBox11.Controls.Add(Label17)
        GroupBox11.Controls.Add(tbSunAz)
        GroupBox11.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox11.Location = New Point(502, 565)
        GroupBox11.Name = "GroupBox11"
        GroupBox11.Size = New Size(359, 134)
        GroupBox11.TabIndex = 104
        GroupBox11.TabStop = False
        GroupBox11.Text = "SOLAR POSITION CALC"
        ' 
        ' EndBtn
        ' 
        EndBtn.BackColor = SystemColors.Desktop
        EndBtn.Font = New Font("Arial Narrow", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        EndBtn.ForeColor = SystemColors.HighlightText
        EndBtn.Location = New Point(872, 636)
        EndBtn.Name = "EndBtn"
        EndBtn.Size = New Size(149, 54)
        EndBtn.TabIndex = 104
        EndBtn.Text = "EXIT"
        EndBtn.UseVisualStyleBackColor = False
        ' 
        ' btnTuner
        ' 
        btnTuner.BackColor = SystemColors.Desktop
        btnTuner.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTuner.ForeColor = SystemColors.HighlightText
        btnTuner.Location = New Point(880, 590)
        btnTuner.Name = "btnTuner"
        btnTuner.Size = New Size(141, 30)
        btnTuner.TabIndex = 137
        btnTuner.Text = "TUNER"
        btnTuner.UseVisualStyleBackColor = False
        ' 
        ' tbAzB2
        ' 
        tbAzB2.Enabled = False
        tbAzB2.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzB2.Location = New Point(1110, 107)
        tbAzB2.Name = "tbAzB2"
        tbAzB2.Size = New Size(40, 26)
        tbAzB2.TabIndex = 110
        tbAzB2.Text = "0.0"
        tbAzB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB
        ' 
        tbAzB.Enabled = False
        tbAzB.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzB.Location = New Point(1110, 75)
        tbAzB.Name = "tbAzB"
        tbAzB.Size = New Size(40, 26)
        tbAzB.TabIndex = 109
        tbAzB.Text = "0.0"
        tbAzB.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzA
        ' 
        tbAzA.Enabled = False
        tbAzA.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzA.Location = New Point(1110, 43)
        tbAzA.Name = "tbAzA"
        tbAzA.Size = New Size(40, 26)
        tbAzA.TabIndex = 108
        tbAzA.Text = "0.0"
        tbAzA.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label24.Location = New Point(1027, 47)
        Label24.Name = "Label24"
        Label24.Size = New Size(76, 19)
        Label24.TabIndex = 111
        Label24.Text = "Az Alpha"
        ' 
        ' Label55
        ' 
        Label55.AutoSize = True
        Label55.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label55.Location = New Point(1027, 79)
        Label55.Name = "Label55"
        Label55.Size = New Size(68, 19)
        Label55.TabIndex = 112
        Label55.Text = "Az Beta"
        ' 
        ' Label56
        ' 
        Label56.AutoSize = True
        Label56.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label56.Location = New Point(1027, 111)
        Label56.Name = "Label56"
        Label56.Size = New Size(77, 19)
        Label56.TabIndex = 113
        Label56.Text = "Az Beta2"
        ' 
        ' Label57
        ' 
        Label57.AutoSize = True
        Label57.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label57.Location = New Point(1285, 115)
        Label57.Name = "Label57"
        Label57.Size = New Size(72, 19)
        Label57.TabIndex = 119
        Label57.Text = "El Beta2"
        ' 
        ' Label58
        ' 
        Label58.AutoSize = True
        Label58.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label58.Location = New Point(1285, 83)
        Label58.Name = "Label58"
        Label58.Size = New Size(63, 19)
        Label58.TabIndex = 118
        Label58.Text = "El Beta"
        ' 
        ' Label59
        ' 
        Label59.AutoSize = True
        Label59.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label59.Location = New Point(1285, 51)
        Label59.Name = "Label59"
        Label59.Size = New Size(71, 19)
        Label59.TabIndex = 117
        Label59.Text = "El Alpha"
        ' 
        ' tbElB2
        ' 
        tbElB2.Enabled = False
        tbElB2.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElB2.Location = New Point(1368, 111)
        tbElB2.Name = "tbElB2"
        tbElB2.Size = New Size(40, 26)
        tbElB2.TabIndex = 116
        tbElB2.Text = "0.0"
        tbElB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB
        ' 
        tbElB.Enabled = False
        tbElB.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElB.Location = New Point(1368, 79)
        tbElB.Name = "tbElB"
        tbElB.Size = New Size(40, 26)
        tbElB.TabIndex = 115
        tbElB.Text = "0.0"
        tbElB.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElA
        ' 
        tbElA.Enabled = False
        tbElA.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElA.Location = New Point(1368, 47)
        tbElA.Name = "tbElA"
        tbElA.Size = New Size(40, 26)
        tbElA.TabIndex = 114
        tbElA.Text = "0.0"
        tbElA.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB2_A
        ' 
        tbElB2_A.Enabled = False
        tbElB2_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElB2_A.Location = New Point(1462, 111)
        tbElB2_A.Name = "tbElB2_A"
        tbElB2_A.Size = New Size(40, 26)
        tbElB2_A.TabIndex = 127
        tbElB2_A.Text = "0.0"
        tbElB2_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB_A
        ' 
        tbElB_A.Enabled = False
        tbElB_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElB_A.Location = New Point(1462, 79)
        tbElB_A.Name = "tbElB_A"
        tbElB_A.Size = New Size(40, 26)
        tbElB_A.TabIndex = 126
        tbElB_A.Text = "0.0"
        tbElB_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbELA_A
        ' 
        tbELA_A.Enabled = False
        tbELA_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbELA_A.Location = New Point(1462, 47)
        tbELA_A.Name = "tbELA_A"
        tbELA_A.Size = New Size(40, 26)
        tbELA_A.TabIndex = 125
        tbELA_A.Text = "0.0"
        tbELA_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB2_A
        ' 
        tbAzB2_A.Enabled = False
        tbAzB2_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzB2_A.Location = New Point(1204, 107)
        tbAzB2_A.Name = "tbAzB2_A"
        tbAzB2_A.Size = New Size(40, 26)
        tbAzB2_A.TabIndex = 122
        tbAzB2_A.Text = "0.0"
        tbAzB2_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB_A
        ' 
        tbAzB_A.Enabled = False
        tbAzB_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzB_A.Location = New Point(1204, 75)
        tbAzB_A.Name = "tbAzB_A"
        tbAzB_A.Size = New Size(40, 26)
        tbAzB_A.TabIndex = 121
        tbAzB_A.Text = "0.0"
        tbAzB_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzA_A
        ' 
        tbAzA_A.Enabled = False
        tbAzA_A.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzA_A.Location = New Point(1204, 43)
        tbAzA_A.Name = "tbAzA_A"
        tbAzA_A.Size = New Size(40, 26)
        tbAzA_A.TabIndex = 120
        tbAzA_A.Text = "0.0"
        tbAzA_A.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label60
        ' 
        Label60.AutoSize = True
        Label60.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label60.Location = New Point(1108, 25)
        Label60.Name = "Label60"
        Label60.Size = New Size(42, 18)
        Label60.TabIndex = 128
        Label60.Text = "NEW"
        ' 
        ' Label61
        ' 
        Label61.AutoSize = True
        Label61.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label61.Location = New Point(1202, 25)
        Label61.Name = "Label61"
        Label61.Size = New Size(40, 18)
        Label61.TabIndex = 129
        Label61.Text = "OLD"
        ' 
        ' TunerTmr
        ' 
        TunerTmr.Interval = 10
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label25.Location = New Point(1460, 28)
        Label25.Name = "Label25"
        Label25.Size = New Size(40, 18)
        Label25.TabIndex = 131
        Label25.Text = "OLD"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(1366, 28)
        Label26.Name = "Label26"
        Label26.Size = New Size(42, 18)
        Label26.TabIndex = 130
        Label26.Text = "NEW"
        ' 
        ' gbTuner
        ' 
        gbTuner.BackColor = SystemColors.ActiveCaptionText
        gbTuner.Controls.Add(btnExit)
        gbTuner.Controls.Add(GroupBox22)
        gbTuner.Controls.Add(GroupBox21)
        gbTuner.Controls.Add(GroupBox20)
        gbTuner.Controls.Add(GroupBox19)
        gbTuner.Controls.Add(GroupBox18)
        gbTuner.Controls.Add(GroupBox17)
        gbTuner.Controls.Add(GroupBox16)
        gbTuner.Controls.Add(GroupBox15)
        gbTuner.Controls.Add(GroupBox12)
        gbTuner.Controls.Add(GroupBox14)
        gbTuner.Controls.Add(GroupBox13)
        gbTuner.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbTuner.ForeColor = SystemColors.ControlLightLight
        gbTuner.Location = New Point(1032, 181)
        gbTuner.Name = "gbTuner"
        gbTuner.Size = New Size(810, 518)
        gbTuner.TabIndex = 141
        gbTuner.TabStop = False
        gbTuner.Text = "ESA-Y  TUNER HF-4138"
        gbTuner.Visible = False
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = SystemColors.ActiveCaptionText
        btnExit.Location = New Point(626, 397)
        btnExit.Margin = New Padding(4, 2, 4, 2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(178, 111)
        btnExit.TabIndex = 389
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' GroupBox22
        ' 
        GroupBox22.BackColor = SystemColors.ActiveCaption
        GroupBox22.BackgroundImageLayout = ImageLayout.None
        GroupBox22.Controls.Add(btnSignal)
        GroupBox22.Controls.Add(btnCN)
        GroupBox22.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox22.Location = New Point(626, 313)
        GroupBox22.Margin = New Padding(4, 3, 4, 3)
        GroupBox22.Name = "GroupBox22"
        GroupBox22.Padding = New Padding(4, 3, 4, 3)
        GroupBox22.Size = New Size(178, 68)
        GroupBox22.TabIndex = 388
        GroupBox22.TabStop = False
        GroupBox22.Text = "DVB CN/Signal"
        ' 
        ' btnSignal
        ' 
        btnSignal.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnSignal.ForeColor = SystemColors.ActiveCaptionText
        btnSignal.Location = New Point(94, 21)
        btnSignal.Margin = New Padding(4, 3, 4, 3)
        btnSignal.Name = "btnSignal"
        btnSignal.Size = New Size(78, 29)
        btnSignal.TabIndex = 192
        btnSignal.Text = "SIGNAL"
        btnSignal.UseVisualStyleBackColor = True
        ' 
        ' btnCN
        ' 
        btnCN.Enabled = False
        btnCN.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnCN.ForeColor = SystemColors.ActiveCaptionText
        btnCN.Location = New Point(15, 25)
        btnCN.Margin = New Padding(4, 3, 4, 3)
        btnCN.Name = "btnCN"
        btnCN.Size = New Size(71, 25)
        btnCN.TabIndex = 191
        btnCN.Text = "CN"
        btnCN.UseVisualStyleBackColor = True
        ' 
        ' GroupBox21
        ' 
        GroupBox21.BackColor = SystemColors.ActiveCaption
        GroupBox21.BackgroundImageLayout = ImageLayout.None
        GroupBox21.Controls.Add(btnLNB_18V)
        GroupBox21.Controls.Add(btnLNB_13V)
        GroupBox21.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox21.Location = New Point(626, 258)
        GroupBox21.Margin = New Padding(4, 3, 4, 3)
        GroupBox21.Name = "GroupBox21"
        GroupBox21.Padding = New Padding(4, 3, 4, 3)
        GroupBox21.Size = New Size(178, 49)
        GroupBox21.TabIndex = 387
        GroupBox21.TabStop = False
        GroupBox21.Text = "LNB 13V/18V"
        ' 
        ' btnLNB_18V
        ' 
        btnLNB_18V.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnLNB_18V.ForeColor = SystemColors.ActiveCaptionText
        btnLNB_18V.Location = New Point(94, 15)
        btnLNB_18V.Margin = New Padding(4, 3, 4, 3)
        btnLNB_18V.Name = "btnLNB_18V"
        btnLNB_18V.Size = New Size(78, 28)
        btnLNB_18V.TabIndex = 192
        btnLNB_18V.Text = "18V"
        btnLNB_18V.UseVisualStyleBackColor = True
        ' 
        ' btnLNB_13V
        ' 
        btnLNB_13V.Enabled = False
        btnLNB_13V.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnLNB_13V.ForeColor = SystemColors.ActiveCaptionText
        btnLNB_13V.Location = New Point(8, 15)
        btnLNB_13V.Margin = New Padding(4, 3, 4, 3)
        btnLNB_13V.Name = "btnLNB_13V"
        btnLNB_13V.Size = New Size(78, 28)
        btnLNB_13V.TabIndex = 191
        btnLNB_13V.Text = "13V"
        btnLNB_13V.UseVisualStyleBackColor = True
        ' 
        ' GroupBox20
        ' 
        GroupBox20.BackColor = SystemColors.ActiveCaption
        GroupBox20.BackgroundImageLayout = ImageLayout.None
        GroupBox20.Controls.Add(btnLNB_Off)
        GroupBox20.Controls.Add(btnLNB_On)
        GroupBox20.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox20.Location = New Point(626, 204)
        GroupBox20.Margin = New Padding(4, 3, 4, 3)
        GroupBox20.Name = "GroupBox20"
        GroupBox20.Padding = New Padding(4, 3, 4, 3)
        GroupBox20.Size = New Size(178, 48)
        GroupBox20.TabIndex = 386
        GroupBox20.TabStop = False
        GroupBox20.Text = "LNB"
        ' 
        ' btnLNB_Off
        ' 
        btnLNB_Off.Enabled = False
        btnLNB_Off.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnLNB_Off.ForeColor = SystemColors.ActiveCaptionText
        btnLNB_Off.Location = New Point(94, 16)
        btnLNB_Off.Margin = New Padding(4, 3, 4, 3)
        btnLNB_Off.Name = "btnLNB_Off"
        btnLNB_Off.Size = New Size(78, 26)
        btnLNB_Off.TabIndex = 192
        btnLNB_Off.Text = "OFF"
        btnLNB_Off.UseVisualStyleBackColor = True
        ' 
        ' btnLNB_On
        ' 
        btnLNB_On.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnLNB_On.ForeColor = SystemColors.ActiveCaptionText
        btnLNB_On.Location = New Point(8, 16)
        btnLNB_On.Margin = New Padding(4, 3, 4, 3)
        btnLNB_On.Name = "btnLNB_On"
        btnLNB_On.Size = New Size(78, 26)
        btnLNB_On.TabIndex = 191
        btnLNB_On.Text = "ON"
        btnLNB_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox19
        ' 
        GroupBox19.BackColor = SystemColors.ActiveCaption
        GroupBox19.BackgroundImageLayout = ImageLayout.None
        GroupBox19.Controls.Add(btnAGC_Off)
        GroupBox19.Controls.Add(btnAGC_On)
        GroupBox19.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox19.Location = New Point(626, 149)
        GroupBox19.Margin = New Padding(4, 3, 4, 3)
        GroupBox19.Name = "GroupBox19"
        GroupBox19.Padding = New Padding(4, 3, 4, 3)
        GroupBox19.Size = New Size(178, 49)
        GroupBox19.TabIndex = 385
        GroupBox19.TabStop = False
        GroupBox19.Text = "AGC"
        ' 
        ' btnAGC_Off
        ' 
        btnAGC_Off.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnAGC_Off.ForeColor = SystemColors.ActiveCaptionText
        btnAGC_Off.Location = New Point(94, 15)
        btnAGC_Off.Margin = New Padding(4, 3, 4, 3)
        btnAGC_Off.Name = "btnAGC_Off"
        btnAGC_Off.Size = New Size(78, 26)
        btnAGC_Off.TabIndex = 192
        btnAGC_Off.Text = "OFF"
        btnAGC_Off.UseVisualStyleBackColor = True
        ' 
        ' btnAGC_On
        ' 
        btnAGC_On.Enabled = False
        btnAGC_On.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnAGC_On.ForeColor = SystemColors.ActiveCaptionText
        btnAGC_On.Location = New Point(8, 16)
        btnAGC_On.Margin = New Padding(4, 3, 4, 3)
        btnAGC_On.Name = "btnAGC_On"
        btnAGC_On.Size = New Size(78, 26)
        btnAGC_On.TabIndex = 191
        btnAGC_On.Text = "ON"
        btnAGC_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox18
        ' 
        GroupBox18.BackColor = SystemColors.ActiveCaption
        GroupBox18.BackgroundImageLayout = ImageLayout.None
        GroupBox18.Controls.Add(btn22K_Off)
        GroupBox18.Controls.Add(btn22K_On)
        GroupBox18.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox18.Location = New Point(626, 94)
        GroupBox18.Margin = New Padding(4, 3, 4, 3)
        GroupBox18.Name = "GroupBox18"
        GroupBox18.Padding = New Padding(4, 3, 4, 3)
        GroupBox18.Size = New Size(178, 50)
        GroupBox18.TabIndex = 384
        GroupBox18.TabStop = False
        GroupBox18.Text = "22K"
        ' 
        ' btn22K_Off
        ' 
        btn22K_Off.Enabled = False
        btn22K_Off.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btn22K_Off.ForeColor = SystemColors.ActiveCaptionText
        btn22K_Off.Location = New Point(94, 17)
        btn22K_Off.Margin = New Padding(4, 3, 4, 3)
        btn22K_Off.Name = "btn22K_Off"
        btn22K_Off.Size = New Size(78, 25)
        btn22K_Off.TabIndex = 192
        btn22K_Off.Text = "OFF"
        btn22K_Off.UseVisualStyleBackColor = True
        ' 
        ' btn22K_On
        ' 
        btn22K_On.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btn22K_On.ForeColor = SystemColors.ActiveCaptionText
        btn22K_On.Location = New Point(8, 17)
        btn22K_On.Margin = New Padding(4, 3, 4, 3)
        btn22K_On.Name = "btn22K_On"
        btn22K_On.Size = New Size(78, 25)
        btn22K_On.TabIndex = 191
        btn22K_On.Text = "ON"
        btn22K_On.UseVisualStyleBackColor = True
        ' 
        ' GroupBox17
        ' 
        GroupBox17.BackColor = SystemColors.ActiveCaption
        GroupBox17.BackgroundImageLayout = ImageLayout.None
        GroupBox17.Controls.Add(btnReportOff)
        GroupBox17.Controls.Add(btnReportOn)
        GroupBox17.Controls.Add(Label99)
        GroupBox17.Controls.Add(tbSNR)
        GroupBox17.Controls.Add(Label95)
        GroupBox17.Controls.Add(tbCNR)
        GroupBox17.Controls.Add(Label96)
        GroupBox17.Controls.Add(tb_Lock)
        GroupBox17.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox17.Location = New Point(4, 318)
        GroupBox17.Margin = New Padding(4, 3, 4, 3)
        GroupBox17.Name = "GroupBox17"
        GroupBox17.Padding = New Padding(4, 3, 4, 3)
        GroupBox17.Size = New Size(285, 190)
        GroupBox17.TabIndex = 383
        GroupBox17.TabStop = False
        GroupBox17.Text = "AUTO REPORT (0xAFB1)"
        ' 
        ' btnReportOff
        ' 
        btnReportOff.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnReportOff.ForeColor = SystemColors.ActiveCaptionText
        btnReportOff.Location = New Point(166, 152)
        btnReportOff.Margin = New Padding(4, 3, 4, 3)
        btnReportOff.Name = "btnReportOff"
        btnReportOff.Size = New Size(98, 24)
        btnReportOff.TabIndex = 192
        btnReportOff.Text = "OFF"
        btnReportOff.UseVisualStyleBackColor = True
        ' 
        ' btnReportOn
        ' 
        btnReportOn.Enabled = False
        btnReportOn.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnReportOn.ForeColor = SystemColors.ActiveCaptionText
        btnReportOn.Location = New Point(23, 152)
        btnReportOn.Margin = New Padding(4, 3, 4, 3)
        btnReportOn.Name = "btnReportOn"
        btnReportOn.Size = New Size(98, 24)
        btnReportOn.TabIndex = 191
        btnReportOn.Text = "ON"
        btnReportOn.UseVisualStyleBackColor = True
        ' 
        ' Label99
        ' 
        Label99.AutoSize = True
        Label99.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label99.Location = New Point(6, 61)
        Label99.Margin = New Padding(2, 0, 2, 0)
        Label99.Name = "Label99"
        Label99.Size = New Size(89, 16)
        Label99.TabIndex = 190
        Label99.Text = "Signal (dBm)"
        ' 
        ' tbSNR
        ' 
        tbSNR.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbSNR.ForeColor = SystemColors.ActiveCaptionText
        tbSNR.Location = New Point(136, 59)
        tbSNR.Margin = New Padding(4, 3, 4, 3)
        tbSNR.Multiline = True
        tbSNR.Name = "tbSNR"
        tbSNR.Size = New Size(140, 25)
        tbSNR.TabIndex = 189
        tbSNR.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label95
        ' 
        Label95.AutoSize = True
        Label95.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label95.Location = New Point(18, 95)
        Label95.Margin = New Padding(2, 0, 2, 0)
        Label95.Name = "Label95"
        Label95.Size = New Size(63, 16)
        Label95.TabIndex = 188
        Label95.Text = "CNR (dB)"
        ' 
        ' tbCNR
        ' 
        tbCNR.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbCNR.ForeColor = SystemColors.ActiveCaptionText
        tbCNR.Location = New Point(136, 93)
        tbCNR.Margin = New Padding(4, 3, 4, 3)
        tbCNR.Multiline = True
        tbCNR.Name = "tbCNR"
        tbCNR.Size = New Size(140, 25)
        tbCNR.TabIndex = 169
        tbCNR.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label96
        ' 
        Label96.AutoSize = True
        Label96.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label96.Location = New Point(13, 24)
        Label96.Margin = New Padding(2, 0, 2, 0)
        Label96.Name = "Label96"
        Label96.Size = New Size(74, 16)
        Label96.TabIndex = 161
        Label96.Text = "Lock State"
        ' 
        ' tb_Lock
        ' 
        tb_Lock.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tb_Lock.ForeColor = SystemColors.ActiveCaptionText
        tb_Lock.Location = New Point(136, 26)
        tb_Lock.Margin = New Padding(4, 3, 4, 3)
        tb_Lock.Multiline = True
        tb_Lock.Name = "tb_Lock"
        tb_Lock.Size = New Size(140, 25)
        tb_Lock.TabIndex = 168
        tb_Lock.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox16
        ' 
        GroupBox16.BackColor = SystemColors.ActiveCaption
        GroupBox16.BackgroundImageLayout = ImageLayout.None
        GroupBox16.Controls.Add(tbBeacon)
        GroupBox16.Controls.Add(Label71)
        GroupBox16.Controls.Add(tbSymbolRate)
        GroupBox16.Controls.Add(Label72)
        GroupBox16.Controls.Add(tbFreqKHz)
        GroupBox16.Controls.Add(Label73)
        GroupBox16.Controls.Add(Label74)
        GroupBox16.Controls.Add(tbDVB)
        GroupBox16.Controls.Add(Label75)
        GroupBox16.Controls.Add(tbSignal)
        GroupBox16.Controls.Add(btnReadData)
        GroupBox16.Controls.Add(Label76)
        GroupBox16.Controls.Add(tbLockState)
        GroupBox16.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox16.Location = New Point(297, 92)
        GroupBox16.Margin = New Padding(4, 3, 4, 3)
        GroupBox16.Name = "GroupBox16"
        GroupBox16.Padding = New Padding(4, 3, 4, 3)
        GroupBox16.Size = New Size(321, 221)
        GroupBox16.TabIndex = 382
        GroupBox16.TabStop = False
        GroupBox16.Text = "TUNER DATA (0xAFA3)"
        ' 
        ' tbBeacon
        ' 
        tbBeacon.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbBeacon.ForeColor = SystemColors.ActiveCaptionText
        tbBeacon.Location = New Point(95, 81)
        tbBeacon.Margin = New Padding(4, 3, 4, 3)
        tbBeacon.Multiline = True
        tbBeacon.Name = "tbBeacon"
        tbBeacon.Size = New Size(56, 25)
        tbBeacon.TabIndex = 196
        tbBeacon.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label71
        ' 
        Label71.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label71.Location = New Point(8, 136)
        Label71.Margin = New Padding(2, 0, 2, 0)
        Label71.Name = "Label71"
        Label71.Size = New Size(132, 36)
        Label71.TabIndex = 195
        Label71.Text = "Symbol Rate(simb/sec)"
        ' 
        ' tbSymbolRate
        ' 
        tbSymbolRate.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbSymbolRate.ForeColor = SystemColors.ActiveCaptionText
        tbSymbolRate.Location = New Point(149, 142)
        tbSymbolRate.Margin = New Padding(4, 3, 4, 3)
        tbSymbolRate.Multiline = True
        tbSymbolRate.Name = "tbSymbolRate"
        tbSymbolRate.Size = New Size(163, 25)
        tbSymbolRate.TabIndex = 194
        tbSymbolRate.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label72
        ' 
        Label72.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label72.Location = New Point(11, 115)
        Label72.Margin = New Padding(2, 0, 2, 0)
        Label72.Name = "Label72"
        Label72.Size = New Size(132, 20)
        Label72.TabIndex = 193
        Label72.Text = "Frequency KHz"
        ' 
        ' tbFreqKHz
        ' 
        tbFreqKHz.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbFreqKHz.ForeColor = SystemColors.ActiveCaptionText
        tbFreqKHz.Location = New Point(149, 112)
        tbFreqKHz.Margin = New Padding(4, 3, 4, 3)
        tbFreqKHz.Multiline = True
        tbFreqKHz.Name = "tbFreqKHz"
        tbFreqKHz.Size = New Size(162, 25)
        tbFreqKHz.TabIndex = 192
        tbFreqKHz.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label73
        ' 
        Label73.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label73.Location = New Point(-1, 83)
        Label73.Margin = New Padding(2, 0, 2, 0)
        Label73.Name = "Label73"
        Label73.Size = New Size(92, 24)
        Label73.TabIndex = 191
        Label73.Text = "Beacon dBm"
        ' 
        ' Label74
        ' 
        Label74.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label74.Location = New Point(157, 53)
        Label74.Margin = New Padding(2, 0, 2, 0)
        Label74.Name = "Label74"
        Label74.Size = New Size(92, 25)
        Label74.TabIndex = 190
        Label74.Text = "DVB CNR dB"
        ' 
        ' tbDVB
        ' 
        tbDVB.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbDVB.ForeColor = SystemColors.ActiveCaptionText
        tbDVB.Location = New Point(255, 50)
        tbDVB.Margin = New Padding(4, 3, 4, 3)
        tbDVB.Multiline = True
        tbDVB.Name = "tbDVB"
        tbDVB.Size = New Size(56, 25)
        tbDVB.TabIndex = 189
        tbDVB.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label75
        ' 
        Label75.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label75.Location = New Point(158, 84)
        Label75.Margin = New Padding(2, 0, 2, 0)
        Label75.Name = "Label75"
        Label75.Size = New Size(92, 23)
        Label75.TabIndex = 188
        Label75.Text = "Signal dBm"
        ' 
        ' tbSignal
        ' 
        tbSignal.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbSignal.ForeColor = SystemColors.ActiveCaptionText
        tbSignal.Location = New Point(254, 82)
        tbSignal.Margin = New Padding(4, 3, 4, 3)
        tbSignal.Multiline = True
        tbSignal.Name = "tbSignal"
        tbSignal.Size = New Size(57, 25)
        tbSignal.TabIndex = 169
        tbSignal.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnReadData
        ' 
        btnReadData.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnReadData.ForeColor = SystemColors.ActiveCaptionText
        btnReadData.Location = New Point(95, 181)
        btnReadData.Margin = New Padding(4, 3, 4, 3)
        btnReadData.Name = "btnReadData"
        btnReadData.Size = New Size(149, 26)
        btnReadData.TabIndex = 187
        btnReadData.Text = "READ DATA"
        btnReadData.UseVisualStyleBackColor = True
        ' 
        ' Label76
        ' 
        Label76.AutoSize = True
        Label76.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label76.Location = New Point(0, 55)
        Label76.Margin = New Padding(2, 0, 2, 0)
        Label76.Name = "Label76"
        Label76.Size = New Size(74, 16)
        Label76.TabIndex = 161
        Label76.Text = "Lock State"
        ' 
        ' tbLockState
        ' 
        tbLockState.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbLockState.ForeColor = SystemColors.ActiveCaptionText
        tbLockState.Location = New Point(95, 50)
        tbLockState.Margin = New Padding(4, 3, 4, 3)
        tbLockState.Multiline = True
        tbLockState.Name = "tbLockState"
        tbLockState.Size = New Size(56, 25)
        tbLockState.TabIndex = 168
        tbLockState.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox15
        ' 
        GroupBox15.BackColor = SystemColors.ActiveCaption
        GroupBox15.BackgroundImageLayout = ImageLayout.None
        GroupBox15.Controls.Add(btnParamRead)
        GroupBox15.Controls.Add(Label68)
        GroupBox15.Controls.Add(Label69)
        GroupBox15.Controls.Add(Label70)
        GroupBox15.Controls.Add(tbModeRead)
        GroupBox15.Controls.Add(tbRateRead)
        GroupBox15.Controls.Add(tbFreqRead)
        GroupBox15.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox15.Location = New Point(4, 91)
        GroupBox15.Margin = New Padding(4, 3, 4, 3)
        GroupBox15.Name = "GroupBox15"
        GroupBox15.Padding = New Padding(4, 3, 4, 3)
        GroupBox15.Size = New Size(285, 221)
        GroupBox15.TabIndex = 381
        GroupBox15.TabStop = False
        GroupBox15.Text = "PARAMETERS READ (0xAFA1)"
        ' 
        ' btnParamRead
        ' 
        btnParamRead.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnParamRead.ForeColor = SystemColors.ActiveCaptionText
        btnParamRead.Location = New Point(74, 182)
        btnParamRead.Margin = New Padding(4, 3, 4, 3)
        btnParamRead.Name = "btnParamRead"
        btnParamRead.Size = New Size(149, 26)
        btnParamRead.TabIndex = 173
        btnParamRead.Text = "READ PARAM"
        btnParamRead.UseVisualStyleBackColor = True
        ' 
        ' Label68
        ' 
        Label68.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label68.Location = New Point(13, 57)
        Label68.Margin = New Padding(2, 0, 2, 0)
        Label68.Name = "Label68"
        Label68.Size = New Size(122, 26)
        Label68.TabIndex = 161
        Label68.Text = "Tracking Mode"
        ' 
        ' Label69
        ' 
        Label69.AutoSize = True
        Label69.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label69.Location = New Point(13, 88)
        Label69.Margin = New Padding(2, 0, 2, 0)
        Label69.Name = "Label69"
        Label69.Size = New Size(105, 16)
        Label69.TabIndex = 162
        Label69.Text = "Frequency MHz"
        ' 
        ' Label70
        ' 
        Label70.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label70.Location = New Point(13, 114)
        Label70.Margin = New Padding(2, 0, 2, 0)
        Label70.Name = "Label70"
        Label70.Size = New Size(108, 44)
        Label70.TabIndex = 164
        Label70.Text = "Symbol Rate (Symb/Sec)"
        ' 
        ' tbModeRead
        ' 
        tbModeRead.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbModeRead.ForeColor = SystemColors.ActiveCaptionText
        tbModeRead.Location = New Point(136, 52)
        tbModeRead.Margin = New Padding(4, 3, 4, 3)
        tbModeRead.Multiline = True
        tbModeRead.Name = "tbModeRead"
        tbModeRead.Size = New Size(140, 25)
        tbModeRead.TabIndex = 168
        tbModeRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbRateRead
        ' 
        tbRateRead.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbRateRead.ForeColor = SystemColors.ActiveCaptionText
        tbRateRead.Location = New Point(136, 121)
        tbRateRead.Margin = New Padding(4, 3, 4, 3)
        tbRateRead.Multiline = True
        tbRateRead.Name = "tbRateRead"
        tbRateRead.Size = New Size(140, 25)
        tbRateRead.TabIndex = 170
        tbRateRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbFreqRead
        ' 
        tbFreqRead.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbFreqRead.ForeColor = SystemColors.ActiveCaptionText
        tbFreqRead.Location = New Point(136, 86)
        tbFreqRead.Margin = New Padding(4, 3, 4, 3)
        tbFreqRead.Multiline = True
        tbFreqRead.Name = "tbFreqRead"
        tbFreqRead.Size = New Size(140, 25)
        tbFreqRead.TabIndex = 169
        tbFreqRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox12
        ' 
        GroupBox12.BackColor = SystemColors.ActiveCaption
        GroupBox12.Controls.Add(lblCommSts)
        GroupBox12.Controls.Add(btnCommOpen)
        GroupBox12.Controls.Add(Label67)
        GroupBox12.Controls.Add(cb_Port)
        GroupBox12.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox12.Location = New Point(4, 25)
        GroupBox12.Margin = New Padding(2)
        GroupBox12.Name = "GroupBox12"
        GroupBox12.Padding = New Padding(2)
        GroupBox12.Size = New Size(328, 62)
        GroupBox12.TabIndex = 380
        GroupBox12.TabStop = False
        GroupBox12.Text = "SERIAL COMM PORT"
        ' 
        ' lblCommSts
        ' 
        lblCommSts.BackColor = SystemColors.ButtonHighlight
        lblCommSts.BorderStyle = BorderStyle.Fixed3D
        lblCommSts.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCommSts.ForeColor = SystemColors.ActiveCaptionText
        lblCommSts.Location = New Point(143, 17)
        lblCommSts.Margin = New Padding(2, 0, 2, 0)
        lblCommSts.Name = "lblCommSts"
        lblCommSts.Size = New Size(68, 27)
        lblCommSts.TabIndex = 151
        lblCommSts.Text = "CLOSED"
        lblCommSts.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnCommOpen
        ' 
        btnCommOpen.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCommOpen.ForeColor = SystemColors.ControlText
        btnCommOpen.Location = New Point(215, 15)
        btnCommOpen.Margin = New Padding(2)
        btnCommOpen.Name = "btnCommOpen"
        btnCommOpen.Size = New Size(109, 31)
        btnCommOpen.TabIndex = 6
        btnCommOpen.Text = "OPEN PORT"
        btnCommOpen.UseVisualStyleBackColor = True
        ' 
        ' Label67
        ' 
        Label67.AutoSize = True
        Label67.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label67.Location = New Point(0, 20)
        Label67.Margin = New Padding(2, 0, 2, 0)
        Label67.Name = "Label67"
        Label67.Size = New Size(46, 15)
        Label67.TabIndex = 1
        Label67.Text = "PORT#"
        ' 
        ' cb_Port
        ' 
        cb_Port.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cb_Port.FormattingEnabled = True
        cb_Port.Location = New Point(59, 20)
        cb_Port.Margin = New Padding(2)
        cb_Port.Name = "cb_Port"
        cb_Port.Size = New Size(76, 23)
        cb_Port.TabIndex = 0
        ' 
        ' GroupBox14
        ' 
        GroupBox14.BackColor = SystemColors.ActiveCaption
        GroupBox14.Controls.Add(tbBytes)
        GroupBox14.Controls.Add(tbMsgID)
        GroupBox14.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox14.Location = New Point(336, 25)
        GroupBox14.Margin = New Padding(2)
        GroupBox14.Name = "GroupBox14"
        GroupBox14.Padding = New Padding(2)
        GroupBox14.Size = New Size(468, 62)
        GroupBox14.TabIndex = 379
        GroupBox14.TabStop = False
        GroupBox14.Text = "MSG"
        ' 
        ' tbBytes
        ' 
        tbBytes.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbBytes.Location = New Point(396, 23)
        tbBytes.Margin = New Padding(4, 3, 4, 3)
        tbBytes.Multiline = True
        tbBytes.Name = "tbBytes"
        tbBytes.Size = New Size(55, 21)
        tbBytes.TabIndex = 355
        tbBytes.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbMsgID
        ' 
        tbMsgID.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbMsgID.Location = New Point(13, 23)
        tbMsgID.Margin = New Padding(4, 3, 4, 3)
        tbMsgID.Multiline = True
        tbMsgID.Name = "tbMsgID"
        tbMsgID.Size = New Size(375, 21)
        tbMsgID.TabIndex = 354
        tbMsgID.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox13
        ' 
        GroupBox13.BackColor = SystemColors.ActiveCaption
        GroupBox13.BackgroundImageLayout = ImageLayout.None
        GroupBox13.Controls.Add(Label66)
        GroupBox13.Controls.Add(Label105)
        GroupBox13.Controls.Add(Label104)
        GroupBox13.Controls.Add(btnParamSet)
        GroupBox13.Controls.Add(Label103)
        GroupBox13.Controls.Add(tbTuneMode)
        GroupBox13.Controls.Add(tbRate)
        GroupBox13.Controls.Add(tbFreq)
        GroupBox13.Font = New Font("Arial", 9F, FontStyle.Bold)
        GroupBox13.Location = New Point(297, 319)
        GroupBox13.Margin = New Padding(4, 3, 4, 3)
        GroupBox13.Name = "GroupBox13"
        GroupBox13.Padding = New Padding(4, 3, 4, 3)
        GroupBox13.Size = New Size(321, 189)
        GroupBox13.TabIndex = 187
        GroupBox13.TabStop = False
        GroupBox13.Text = "PARAMETERS SET (0xAFA0)"
        ' 
        ' Label66
        ' 
        Label66.AutoSize = True
        Label66.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label66.Location = New Point(0, 86)
        Label66.Margin = New Padding(2, 0, 2, 0)
        Label66.Name = "Label66"
        Label66.Size = New Size(119, 15)
        Label66.TabIndex = 172
        Label66.Text = "Frequency = RF - LO"
        ' 
        ' Label105
        ' 
        Label105.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label105.Location = New Point(6, 15)
        Label105.Margin = New Padding(2, 0, 2, 0)
        Label105.Name = "Label105"
        Label105.Size = New Size(159, 45)
        Label105.TabIndex = 161
        Label105.Text = "Tracking Mode (0=DVB S/S2/S2X, 1 = Beacon)"
        ' 
        ' Label104
        ' 
        Label104.AutoSize = True
        Label104.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label104.Location = New Point(3, 66)
        Label104.Margin = New Padding(2, 0, 2, 0)
        Label104.Name = "Label104"
        Label104.Size = New Size(154, 15)
        Label104.TabIndex = 162
        Label104.Text = "Frequency (950-2150)MHz"
        ' 
        ' btnParamSet
        ' 
        btnParamSet.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnParamSet.ForeColor = SystemColors.ActiveCaptionText
        btnParamSet.Location = New Point(95, 151)
        btnParamSet.Margin = New Padding(4, 3, 4, 3)
        btnParamSet.Name = "btnParamSet"
        btnParamSet.Size = New Size(149, 26)
        btnParamSet.TabIndex = 160
        btnParamSet.Text = "SEND PARAM"
        btnParamSet.UseVisualStyleBackColor = True
        ' 
        ' Label103
        ' 
        Label103.FlatStyle = FlatStyle.Flat
        Label103.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label103.Location = New Point(8, 113)
        Label103.Margin = New Padding(2, 0, 2, 0)
        Label103.Name = "Label103"
        Label103.Size = New Size(159, 34)
        Label103.TabIndex = 164
        Label103.Text = "Symbol Rate (100-500000 KiloSymb/Sec)"
        ' 
        ' tbTuneMode
        ' 
        tbTuneMode.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbTuneMode.Location = New Point(171, 26)
        tbTuneMode.Margin = New Padding(4, 3, 4, 3)
        tbTuneMode.Multiline = True
        tbTuneMode.Name = "tbTuneMode"
        tbTuneMode.Size = New Size(140, 25)
        tbTuneMode.TabIndex = 168
        tbTuneMode.Text = "0"
        tbTuneMode.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbRate
        ' 
        tbRate.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbRate.Location = New Point(173, 113)
        tbRate.Margin = New Padding(4, 3, 4, 3)
        tbRate.Multiline = True
        tbRate.Name = "tbRate"
        tbRate.Size = New Size(140, 25)
        tbRate.TabIndex = 170
        tbRate.Text = "30000000"
        tbRate.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbFreq
        ' 
        tbFreq.Font = New Font("Arial", 9F, FontStyle.Bold)
        tbFreq.Location = New Point(171, 70)
        tbFreq.Margin = New Padding(4, 3, 4, 3)
        tbFreq.Multiline = True
        tbFreq.Name = "tbFreq"
        tbFreq.Size = New Size(140, 25)
        tbFreq.TabIndex = 169
        tbFreq.Text = "1600000"
        tbFreq.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB3
        ' 
        tbAzB3.Enabled = False
        tbAzB3.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbAzB3.Location = New Point(1151, 141)
        tbAzB3.Name = "tbAzB3"
        tbAzB3.Size = New Size(40, 26)
        tbAzB3.TabIndex = 142
        tbAzB3.Text = "0.0"
        tbAzB3.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB3
        ' 
        tbElB3.Enabled = False
        tbElB3.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        tbElB3.Location = New Point(1417, 141)
        tbElB3.Name = "tbElB3"
        tbElB3.Size = New Size(40, 26)
        tbElB3.TabIndex = 143
        tbElB3.Text = "0.0"
        tbElB3.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label78
        ' 
        Label78.AutoSize = True
        Label78.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label78.Location = New Point(1043, 145)
        Label78.Name = "Label78"
        Label78.Size = New Size(102, 19)
        Label78.TabIndex = 144
        Label78.Text = "Az CalcBeta"
        ' 
        ' Label79
        ' 
        Label79.AutoSize = True
        Label79.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label79.Location = New Point(1306, 145)
        Label79.Name = "Label79"
        Label79.Size = New Size(97, 19)
        Label79.TabIndex = 145
        Label79.Text = "El CalcBeta"
        ' 
        ' tbUtcTimt
        ' 
        tbUtcTimt.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        tbUtcTimt.Location = New Point(1263, 3)
        tbUtcTimt.Name = "tbUtcTimt"
        tbUtcTimt.Size = New Size(185, 22)
        tbUtcTimt.TabIndex = 146
        tbUtcTimt.TextAlign = HorizontalAlignment.Center
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(5F, 12F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1845, 705)
        ControlBox = False
        Controls.Add(tbUtcTimt)
        Controls.Add(Label79)
        Controls.Add(Label78)
        Controls.Add(tbElB3)
        Controls.Add(tbAzB3)
        Controls.Add(txtTimeCmd)
        Controls.Add(btnTuner)
        Controls.Add(EndBtn)
        Controls.Add(gbTuner)
        Controls.Add(Label25)
        Controls.Add(Label26)
        Controls.Add(Label61)
        Controls.Add(Label60)
        Controls.Add(tbElB2_A)
        Controls.Add(tbElB_A)
        Controls.Add(tbELA_A)
        Controls.Add(tbAzB2_A)
        Controls.Add(tbAzB_A)
        Controls.Add(lbTimeZones)
        Controls.Add(tbAzA_A)
        Controls.Add(Label57)
        Controls.Add(Label58)
        Controls.Add(Label59)
        Controls.Add(tbElB2)
        Controls.Add(tbElB)
        Controls.Add(tbElA)
        Controls.Add(Label56)
        Controls.Add(Label55)
        Controls.Add(Label24)
        Controls.Add(tbAzB2)
        Controls.Add(tbAzB)
        Controls.Add(tbAzA)
        Controls.Add(GroupBox11)
        Controls.Add(GroupBox10)
        Controls.Add(tbMonth)
        Controls.Add(gbSMLC_Point)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox9)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox6)
        Controls.Add(tbYear)
        Controls.Add(tbHour)
        Controls.Add(tbDay)
        Controls.Add(GroupBox5)
        Controls.Add(GroupBox3)
        Controls.Add(tabCtrlLists)
        Controls.Add(grpSatTelemetry)
        Font = New Font("Segoe UI", 6.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(2, 3, 2, 3)
        MdiChildrenMinimizedAnchorBottom = False
        MinimumSize = New Size(800, 600)
        Name = "MainForm"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "ACU/SMLC INTERFACE Ver. 0.01"
        grpSatTelemetry.ResumeLayout(False)
        grpSatInfo.ResumeLayout(False)
        FlowLayoutPanel1.ResumeLayout(False)
        FlowLayoutPanel1.PerformLayout()
        GB_ACU_Cmds.ResumeLayout(False)
        GB_ACU_Cmds.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox7.ResumeLayout(False)
        GroupBox8.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        tabSatPassPred.ResumeLayout(False)
        tabSatCurrentUpcoming.ResumeLayout(False)
        tabSatVisible.ResumeLayout(False)
        tabCtrlLists.ResumeLayout(False)
        tabSatLibrary.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox26.ResumeLayout(False)
        GroupBox26.PerformLayout()
        GroupBox25.ResumeLayout(False)
        GroupBox25.PerformLayout()
        GroupBox24.ResumeLayout(False)
        GroupBox24.PerformLayout()
        GroupBox23.ResumeLayout(False)
        GroupBox23.PerformLayout()
        GroupBox6.ResumeLayout(False)
        GroupBox6.PerformLayout()
        GroupBox9.ResumeLayout(False)
        GroupBox9.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        gbSMLC_Point.ResumeLayout(False)
        gbSMLC_Point.PerformLayout()
        GroupBox10.ResumeLayout(False)
        GroupBox10.PerformLayout()
        GroupBox11.ResumeLayout(False)
        GroupBox11.PerformLayout()
        gbTuner.ResumeLayout(False)
        GroupBox22.ResumeLayout(False)
        GroupBox21.ResumeLayout(False)
        GroupBox20.ResumeLayout(False)
        GroupBox19.ResumeLayout(False)
        GroupBox18.ResumeLayout(False)
        GroupBox17.ResumeLayout(False)
        GroupBox17.PerformLayout()
        GroupBox16.ResumeLayout(False)
        GroupBox16.PerformLayout()
        GroupBox15.ResumeLayout(False)
        GroupBox15.PerformLayout()
        GroupBox12.ResumeLayout(False)
        GroupBox12.PerformLayout()
        GroupBox14.ResumeLayout(False)
        GroupBox14.PerformLayout()
        GroupBox13.ResumeLayout(False)
        GroupBox13.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents grpSatTelemetry As GroupBox
    Public WithEvents lblDispValAntStateIndex As Label
    Friend WithEvents grpSatInfo As GroupBox
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents lblSatName As Label
    Friend WithEvents lblSatID As Label
    Friend WithEvents lblTopEpoc As Label
    Friend WithEvents lblSatRA As Label
    Friend WithEvents lblSatDec As Label
    Friend WithEvents lblSatRange As Label
    Friend WithEvents lblSatVel As Label
    Friend WithEvents lblSatAOS As Label
    Friend WithEvents lblSatLOS As Label
    Friend WithEvents dispAOSLOSTime As Label
    Friend WithEvents lblSatVar As Label
    Friend WithEvents tabSatPassPred As TabPage
    Friend WithEvents lstSatPassPred As DoubleBufferedListView
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents ColumnHeader13 As ColumnHeader
    Friend WithEvents ColumnHeader14 As ColumnHeader
    Friend WithEvents ColumnHeader15 As ColumnHeader
    Friend WithEvents ColumnHeader16 As ColumnHeader
    Friend WithEvents tabSatCurrentUpcoming As TabPage
    Friend WithEvents lstSatCurrentUpcoming As DoubleBufferedListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents tabSatVisible As TabPage
    Friend WithEvents lstSatVisible As DoubleBufferedListView
    Friend WithEvents lstSatVisibleNames As ColumnHeader
    Friend WithEvents lstSatVisibleNORADID As ColumnHeader
    Friend WithEvents lstSatVisibleAOSLOSCountdown As ColumnHeader
    Friend WithEvents lstSatVisibleAOSTime As ColumnHeader
    Friend WithEvents lstSatVisibleLOSTime As ColumnHeader
    Friend WithEvents lstSatVisibleElevation As ColumnHeader
    Friend WithEvents lstSatVisibleMax As ColumnHeader
    Friend WithEvents lstSatVisibleMin As ColumnHeader
    Friend WithEvents tabCtrlLists As TabControl
    Friend WithEvents tabSatLibrary As TabPage
    Friend WithEvents lstSatLibrary As DoubleBufferedListView
    Friend WithEvents ColumnHeader17 As ColumnHeader
    Friend WithEvents ColumnHeader18 As ColumnHeader
    Friend WithEvents ColumnHeader19 As ColumnHeader
    Friend WithEvents ColumnHeader20 As ColumnHeader
    Friend WithEvents ColumnHeader21 As ColumnHeader
    Friend WithEvents ColumnHeader22 As ColumnHeader
    Friend WithEvents ColumnHeader23 As ColumnHeader
    Friend WithEvents ColumnHeader24 As ColumnHeader
    Friend WithEvents btnStartTrackingSat As Button
    Friend WithEvents btnStopTrackingSat As Button
    Friend WithEvents tmrRun As Timer
    Friend WithEvents lblEthSts As Label
    Friend WithEvents txtIpAddress As TextBox
    Friend WithEvents txtPort As TextBox
    Friend WithEvents BTN_Connect As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnDisconnect As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents cb_Stow As CheckBox
    Friend WithEvents cb_Manual As CheckBox
    Friend WithEvents cb_Stop As CheckBox
    Friend WithEvents cb_Demo As CheckBox
    Friend WithEvents cb_Track As CheckBox
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents cb_SoftStop As CheckBox
    Friend WithEvents cb_SMLC As CheckBox
    Friend WithEvents cb_XFault As CheckBox
    Friend WithEvents cb_Cmd As CheckBox
    Friend WithEvents cb_YFault As CheckBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbSoftLoad As CheckBox
    Friend WithEvents cbSystemReady As CheckBox
    Friend WithEvents cb_YVel As CheckBox
    Friend WithEvents cb_Move As CheckBox
    Friend WithEvents cb_XVel As CheckBox
    Friend WithEvents tb_XVel As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents tb_XPos As TextBox
    Friend WithEvents Label37 As Label
    Friend WithEvents tb_YVel As TextBox
    Friend WithEvents Label38 As Label
    Friend WithEvents tb_YPos As TextBox
    Friend WithEvents Label39 As Label
    Friend WithEvents GB_ACU_Cmds As GroupBox
    Friend WithEvents TxtSatEl As TextBox
    Friend WithEvents Label32 As Label
    Friend WithEvents tbSkew As TextBox
    Friend WithEvents TxtSatAz As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents tb_ElTrgt As TextBox
    Friend WithEvents tb_Y_Vel As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents tb_Y_Trgt As TextBox
    Friend WithEvents tb_AzTrgt As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents tb_X_Vel As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents tb_X_Trgt As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents Label46 As Label
    Friend WithEvents tbTimeZone As TextBox
    Friend WithEvents tbLocDate As TextBox
    Friend WithEvents Label45 As Label
    Friend WithEvents tbGpsSats As TextBox
    Friend WithEvents Label42 As Label
    Friend WithEvents tbGpsValid As TextBox
    Friend WithEvents Label41 As Label
    Friend WithEvents tbUTC As TextBox
    Friend WithEvents Label36 As Label
    Friend WithEvents TxtYaw As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents TxtRoll As TextBox
    Friend WithEvents TxtPitch As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents TxtSatLon As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents TxtSatLat As TextBox
    Friend WithEvents TxtLocLon As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents TxtLocAlt As TextBox
    Friend WithEvents TxtLocLat As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents tbYear As TextBox
    Friend WithEvents tbHour As TextBox
    Friend WithEvents tbDay As TextBox
    Friend WithEvents gbSats As GroupBox
    Friend WithEvents btnFake As Button
    Friend WithEvents btnLEO As Button
    Friend WithEvents btnMEO As Button
    Friend WithEvents btnGEO As Button
    Friend WithEvents btnCalc As Button
    Friend WithEvents lbTimeZones As ListBox
    Friend WithEvents tb_X_Vel_Err As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents tb_X_Pos_Err As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents tb_Y_Vel_Err As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents tb_Y_Pos_Err As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnComOpen As Button
    Friend WithEvents Label35 As Label
    Friend WithEvents tbCommStatus As TextBox
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents NAV_TIMER As Timer
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents txtServerSts As Label
    Friend WithEvents txtBytes As TextBox
    Friend WithEvents Label40 As Label
    Friend WithEvents smlcTmr As Timer
    Friend WithEvents txtTimeCmd As TextBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents tbSysError As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents tbAntError As TextBox
    Friend WithEvents Label49 As Label
    Friend WithEvents btnAnt0 As Button
    Friend WithEvents btnSys0 As Button
    Friend WithEvents btnAntDn As Button
    Friend WithEvents btnSysDn As Button
    Friend WithEvents btnAntUp As Button
    Friend WithEvents btnSysUp As Button
    Friend WithEvents lblLine1 As Label
    Friend WithEvents lblLine2 As Label
    Friend WithEvents tbYvel As TextBox
    Friend WithEvents tbXvel As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents tbElOff As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents tbAzOff As TextBox
    Friend WithEvents gbSMLC_Point As GroupBox
    Friend WithEvents btnMyPoint As Button
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents tbY_Vel As TextBox
    Friend WithEvents Label43 As Label
    Friend WithEvents Label44 As Label
    Friend WithEvents tbYPos As TextBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label48 As Label
    Friend WithEvents Label50 As Label
    Friend WithEvents tbX_Vel As TextBox
    Friend WithEvents Label51 As Label
    Friend WithEvents tbXPos As TextBox
    Friend WithEvents Label52 As Label
    Friend WithEvents tbMonth As TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label53 As Label
    Friend WithEvents Label54 As Label
    Friend WithEvents btnCalcSun As Button
    Friend WithEvents tbSunEl As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents tbSunAz As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents tbAzB2 As TextBox
    Friend WithEvents tbAzB As TextBox
    Friend WithEvents tbAzA As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label55 As Label
    Friend WithEvents Label56 As Label
    Friend WithEvents Label57 As Label
    Friend WithEvents Label58 As Label
    Friend WithEvents Label59 As Label
    Friend WithEvents tbElB2 As TextBox
    Friend WithEvents tbElB As TextBox
    Friend WithEvents tbElA As TextBox
    Friend WithEvents tbElB2_A As TextBox
    Friend WithEvents tbElB_A As TextBox
    Friend WithEvents tbELA_A As TextBox
    Friend WithEvents tbAzB2_A As TextBox
    Friend WithEvents tbAzB_A As TextBox
    Friend WithEvents tbAzA_A As TextBox
    Friend WithEvents Label60 As Label
    Friend WithEvents Label61 As Label
    Friend WithEvents Label62 As Label
    Friend WithEvents tbY_Off As TextBox
    Friend WithEvents Label63 As Label
    Friend WithEvents tbX_Off As TextBox
    Friend WithEvents EndBtn As Button
    Friend WithEvents TunerTmr As Timer
    Friend WithEvents btnTuner As Button
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents gbTuner As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents GroupBox22 As GroupBox
    Friend WithEvents btnSignal As Button
    Friend WithEvents btnCN As Button
    Friend WithEvents GroupBox21 As GroupBox
    Friend WithEvents btnLNB_18V As Button
    Friend WithEvents btnLNB_13V As Button
    Friend WithEvents GroupBox20 As GroupBox
    Friend WithEvents btnLNB_Off As Button
    Friend WithEvents btnLNB_On As Button
    Friend WithEvents GroupBox19 As GroupBox
    Friend WithEvents btnAGC_Off As Button
    Friend WithEvents btnAGC_On As Button
    Friend WithEvents GroupBox18 As GroupBox
    Friend WithEvents btn22K_Off As Button
    Friend WithEvents btn22K_On As Button
    Friend WithEvents GroupBox17 As GroupBox
    Friend WithEvents btnReportOff As Button
    Friend WithEvents btnReportOn As Button
    Friend WithEvents Label99 As Label
    Friend WithEvents tbSNR As TextBox
    Friend WithEvents Label95 As Label
    Friend WithEvents tbCNR As TextBox
    Friend WithEvents Label96 As Label
    Friend WithEvents tb_Lock As TextBox
    Friend WithEvents GroupBox16 As GroupBox
    Friend WithEvents Label71 As Label
    Friend WithEvents tbSymbolRate As TextBox
    Friend WithEvents Label72 As Label
    Friend WithEvents tbFreqKHz As TextBox
    Friend WithEvents Label73 As Label
    Friend WithEvents Label74 As Label
    Friend WithEvents tbDVB As TextBox
    Friend WithEvents Label75 As Label
    Friend WithEvents tbSignal As TextBox
    Friend WithEvents btnReadData As Button
    Friend WithEvents Label76 As Label
    Friend WithEvents tbLockState As TextBox
    Friend WithEvents GroupBox15 As GroupBox
    Friend WithEvents btnParamRead As Button
    Friend WithEvents Label68 As Label
    Friend WithEvents Label69 As Label
    Friend WithEvents Label70 As Label
    Friend WithEvents tbModeRead As TextBox
    Friend WithEvents tbRateRead As TextBox
    Friend WithEvents tbFreqRead As TextBox
    Friend WithEvents GroupBox12 As GroupBox
    Friend WithEvents lblCommSts As Label
    Friend WithEvents btnCommOpen As Button
    Friend WithEvents Label67 As Label
    Friend WithEvents cb_Port As ComboBox
    Friend WithEvents GroupBox14 As GroupBox
    Friend WithEvents tbMsgID As TextBox
    Friend WithEvents GroupBox13 As GroupBox
    Friend WithEvents Label66 As Label
    Friend WithEvents Label105 As Label
    Friend WithEvents Label104 As Label
    Friend WithEvents btnParamSet As Button
    Friend WithEvents Label103 As Label
    Friend WithEvents tbTuneMode As TextBox
    Friend WithEvents tbRate As TextBox
    Friend WithEvents tbFreq As TextBox
    Friend WithEvents tbBytes As TextBox
    Friend WithEvents tbBeacon As TextBox
    Friend WithEvents tbGrndSpeed As TextBox
    Friend WithEvents Label47 As Label
    Friend WithEvents tbGrndCourse As TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents GroupBox23 As GroupBox
    Friend WithEvents GroupBox24 As GroupBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label64 As Label
    Friend WithEvents GroupBox25 As GroupBox
    Friend WithEvents GroupBox26 As GroupBox
    Friend WithEvents Label65 As Label
    Friend WithEvents TB2 As TextBox
    Friend WithEvents Label77 As Label
    Friend WithEvents TB3 As TextBox
    Friend WithEvents tbAzB3 As TextBox
    Friend WithEvents tbElB3 As TextBox
    Friend WithEvents Label78 As Label
    Friend WithEvents Label79 As Label
    Friend WithEvents tbUtcTimt As TextBox
End Class
