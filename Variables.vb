Imports System.IO
Imports System.Net
Imports System.Threading

Module Variables
    Public inventoryStr As String ' = "04.08.25.01.SN002"
    Public myTitle As String = "ACU/SMLC INTERFACE"

    Public Structure VisibleSatInfo
        Public Name As String
        Public SatID As String
        Public Az As Double
        Public El As Double
        Public ElMax As Double
        Public AOS As DateTime
        Public LOS As DateTime
    End Structure
    '  Public SatAOS As New Dictionary(Of String, Date)
    '  Public SatLOS As New Dictionary(Of String, Date)
    Public watchDogToSMLC As Integer = 0
    Public watchDogVal As Integer = 0
    Public Const ElevationThreshold As Double = 0.0 '10.0
    Public SatCatalog As New List(Of newSatellite)
    Public VisibleSats As New List(Of VisibleSatInfo)
    Public aosTime As DateTime
    Public losTime As DateTime
    Public maxElevation As Double


    ' ACU Tags written to SMLC
    Public ant_default_velocity As Double = 5.0
    Public xTrackingMode As Integer = 0
    Public xACUError As Integer = 0
    Public rX_MoveToPos As Double = 5.0
    Public rX_MoveSpd As Double = 2.1
    Public rY_MoveToPos As Double = 5.1
    Public rY_MoveSpd As Double = 2.3
    Public rAzimuthTarget As Single = 77.3
    Public rElevationTarget As Double = 49.7
    Public rSignalStrength As Double = 99.73
    Public rX_MoveAccel As Double = 10.0
    Public rY_MoveAccel As Double = 10.0
    Public rSpare_21 As Double = 10.721
    Public iACUMonth As Integer = 10
    Public iACUDay As Integer = 1
    Public iACUYear As Integer = 2024
    Public iACUHour As Integer = 11
    Public iACUMinute As Integer = 21
    Public iACUSecond As Integer = 49
    Public iACUMillisecond As Integer = 133
    Public AzTarget As Integer()
    Public Sat_Pos_out_of_Range As String = "In a View"
    ' Tags read from SMLC
    Public xXAxisAtVelocity As Single = 0
    Public xYAxisAtVelocity As Single = 0
    Public xSMLCError As Integer = 0
    Public xSystemReady As Integer = 0
    Public xMoveComplete As Integer = 0
    Public rXPositionActual As Single = 0
    Public rXVelocityActual As Single = 0

    Public rXCommandedPos As Single = 0.0
    Public rYCommandedPos As Single = 0.0


    Public rYPositionActual As Single = 0
    Public rYVelocityActual As Single = 0
    Public bWatchdog As Integer = 0
    Public bWatchdog_1 As Integer = 0
    Public rSpare_551 As Integer = 0
    Public rSpare_553 As Integer = 0
    Public satIndx As Integer = 1
    Public satInViewCnt As Integer = 0
    Public satMaxElevation As Double = 0.0
    Public crntSatInTrack As String = "NONE"
    Public systemStatus As Integer = 0

    Public LogDataFlag As Boolean = False
    Public RunDataFlag As Boolean = False
    Public ModBusConnected As Boolean = False

    Public test_cntr As Integer
    Public FileName As String = ""
    Public DirName As String = "C:\ESA_LOG\"
    Public DirNameRun As String = "C:\ESA_RUN\"
    Public objFile As StreamWriter 'BinaryWriter '
    Public MyFileInfo As System.IO.FileInfo

    Public Hand2Shake As Integer
    Public sendHand(2) As Integer
    Public acuData(30) As Integer
    Public smlcData(30) As Integer
    Public rxStartReg As Integer = 501
    Public rxMsgLen As Integer = 17

    Public gdSatAzVel As Double
    Public gdSatElVel As Double
    Public gdAzOldPosDeg As Double
    Public gdElOldPosDeg As Double

    Public antMode As Integer = 0
    Public activeMode As Integer = 0
    Public demoModeRun As Boolean = False

    Public Const TEST As Integer = 5
    Public Const DEMO = 5
    Public Const TRACKING = 4
    Public Const MAN_POINT = 2
    Public Const STANDBY = 1
    Public Const STOW = 32
    Public Const RESET = 64
    Public Const SUNTRK = 128
    Public sendTrkCmd As Boolean = False

    Public SmlcMode As Integer = 0

    'Public invPath As String = "C:\ACU_CNFG\Cnfg\acuInventory.txt"
    ' Public cnfgPath As String = "C:\ACU_CNFG\Cnfg\SmlcCnfg.txt"
    ' Public offsetsPath As String = "C:\ACU_CNFG\Cnfg\OffsetsCnfg.txt"
    ' Public xyOffsetsPath As String = "C:\ACU_CNFG\Cnfg\XyOffsetsCnfg.txt"
    ' Public timeZonesPath As String = "C:\ACU_CNFG\Cnfg\ZonesPath.txt"


    Public cnfgPath As String = IO.Path.Combine(Application.StartupPath, "SmlcCnfg.txt")
    Public offsetsPath As String = IO.Path.Combine(Application.StartupPath, "OffsetsCnfg.txt")
    Public xyOffsetsPath As String = IO.Path.Combine(Application.StartupPath, "XyOffsetsCnfg.txt")
    Public timeZonesPath As String = IO.Path.Combine(Application.StartupPath, "ZonesPath.txt")
    Public invPath As String = IO.Path.Combine(Application.StartupPath, "acuInventory.txt")


    Public tleFile As IO.StreamReader
    Public cnfgFile As IO.StreamReader
    Public satelliteName As String

    Public localData As GeodeticCoordinate
    Public localStation As GroundStation
    Public DayOfYear As Integer
    Public SatOrbit As Integer = 0
    Public LocAltMet As Double
    Public LocLonDeg As Double
    Public LocLatDeg As Double
    Public GpsDataValid As Boolean = False
    Public GpsUtcTime As String
    Public GpsAltitude As String
    Public GpsSatellites As String
    Public SpeedKnots As Double
    Public Course As Double
    Public GpsDate As String
    Public timeZoneId As String

    Public utcDate As DateTime
    Public gpsTime As DateTime
    Public gpsDateTime As DateTime
    Public utcFixedTime As DateTime
    Public jdUtc As Double




    Public setUTC As Boolean = False

    Public yearUTC As Integer
    Public monthUTC As Integer
    Public dayUTC As Integer
    Public hourUTC As Integer
    Public minUTC As Integer
    Public secUTC As Integer
    Public msecUTC As Integer

    Public yearGPS As Integer
    Public monthGPS As Integer
    Public dayGPS As Integer
    Public hourGPS As Integer
    Public minGPS As Integer
    Public secGPS As Integer
    Public msecGPS As Integer




    Public vel_X As Double = 0.0
    Public vel_Y As Double = 0.0
    Public pointCmd_X As Double = 0.0
    Public pointCmd_Y As Double = 0.0

    'Demo Mode
    Public DemoStep As Integer = 0
    Public MoveComlete As Boolean = False

    'Pointing Test
    Public runTestMode As Boolean = False
    Public testStep As Integer = 0
    Public testCmd As Double = 0.0
    Public testCmdIncr As Double = 10.0
    Public X_PntErr As Double = 0.0
    Public Y_PntErr As Double = 0.0
    Public testVelCmd As Double = 0.0
    Public pointTest As Integer = 1
    Public runTest As Integer = 2
    Public boolFake As Boolean = False




    ' GPS Serial Port
    ' Public SerComm As SerialPort
    Public GpsBuffer As Byte()
    Public GpsHeader As String
    Public GpsData As String
    Public GpsThread As Thread
    Public comOpen = False

    Public dbYaw As Double = 0.0
    Public dbPitch As Double = 0.0
    Public dbRoll As Double = 0.0

    Public jd1
    'Public Az_Trgt As Double
    'Public El_Trgt As Double
    ' Public ThetaGJD As Double
    Public SkewAng As Double
    Public Const Pi = 3.14159265358979
    ' Public Const deg2rad = 3.14159265358979 / 180
    Public Const Re = 6378.135
    'Public Const dev180_pi = 57.2957795
    Public Const secday = 86400.0#
    Public Const twopi = 6.28318530717959
    Public Const omega_E = 1.00273790934
    Public Const pio2 = 1.5707963267949
    Public Const LEAP_SEC = 18


    Public jd As Double
    Public Az_Off As Double
    Public El_Off As Double

    Public SatAzTrgt As Double = 0.0
    Public SatElTrgt As Double = 0.0
    Public X_Calc_Vel As Double = 0.0
    Public Y_Calc_Vel As Double = 0.0
    Public X_Calc_Pos As Double = 0.0
    Public Y_Calc_Pos As Double = 0.0
    Public X_Old_Pos As Double = 0.0
    Public Y_Old_Pos As Double = 0.0

    Public X_Accel As Double = 0.0
    Public Y_Accel As Double = 0.0

    Public X_Vel_Err As Double = 0.0
    Public Y_Vel_Err As Double = 0.0
    Public X_Pos_Err As Double = 0.0
    Public Y_Pos_Err As Double = 0.0
    Public systemByte As Integer = 0
    Public dbAzTrgt As Double = 0.0
    Public dbElTrgt As Double = 0.0
    Public antennaStatus As Integer = 0
    Public dbAzReport As Double = 0.0
    Public dbElReport As Double = 0.0
    Public dbX_UpTravel_Lim As Double = 80.0
    Public dbX_DnTravel_Lim As Double = -80.0
    Public dbY_UpTravel_Lim As Double = 80.0
    Public dbY_DnTravel_Lim As Double = -80.0



    Public serverIPAddress As IPAddress = IPAddress.Parse("192.168.0.11") ' Replace with your server IP address
    Public guiPort As Integer = 54321
    Public guiMsg As String
    Public bytesRead As Integer
    Public guiBuffer(256) As Byte
    Public acuStsMsg(256) As Byte
    Public acuInvMsg(128) As Byte
    Public connectSts As Integer
    Public sendSts As Boolean = False
    Public sendInvent As Boolean = False
    Public sendBbordner As Boolean = False
    Public sendErrMsg As Boolean = False
    Public guiWaitCntr As Integer
    Public guiConnected As Boolean = False
    Public serverCntr As Integer = 0
    Public serverTried As Boolean = False
    Public serverWait As Integer = 10
    Public serverCloseCntr As Integer = serverWait
    Public lastCmdRcvd As Integer = 0

    Public satName As String = ""
    Public satLine1 As String = ""
    Public satLine2 As String = ""
    Public tleRcvd As Boolean = False


    Public updateSatellite As Boolean = False
    Public locTimeZone As Integer = 0
    Public utcGPS
    ' Public timeZoneId As String

    Public guiYear As Integer = 0
    Public guiMonth As Integer = 0
    Public guiDay As Integer = 0
    Public guiHr As Integer = 0
    Public guiMin As Integer = 0
    Public guiSec As Integer = 0
    Public guiMSec As Integer = 0
    Public guiTime As Boolean = False

    Public locYear As Short = 0
    Public locMonth As Short = 0
    Public locDay As Short = 0
    Public locHr As Short = 0
    Public locMin As Short = 0
    Public locSec As Short = 0
    Public locMSec As Short = 0
    Public locTime As Boolean = False
    Public lastCmd As Integer
    Public lastCmdSts As Integer = 10
    Public serverStart As Boolean = False
    Public utcTime As DateTime
    Public utcTrackingTime As DateTime
    Public mSecCalc As Integer
    Private observerLocation As GeodeticCoordinate
    Public offsetHours As Integer

    Public lat As Double ' Latitude in degrees
    Public lon As Double ' Longitude in degrees
    Public alt As Double = 300.0 ' Altitude in kilometers

    Public niksCntr As Integer = 0

    Public azOffset As Double = 0.0
    Public elOffset As Double = 0.0
    Public xOffset As Double = 0.0
    Public yOffset As Double = 0.0
    Public azCoef As Double = 1.043 '1.016
    Public elCoef As Double = 1.018 '1.016

    Public SolarElAngle As Double
    Public SolarAzAngle As Double
    Public SmlcTmrInterval As Integer = 500
    Public satTrackPointSent As Boolean = False

    Public satTrackSts As Integer = 0

    Public serCmdID As Integer = 99
    Public serDataToSend(128) As Byte
    Public CmdToSend(128) As Byte
    Public PayloadSize As Integer
    Public AngByte(2) As Byte
    ' Public sum1 As Long
    Public csumbyte2 As Byte
    Public csumbyte3 As Byte
    Public seqNumber As UInt16


    'TUNER DATA ON SERIAL PORT
    Public tunerLock As UInt16 = 0
    Public tunerCNR As Integer = 0 '//-512/+511
    Public tunerRSSI As Integer = 0 ' signal strength -128/+127
    Public tunerFreq As UInt32 = 0
    Public tunerRate As UInt32 = 0
    Public CN_Value As Int16 = 0
    Public SignalValue As Double = 0.0
    Public tunerMode As Int16

    Public Const INIT_CODE As Byte = &HAF
    Public Const PARAM_SET As Byte = &HA0
    Public Const PARAM_READ As Byte = &HA1
    Public Const DATA_READ As Byte = &HA3
    Public Const CN_RPRT As Byte = &HB1


    Public comBuffer As Byte()
    Public TUNER_TX_BUF(512) As Byte
    Public TUNER_RX_BUF(1024) As Byte
    Public Const SyncByte As Byte = &H5
    Public Const navDataID As Byte = &H1
    Public Const navPBIT As Byte = &H4
    Public Const navGPS1 As Byte = &H9
    Public Const navKollsman As Byte = &HA
    Public Const navGPS2 As Byte = &HB
    Public Const navIron As Byte = &HC
    Public Const navMagnet As Byte = &HD

    Public FourBytes(4) As Byte
    Public MagField As Long
    Public TunerSource As UInt16
    Public LoSource As UInt16
    Public rxLock As Integer = 0
    Public txLock As Integer = 0
    Public msgLen As Integer = 0
    Public msgByte As Byte = 0
    Public CmdID As Byte = &HAF
    Public tuneMode As Integer = 0

    Public msgID As Byte
    Public msgHead As Byte
    Public msgData(64) As Byte
    Public totalReadBytes As Integer
    Public tunerComOpen As Boolean = False

    Public gpsPortWatchDog As Integer = 3
    Public gpsDataRcvd As Boolean = False

    Public Incl As Double
    Public RAAN As Double
    Public Ecc As Double
    Public ArgPer As Double
    Public M0 As Double
    Public N0 As Double
    Public EpochJD As Double

    Public changeSat As Boolean = False

    '=============HTML================
    Public SmlcComm As String = ""
    Public ModemComm As String = ""
    Public GpsComm As String = ""
    Public SmlcSts As String = "__"
    Public SmlcErr As String = "__"
    Public HTTP_Heartbeat_Cntr As Integer = 0
    Public HTTP_Connected As Boolean = False
    Public countdownTime As String
    Public killWatchdog As Boolean = False


End Module

