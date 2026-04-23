Module Globals
    Public gdAzCurrentPosDeg As Double = 0.0
    Public gdElCurrentPosDeg As Double = 0.0
    Public gdElTargetDeg As Double
    Public gdAzTargetDeg As Double
    Public send_sts_rqust As Boolean = True
    Public cal_in_progress As Boolean = False
    Public got_connected As Boolean = False
    Public fine_scan As Boolean = False
    Public GuiAutotrack As Boolean = False
    Public Autotrack As Boolean = False
    Public manualPoint = False
    Public InstallCal_Msg(8) As Byte
    Public Cmd_Sent As Boolean = 0
    Public Cmd_Msg_Data(255) As Byte
    Public guiSocket As New System.Net.Sockets.TcpClient()
    Public CmdID_Sent As Byte

    Public byteArray() As Byte
    Public MyBytes() As Byte
    Public num As Integer
    ' Public AngByte(2) As Byte
    Public sum1 As Long
    '  Public csumbyte2 As Byte
    ' Public csumbyte3 As Byte

    Public xyzVal As Double()
    Public satAlt As Double
End Module
