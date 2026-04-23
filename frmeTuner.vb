Imports System.Globalization
Imports System.Threading
Imports System
Imports System.IO
Imports System.Drawing
Imports System.Text
Imports System.Text.UTF7Encoding
Imports System.IO.Ports

Public Class frmeTuner

    Inherits Form
    '   Public cntr As Integer = 0
    '    Public msgID As Byte
    '  Public msgHead As Byte
    '   Public msgData(64) As Byte
    ' Public totalReadBytes As Integer

    Private Sub InitializeCommPort()
        Dim Portnames As String() = System.IO.Ports.SerialPort.GetPortNames
        ' Create a new SerialPort object with default settings.
        ' SerialPort1 = New SerialPort()
        If Portnames.Length = 0 Then '  Is Nothing Then
            MsgBox("There are no Serial Ports detected!", , "COMMUNICATION ERROR!")
            '  Me.Close()
        Else
            cb_Port.Items.AddRange(Portnames)
            'cboComPort.SelectedIndex = 0
            cb_Port.Text = Portnames(0)

            comOpen = False
        End If
    End Sub
    Private Sub InitMsg()
        CmdToSend(0) = &HFE
        CmdToSend(1) = &H6B
        CmdToSend(2) = &H28
        CmdToSend(3) = &H40
        CmdToSend(4) = &H0


    End Sub

    Private Sub frmTuner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitMsg()
        InitializeCommPort()
        lblCommSts.Text = "CLOSED"
        lblCommSts.BackColor = Color.Yellow
        lblCommSts.ForeColor = Color.Black
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US")
        Application.CurrentCulture = New CultureInfo("EN-US")
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Hide()
    End Sub


    Public Function Bytes2Float(B1 As Byte, B2 As Byte, B3 As Byte, B4 As Byte) As Long
        Dim FltVal As Double = 0.0
        FourBytes(3) = B1
        FourBytes(2) = B2
        FourBytes(1) = B3
        FourBytes(0) = B4
        FltVal = BitConverter.ToSingle(FourBytes, 0)
        Return FltVal '.ToString("##0.00")
    End Function
    Public Function Bytes2Deg(Min As Double, Max As Double, val As ULong, NumOfBytes As Integer) As Double
        Dim DegVal As Double = 0.0
        Dim Exp As Integer = 0
        If NumOfBytes = 1 Then
            Exp = 8
        ElseIf NumOfBytes = 2 Then
            Exp = 16
        ElseIf NumOfBytes = 3 Then
            Exp = 24
        ElseIf NumOfBytes = 4 Then
            Exp = 32
        End If


        DegVal = ((Max - Min) / (2 ^ Exp - 1) * val) + Min
        ' FourBytes(1) = B1
        '  FourBytes(0) = B2
        ' FltVal = BitConverter.ToSingle(FourBytes, 0)
        Return DegVal '.ToString("##0.00")
    End Function


    Private Sub btnParamSet_Click(sender As Object, e As EventArgs) Handles btnParamSet.Click
        Dim dataLong As ULong
        Dim cSum As Integer = 0
        Dim cntr As Integer = 0
        msgByte = &HA0
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &HA
        Cmd_Msg_Data(3) = Val(tbTuneMode.Text)

        dataLong = Val(tbFreq.Text) * 1000
        byteArray = BitConverter.GetBytes(dataLong) 'Val(TB_RxBand1.Text) * 100)
        Cmd_Msg_Data(4) = byteArray(3)
        Cmd_Msg_Data(5) = byteArray(2)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)
        dataLong = Val(tbRate.Text) * 1000
        byteArray = BitConverter.GetBytes(dataLong) 'Val(TB_RxBand1.Text) * 100)
        Cmd_Msg_Data(8) = byteArray(3)
        Cmd_Msg_Data(9) = byteArray(2)
        Cmd_Msg_Data(10) = byteArray(1)
        Cmd_Msg_Data(11) = byteArray(0)
        tuneMode = Cmd_Msg_Data(3)
        cSum = 0
        For cntr = 0 To 11
            cSum = cSum Xor Cmd_Msg_Data(cntr)
        Next cntr
        tbMsgID.Text = ""
        Cmd_Msg_Data(12) = cSum '&HFC '
        msgLen = 13
    End Sub

    Private Sub btnCommOpen_Click(sender As Object, e As EventArgs) Handles btnCommOpen.Click
        If btnCommOpen.Text = "CLOSE PORT" Then
            Try
                serCom.DiscardInBuffer()
                btnCommOpen.Text = "OPEN PORT"
                comOpen = False
            Catch ex As Exception
                MsgBox("Error Close: " & ex.Message)
            End Try
        Else
            Try
                If serCom.IsOpen = True Then
                    serCom.Close()
                End If
                With serCom
                    .ParityReplace = &H3B                    ' replace ";" when parity error occurs 
                    .PortName = cb_Port.Text
                    .BaudRate = CInt("115200")
                    .Parity = IO.Ports.Parity.None
                    .DataBits = CInt("8") ' 8
                    .StopBits = IO.Ports.StopBits.One 'CInt(cobStopBits.Text) 'IO.Ports.StopBits.One
                    .Handshake = IO.Ports.Handshake.None
                    .RtsEnable = False
                    .ReceivedBytesThreshold = 1             'threshold: one byte in buffer > event is fired 
                    '.NewLine = vbCr         ' CR must be the last char in frame. This terminates the SerialPort.readLine 
                    .ReadTimeout = 5000 '100
                    'AddHandler .DataReceived, AddressOf DoUpdate ' DataReceivedHandler
                End With
                'comm_fault_cntr = 0
                serCom.Open()
                comOpen = serCom.IsOpen
                btnCommOpen.Text = "CLOSE PORT"
            Catch ex As Exception
                comOpen = False
                MsgBox("Error Open: " & ex.Message)
            End Try
        End If
        If comOpen = True Then
            lblCommSts.Text = "OPEN"
            lblCommSts.ForeColor = Color.Black
            lblCommSts.BackColor = Color.LightGreen
        Else
            lblCommSts.Text = "CLOSED"
            lblCommSts.BackColor = Color.Yellow
            lblCommSts.ForeColor = Color.Black
        End If
    End Sub
    Private Sub btnParamRead_Click(sender As Object, e As EventArgs) Handles btnParamRead.Click
        msgByte = &HA1
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 1
        Cmd_Msg_Data(3) = &HF
        msgLen = 4
    End Sub

    Private Sub btnReadData_Click_1(sender As Object, e As EventArgs) Handles btnReadData.Click
        msgByte = &HA3
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 1
        Cmd_Msg_Data(3) = &HD
        msgLen = 4
    End Sub

    Private Sub btnReportOff_Click(sender As Object, e As EventArgs) Handles btnReportOff.Click
        btnReportOn.Enabled = True
        btnReportOff.Enabled = False
        msgByte = &HA7
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 2
        Cmd_Msg_Data(3) = 1
        Cmd_Msg_Data(4) = &HB
        msgLen = 5
    End Sub

    Private Sub btnReportOn_Click(sender As Object, e As EventArgs) Handles btnReportOn.Click
        btnReportOn.Enabled = False
        btnReportOff.Enabled = True
        msgByte = &HA6
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 2
        Cmd_Msg_Data(3) = 1
        Cmd_Msg_Data(4) = &HA
        msgLen = 5
    End Sub

    Private Sub btn22K_On_Click(sender As Object, e As EventArgs) Handles btn22K_On.Click
        btn22K_On.Enabled = False
        btn22K_Off.Enabled = True
        msgByte = &HC0
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H3
        Cmd_Msg_Data(3) = &H6F
        Cmd_Msg_Data(4) = &H31
        Cmd_Msg_Data(5) = &H32
        msgLen = 6
    End Sub

    Private Sub btn22K_Off_Click(sender As Object, e As EventArgs) Handles btn22K_Off.Click
        btn22K_On.Enabled = True
        btn22K_Off.Enabled = False
        msgByte = &HC0
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 3
        Cmd_Msg_Data(3) = &H6F
        Cmd_Msg_Data(4) = &H30
        Cmd_Msg_Data(5) = &H33
        msgLen = 6
    End Sub

    Private Sub btnAGC_On_Click(sender As Object, e As EventArgs) Handles btnAGC_On.Click
        btnAGC_On.Enabled = False
        btnAGC_Off.Enabled = True
        msgByte = &HA6
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H2
        Cmd_Msg_Data(4) = &H9
        msgLen = 5
    End Sub

    Private Sub btnAGC_Off_Click(sender As Object, e As EventArgs) Handles btnAGC_Off.Click
        btnAGC_On.Enabled = True
        btnAGC_Off.Enabled = False
        msgByte = &HA7
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H2
        Cmd_Msg_Data(4) = &H8
        msgLen = 5
    End Sub

    Private Sub btnLNB_On_Click(sender As Object, e As EventArgs) Handles btnLNB_On.Click
        btnLNB_On.Enabled = False
        btnLNB_Off.Enabled = True
        msgByte = &HAB
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H1
        Cmd_Msg_Data(4) = &H7
        msgLen = 5
    End Sub

    Private Sub btnLNB_Off_Click(sender As Object, e As EventArgs) Handles btnLNB_Off.Click
        btnLNB_On.Enabled = True
        btnLNB_Off.Enabled = False
        msgByte = &HAB
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H0
        Cmd_Msg_Data(4) = &H6
        msgLen = 5
    End Sub

    Private Sub btnLNB_13V_Click(sender As Object, e As EventArgs) Handles btnLNB_13V.Click
        btnLNB_13V.Enabled = False
        btnLNB_18V.Enabled = True
        msgByte = &HAC
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H0
        Cmd_Msg_Data(4) = &H1
        msgLen = 5
    End Sub

    Private Sub btnLNB_18V_Click(sender As Object, e As EventArgs) Handles btnLNB_18V.Click
        btnLNB_13V.Enabled = True
        btnLNB_18V.Enabled = False
        msgByte = &HAC
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H1
        Cmd_Msg_Data(4) = &H0
        msgLen = 5
    End Sub

    Private Sub btnCN_Click(sender As Object, e As EventArgs) Handles btnCN.Click
        btnCN.Enabled = False
        btnSignal.Enabled = True
        msgByte = &HAA
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H0
        Cmd_Msg_Data(4) = &H7
        msgLen = 5
    End Sub

    Private Sub btnSignal_Click(sender As Object, e As EventArgs) Handles btnSignal.Click
        btnCN.Enabled = True
        btnSignal.Enabled = False
        msgByte = &HAA
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H1
        Cmd_Msg_Data(4) = &H6
        msgLen = 5
    End Sub
End Class