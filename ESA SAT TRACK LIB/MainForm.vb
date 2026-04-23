Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.IO.Ports
Imports System.Net
Imports System.Net.Sockets
Imports System.Numerics
Imports System.Resources
Imports System.Runtime.ConstrainedExecution
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.JavaScript.JSType
Imports System.Runtime.Intrinsics.X86
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks.Dataflow
Imports System.Windows.Forms
Imports System.Windows.Forms.AxHost
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports EasyModbus
Imports Microsoft.SqlServer
Imports Newtonsoft.Json
Imports SGPdotNET.CoordinateSystem
Imports SGPdotNET.Observation
Imports SGPdotNET.Util


Public Class MainForm

    Private lastGpsFix As DateTime
    Private sw As Stopwatch = Stopwatch.StartNew()
    Private hasGpsFix As Boolean = False




    Private httpServer As HttpListener
    Private running As Boolean = False
    Public TleStorage As New Dictionary(Of String, String)

    Private server As New WebServer()
    Public Shared allSatManeger As Satellite_Manager = Nothing
    Private SelectedSatelliteName As String = ""

    Private guiServer As GuiControl
    <StructLayout(LayoutKind.Sequential)>
    Structure SYSTEMTIME
        Public Year As Short
        Public Month As Short
        Public DayOfWeek As Short
        Public Day As Short
        Public Hour As Short
        Public Minute As Short
        Public Second As Short
        Public Milliseconds As Short
    End Structure
    <DllImport("kernel32.dll", SetLastError:=True)>
    Public Shared Function SetSystemTime(ByRef systemTime As SYSTEMTIME) As Boolean
    End Function
    ' Windows API functions and constant for scroll position.
    <DllImport("user32.dll")>
    Private Shared Function GetScrollPos(ByVal hwnd As IntPtr, ByVal nBar As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SetScrollPos(ByVal hwnd As IntPtr, ByVal nBar As Integer, ByVal nPos As Integer, ByVal bRedraw As Boolean) As Integer
    End Function
    Public encoding As Encoding
    Private Const SB_VERT As Integer = 1
    Dim appName As String = "ACU/SMLC INTERFACE " ' My.Application.Info.AssemblyName
    Dim majorVersion As String = My.Application.Info.Version.Major.ToString()
    Dim minorVersion As String = My.Application.Info.Version.Minor.ToString()
    '  Dim thisTitle As String = appName ' & " Ver." & majorVersion & "." & minorVersion
    Dim thisVersion As Version = System.Reflection.Assembly.GetExecutingAssembly().GetName.Version
    Private lblPrefixText As New Dictionary(Of String, String)
    Public Shared CurrentProject As New Satellite_Tracker_Project
    Public Shared SatManager As Satellite_Manager = Nothing
    Dim uiUpdates As Integer = 0
    Dim updateAntenna As Boolean = False
    '  Dim updateSatellite As Boolean = False
    Dim AntennaManager As New Satellite_Tracker_Antenna_Manager
    Dim ModClient As ModbusClient
    Private GpsSerial As New SerialPort
    ' Private serCom As New SerialPort
    Private WithEvents serCom As New SerialPort()
    Private GpsBuffer As New StringBuilder()
    Private bufferLock As New Object()



    Private Async Function InitializeProject(Optional skipQuestion As Boolean = False) As Task(Of (IsSuccess As Boolean, ErrorMessage As String))
        Dim isSuccess As Boolean = False
        Dim errorMessage As String = String.Empty
        Dim cancelCounter As Integer = 0

        While cancelCounter < 3
            Try

                CurrentProject.Load("C:\ACU_CNFG\Cnfg\esa_cnfg.rtp") 'openFileDialog.FileName)
                isSuccess = True
                Return (True, "")
            Catch ex As Exception
                ' An error occurred
                errorMessage = ex.Message
                Return (isSuccess, errorMessage)
            End Try
            ' Add a small delay before showing the MessageBox
            Await Task.Delay(1)
        End While

        If cancelCounter >= 3 Then
            Application.Exit()
        End If

        Return (isSuccess, errorMessage)
    End Function
    ' Event handler for incoming serial data
    Private Sub serialPort_DataReceived(sender As Object, e As SerialDataReceivedEventArgs) Handles serCom.DataReceived
        Dim cntr As Integer = 0
        Dim bytes2read As Integer = 0
        Dim newID As Byte = 0

        bytes2read = serCom.BytesToRead
        If bytes2read < 32 Then
            Try
                cntr = serCom.Read(TUNER_RX_BUF, 0, bytes2read)
                '     Dim incoming As String = serCom.ReadExisting()
                ' Update UI safely from background thread
                Me.Invoke(Sub()
                              readTunerMsg(TUNER_RX_BUF, cntr)
                          End Sub)
            Catch ex As Exception
                ' Handle read errors
            End Try
        Else
            serCom.DiscardInBuffer()
        End If
    End Sub


    Private Function CreateProject() As (IsSuccess As Boolean, ErrorMessage As String)
        Dim isSuccess As Boolean = False
        Dim errorMessage As String = String.Empty
        Dim cancelCounter As Integer = 0

        While cancelCounter < 3
            ' Dim projectName As String = "esa_1" 'InputBox("Enter the project name:", thisTitle)
            Dim projectName As String = InputBox("Enter the project name:", appName)
            CurrentProject.ProjectName = projectName

            If String.IsNullOrEmpty(projectName) Then
                ' User clicked Cancel or entered an empty name
                cancelCounter += 1
                If cancelCounter >= 3 Then
                    errorMessage = "User canceled project creation!"
                    Return (isSuccess, errorMessage)
                End If
            ElseIf Not projectName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 Then
                MainForm.CurrentProject.SatellitesToObserve = Nothing
                MainForm.CurrentProject.SatelliteToTrack = Nothing
                isSuccess = True
                Return (isSuccess, errorMessage)
            Else
                ' The project name is invalid
                errorMessage = "The project name contains invalid characters!"
            End If
        End While

        Return (isSuccess, errorMessage)
    End Function


    Public Sub GetVisibleSatellitesData()
        Dim currentTime As DateTime = DateTime.Now 'UtcNow
        allSatManeger = New Satellite_Manager()
        For Each sat In SatCatalog.OrderBy(Function(s) s.Name)

            Dim satelliteName = sat.Name
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)

            ' Find the next pass (SatellitePass is a Structure → cannot be Nothing)
            Dim currentOrNextPass = passes.FirstOrDefault(
            Function(p) p.End >= currentTime   'Function(p) p.End.ToUniversalTime() >= currentTime
        )
            countdownTime = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)
            ' A valid pass has a real End time, not DateTime.MinValue
            If currentOrNextPass.End <> DateTime.MinValue Then
                sat.NextAOS = currentOrNextPass.Start '.ToUniversalTime()
                sat.NextLOS = currentOrNextPass.End '.ToUniversalTime()
                sat.MaxElevation = currentOrNextPass.MaxElevation.Degrees
            Else
                sat.NextAOS = Nothing
                sat.NextLOS = Nothing
                sat.MaxElevation = 0
            End If

        Next
    End Sub
    ' Method to get the countdown text for a satellite's next pass.
    Public Function GetCountdownText(ByVal startTime As DateTime, ByVal endTime As DateTime) As String   ' NIK
        ' Initialize the countdown text.
        Dim countdownText As String = ""
        Dim NIK As String = "NIK"
        ' Get the current time.
        Dim currentTime As DateTime = DateTime.Now

        ' Determine the countdown text based on the satellite's acquisition and loss of signal times.
        If currentTime < startTime Then
            ' Satellite is yet to be acquired.
            Dim timeUntilAOS = startTime.Subtract(currentTime)
            If timeUntilAOS.TotalSeconds <= 0 Then
                countdownText = "Until AOS: NOW"
            Else
                countdownText = "Until AOS: " & timeUntilAOS.ToString("hh\:mm\:ss")
            End If
        ElseIf currentTime >= startTime AndAlso currentTime <= endTime Then
            ' Satellite is currently visible.
            Dim timeUntilLOS = endTime.Subtract(currentTime)
            If timeUntilLOS.TotalSeconds <= 0 Then
                countdownText = "Until LOS: NOW"
            Else
                countdownText = "Until LOS: " & timeUntilLOS.ToString("hh\:mm\:ss")
            End If
        End If

        Return countdownText
    End Function





    Public Function GetVisibleSatellitesMaxEl(ByVal satName As String) As Double
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        Dim maxEl As Double = 0.0
        If lstSatVisible.SelectedItems.Count > 0 Then
            selectedItem = lstSatVisible.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatVisible.TopItem
        ' Create a list to store the visible satellites and their LOS times.
        Dim visibleSatellites As New List(Of Tuple(Of String, DateTime))

        satInViewCnt = lstSatVisible.Items.Count

    End Function
    ' Retrieves a list of satellites that are currently visible or will be visible in the next hour.
    Public Sub GetCurrentUpcomingSatelliteData()
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        If lstSatCurrentUpcoming.SelectedItems.Count > 0 Then
            selectedItem = lstSatCurrentUpcoming.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatCurrentUpcoming.TopItem

        lstSatCurrentUpcoming.SuspendLayout()
        lstSatCurrentUpcoming.Items.Clear()

        ' Create a list to store the visible satellites and their AOS times.
        Dim currentUpcomingSatellites As New List(Of Tuple(Of String, DateTime))




        ' Set the column widths of lstSatCurrentUpcoming based on lstSatLibrary.
        For i As Integer = 0 To lstSatCurrentUpcoming.Columns.Count - 1
            If i < lstSatLibrary.Columns.Count Then
                lstSatCurrentUpcoming.Columns(i).Width = lstSatLibrary.Columns(i).Width
            End If
        Next

        If selectedItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatCurrentUpcoming.Items
                If item.Text = selectedItem.Text Then
                    item.Selected = True
                    Exit For
                End If
            Next
        End If
        If topItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatCurrentUpcoming.Items
                If item.Text = topItem.Text Then
                    lstSatCurrentUpcoming.TopItem = item
                    Exit For
                End If
            Next
        End If

        ' Set the Text property of the ToolStripStatusLabel controls.
        '    stsStripLblCurrentUpcomingCount.Text = lblPrefixText("stsStripLblCurrentUpcomingCount") & lstSatCurrentUpcoming.Items.Count.ToString()
        '    stsStripLblCurrentUpcomingLastUpdate.Text = lblPrefixText("stsStripLblCurrentUpcomingLastUpdate") & DateTime.Now.ToString()

        lstSatCurrentUpcoming.ResumeLayout()
    End Sub
    ' Retrieves a list of satellite passes within the next 24 hours.
    Public Sub GetPassPredictionData()
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        Dim invalidPass As New SatellitePass() With {.Start = DateTime.MinValue}

        If lstSatPassPred.SelectedItems.Count > 0 Then
            selectedItem = lstSatPassPred.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatPassPred.TopItem

        lstSatPassPred.SuspendLayout()
        lstSatPassPred.Items.Clear()

        ' Create a list to store the visible satellites and their AOS times.
        Dim currentUpcomingSatellites As New List(Of Tuple(Of String, DateTime, Integer))




        ' Set the column widths of lstSatPassPred based on lstSatLibrary.
        For i As Integer = 0 To lstSatPassPred.Columns.Count - 1
            If i < lstSatLibrary.Columns.Count Then
                lstSatPassPred.Columns(i).Width = lstSatLibrary.Columns(i).Width
            End If
        Next

        If selectedItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatPassPred.Items
                If item.Text = selectedItem.Text Then
                    item.Selected = True
                    Exit For
                End If
            Next
        End If
        If topItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatPassPred.Items
                If item.Text = topItem.Text Then
                    lstSatPassPred.TopItem = item
                    Exit For
                End If
            Next
        End If

        lstSatPassPred.ResumeLayout()
    End Sub
    Private Sub GuiMsgRcvd(sender As GuiControl, data As String)
        Dim newData As String = data
    End Sub
    Public Sub SunTracking()
        Dim UTHours As Double = hourUTC
        Dim UTMinutes As Double = minUTC
        Dim UTSeconds As Double = secUTC
        processGpsData()
        Dim longitude As Double = lon '
        Dim latitude As Double = lat '

        Dim zenith As Double
        Dim pi As Double = 3.1415926535897931
        Dim rad As Double = (pi / 180)
        Dim EarthMeanRadius As Double = 6371.01 ' In km
        Dim AstronomicalUnit As Double = 149597890.0 '	// In km
        Dim DecimalHours As Double = UTHours + (UTMinutes + UTSeconds / 60.0) / 60.0
        Dim liAux1 As Double = (locMonth - 14) / 12
        Dim liAux2 As Double = (1461 * (locYear + 4800 + liAux1)) / 4 + (367 * (locMonth - 2 - 12 * liAux1)) / 12 - (3 * (locYear + 4900 + liAux1) / 100) / 4 + locDay - 32075
        Dim JulianDate As Double = (liAux2) - 0.5 + DecimalHours / 24.0
        Dim ElapsedJulianDays As Double = JulianDate - 2451545.0
        Dim Omega As Double = 2.1429 - 0.0010394594 * ElapsedJulianDays
        Dim MeanLongitude As Double = 4.895063 + 0.017202791698 * ElapsedJulianDays '// Radians
        Dim MeanAnomaly As Double = 6.24006 + 0.0172019699 * ElapsedJulianDays
        Dim EclipticLongitude As Double = MeanLongitude + 0.03341607 * Math.Sin(MeanAnomaly) + 0.00034894 * Math.Sin(2 * MeanAnomaly) - 0.0001134 - 0.0000203 * Math.Sin(Omega)
        Dim EclipticObliquity As Double = 0.4090928 - 0.000000006214 * ElapsedJulianDays + 0.0000396 * Math.Cos(Omega)
        Dim Sin_EclipticLongitude = Math.Sin(EclipticLongitude)
        Dim Y As Double = Math.Cos(EclipticObliquity) * Sin_EclipticLongitude
        Dim X As Double = Math.Cos(EclipticLongitude)
        Dim RightAscension As Double = Math.Atan2(Y, X)
        If (RightAscension < 0.0) Then RightAscension = RightAscension + twopi
        Dim Declination As Double = Math.Asin(Math.Sin(EclipticObliquity) * Sin_EclipticLongitude)
        Dim GreenwichMeanSiderealTime As Double = 6.6974243242 + 0.0657098283 * ElapsedJulianDays + DecimalHours
        Dim LocalMeanSiderealTime = (GreenwichMeanSiderealTime * 15 + longitude) * rad
        Dim HourAngle = LocalMeanSiderealTime - RightAscension
        Dim LatitudeInRadians As Double = latitude * rad
        Dim Cos_Latitude As Double = Math.Cos(LatitudeInRadians)
        Dim Sin_Latitude As Double = Math.Sin(LatitudeInRadians)
        Dim Cos_HourAngle As Double = Math.Cos(HourAngle)
        Dim UTSunCoordinatesZenithAngle As Double = (Math.Acos(Cos_Latitude * Cos_HourAngle * Math.Cos(Declination) + Math.Sin(Declination) * Sin_Latitude))
        Y = -Math.Sin(HourAngle)
        X = Math.Tan(Declination) * Cos_Latitude - Sin_Latitude * Cos_HourAngle
        Dim UTSunCoordinatesAzimuth As Double = Math.Atan2(Y, X)
        If UTSunCoordinatesAzimuth < 0.0 Then
            UTSunCoordinatesAzimuth = UTSunCoordinatesAzimuth + twopi
        End If
        UTSunCoordinatesAzimuth = UTSunCoordinatesAzimuth / rad
        Dim Parallax As Double = (EarthMeanRadius / AstronomicalUnit) * Math.Sin(UTSunCoordinatesZenithAngle)
        UTSunCoordinatesZenithAngle = (UTSunCoordinatesZenithAngle + Parallax) / rad
        SolarAzAngle = UTSunCoordinatesAzimuth
        zenith = UTSunCoordinatesZenithAngle
        SolarElAngle = 90.0 - UTSunCoordinatesZenithAngle
        '.tbSunEl.Text = Format(SolarElAngle, "#0.000")
        '   .tbSunAz.Text = Format(SolarAzAngle, "##0.000")
        activeMode = SUNTRK

        Dim a As Integer = 90

    End Sub
    Public Sub sendSunTracking(ByVal SunAz As Double, ByVal SunEl As Double)
        dbAzReport = SunAz
        dbElReport = SunEl

        Calc_AzEl_Offset(SunAz, SunEl, Val(TxtYaw.Text), Val(TxtPitch.Text), Val(TxtRoll.Text))
        X_Calc_Pos = Xangle(Az_Trgt + azOffset, El_Trgt + elOffset) + xOffset
        Y_Calc_Pos = Yangle(Az_Trgt + azOffset, El_Trgt + elOffset) + yOffset

        tbXvel.Text = Format((X_Calc_Pos - rXPositionActual) / 2, "#0.00")
        tbYvel.Text = Format((Y_Calc_Pos - rYPositionActual) / 2, "#0.00")

        X_Pos_Err = X_Calc_Pos - rXPositionActual
        Y_Pos_Err = Y_Calc_Pos - rYPositionActual
        gdSatAzVel = (X_Calc_Pos - X_Old_Pos) '/ 2
        gdSatElVel = (Y_Calc_Pos - Y_Old_Pos) '/ 2
        X_Old_Pos = X_Calc_Pos
        Y_Old_Pos = Y_Calc_Pos

        X_Calc_Vel = BBordner.ManageTrackFilter(AZIMUTH, X_Calc_Pos, rXPositionActual)
        Y_Calc_Vel = BBordner.ManageTrackFilter(ELEVATION, Y_Calc_Pos, rYPositionActual)

        X_Vel_Err = X_Calc_Vel - rXVelocityActual
        Y_Vel_Err = Y_Calc_Vel - rYVelocityActual
        antMode = TRACKING
        activeMode = SUNTRK

        If dbElReport > 1.0 And getTravLimits() = 0 Then
            sendTrkCmd = True
            sendAutotrack(X_Calc_Pos, X_Calc_Vel, Y_Calc_Pos, Y_Calc_Vel, Az_Trgt, El_Trgt)
            lastCmdSts = 0
            sendTrkCmd = False
        Else
            GUI_STOW_RCVD()
        End If
    End Sub
    Public Sub doSunTracking()
        SunTracking()
        sendSunTracking(SolarAzAngle, SolarElAngle)
    End Sub

    Public Sub GUI_SUNTRACK_CMD()
        antMode = TRACKING
        activeMode = SUNTRK
        lastCmdSts = 0
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
    End Sub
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
    Public Sub startTracking(tle As String)

        ' Normalize line endings
        tle = tle.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)

        Dim parts = tle.Split(","c)

        ' Case 1: Comma-separated format (NAME,LINE1,LINE2)
        If parts.Length = 3 Then
            satName = parts(0).Trim()
            satLine1 = parts(1).Trim()
            satLine2 = parts(2).Trim()

        Else
            ' Case 2: Multi-line TLE format (NAME\nLINE1\nLINE2)
            Dim lines = tle.Split({vbLf}, StringSplitOptions.RemoveEmptyEntries)

            If lines.Length = 3 Then
                satName = lines(0).Trim()
                satLine1 = lines(1).Trim()
                satLine2 = lines(2).Trim()
            Else
                MessageBox.Show("Invalid TLE format received:" & vbCrLf & tle)
                Exit Sub
            End If
        End If

        ' Update tracking state
        tleRcvd = True
        updateSatellite = True
        satTrackPointSent = False
        Autotrack = True
        antMode = TRACKING
        activeMode = TRACKING
        changeSat = True
    End Sub
    Public Sub StartHttpServer()
        running = True
        httpServer = New HttpListener()
        httpServer.Prefixes.Add("http://+:8080/")
        httpServer.Start()

        Task.Run(Sub()
                     Try
                         While running
                             Dim ctx = httpServer.GetContext()
                             HandleRequest(ctx)
                         End While
                     Catch ex As HttpListenerException
                         ' Expected when Stop() is called
                     Catch ex As Exception
                         ' Log unexpected errors
                     End Try
                 End Sub)
    End Sub

    Public Sub Kill_HTTP_Server()
        running = False
        If httpServer IsNot Nothing Then
            httpServer.Stop()   ' Forces GetContext() to throw
            httpServer.Close()
        End If
    End Sub

    Public Function GetVisibleSatelliteNames() As List(Of String)
        Dim visible As New List(Of String)
        allSatManeger = New Satellite_Manager()
        For Each sat In SatCatalog
            Dim el = allSatManeger.CalculateElevation(sat.Name, sat.TLELine1, sat.TLELine2, utcTime)
            If el > ElevationThreshold Then
                visible.Add(sat.Name)
            End If
        Next

        Return visible
    End Function
    Private Function getAntMode(sysMode As String) As String
        Dim mode As String = "STOW"
        If sysMode = STANDBY Then
            mode = "STANDBY"
        ElseIf sysMode = TRACKING And activeMode = SUNTRK Then
            mode = "SUN TRACKING"
        ElseIf sysMode = MAN_POINT Then
            mode = "MAN POINT"
        ElseIf sysMode = TRACKING Then
            mode = "TRACKING"
        ElseIf sysMode = STOW Then
            mode = "STOW"
        End If
        Return mode
    End Function
    Private Sub getCommSts()

        If ModClient.Connected Then
            SmlcComm = "CONNECTED"
        Else
            SmlcComm = "NOT CONNECTED"
        End If
        If guiConnected = False Then
            ModemComm = "NOT CONNECTED"
        Else
            ModemComm = "CONNECTED"
        End If
        If GpsDataValid = True Then
            GpsComm = "VALID"
        Else
            GpsComm = "INVALID"
        End If

        If cb_SMLC.Checked = True Then
            SmlcErr = "ERROR"
        Else
            SmlcErr = "NO ERRORS"
        End If
        If cb_Move.Checked = True Then
            SmlcSts = "MOVING"
        ElseIf cbSystemReady.Checked = True Then
            SmlcSts = "READY"
        ElseIf cbSystemReady.Checked = True Then
            SmlcSts = "STOPPED"
        End If

    End Sub
    Private Function GetNextSatelliteName() As String
        Dim nowUtc As DateTime = DateTime.UtcNow
        allSatManeger = New Satellite_Manager()
        ' 1) Update AOS/LOS for all satellites
        For Each sat In SatCatalog

            Dim passes = allSatManeger.CalculateSatellitePasses(sat.Name)

            ' SatellitePass is a Structure → cannot be Nothing
            Dim nextPass = passes.FirstOrDefault(
            Function(p) p.End.ToUniversalTime() >= nowUtc
        )


            ' If countdownText <> "" Then
            '  Dim aosTime As String = currentOrNextPass.Start.ToString()
            ' Dim losTime As String = currentOrNextPass.End.ToString()
            ' Dim maxElevation As String = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"

            If nextPass.End <> DateTime.MinValue Then
                sat.NextAOS = nextPass.Start '.ToUniversalTime()
                sat.NextLOS = nextPass.End '.ToUniversalTime()
                sat.MaxElevation = nextPass.MaxElevation.Degrees
                Else
                    sat.NextAOS = Nothing
                    sat.NextLOS = Nothing
                    sat.MaxElevation = 0
                End If

                Dim countdownText As String = GetCountdownText(nextPass.Start, nextPass.End)

        Next

        ' 2) If any satellite is currently in view, return the one with earliest LOS
        Dim inView = SatCatalog _
        .Where(Function(s) El_Trgt > ElevationThreshold) _
        .OrderBy(Function(s) s.NextLOS) _
        .FirstOrDefault()

        If inView IsNot Nothing Then
            Return inView.Name
        End If

        ' 3) Otherwise pick the satellite with the next AOS
        Dim nextByAos = SatCatalog _
        .Where(Function(s) s.NextAOS.HasValue AndAlso s.NextAOS.Value > nowUtc) _
        .OrderBy(Function(s) s.NextAOS.Value) _
        .FirstOrDefault()

        If nextByAos IsNot Nothing Then
            Return nextByAos.Name
        End If

        Return ""
    End Function






    Private Sub HandleRequest(ctx As HttpListenerContext)
        Dim path = ctx.Request.Url.AbsolutePath.ToLowerInvariant()
        Dim responseText As String = ""
        Dim contentType As String = "text/plain"
        getCommSts()
        Select Case path
            Case "/"
                contentType = "text/html"
                responseText = WebServer.GetDashboardHtml()
            Case "/stow"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse
                       Not obj.ContainsKey("cmd") Then

                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim cmd = obj("cmd")
                            If cmd = "STOW" Then
                                If Autotrack = True Then
                                    Autotrack = False
                                End If
                                antMode = STOW
                                GUI_STOW_RCVD()
                            End If
                        End If
                    End If

                    contentType = "application/json"
                End If
            Case "/sun"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse Not obj.ContainsKey("cmd") Then

                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim cmd = obj("cmd")
                            If cmd = "SUN" Then
                                GUI_SUNTRACK_CMD()
                                responseText = "{""message"":""STANDBY command sent""}"
                            End If
                        End If
                    End If

                    contentType = "application/json"
                End If

            Case "/standby"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse Not obj.ContainsKey("cmd") Then

                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim cmd = obj("cmd")
                            If cmd = "STBY" Then
                                If updateSatellite = True Then
                                    updateSatellite = False
                                End If
                                If Autotrack = True Then
                                    Autotrack = False
                                End If
                                GUI_STANDBY_CMD() 'NIK make error message return

                                responseText = "{""message"":""STANDBY command sent""}"
                            End If
                        End If
                    End If

                    contentType = "application/json"
                End If
            Case "/status"
                Dim nowUtc = DateTime.UtcNow
                HTTP_Heartbeat_Cntr = 0
                HTTP_Connected = True
                Dim statusObj = New With {
                    .connections = New With {
                        .smlc = SmlcComm,
                        .modem = ModemComm,
                        .gps = GpsComm
                    },
                    .system = New With {
                        .xPos = Format(rXPositionActual, "00.00"),
                        .xErr = Format(X_Pos_Err, "00.00"),
                        .yPos = Format(rYPositionActual, "00.00"),
                        .yErr = Format(Y_Pos_Err, "00.00"),
                        .xVel = Format(X_Vel_Err, "00.00"),
                        .yVel = Format(rYVelocityActual, "00.00"),
                        .mode = getAntMode(antMode),
                        .status = SmlcSts,
                        .error = SmlcErr,
                        .azCur = Format(dbAzReport, "##00.00"),
                        .elCur = Format(dbElReport, "##00.00")
                    },
                        .command = New With {
                        .azPos = Format(Az_Trgt, "#00.00"),
                        .elPos = Format(El_Trgt, "#00.00"),
                        .xPos = Format(X_Calc_Pos, "#00.00"),
                        .yPos = Format(Y_Calc_Pos, "#00.00"),
                        .xVel = Format(X_Calc_Vel, "#00.00"),
                        .yVel = Format(Y_Calc_Vel, "#00.00")
                        },
                    .location = New With {
                        .lon = Format(lon, "##0.00"),
                        .lat = Format(lat, "##0.00"),
                        .alt = Format(alt, "##0.00"),
                        .utc = nowUtc.ToString("o"),
                        .offset = 0
                    },
                    .offsets = New With {
                        .yaw = Val(TxtYaw.Text),
                        .pitch = Val(TxtPitch.Text),
                        .roll = Val(TxtRoll.Text),
                        .az = azOffset,
                        .el = elOffset
                    }
                }

                responseText = Newtonsoft.Json.JsonConvert.SerializeObject(statusObj)
                contentType = "application/json"

            Case "/visible-satellites"
                Dim nowUtc = DateTime.UtcNow

                ' Update AOS/LOS/MaxElevation for ALL satellites
                GetVisibleSatellitesData()

                ' Visible satellite names
                Dim visible = GetVisibleSatelliteNames()

                ' Convert visible names → satellite objects
                Dim visibleSats = visible.
                    Select(Function(name) SatCatalog.FirstOrDefault(Function(s) s.Name = name)).
                    Where(Function(s) s IsNot Nothing)

                ' Sort by next AOS
                Dim sortedVisible = visibleSats.OrderBy(Function(s) If(s.NextAOS.HasValue, s.NextAOS.Value, DateTime.MaxValue))

                ' Build full library (all satellites)
                Dim fullLibrary = SatCatalog.Select(Function(satObj)

                                                        Dim untilAosSec As Integer = 0
                                                        If satObj.NextAOS.HasValue Then
                                                            Dim diff = satObj.NextAOS.Value.ToUniversalTime() - nowUtc '     Dim diff = satObj.NextAOS.Value.ToUniversalTime() - nowUtc
                                                            untilAosSec = Math.Max(0, CInt(diff.TotalSeconds))
                                                        End If
                                                        Return New With {
                                                            .name = satObj.Name,
                                                            .norad = satObj.NoradID,
                                                            .az = allSatManeger.CalculateAzimuth(satObj.Name, satObj.TLELine1, satObj.TLELine2, nowUtc),
                                                            .elCurrent = Format(allSatManeger.CalculateElevation(satObj.Name, satObj.TLELine1, satObj.TLELine2, nowUtc), "#0.00"),
                                                            .elMax = Format(satObj.MaxElevation, "#0.0"),
                                                            .aos = If(satObj.NextAOS.HasValue, satObj.NextAOS.Value.ToString("o"), Nothing),
                                                            .los = If(satObj.NextLOS.HasValue, satObj.NextLOS.Value.ToString("o"), Nothing),
                                                            .UntilAOS = untilAosSec' countdownTime ' 
                                                        }
                                                    End Function)

                ' Build visible list
                Dim visibleList = sortedVisible.Select(Function(satObj)

                                                           Dim untilLosSec As Integer = 0
                                                           If satObj.NextLOS.HasValue Then
                                                               Dim diff = satObj.NextLOS.Value.ToUniversalTime() - nowUtc
                                                               untilLosSec = Math.Max(0, CInt(diff.TotalSeconds))
                                                           End If


                                                           Return New With {
                                                               .name = satObj.Name,
                                                               .norad = satObj.NoradID,
                                                               .az = allSatManeger.CalculateAzimuth(satObj.Name, satObj.TLELine1, satObj.TLELine2, nowUtc),
                                                               .elCurrent = Format(allSatManeger.CalculateElevation(satObj.Name, satObj.TLELine1, satObj.TLELine2, nowUtc), "#0.00"),
                                                               .elMax = Format(satObj.MaxElevation, "#0.0"),
                                                               .aos = If(satObj.NextAOS.HasValue, satObj.NextAOS.Value.ToString("o"), Nothing),
                                                               .los = If(satObj.NextLOS.HasValue, satObj.NextLOS.Value.ToString("o"), Nothing),
                                                               .UntilLOS = untilLosSec
                                                           }
                                                       End Function)

                ' Final JSON structure the dashboard expects
                Dim finalObj = New With {
                    .library = fullLibrary,
                    .visible = visibleList
                }

                responseText = Newtonsoft.Json.JsonConvert.SerializeObject(finalObj)
                contentType = "application/json"


            Case "/next-satellite"
                Dim name As String = GetNextSatelliteName()
                responseText = "{""name"":""" & name & """}"
                contentType = "application/json"

            Case "/load-tle"
                If File.Exists("C:\ACU\TLE\current.tle") Then

                    Dim body As String = File.ReadAllText("C:\ACU\TLE\current.tle")

                    ' Split into lines
                    Dim lines = body.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

                    ' Replace entire catalog
                    SatCatalog.Clear()

                    ' Parse 3-line TLE blocks
                    For i = 0 To lines.Length - 1 Step 3
                        SatCatalog.Add(New newSatellite With {
                .Name = lines(i).Trim(),
                .TLELine1 = lines(i + 1).Trim(),
                .TLELine2 = lines(i + 2).Trim()
            })
                    Next

                    ' Reset tracking state
                    Autotrack = False
                    updateSatellite = False
                    antMode = STANDBY

                    ' Recompute AOS/LOS/MaxElevation
                    GetVisibleSatellitesData()

                    ' Refresh Visible list
                    GetVisibleSatelliteNames()

                    lstSatLibrary.Items.Clear()

                    responseText = "OK"
                    contentType = "application/json"
                Else
                    responseText = "No TLE file found"
                    contentType = "application/json"
                End If



            Case "/upload-tle"
                If ctx.Request.HttpMethod = "POST" Then

                    ' Read TLE text from request body
                    Dim encoding As New System.Text.UTF8Encoding()
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, encoding)
                        body = reader.ReadToEnd()
                    End Using

                    ' Save uploaded TLE to a fixed file on ACU hard drive
                    File.WriteAllText("C:\ACU\TLE\current.tle", body)

                    ' Split into lines
                    Dim lines = body.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

                    ' Replace entire catalog
                    SatCatalog.Clear()

                    ' Parse 3-line TLE blocks
                    For i = 0 To lines.Length - 1 Step 3
                        SatCatalog.Add(New newSatellite With {
                            .Name = lines(i).Trim(),
                            .TLELine1 = lines(i + 1).Trim(),
                            .TLELine2 = lines(i + 2).Trim()
                        })
                    Next

                    ' Reset tracking state (ACU must not track old satellite)
                    Autotrack = False
                    updateSatellite = False
                    antMode = STANDBY

                    ' Recompute AOS/LOS/MaxElevation for all satellites
                    GetVisibleSatellitesData()

                    ' Refresh Visible list
                    GetVisibleSatelliteNames()

                    ' Clear WinForms listbox (ACU local UI)
                    If lstSatLibrary.InvokeRequired Then
                        lstSatLibrary.Invoke(Sub()
                                                 lstSatLibrary.Items.Clear()
                                             End Sub)
                    Else
                        lstSatLibrary.Items.Clear()
                    End If


                    responseText = "OK"
                    contentType = "application/json"

                Else
                    responseText = "POST only"
                End If


            Case "/point-azel"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse Not obj.ContainsKey("az") OrElse Not obj.ContainsKey("el") Then
                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim az = Val(obj("az"))
                            Dim el = Val(obj("el"))
                            Dim azv = Val(obj("xVel"))
                            Dim elv = Val(obj("yVel"))
                            AzEl_MAN_POINT(az, el, azv, elv)
                            responseText = "{""message"":""Az/El command sent""}"
                        End If
                    End If

                    contentType = "application/json"
                End If

            Case "/point-xy"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse
                       Not obj.ContainsKey("x") OrElse
                       Not obj.ContainsKey("y") OrElse
                       Not obj.ContainsKey("xVel") OrElse
                       Not obj.ContainsKey("yVel") Then
                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim x = Val(obj("x"))
                            Dim y = Val(obj("y"))
                            Dim xv = Val(obj("xVel"))
                            Dim yv = Val(obj("yVel"))
                            XY_MAN_POINT(x, y, xv, yv)
                            responseText = "{""message"":""XY command sent""}"
                        End If
                    End If

                    contentType = "application/json"
                End If


            Case "/apply-offsets"
                If ctx.Request.HttpMethod <> "POST" Then
                    responseText = "{""message"":""POST only""}"
                    contentType = "application/json"
                Else
                    Dim body As String
                    Using reader As New IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8)
                        body = reader.ReadToEnd()
                    End Using

                    If String.IsNullOrWhiteSpace(body) Then
                        responseText = "{""message"":""empty body""}"
                    Else
                        Dim obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(body)

                        If obj Is Nothing OrElse
                       Not obj.ContainsKey("az") OrElse
                       Not obj.ContainsKey("el") Then
                            responseText = "{""message"":""invalid json""}"
                        Else
                            Dim azOff = Val(obj("az"))
                            Dim elOff = Val(obj("el"))
                            HTML_OFFSETS_CMD(azOff, elOff)
                            responseText = "{""message"":""Offsets command sent""}"
                        End If
                    End If

                    contentType = "application/json"
                End If
            Case "/select-satellite"
                Dim name = ctx.Request.QueryString("sat")
                Dim satObj = SatCatalog.FirstOrDefault(Function(s) s.Name = name)

                If satObj IsNot Nothing Then
                    SelectedSatelliteName = satObj.Name

                    Dim tle As String = satObj.Name & "," & satObj.TLELine1 & "," & satObj.TLELine2
                    BeginInvoke(Sub()
                                    startTracking(tle)
                                End Sub)

                    responseText = "{""selected"":""" & SelectedSatelliteName & """}"
                    contentType = "application/json"
                Else
                    responseText = "{""selected"":""""}"
                    contentType = "application/json"
                End If

            Case Else
                responseText = "Not found"
        End Select

        Dim buffer = Encoding.UTF8.GetBytes(responseText)
        ctx.Response.ContentType = contentType
        ctx.Response.ContentLength64 = buffer.Length
        ctx.Response.OutputStream.Write(buffer, 0, buffer.Length)
        ctx.Response.OutputStream.Close()
    End Sub


    Private Function ExtractNorad(tle1 As String) As Integer
        If tle1.Length >= 7 Then
            Return Integer.Parse(tle1.Substring(2, 5))
        End If
        Return 0
    End Function
    Private Sub findVisibleSats()
        Dim visible = GetVisibleSatelliteNames()

        Me.BeginInvoke(Sub()
                           lstSatLibrary.Items.Clear()
                           For Each satName In visible
                               lstSatLibrary.Items.Add(New ListViewItem(satName))
                           Next
                       End Sub)
    End Sub

    Public Sub SelectSatelliteByName(name As String)
        Dim sat = SatCatalog.FirstOrDefault(Function(x) x.Name = name)
        If sat Is Nothing Then
            MessageBox.Show("Satellite not found: " & name)
        Else
            updateSatellite = True
            satTrackPointSent = False
            Autotrack = True
            antMode = TRACKING
            activeMode = TRACKING
            changeSat = True
        End If
    End Sub

    Private Async Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Size = New Drawing.Size(1048, 735)
        InitMsg()
        InitializeCommPort()
        Me.BeginInvoke(Sub()
                           StartHttpServer()
                       End Sub)

        '  server.Start("http://*:8080/")
        lblCommSts.Text = "CLOSED"
        lblCommSts.BackColor = Color.Yellow
        lblCommSts.ForeColor = Color.Black

        tbAzA_A.Text = Format(gdAZ_BBordnerAlpha, "##0.00")
        tbAzB_A.Text = Format(gdAZ_BBordnerBeta, "##0.00")
        tbAzB2_A.Text = Format(gdAZ_BBordnerBeta2, "##0.00")

        tbELA_A.Text = Format(gdEL_BBordnerAlpha, "##0.00")
        tbElB_A.Text = Format(gdEL_BBordnerBeta, "##0.00")
        tbElB2_A.Text = Format(gdEL_BBordnerBeta2, "##0.00")

        guiServer = New GuiControl
        AddHandler guiServer.MessageReceived, AddressOf GuiMsgRcvd
        getTimeZones()
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US")
        Application.CurrentCulture = New CultureInfo("EN-US")

        Dim stack As New Stack(Of Control)(Me.Controls.Cast(Of Control)())
        While stack.Count > 0
            Dim control As Control = stack.Pop()

            ' Store the control's Text property.
            lblPrefixText(control.Name) = control.Text

            ' Check if the control has an Items property.
            Dim itemsProperty = control.GetType().GetProperty("Items")
            If itemsProperty IsNot Nothing Then
                Dim items = TryCast(itemsProperty.GetValue(control), IEnumerable)
                If items IsNot Nothing Then
                    For Each item As Object In items
                        Dim itemAsToolStripItem = TryCast(item, ToolStripItem)
                        If itemAsToolStripItem IsNot Nothing Then
                            lblPrefixText(itemAsToolStripItem.Name) = itemAsToolStripItem.Text
                        End If
                    Next
                End If
            End If

            ' Add the control's child controls to the stack.
            For Each childControl As Control In control.Controls
                stack.Push(childControl)
            Next
        End While
        '      Dim CLIIPOctets() As Integer = CurrentProject.CLIIPAddress.Split("."c).Select(Function(o) Convert.ToInt32(o)).ToArray()
        Me.appName = appName
        readCnfg()
        readInv()
        readOffsets()
        readXY_Offsets()
        Me.Text = appName ' & " INV." & inventoryStr

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
        ' Now you can use the encoding 1252
        encoding = Encoding.GetEncoding(1252)
        smlcTmr.Interval = SmlcTmrInterval
        connect2SMLC()
        seqNumber = 0
        connect_GPS()
        Timing_Init()
    End Sub


    Private Sub calcSatPointAngles()
        Dim localTime As DateTime = DateTime.Now
        Dim xNewPos As Double = 0.0
        Dim yNewPos As Double = 0.0

        Dim utcNow = Timing_GetUtcNow()
        tbUtcTimt.Text = utcNow.ToString("HH:mm:ss.fff")

        If Autotrack = True Then
            Dim SatManager As New Satellite_Manager()
            If SatManager Is Nothing Then
                Throw New Exception("SatManager is not initialized")
            End If
            If satName Is Nothing OrElse satLine2 Is Nothing Then
                Throw New Exception("TLE line1 are missing")
            End If
            If satLine1 Is Nothing Then
                Throw New Exception("TLE line1 are missing")
            End If
            If satLine2 Is Nothing Then
                Throw New Exception("TLE line2 are missing")
            End If
            If utcNow = Nothing Then
                Throw New Exception("utcTime is not set")
            End If

            Dim Az As Double = SatManager.CalculateAzimuth(satName, satLine1, satLine2, utcNow)
            Dim El As Double = SatManager.CalculateElevation(satName, satLine1, satLine2, utcNow)
            satAlt = SatManager.CalculateAltitude(satName, satLine1, satLine2)
            dbAzReport = Az
            dbElReport = El


            If ModBusConnected = False Then
                tb_AzTrgt.Text = Format(dbAzReport, "#0.00")
                tb_ElTrgt.Text = Format(dbElReport, "#0.00")
            End If




            Calc_AzEl_Offset(Az, El, Val(TxtYaw.Text), Val(TxtPitch.Text), Val(TxtRoll.Text))

            X_Calc_Pos = Xangle(Az_Trgt + azOffset, El_Trgt + elOffset) + xOffset
            Y_Calc_Pos = Yangle(Az_Trgt + azOffset, El_Trgt + elOffset) + yOffset
            If X_Calc_Pos > 180.0 Then X_Calc_Pos = X_Calc_Pos - 360.0
            If Y_Calc_Pos > 180.0 Then Y_Calc_Pos = Y_Calc_Pos - 360.0

            Y_Pos_Err = Y_Calc_Pos - rYPositionActual '* elCoef
            X_Pos_Err = X_Calc_Pos - rXPositionActual '* azCoef

            satTrackSts = 2
            gdSatAzVel = (X_Calc_Pos - X_Old_Pos) * 2
            gdSatElVel = (Y_Calc_Pos - Y_Old_Pos) * 2

            tbXvel.Text = Format(gdSatAzVel, "#0.000")
            tbYvel.Text = Format(gdSatElVel, "#0.000")

            X_Old_Pos = X_Calc_Pos
            Y_Old_Pos = Y_Calc_Pos

            gdAzOldPosDeg = dbAzReport
            gdElOldPosDeg = dbElReport

            Y_Pos_Err = Y_Calc_Pos - rYPositionActual '* elCoef
            X_Pos_Err = X_Calc_Pos - rXPositionActual '* azCoef
            X_Vel_Err = X_Calc_Vel - rXVelocityActual
            Y_Vel_Err = Y_Calc_Vel - rYVelocityActual
            X_Calc_Vel = BBordner.ManageTrackFilter(AZIMUTH, X_Calc_Pos, rXPositionActual)
            Y_Calc_Vel = BBordner.ManageTrackFilter(ELEVATION, Y_Calc_Pos, rYPositionActual)


            If dbElReport > 5.0 And getTravLimits() = 0 Then
                antMode = TRACKING
                activeMode = TRACKING
                sendAutotrack(X_Calc_Pos, X_Calc_Vel, Y_Calc_Pos, Y_Calc_Vel, Az_Trgt, El_Trgt)
                lastCmdSts = 0
            Else
                antMode = STOW
                Autotrack = False
                GUI_STOW_RCVD()
                satTrackSts = 0
            End If

        End If

        '   End If
    End Sub
    Private Sub dataDisplay()
        tb_AzTrgt.Text = Format(dbAzReport, "##00.00")
        tb_ElTrgt.Text = Format(dbElReport, "##00.00")

        tb_Y_Trgt.Text = Format(Y_Calc_Pos, "#00.00")
        tb_Y_Vel.Text = Format(Y_Calc_Vel, "##0.00")
        tb_Y_Vel_Err.Text = Format(Y_Vel_Err, "00.00")
        tb_Y_Pos_Err.Text = Format(Y_Pos_Err, "00.00")

        tb_X_Trgt.Text = Format(X_Calc_Pos, "#00.00")
        tb_X_Vel_Err.Text = Format(X_Vel_Err, "00.00")
        tb_X_Vel.Text = Format(X_Calc_Vel, "##0.00")
        tb_X_Pos_Err.Text = Format(X_Pos_Err, "00.00")
    End Sub


    Private Sub MainForm_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If serCom.IsOpen Then
            serCom.Close()
        End If
        Application.Exit()
    End Sub
    Private Sub UpdateSatData()
        TxtSatAz.Text = SatAzTrgt
        TxtSatEl.Text = SatElTrgt
    End Sub
    Private Sub DemoMode()

        Select Case DemoStep
            Case 1
                antMode = MAN_POINT
                tb_X_Trgt.Text = "0.0"
                tb_Y_Trgt.Text = "0.0"
                tb_X_Vel.Text = "10"
                tb_Y_Vel.Text = "10"
                send2SMLC()
                DemoStep = 2
            Case 2
                If (Val(tb_XPos.Text) < 1.0 And Val(tb_YPos.Text) < 1.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "80.0"
                    tb_Y_Trgt.Text = "80.0"
                    send2SMLC()
                    DemoStep = 3
                End If
            Case 3
                If (Val(tb_XPos.Text) > 79.0 And Val(tb_YPos.Text) > 79.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "80.0"
                    tb_Y_Trgt.Text = "-80.0"
                    send2SMLC()
                    DemoStep = 4
                End If
            Case 4
                If (Val(tb_XPos.Text) > 79.0 And Val(tb_YPos.Text) < -79.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "80.0"
                    tb_Y_Trgt.Text = "0.0"
                    send2SMLC()
                    DemoStep = 5
                End If
            Case 5
                If (Val(tb_XPos.Text) > 79.0 And Val(tb_YPos.Text) > -1.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "-80.0"
                    tb_Y_Trgt.Text = "80.0"
                    send2SMLC()
                    DemoStep = 6
                End If
            Case 6
                If (Val(tb_XPos.Text) < -79.0 And Val(tb_YPos.Text) > 79.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "-80.0"
                    tb_Y_Trgt.Text = "-80.0"
                    send2SMLC()
                    DemoStep = 7
                End If
            Case 7
                If (Val(tb_XPos.Text) < -79.0 And Val(tb_YPos.Text) < -79.0) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "0.0"
                    tb_Y_Trgt.Text = "0.0"
                    send2SMLC()
                    DemoStep = 8
                End If
            Case 8
                If (Val(tb_XPos.Text) > -0.5 And Val(tb_YPos.Text) > -0.5) And cb_Move.Checked = True Then
                    tb_X_Trgt.Text = "0.0"
                    tb_Y_Trgt.Text = "0.0"
                    send2SMLC()
                    DemoStep = 1
                End If
        End Select
    End Sub
    Private Sub parseGuiMsg(Buffer() As Byte, msgLen As Integer)
        Dim message As String = ""
        Dim rcvdData As String = ""
        Dim NumOfBytesRead As Integer = 0
        Dim Header(255) As Byte
        Dim ID_Byte As Byte = 0
        Dim Rtn_Msg(7) As Byte
        Dim Rtn_Msg_Data(7) As Byte
        Dim newpoint As Integer = 0
        Dim ang_factor As Double = 32767 / 180
        Dim az_peak As Double = 0.0
        Dim el_peak As Double = 0.0
        Dim SNR As Double = 0.0
        Dim byte_cnt As Integer = 0
        Dim msg_length As Integer = 0
        Dim Ang As Double = 0.0

        ID_Byte = Buffer(0)
        rcvdData = System.Text.Encoding.Default.GetString(Buffer)
        message = BitConverter.ToString(Buffer, 0, msgLen).Replace("-", "")
        If ID_Byte = &HA1 Then '&HA1 Then
            AcuMsg()
            sendSts = True
        ElseIf ID_Byte = &HA2 Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            GUI_STANDBY_CMD() 'NIK make error message return
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HA3 Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            GUI_MAN_POINT(Buffer, msgLen)
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HA4 Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            GUI_SOFT_RESET()
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HA5 Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            sendErrMsg = True
            GUI_STOW_RCVD()
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HA6 Then
            GUI_AUTOTRACK(Buffer, msgLen)
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HA7 Then
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
            GUI_GPS_CMD(Buffer, msgLen)
        ElseIf ID_Byte = &HA8 Then
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
            GUI_SET_TIME(Buffer, msgLen)
        ElseIf ID_Byte = &HA9 Then
            sendInvent = True
            ANT_INVENTORY_RESPONSE(inventoryStr)
        ElseIf ID_Byte = &HAA Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            lastCmdRcvd = ID_Byte
            ACU2SMLC_Cntrl()
            If Autotrack = True Then
                Autotrack = False
            End If
        ElseIf ID_Byte = &HAB Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            ACU2SMLC_SoftReset()
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HAC Then
            sendErrMsg = True
            GUI_IRU_CMD(Buffer, msgLen)
        ElseIf ID_Byte = &HAD Then
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
            GUI_INV_CMD(Buffer, msgLen)
        ElseIf ID_Byte = &HAE Then
            sendErrMsg = True
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            GUI_SMLC_POINT(Buffer, msgLen)
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HAF Then
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
            GUI_OFFSETS_CMD(Buffer, msgLen)
        ElseIf ID_Byte = &HB0 Then
            If updateSatellite = True Then
                updateSatellite = False
            End If
            If Autotrack = True Then
                Autotrack = False
            End If
            GUI_SUNTRACK_CMD()
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HB1 Then
            GUI_BB_SET_CMD(Buffer, msgLen)
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HB2 Then
            GUI_BB_RQST_CMD()
            sendErrMsg = True
        ElseIf ID_Byte = &HB3 Then
            sendErrMsg = True
            GUI_XY_OFFSETS_CMD(Buffer, msgLen)
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HB4 Then
            sendErrMsg = True
            GUI_UpdateRate_CMD(Buffer, msgLen)
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HB5 Then
            sendErrMsg = True
            GUI_SMLC_TEST(Buffer, msgLen)
            lastCmdRcvd = ID_Byte
        ElseIf ID_Byte = &HB6 Then
            sendErrMsg = True
            lastCmdRcvd = ID_Byte
            If killWatchdog = False Then
                killWatchdog = True

            Else
                killWatchdog = False
            End If
            TB2.Text = killWatchdog
        Else
            Dim receivedString As String = Encoding.UTF8.GetString(Buffer, 0, msgLen)
            Dim stringArray() As String
        End If
        Array.Clear(guiBuffer, 0, guiBuffer.Length)
    End Sub
    Public Sub GUI_SET_TIME(msg() As Byte, data_len As Integer)
        guiYear = msg(2) * 256 + msg(3)
        guiMonth = msg(4)
        guiDay = msg(5)
        guiHr = msg(6)
        guiMin = msg(7)
        guiSec = msg(8)
        guiMSec = msg(9) * 256 + msg(10)

        Dim newTime As SYSTEMTIME
        newTime.Year = guiYear
        newTime.Month = guiMonth
        newTime.Day = guiDay
        newTime.Hour = guiHr
        newTime.Minute = guiMin
        newTime.Second = guiSec
        newTime.Milliseconds = guiMSec
        '   txtTimeCmd.Text = ""
        '    Dim d As New DateTime
        '   d = guiHr.ToString & ":" & guiMin.ToString & ":" & guiSec.ToString & "." & guiMSec.ToString
        Try
            '  Microsoft.VisualBasic.TimeOfDay = d 'Your time...
            '  Microsoft.VisualBasic.DateString = New Date(guiYear, guiMonth, guiDay) 'The date...
            If SetSystemTime(newTime) Then
                lastCmdSts = 0
                '    txtTimeCmd.Text = "System time successfully updated."
            Else
                '   txtTimeCmd.Text = "Failed to update system time."
                lastCmdSts = 1
            End If
            lastCmd = 8
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try

    End Sub
    Private Sub getTimeZones()
        Try
            ' Get all available time zones
            Dim timeZones = TimeZoneInfo.GetSystemTimeZones()
            For Each timeZone As TimeZoneInfo In timeZones
                lbTimeZones.Items.Add(timeZone.Id)
            Next
            Using writer As New StreamWriter(timeZonesPath, append:=False)
                For Each item As Object In lbTimeZones.Items
                    writer.WriteLine(item.ToString())
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
        ' Display time zone names and details
    End Sub
    Public Sub GUI_INV_CMD(msg() As Byte, data_len As Integer)
        Dim invMsg As String = Encoding.UTF8.GetString(msg, 2, data_len - 2)
        writeInv(invMsg)
        inventoryStr = "09.30.25_032. SN006" ' invMsg
        Me.Text = appName + invMsg
        lastCmdSts = 0
        lastCmd = lastCmdRcvd

    End Sub

    Public Sub ANT_INVENTORY_RESPONSE(invMsg As String)
        Dim str2bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(invMsg)
        Dim msgHead As Byte() = {&HA9, 20}
        'msgHead(0) = &HAD
        'msgHead(1) = 4
        Dim combinedMsg As Byte() = New Byte(msgHead.Length + str2bytes.Length - 1) {}
        Array.Copy(msgHead, 0, combinedMsg, 0, msgHead.Length)
        Array.Copy(str2bytes, 0, combinedMsg, msgHead.Length, str2bytes.Length)
        Buffer.BlockCopy(combinedMsg, 0, acuInvMsg, 0, combinedMsg.Length)
    End Sub
    Public Sub GUI_IRU_CMD(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0

        'angle = CDbl(CLng(msg(8)) * 256 + msg(9))  
        angle = msg(2) * 256 + msg(3)
        If angle > 32768 Then angle = angle - 65536
        dbYaw = angle / 100

        ' angle = CDbl(CLng(msg(10)) * 256 + msg(11))
        angle = msg(4) * 256 + msg(5)
        If angle > 32768 Then angle = angle - 65536
        dbPitch = angle / 100

        'angle = CDbl(CLng(msg(12)) * 256 + msg(13))
        angle = msg(6) * 256 + msg(7)
        If angle > 32768 Then angle = angle - 65536
        dbRoll = angle / 100

        TxtYaw.Text = Format(dbYaw, "##0.00")
        TxtPitch.Text = Format(dbPitch, "##0.00")
        TxtRoll.Text = Format(dbRoll, "##0.00")
        lastCmdSts = 0
        lastCmd = lastCmdRcvd
        writeCnfg()
    End Sub
    Public Sub HTML_OFFSETS_CMD(az As Double, el As Double)
        azOffset = az
        'tbAzOff.Text = azOffset.ToString()
        elOffset = el
        'tbElOff.Text = elOffset.ToString()
        writeOffsets()
        lastCmd = lastCmdRcvd
    End Sub

    Public Sub GUI_OFFSETS_CMD(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0

        'angle = CDbl(CLng(msg(8)) * 256 + msg(9))  
        angle = msg(2) * 256 + msg(3)
        If angle > 32768 Then angle = angle - 65536
        azOffset = angle / 100
        tbAzOff.Text = azOffset.ToString()

        ' angle = CDbl(CLng(msg(10)) * 256 + msg(11))
        angle = msg(4) * 256 + msg(5)
        If angle > 32768 Then angle = angle - 65536
        elOffset = angle / 100
        tbElOff.Text = elOffset.ToString()
        writeOffsets()
        lastCmd = lastCmdRcvd

    End Sub
    Public Sub GUI_XY_OFFSETS_CMD(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0
        'angle = CDbl(CLng(msg(8)) * 256 + msg(9))  
        angle = msg(2) * 256 + msg(3)
        If angle > 32768 Then angle = angle - 65536
        xOffset = angle / 100
        '  tbAzOff.Text = azOffset.ToString()

        ' angle = CDbl(CLng(msg(10)) * 256 + msg(11))
        angle = msg(4) * 256 + msg(5)
        If angle > 32768 Then angle = angle - 65536
        yOffset = angle / 100
        ' tbElOff.Text = elOffset.ToString()
        write_XY_Offsets()
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
    End Sub

    Public Sub GUI_UpdateRate_CMD(msg() As Byte, data_len As Integer)

        Dim newRate As Integer = 0
        newRate = CDbl(CLng(msg(2)) * 256 + msg(3))
        If newRate > 32768 Then newRate = newRate - 65536
        SmlcTmrInterval = newRate
        If SmlcTmrInterval > 10 And SmlcTmrInterval < 2000 Then
            smlcTmr.Interval = SmlcTmrInterval
            lastCmdSts = 0
        Else
            lastCmdSts = 1
        End If
        lastCmd = lastCmdRcvd

    End Sub

    Public Sub ANT_BB_SEND_CMD(AzA As Double, AzB As Double, AzB2 As Double, ElA As Double, ElB As Double, ElB2 As Double)

        Cmd_Msg_Data(0) = &HB3
        Cmd_Msg_Data(1) = &HE

        num = AzA * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = AzB * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = AzB2 * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = ElA * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)

        num = ElB * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(10) = byteArray(1)
        Cmd_Msg_Data(11) = byteArray(0)

        num = ElB2 * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(12) = byteArray(1)
        Cmd_Msg_Data(13) = byteArray(0)


        '   Dim rcvdData = System.Text.Encoding.Default.GetString(Cmd_Msg_Data)
        '     Message = BitConverter.ToString(Cmd_Msg_Data, 0, 14).Replace("-", "")
        '    If ID_Byte <> &HA1 Then lblMsg.Text = Message


        CmdID_Sent = Cmd_Msg_Data(0)
        sendBbordner = True
    End Sub


    Public Sub GUI_GPS_CMD(msg() As Byte, data_len As Integer)

        Dim angle As Double = 0.0

        angle = msg(2) * 256 + msg(3)
        If angle > 32768 Then angle = angle - 65536
        LocLonDeg = angle / 100
        '  angle = CDbl(CLng(msg(4)) * 256 + msg(5))
        angle = msg(4) * 256 + msg(5)
        If angle > 32768 Then angle = angle - 65536
        LocLatDeg = angle / 100

        ' angle = CDbl(CLng(msg(6)) * 256 + msg(7))   
        angle = msg(6) * 256 + msg(7)
        '  If angle > 32768 Then angle = angle - 65536
        LocAltMet = angle / 100

        locTimeZone = Convert.ToInt16(msg(8))
        If locTimeZone > 128 Then
            locTimeZone = locTimeZone - 256
        End If
        If locTimeZone = -8 Then
            timeZoneId = "Pacific Standard Time"
        ElseIf locTimeZone = -7 Then
            timeZoneId = "Mountain Standard Time"
        ElseIf locTimeZone = -6 Then
            timeZoneId = "Central America Standard Time"
        ElseIf locTimeZone = -5 Then
            timeZoneId = "Eastern Standard Time"
        End If

        tbTimeZone.Text = timeZoneId
        TxtLocLon.Text = Format(LocLonDeg, "##0.00")
        TxtLocLat.Text = Format(LocLatDeg, "##0.00")
        TxtLocAlt.Text = Format(LocAltMet, "##0.00")

        lastCmdSts = 0
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
        writeCnfg()

    End Sub
    Private Sub ACU2SMLC_SoftReset()
        antMode = RESET
        activeMode = RESET
        SoftReset2SMLC()
        Thread.Sleep(1000)
        antMode = STANDBY
        activeMode = STANDBY
        If demoModeRun = True Then
            demoModeRun = False
            DemoStep = 0
        End If
        lastCmdSts = 0
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
        stop2SMLC()
    End Sub
    Private Sub ACU2SMLC_Cntrl()
        antMode = 0
        activeMode = STANDBY
        If demoModeRun = True Then
            demoModeRun = False
            DemoStep = 0
        End If
        lastCmdSts = 0
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
        stop2SMLC()
    End Sub

    Public Sub GUI_STANDBY_CMD()
        antMode = STANDBY
        activeMode = STANDBY
        If demoModeRun = True Then
            demoModeRun = False
            DemoStep = 0
        End If
        satTrackSts = 0
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
        stop2SMLC()
    End Sub
    Public Sub GUI_SMLC_POINT(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0
        antMode = MAN_POINT
        ' angle = msg(2) * 256 + msg(3)
        angle = CDbl(CLng(msg(2)) * 256 + msg(3))
        If angle > 32768 Then angle = angle - 65536
        X_Calc_Pos = angle / 100

        angle = CDbl(CLng(msg(4)) * 256 + msg(5))
        If angle > 32768 Then angle = angle - 65536
        X_Calc_Vel = angle / 100

        angle = CDbl(CLng(msg(6)) * 256 + msg(7))
        If angle > 32768 Then angle = angle - 65536
        Y_Calc_Pos = angle / 100

        angle = CDbl(CLng(msg(8)) * 256 + msg(9))   'Sat Longitude Word
        If angle > 32768 Then angle = angle - 65536
        Y_Calc_Vel = angle / 100

        X_Calc_Pos = X_Calc_Pos + xOffset
        Y_Calc_Pos = Y_Calc_Pos + yOffset

        lastCmd = 2
        If getTravLimits() = 0 Then
            activeMode = MAN_POINT
            lastCmdSts = 0
            send2SMLC()
        Else
            lastCmdSts = 1
            If antMode <> STANDBY Then
                GUI_STANDBY_CMD()
            End If
        End If
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If

    End Sub
    Public Sub GUI_SMLC_TEST(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0
        antMode = msg(2)

        angle = CDbl(CLng(msg(3)) * 256 + msg(4))
        If angle > 32768 Then angle = angle - 65536
        X_Calc_Pos = angle / 100

        angle = CDbl(CLng(msg(5)) * 256 + msg(6))
        If angle > 32768 Then angle = angle - 65536
        X_Calc_Vel = angle / 100

        angle = CDbl(CLng(msg(7)) * 256 + msg(8))
        If angle > 32768 Then angle = angle - 65536
        Y_Calc_Pos = angle / 100

        angle = CDbl(CLng(msg(9)) * 256 + msg(10))   'Sat Longitude Word
        If angle > 32768 Then angle = angle - 65536
        Y_Calc_Vel = angle / 100

        angle = CDbl(CLng(msg(11)) * 256 + msg(12))
        If angle > 32768 Then angle = angle - 65536
        dbAzTrgt = angle / 100

        angle = CDbl(CLng(msg(13)) * 256 + msg(14))
        If angle > 32768 Then angle = angle - 65536
        dbElTrgt = angle / 100

        angle = CDbl(CLng(msg(15)) * 256 + msg(16))
        If angle > 32768 Then angle = angle - 65536
        X_Accel = angle / 100

        angle = CDbl(CLng(msg(17)) * 256 + msg(18))   'Sat Longitude Word
        If angle > 32768 Then angle = angle - 65536
        Y_Accel = angle / 100

        monthUTC = msg(19)
        dayUTC = msg(20)

        angle = CDbl(CLng(msg(21)) * 256 + msg(22))
        If angle > 32768 Then angle = angle - 65536
        yearUTC = angle

        hourUTC = msg(23)
        minUTC = msg(24)
        secUTC = msg(25)

        angle = CDbl(CLng(msg(26)) * 256 + msg(27))
        If angle > 32768 Then angle = angle - 65536
        msecUTC = angle
        lastCmd = MAN_POINT
        send2SMLC()
        If Autotrack = True Then
            Autotrack = False
        End If

    End Sub


    Public Sub GUI_BB_SET_CMD(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0

        angle = CDbl(CLng(msg(2)) * 256 + msg(3))
        If angle > 32768 Then angle = angle - 65536
        'If angle <= 1.0 Then
        gdAZ_BBordnerAlpha = angle / 100
        ' End If

        angle = CDbl(CLng(msg(4)) * 256 + msg(5))
        If angle > 32768 Then angle = angle - 65536
        ' If angle <= 1.0 Then
        gdAZ_BBordnerBeta = angle / 100
        '  End If

        angle = CDbl(CLng(msg(6)) * 256 + msg(7))
        If angle > 32768 Then angle = angle - 65536
        '  If angle <= 1.0 Then
        gdAZ_BBordnerBeta2 = angle / 100
        '  End If

        angle = CDbl(CLng(msg(8)) * 256 + msg(9))
        If angle > 32768 Then angle = angle - 65536
        '  If angle <= 1.0 Then
        gdEL_BBordnerAlpha = angle / 100
        '  End If

        angle = CDbl(CLng(msg(10)) * 256 + msg(11))
        If angle > 32768 Then angle = angle - 65536
        '    If angle <= 1.0 Then
        gdEL_BBordnerBeta = angle / 100
        '   End If

        angle = CDbl(CLng(msg(12)) * 256 + msg(13))
        If angle > 32768 Then angle = angle - 65536
        '    If angle <= 1.0 Then
        gdEL_BBordnerBeta2 = angle / 100
        '    End If

        Dim saveFlag As Integer = msg(14)
        If saveFlag = 1 Then
            'save to config file
        End If

        tbAzA.Text = Format(gdAZ_BBordnerAlpha, "##0.00")
        tbAzB.Text = Format(gdAZ_BBordnerBeta, "##0.00")
        tbAzB2.Text = Format(gdAZ_BBordnerBeta2, "##0.00")

        tbElA.Text = Format(gdEL_BBordnerAlpha, "##0.00")
        tbElB.Text = Format(gdEL_BBordnerBeta, "##0.00")
        tbElB2.Text = Format(gdEL_BBordnerBeta2, "##0.00")

        lastCmd = 18
    End Sub
    Public Sub AzEl_MAN_POINT(az As Double, el As Double, azVel As Integer, elVel As Integer)
        Dim angle As Double = 0.0
        antMode = MAN_POINT
        dbAzTrgt = az
        X_Calc_Vel = azVel
        dbElTrgt = el
        Y_Calc_Vel = elVel
        dbAzReport = dbAzTrgt '+ azOffset
        dbElReport = dbElTrgt '+ elOffset
        Calc_AzEl_Offset(dbAzTrgt, dbElTrgt, Val(TxtYaw.Text), Val(TxtPitch.Text), Val(TxtRoll.Text))
        X_Calc_Pos = Xangle(Az_Trgt + azOffset, El_Trgt + elOffset)
        Y_Calc_Pos = Yangle(Az_Trgt + azOffset, El_Trgt + elOffset)
        If getTravLimits() = 0 Then
            activeMode = MAN_POINT
            send2SMLC()
            lastCmdSts = 2
        Else
            If antMode <> STANDBY Then
                GUI_STANDBY_CMD()
            End If
            lastCmdSts = 1
        End If
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
    End Sub
    Public Sub XY_MAN_POINT(x As Double, y As Double, xVel As Integer, yVel As Integer)
        Dim angle As Double = 0.0
        antMode = MAN_POINT
        X_Calc_Vel = xVel
        Y_Calc_Vel = yVel
        X_Calc_Pos = x
        Y_Calc_Pos = y
        If getTravLimits() = 0 Then
            activeMode = MAN_POINT
            send2SMLC()
            lastCmdSts = 2
        Else
            If antMode <> STANDBY Then
                GUI_STANDBY_CMD()
            End If
            lastCmdSts = 1
        End If
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
    End Sub
    Public Sub GUI_AUTOTRACK(msg() As Byte, data_len As Integer)

        If data_len < 2 Then Exit Sub

        Dim payloadLength As Integer = data_len - 1
        Dim payloadBytes(payloadLength - 1) As Byte
        Array.Copy(msg, 1, payloadBytes, 0, payloadLength)

        Dim payload As String = Encoding.UTF8.GetString(payloadBytes)
        payload = payload.Replace(vbNullChar, "").Trim()

        Dim stringArray() As String = payload.Split(","c)
        If stringArray.Length < 3 Then Exit Sub

        satName = stringArray(0).Trim()
        satLine1 = stringArray(1).Trim()
        satLine2 = stringArray(2).Trim()

        tleRcvd = True
        updateSatellite = True
        satTrackPointSent = False
        Autotrack = True
        antMode = TRACKING
        activeMode = TRACKING
        changeSat = True

    End Sub

    Public Sub GUI_AUTOTRACK_OLD_A(msg() As Byte, data_len As Integer)
        '-----------------------------------------
        ' 1. Validate minimum message length
        '-----------------------------------------
        If data_len < 2 Then Exit Sub   ' must have at least [ID][payload]
        '-----------------------------------------
        ' 2. Extract payload bytes (skip ID byte)
        '-----------------------------------------
        Dim payloadBytes(data_len - 2) As Byte
        Array.Copy(msg, 1, payloadBytes, 0, data_len - 1)
        '-----------------------------------------
        ' 3. Decode UTF‑8 payload safely
        '-----------------------------------------
        Dim payload As String = Encoding.UTF8.GetString(payloadBytes)
        ' Remove any nulls or stray control characters
        payload = payload.Replace(vbNullChar, "").Trim()
        '-----------------------------------------
        ' 4. Split CSV fields
        '-----------------------------------------
        Dim stringArray() As String = payload.Split(","c)
        If stringArray.Length < 3 Then
            ' malformed message — ignore
            Exit Sub
        End If
        stringArray(2) = stringArray(2).Replace(vbNullChar, "").Trim()
        '-----------------------------------------
        ' 5. Assign satellite fields
        '-----------------------------------------
        satName = stringArray(0).Trim()
        satLine1 = stringArray(1).Trim()
        satLine2 = stringArray(2).Trim()
        '-----------------------------------------
        ' 6. Update ACU tracking state
        '-----------------------------------------
        tleRcvd = True
        updateSatellite = True
        satTrackPointSent = False
        Autotrack = True
        antMode = TRACKING
        activeMode = TRACKING
        changeSat = True

    End Sub

    Public Sub GUI_AUTOTRACK_OLD(msg() As Byte, data_len As Integer)
        Dim stringArray() As String
        Dim payloadBytes(data_len - 2) As Byte
        Array.Copy(msg, 1, payloadBytes, 0, data_len - 1)
        Dim payload As String = Encoding.UTF8.GetString(payloadBytes)
        payload = payload.Replace(vbNullChar, "").Trim()
        '  guiMsg = Encoding.UTF8.GetString(msg, 0, data_len)
        tleRcvd = True
        stringArray = payload.Split(","c)
        satName = stringArray(0)
        satLine1 = stringArray(1)
        satLine2 = stringArray(2)
        updateSatellite = True
        satTrackPointSent = False
        Autotrack = True
        antMode = TRACKING
        activeMode = TRACKING
        changeSat = True
    End Sub


    Public Sub GUI_MAN_POINT(msg() As Byte, data_len As Integer)
        Dim angle As Double = 0.0
        antMode = MAN_POINT
        ' angle = msg(2) * 256 + msg(3)
        angle = CDbl(CLng(msg(2)) * 256 + msg(3)) 'msg(2) * 256 + msg(3)     ' 
        If angle > 32768 Then angle = angle - 65536
        dbAzTrgt = angle / 100

        angle = msg(4) * 256 + msg(5)  'CDbl(CLng(msg(4)) * 256 + msg(5))
        If angle > 32768 Then angle = angle - 65536
        X_Calc_Vel = angle / 100

        angle = CDbl(CLng(msg(6)) * 256 + msg(7))
        '      If angle > 32768 Then angle = angle - 65536
        dbElTrgt = angle / 100

        angle = CDbl(CLng(msg(8)) * 256 + msg(9))   'Sat Longitude Word
        If angle > 32768 Then angle = angle - 65536
        Y_Calc_Vel = angle / 100

        dbAzReport = dbAzTrgt '+ azOffset
        dbElReport = dbElTrgt '+ elOffset
        Calc_AzEl_Offset(dbAzTrgt, dbElTrgt, Val(TxtYaw.Text), Val(TxtPitch.Text), Val(TxtRoll.Text))

        X_Calc_Pos = Xangle(Az_Trgt + azOffset, El_Trgt + elOffset)
        Y_Calc_Pos = Yangle(Az_Trgt + azOffset, El_Trgt + elOffset)


        If getTravLimits() = 0 Then
            activeMode = MAN_POINT
            send2SMLC()
            lastCmdSts = 2

        Else
            If antMode <> STANDBY Then
                GUI_STANDBY_CMD()
            End If
            lastCmdSts = 1
        End If
        lastCmd = lastCmdRcvd
        If Autotrack = True Then
            Autotrack = False
        End If
    End Sub
    Private Sub getLocalZone()
        Dim localZone As TimeZoneInfo = TimeZoneInfo.Utc   ' Local

        If offsetHours = -8 Then
            timeZoneId = "Pacific Standard Time"
        ElseIf locTimeZone = -7 Then
            timeZoneId = "Mountain Standard Time"
        ElseIf locTimeZone = -6 Then
            timeZoneId = "Central America Standard Time"
        ElseIf locTimeZone = -5 Then
            timeZoneId = "Eastern Standard Time"
        End If
        tbTimeZone.Text = timeZoneId

    End Sub
    Private Sub getUTC()
        Dim localTime As DateTime = DateTime.Now
        Dim ZoneInfo As TimeZoneInfo
        Dim dtUtc_1 As Double
        txtTimeCmd.Text = "Received: " & GpsData
        If timeZoneId <> "" Then
            ZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
        Else
            ZoneInfo = TimeZoneInfo.Local
        End If
        Dim utcNow = TimeZoneInfo.ConvertTimeToUtc(localTime, ZoneInfo.Local)

        yearUTC = utcNow.Year
        monthUTC = utcNow.Month
        dayUTC = utcNow.Day
        If GpsDataValid = True Then
            hourUTC = hourGPS
            minUTC = minGPS
            secUTC = secGPS
            msecUTC = utcNow.Millisecond
            utcTime = DateTime.SpecifyKind(gpsDateTime, DateTimeKind.Utc)
            tbUTC.Text = utcTime.ToString()
        Else
            hourUTC = utcNow.Hour
            minUTC = utcNow.Minute
            secUTC = utcNow.Second
            msecUTC = utcNow.Millisecond
            '  utcTime = New DateTime(yearUTC, monthUTC, dayUTC, hourUTC, minUTC, secUTC, DateTimeKind.Utc)
            utcTime = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)
            tbUTC.Text = utcTime 'localTime
        End If
    End Sub
    Private Sub checkGpsComm()
        If gpsDataRcvd = True Then
            gpsPortWatchDog = 0

        Else
            If gpsPortWatchDog < 4 Then
                gpsPortWatchDog += 1
            Else
                comOpen = False
                'NAV_TIMER.Enabled = False
                tbCommStatus.Text = "OPEN"
                gpsDataRcvd = False
                'GpsSerial.DiscardInBuffer()
                gpsPortWatchDog = 0
                GpsSerial.Close()
                If comOpen = False Then
                    connect_GPS()
                End If
            End If
        End If

    End Sub


    Private Sub tmrRun_Tick(sender As Object, e As EventArgs) Handles tmrRun.Tick
        getLocalZone()
        findVisibleSats()
        getUTC()
        If guiConnected = False And serverTried = False Then
            GuiControl.startServer()
        End If
        If guiConnected = False Then
            txtServerSts.Text = "GUI DISCONNECTED"
        Else
            txtServerSts.Text = "GUI CONNECTED"
        End If

        If changeSat = True Then
            If activeMode = TRACKING Then
                lblName.Text = satName
                lblLine1.Text = satLine1
                lblLine2.Text = satLine2
            Else
                lblName.Text = " "
                lblLine1.Text = " "
                lblLine2.Text = ""
            End If
            changeSat = False
        End If

        locYear = DateTime.Now.Year
        locMonth = DateTime.Now.Month
        locDay = DateTime.Now.Day
        locHr = DateTime.Now.Hour
        locMin = DateTime.Now.Minute
        locSec = DateTime.Now.Second
        locMSec = DateTime.Now.Millisecond

        If HTTP_Connected = True Then
            If HTTP_Heartbeat_Cntr < 30 Then
                HTTP_Heartbeat_Cntr += 1
            Else
                Kill_HTTP_Server()
                Thread.Sleep(300)
                StartHttpServer()
                HTTP_Connected = False
                HTTP_Heartbeat_Cntr = 0
            End If
        End If



        If comOpen = True Then
            tbCommStatus.Text = "PORT OPEN"
            tbCommStatus.ForeColor = Color.Black
            tbCommStatus.BackColor = Color.Lime
        Else
            tbCommStatus.Text = "PORT CLOSED"
            tbCommStatus.BackColor = Color.LightYellow
            tbCommStatus.ForeColor = Color.Black
        End If

        If ModBusConnected = False Then
            connect2SMLC()
        End If
        If ModBusConnected = True And updateSatellite = False Then
            Try
                readRegisters(rxStartReg, rxMsgLen)
            Catch ex As Exception
            End Try
        End If

        If watchDogToSMLC < 10 Then
            watchDogToSMLC = watchDogToSMLC + 1
        Else
            watchDogToSMLC = 0
            If killWatchdog = False Then
                WD2SMLC_1(watchDogVal)
            End If
            If watchDogVal = 0 Then
                    watchDogVal = 1
                Else
                    watchDogVal = 0
                End If
                If killWatchdog = False Then
                    WD2SMLC()
                End If
            End If
        TB3.Text = watchDogVal & "," & killWatchdog
        dataDisplay()
        If demoModeRun = True Then
            DemoMode()
        End If

        txtBytes.Text = bytesRead.ToString()
        If bytesRead > 0 Then
            parseGuiMsg(guiBuffer, bytesRead)
            txtServerSts.Text = "GUI CONNECTED"
            guiWaitCntr = 100
            bytesRead = 0
        End If
        FormatDateTime(Now, DateFormat.GeneralDate)
        tbYear.Text = DateTime.Now.ToString("yyyy")
        tbMonth.Text = DateTime.Now.ToString("MM")
        tbDay.Text = DateTime.Now.ToString("dd")
        tbHour.Text = DateTime.Now.ToString("HH")

        tbLocDate.Text = FormatDateTime(Now, DateFormat.GeneralDate)

        If RunDataFlag = True Then
            Try
                objFile.WriteLine(System.DateTime.Now.Hour & ":" & System.DateTime.Now.Minute & ":" & System.DateTime.Now.Second & "," & crntSatInTrack _
                & "," & Format(X_Calc_Pos, "00.00") & "," & Format(rXPositionActual, "00.00") & "," & Format((X_Calc_Pos - rXPositionActual), "00.00") _
                & "," & Format(X_Calc_Vel, "00.00") & "," & Format(rXVelocityActual, "00.00") & "," & Format((X_Calc_Vel - rXVelocityActual), "00.00") _
                & "," & Format(Y_Calc_Pos, "00.00") & "," & Format(rYPositionActual, "00.00") & "," & Format((Y_Calc_Pos - rYPositionActual), "00.00") _
                & "," & Format(Y_Calc_Vel, "00.00") & "," & Format(rYVelocityActual, "00.00") & "," & Format((Y_Calc_Vel - rYVelocityActual), "00.00"))
                MyFileInfo = My.Computer.FileSystem.GetFileInfo(FileName)



                If MyFileInfo.Length / 1000 >= 10000 Then
                    LogStop()
                    LogStart(runTest)
                End If

            Catch ex As Exception
                Dim errMsg As String = "ERROR"
            End Try
        End If
    End Sub
    Private Sub addOneByte(indx As Integer, value As Integer)
        Dim valMode As Integer = 0
        '  If indx = 0 Then
        acuData(indx) = value
        '  End If
    End Sub
    Private Sub addInteger(indata As Integer, indx As Integer)
        Try
            acuData(indx) = indata 'Convert from short to 16 bit integer
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub addTwoBytes(indata As Single, indx As Integer)
        Try
            Dim byteArray() As Byte = BitConverter.GetBytes(indata) 'singleValue)
            ' Convert the byte array to a 16-bit short array
            Dim shortArray(byteArray.Length \ 2 - 1) As Short
            Buffer.BlockCopy(byteArray, 0, shortArray, 0, byteArray.Length)
            acuData(indx) = shortArray(1) 'Convert from short to 16 bit integer
            acuData(indx - 1) = shortArray(0)
            ' For Each value In acuData
            'lstWrite.Items.Add(value)
            ' Next
            '  ModClient.WriteMultipleRegisters(tbWriteAddr.Text, acuData)
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Function ConvertBytes2Single(Reg_1 As Integer, Reg_0 As Integer) As Single
        Dim register1 As Short
        Dim register2 As Short
        Dim combined As UInteger
        Dim uReg1 As UShort '
        Dim uReg2 As UShort
        ' Convert the 32-bit integer to a byte array
        Dim bytes() As Byte
        ' Convert the byte array to a float
        Dim result As Single
        register1 = Reg_1
        register2 = Reg_0
        If register2 < 0 Then
            uReg2 = BitConverter.ToUInt16(BitConverter.GetBytes(register2), 0)
        Else
            uReg2 = register2
        End If
        If register1 < 0 Then
            uReg1 = BitConverter.ToUInt16(BitConverter.GetBytes(register1), 0)
        Else
            uReg1 = register1
        End If
        ' Combine the two 16-bit registers into a 32-bit integer
        combined = CType(uReg1, UInteger) << 16 Or uReg2 'register2
        ' Convert the 32-bit integer to a byte array
        bytes = BitConverter.GetBytes(combined)
        ' Convert the byte array to a float
        result = BitConverter.ToSingle(bytes, 0)
        Return result ' = BitConverter.ToSingle(bytes, 0)
    End Function
    Private Sub checkAntennaStatus(ByVal status As UInt16)
        If status >= 32768 Then
            status = status - 32768
        Else

        End If
        If status >= 16384 Then
            status = status - 16384

        Else

        End If
        If status >= 8192 Then
            status = status - 8192
        End If
        If status >= 4096 Then
            status = status - 4096
        End If
        If status >= 2048 Then
            status = status - 2048
        End If
        If status >= 1024 Then
            status = status - 1024
        End If
        If status >= 512 Then
            status = status - 512
        End If
        If status >= 255 Then
            status = status - 256
        End If
        If status >= 128 Then
            status = status - 128
        End If
        If status >= 64 Then
            status = status - 64
        End If
        If status >= 32 Then
            status = status - 32
        End If
        If status >= 16 Then
            status = status - 16

        Else
            MoveComlete = False

        End If
        If status >= 8 Then
            status = status - 8

        Else

        End If
        If status >= 4 Then
            status = status - 4

        Else

        End If
    End Sub
    Private Sub checkMode(ByVal status As UInt16)
        antMode = 0
        bWatchdog = 0
        If status >= 32768 Then
            status = status - 32768
        End If
        If status >= 16384 Then
            status = status - 16384
        End If
        If status >= 8192 Then
            status = status - 8192
            cb_Stow.Checked = True
            antMode = 16
        Else
            cb_Stow.Checked = False

        End If
        If status >= 4096 Then
            status = status - 4096
        End If
        If status >= 2048 Then
            status = status - 2048
        End If
        If status >= 1024 Then
            status = status - 1024
            'Tracing
            cb_Track.Checked = True
            antMode = 4

        Else
            cb_Track.Checked = False
        End If
        If status >= 512 Then
            status = status - 512
            'ManPoint
            cb_Manual.Checked = True
            antMode = 2
        Else
            cb_Manual.Checked = False
        End If
        If status >= 255 Then
            status = status - 256
            'STANDBY
            cb_Stop.Checked = True
            antMode = 1
        Else
            cb_Stop.Checked = False
        End If
        If status >= 128 Then
            status = status - 128
        End If
        If status >= 64 Then
            status = status - 64
            'Stow
        End If
        If status >= 32 Then
            status = status - 32
            'Search
        End If
        If status >= 16 Then
            status = status - 16
            'Test

        End If
        If status >= 8 Then
            status = status - 8

        End If
        If status >= 4 Then
            status = status - 4

        End If
        If status >= 2 Then
            status = status - 2
        End If
        bWatchdog = status

    End Sub

    Private Sub checkSysStatus(ByVal status As UInt16)
        cb_SMLC.Checked = False
        If status >= 32768 Then
            status = status - 32768
            cbSoftLoad.Checked = True
            '  cbSoftLoad.BackColor = Color.Lime
        Else
            cbSoftLoad.Checked = False
            ' cbSoftLoad.BackColor = Color.DarkGreen
        End If
        If status >= 16384 Then
            status = status - 16384
            cb_SoftStop.Checked = True
            '   cb_SoftStop.BackColor = Color.LightCoral
        Else
            cb_SoftStop.Checked = False
            '   cb_SoftStop.BackColor = Color.DarkRed
        End If
        If status >= 8192 Then
            status = status - 8192
        End If
        If status >= 4096 Then
            status = status - 4096
        End If
        If status >= 2048 Then
            status = status - 2048
        End If
        If status >= 1024 Then
            status = status - 1024
        End If
        If status >= 512 Then
            status = status - 512
        End If
        If status >= 255 Then
            status = status - 256
        End If
        If status >= 128 Then
            status = status - 128
        End If
        If status >= 64 Then
            status = status - 64
        End If
        If status >= 32 Then
            status = status - 32
        End If
        If status >= 16 Then
            status = status - 16
            MoveComlete = True
            cb_Move.Checked = True
            '   cb_Move.BackColor = Color.Lime
        Else
            MoveComlete = False
            cb_Move.Checked = False
            '   cb_Move.BackColor = Color.DarkGreen
        End If
        If status >= 8 Then
            status = status - 8
            cbSystemReady.Checked = True
            '  cbSystemReady.BackColor = Color.Lime
        Else
            cbSystemReady.Checked = False
            '  cbSystemReady.BackColor = Color.DarkGreen
        End If
        If status >= 4 Then
            status = status - 4
            cb_SMLC.Checked = True
            '    cb_SMLC.BackColor = Color.LightCoral
        Else
            cb_SMLC.Checked = False
            '   cb_SMLC.BackColor = Color.DarkRed
        End If
    End Sub
    Private Sub readRegisters(startReg As Integer, msgLen As Integer)
        Dim RegVals As Integer()
        Try
            RegVals = ModClient.ReadHoldingRegisters(startReg, msgLen)
            If RegVals.Length > 0 Then
                systemStatus = Math.Abs(RegVals(0))
                checkSysStatus(systemStatus)
                antennaStatus = Math.Abs(RegVals(1))
                checkAntennaStatus(antennaStatus)
                rXPositionActual = ConvertBytes2Single(RegVals(3), RegVals(2))
                rXVelocityActual = ConvertBytes2Single(RegVals(5), RegVals(4))
                rYPositionActual = ConvertBytes2Single(RegVals(7), RegVals(6))
                rYVelocityActual = ConvertBytes2Single(RegVals(9), RegVals(8))
                SmlcMode = Math.Abs(RegVals(10))
                rXCommandedPos = ConvertBytes2Single(RegVals(13), RegVals(12))
                rYCommandedPos = ConvertBytes2Single(RegVals(15), RegVals(14))



                checkMode(SmlcMode)

                X_Pos_Err = X_Calc_Pos - rXPositionActual
                Y_Pos_Err = Y_Calc_Pos - rYPositionActual
                X_Vel_Err = X_Calc_Vel - rXVelocityActual
                Y_Vel_Err = Y_Calc_Vel - rYVelocityActual
                tb_X_Pos_Err.Text = Format(X_Pos_Err, "00.00")
                tb_X_Vel_Err.Text = Format(X_Vel_Err, "00.00")
                tb_Y_Pos_Err.Text = Format(Y_Pos_Err, "00.00")
                tb_Y_Vel_Err.Text = Format(Y_Vel_Err, "00.00")
                tb_XPos.Text = Format(rXPositionActual, "00.00")
                tb_XVel.Text = Format(rXVelocityActual, "00.00")
                tb_YPos.Text = Format(rYPositionActual, "00.00")
                tb_YVel.Text = Format(rYVelocityActual, "00.00")
            End If

        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))

        End Try
    End Sub
    Private Sub AcuMsg() 'NIK
        connectSts = 0
        If comOpen = True Then
            connectSts = 2
        End If
        If GpsDataValid = True Then
            connectSts = connectSts Or 4
        End If


        If ModBusConnected = True Then
            connectSts = connectSts Or 1
        End If

        acuStsMsg(0) = &HA1
        acuStsMsg(1) = 78
        acuStsMsg(2) = antMode  'activeMode 'SmlcMode '' 
        acuStsMsg(3) = connectSts

        num = antennaStatus ' * 100 'systemByte * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(4) = byteArray(1)
        acuStsMsg(5) = byteArray(0)

        num = systemStatus ' * 100 'systemByte * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(6) = byteArray(1)
        acuStsMsg(7) = byteArray(0)
        num = dbAzReport * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(8) = byteArray(1)
        acuStsMsg(9) = byteArray(0)

        num = X_Calc_Pos * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(10) = byteArray(1)
        acuStsMsg(11) = byteArray(0)

        num = rXPositionActual * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(12) = byteArray(1)
        acuStsMsg(13) = byteArray(0)

        num = X_Pos_Err * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(14) = byteArray(1)
        acuStsMsg(15) = byteArray(0)

        num = X_Calc_Vel * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(16) = byteArray(1)
        acuStsMsg(17) = byteArray(0)
        num = rXVelocityActual * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(18) = byteArray(1)
        acuStsMsg(19) = byteArray(0)

        num = X_Vel_Err * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(20) = byteArray(1)
        acuStsMsg(21) = byteArray(0)

        'num = El_Trgt * 100
        num = dbElReport * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(22) = byteArray(1)
        acuStsMsg(23) = byteArray(0)

        num = Y_Calc_Pos * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(24) = byteArray(1)
        acuStsMsg(25) = byteArray(0)

        num = rYPositionActual * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(26) = byteArray(1)
        acuStsMsg(27) = byteArray(0)

        num = Y_Pos_Err * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(28) = byteArray(1)
        acuStsMsg(29) = byteArray(0)

        num = Y_Calc_Vel * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(30) = byteArray(1)
        acuStsMsg(31) = byteArray(0)

        num = rYVelocityActual * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(32) = byteArray(1)
        acuStsMsg(33) = byteArray(0)

        num = Y_Vel_Err * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(34) = byteArray(1)
        acuStsMsg(35) = byteArray(0)


        num = Val(TxtLocLat.Text) * 100 'LocLatDeg * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(36) = byteArray(1)
        acuStsMsg(37) = byteArray(0)


        num = Val(TxtLocLon.Text) * 100 'LocLonDeg * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(38) = byteArray(1)
        acuStsMsg(39) = byteArray(0)

        num = Val(TxtLocAlt.Text) * 100 'GpsAltitude * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(40) = byteArray(1)
        acuStsMsg(41) = byteArray(0)

        num = dbYaw * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(42) = byteArray(1)
        acuStsMsg(43) = byteArray(0)

        num = dbPitch * 100
        byteArray = BitConverter.GetBytes(num) 'Val(TB_RxBand1.Text) * 100)
        acuStsMsg(44) = byteArray(1)
        acuStsMsg(45) = byteArray(0)

        num = dbRoll * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(46) = byteArray(1)
        acuStsMsg(47) = byteArray(0)


        Dim byteVal As Byte = CByte((locTimeZone Mod 256 + 256) Mod 256)
        acuStsMsg(48) = byteVal
        num = yearUTC
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(49) = byteArray(1)
        acuStsMsg(50) = byteArray(0)

        acuStsMsg(51) = monthUTC
        acuStsMsg(52) = dayUTC
        acuStsMsg(53) = hourUTC
        acuStsMsg(54) = minUTC
        acuStsMsg(55) = secUTC
        num = msecUTC
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(56) = byteArray(1)
        acuStsMsg(57) = byteArray(0)
        acuStsMsg(58) = lastCmd

        acuStsMsg(59) = lastCmdSts
        num = azOffset * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(60) = byteArray(1)
        acuStsMsg(61) = byteArray(0)
        num = elOffset * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(62) = byteArray(1)
        acuStsMsg(63) = byteArray(0)

        num = gdSatAzVel * 100
        If gdSatAzVel <> 0 Then
            Dim test As Integer = 345
        End If
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(64) = byteArray(1)
        acuStsMsg(65) = byteArray(0)
        num = gdSatElVel * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(66) = byteArray(1)
        acuStsMsg(67) = byteArray(0)

        num = xOffset * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(68) = byteArray(1)
        acuStsMsg(69) = byteArray(0)

        num = yOffset * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(70) = byteArray(1)
        acuStsMsg(71) = byteArray(0)

        num = SmlcTmrInterval
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(72) = byteArray(1)
        acuStsMsg(73) = byteArray(0)

        num = dbX_UpTravel_Lim * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(74) = byteArray(1)
        acuStsMsg(75) = byteArray(0)

        num = dbY_UpTravel_Lim * 100
        byteArray = BitConverter.GetBytes(num)
        acuStsMsg(76) = byteArray(1)
        acuStsMsg(77) = byteArray(0)

    End Sub


    Private Sub connect2SMLC()
        ModClient = New ModbusClient(txtIpAddress.Text, Val(txtPort.Text))
        ModClient.IPAddress = txtIpAddress.Text
        ModClient.Port = Val(txtPort.Text)
        ModClient.NumberOfRetries = 5
        ModClient.ConnectionTimeout = 5000
        lblEthSts.Text = "Connecting" 'Connecting. "ATTENTION! NO SMLC!"
        Try
            ModClient.Connect() ' NIK
            If ModClient.Connected Then
                lblEthSts.Text = "Connected"
                BTN_Connect.Enabled = False
                btnDisconnect.Enabled = True
                tmrRun.Enabled = True
                ModBusConnected = True
            Else
                lblEthSts.Text = "Error Connection!"
                smlcTmr.Enabled = False
            End If
        Catch ex As Exception
            lblEthSts.Text = "Error Connection!"
            smlcTmr.Enabled = False
        End Try
    End Sub
    Private Sub BTN_Connect_Click_1(sender As Object, e As EventArgs) Handles BTN_Connect.Click
        ModClient = New ModbusClient(txtIpAddress.Text, Val(txtPort.Text))
        ModClient.IPAddress = txtIpAddress.Text
        ModClient.Port = Val(txtPort.Text)
        ModClient.NumberOfRetries = 5
        ModClient.ConnectionTimeout = 5000
        lblEthSts.Text = "Connecting"
        Try
            ModClient.Connect()

            If ModClient.Connected Then
                lblEthSts.Text = "Connected"
                BTN_Connect.Enabled = False
                btnDisconnect.Enabled = True
                ' tmrRun.Enabled = True
                ModBusConnected = True
            End If
        Catch ex As Exception
            lblEthSts.Text = "Error Connection!"
        End Try
    End Sub

    Public Sub AngToByte(ByVal angle As Double) ' As Byte ' C
        If angle < 0 Then angle = angle + 360
        Dim intData As UShort = 0
        intData = CUInt(angle * 100)
        AngByte = BitConverter.GetBytes(intData)
        '  frmMain.TB1.Text = "0= " & AngByte(0).ToString & ",1= " & AngByte(1).ToString & ", intData = " & intData
    End Sub

    Public Sub CHECKSUM(ByVal inmsg As Object, ByVal bytecnt As Integer)
        Dim X As Integer
        Dim Y
        Dim z
        Dim i_byte1 As Long
        Dim i_byte2 As Long
        i_byte1 = 0
        i_byte1 = 0

        If sum1 = 0 Then
            i_byte1 = inmsg(0) * 256 + inmsg(1)
            i_byte2 = inmsg(2) * 256 + inmsg(3)
            sum1 = i_byte1 + i_byte2
            If sum1 > 65536 Then sum1 = sum1 - 65535
        End If
        For X = 4 To bytecnt Step 2
            i_byte1 = inmsg(X) * 256 + inmsg(X + 1)
            sum1 = sum1 + i_byte1
            If sum1 > 65536 Then sum1 = sum1 - 65535
        Next X
        ' IntVal = CInt(sum1)
        sum1 = sum1 Xor &HFFFF
        'If sum1 < 0 Then sum1 = sum1 + 65536
        Y = sum1 / 256

        csumbyte2 = CByte(Y - 0.5) 'System.Convert.ToByte(Y - 0.5) 'CByte(Y - 0.5)
        z = (Y - csumbyte2) 'Format(, "##0.0000")
        z = (z * 256) ' - 0.5
        If z > 255 Then
            z = 255
        End If

        ' csumbyte3 = CByte(z - 0.5)
        csumbyte3 = System.Convert.ToByte(z)
    End Sub

    Private Function azel_to_xyz(az As Double, el As Double) As Tuple(Of Double, Double, Double)
        Dim azRad As Double = 0.0
        Dim elRad As Double = 0.0
        Dim xRet As Double = 0.0
        Dim yRet As Double = 0.0
        Dim zRet As Double = 0.0
        'Convert to radians
        azRad = (az) * (Math.PI / 180) '+ xSlamRange) 
        elRad = (el) * (Math.PI / 180) ' + ySlamRange

        zRet = Math.Cos(elRad)
        yRet = Math.Asin(Math.Sin(azRad) * Math.Cos(elRad)) ' This is xRet
        xRet = Math.Atan(Math.Cos(azRad) * Math.Cos(elRad) / Math.Sin(elRad)) ' this Is yRet 

        Dim X As Double = Math.Asin(Math.Sin(azRad) * Math.Cos(elRad))
        Dim Y As Double = Math.Atan(Math.Cos(azRad) * Math.Cos(elRad) / Math.Sin(elRad)) '
        Dim Z As Double = Math.Cos(elRad)

        xRet = xRet * (180.0 / Math.PI) * -1
        yRet = yRet * (180.0 / Math.PI)
        zRet = zRet * (180.0 / Math.PI)
        Return New Tuple(Of Double, Double, Double)(xRet, yRet, zRet)

    End Function

    Public Sub LogStart(ByVal testType As Integer)

        Dim MyDay As String = ""
        Dim MyYear As String = ""
        Dim MyMonth As String = ""
        MyDay = System.DateTime.Now.Day    'Format(MyDate, "dd")
        MyMonth = System.DateTime.Now.Month 'Format(MyDate, "MM")
        MyYear = System.DateTime.Now.Year  'Format(MyDate, "yy")
        Try
            '
            FileName = DirNameRun & "Log_" & MyMonth & "_" & MyDay & "_" & MyYear & "_" & System.DateTime.Now.Hour & "_" & System.DateTime.Now.Minute & "_" & System.DateTime.Now.Second & ".txt"
            If Not System.IO.Directory.Exists(DirNameRun) Then System.IO.Directory.CreateDirectory(DirNameRun)
            objFile = New System.IO.StreamWriter(FileName)
            objFile.WriteLine("Started: " & MyMonth & "_" & MyDay & "_" & MyYear & "_" & System.DateTime.Now.Hour & "_" & System.DateTime.Now.Minute & "_" & System.DateTime.Now.Second)
            objFile.WriteLine("Time, SAT_NAME, X_CMD_POS, X_CRNT_POS, X_POS_ERR, Y_CMD_POS, Y_CRNT_POS, Y_POS_ERR")
            RunDataFlag = True
        Catch e As IOException
            MsgBox("Can not create file. Err: " + e.Message, MsgBoxStyle.DefaultButton1, "ERROR")
        End Try
    End Sub
    Public Sub LogStop()
        objFile.Close()
        ' tmrRun.Enabled = False
    End Sub
    Private Sub runLog(ByVal run As Boolean) ' NIK
        '  RunDataFlag = run
        If RunDataFlag = False Then
            LogStart(runTest)

        Else
            RunDataFlag = False
            LogStop()
        End If
    End Sub

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click
        ModClient.Disconnect()
        lblEthSts.Text = "Disconnected"
        ' tmrRun.Enabled = False
        BTN_Connect.Enabled = True
        btnDisconnect.Enabled = False
        ModBusConnected = False
    End Sub
    Private Sub readInv()
        Try
            Dim lines() As String = File.ReadAllLines(invPath)
            '    inventoryStr = lines(0) ' As String ' = "04.08.25.01.SN002"
            inventoryStr = "04.23.26_V49_004"
            Me.appName = Me.appName + "  " + inventoryStr
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub readCnfg()
        Try
            Dim lines() As String = File.ReadAllLines(cnfgPath)
            TxtLocLon.Text = lines(0)
            TxtLocLat.Text = lines(1)
            TxtLocAlt.Text = lines(2)
            TxtSatLon.Text = lines(3)
            TxtYaw.Text = lines(4)
            TxtPitch.Text = lines(5)
            TxtRoll.Text = lines(6)
            timeZoneId = lines(7)

            tbTimeZone.Text = timeZoneId
            lat = Val(TxtLocLat.Text)
            lon = Val(TxtLocLon.Text)
            alt = Val(TxtLocAlt.Text)
            If timeZoneId = "Pacific Standard Time" Then
                locTimeZone = -8
            ElseIf timeZoneId = "Mountain Standard Time" Then
                locTimeZone = -7
            ElseIf timeZoneId = "Central America Standard Time" Then
                locTimeZone = -6
            ElseIf timeZoneId = "Eastern Standard Time" Then
                locTimeZone = -5
            End If
            offsetHours = locTimeZone
            dbYaw = Val(TxtYaw.Text)
            dbPitch = Val(TxtPitch.Text)
            dbRoll = Val(TxtRoll.Text)
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub readOffsets()
        Try
            Dim lines() As String = File.ReadAllLines(offsetsPath)
            tbAzOff.Text = lines(0)
            tbElOff.Text = lines(1)
            azOffset = Val(tbAzOff.Text)
            elOffset = Val(tbElOff.Text)

        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub readXY_Offsets()
        Try
            Dim lines() As String = File.ReadAllLines(xyOffsetsPath)
            tbX_Off.Text = lines(0)
            tbY_Off.Text = lines(1)
            xOffset = Val(tbX_Off.Text)
            yOffset = Val(tbY_Off.Text)

        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub writeInv(acuInventory As String)
        Try
            Using writer As New StreamWriter(invPath)
                writer.WriteLine(acuInventory)
            End Using
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub writeCnfg()
        Try
            Using writer As New StreamWriter(cnfgPath)
                writer.WriteLine(TxtLocLon.Text)
                writer.WriteLine(TxtLocLat.Text)
                writer.WriteLine(TxtLocAlt.Text)
                writer.WriteLine(TxtSatLon.Text)
                writer.WriteLine(TxtYaw.Text)
                writer.WriteLine(TxtPitch.Text)
                writer.WriteLine(TxtRoll.Text)
                writer.WriteLine(timeZoneId)
                writer.WriteLine(azOffset.ToString())
                writer.WriteLine(elOffset.ToString())
            End Using
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub

    Private Sub writeOffsets()
        Try
            Using writer As New StreamWriter(offsetsPath)
                writer.WriteLine(azOffset.ToString())
                writer.WriteLine(elOffset.ToString())
            End Using
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub write_XY_Offsets()
        Try
            Using writer As New StreamWriter(xyOffsetsPath)
                writer.WriteLine(xOffset.ToString())
                writer.WriteLine(yOffset.ToString())
            End Using
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub send2SMLC()
        If antMode = TRACKING Then
            gd_X_FilterVelDeg = BBordner.ManageTrackFilter(AZIMUTH, X_Calc_Pos, rXPositionActual)
            gd_Y_FilterVelDeg = BBordner.ManageTrackFilter(ELEVATION, Y_Calc_Pos, rYPositionActual)
            X_Calc_Vel = gd_X_FilterVelDeg
            Y_Calc_Vel = gd_Y_FilterVelDeg
        End If
        If seqNumber < 65534 Then
            seqNumber += 1
        Else
            seqNumber = 0
        End If
        addOneByte(0, antMode)
        addInteger(bWatchdog, 1)
        addInteger(bWatchdog, 2)
        addTwoBytes(X_Calc_Pos, 3)
        addTwoBytes(X_Calc_Vel, 5)
        addTwoBytes(Y_Calc_Pos, 7)
        addTwoBytes(Y_Calc_Vel, 9)
        addTwoBytes(dbAzTrgt, 11)
        addTwoBytes(dbElTrgt, 13)
        addTwoBytes(0.0, 15)
        addTwoBytes(X_Accel, 17)
        addTwoBytes(Y_Accel, 19)
        addInteger(monthUTC, 22)
        addInteger(dayUTC, 23)
        addInteger(yearUTC, 24)
        addInteger(hourUTC, 25)
        addInteger(minUTC, 26)
        addInteger(secUTC, 27)
        addInteger(msecUTC, 28)
        addInteger(seqNumber, 29)
        X_Accel = 10
        Y_Accel = 10

        If ModBusConnected = True Then
            Try
                ModClient.WriteMultipleRegisters(1, acuData)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
            ' Else
            '    If antMode = 1 Then trackCmd()
        End If
    End Sub

    Private Sub WD2SMLC()
        Hand2Shake = bWatchdog
        If ModBusConnected = True Then
            Try
                ModClient.WriteSingleRegister(2, Hand2Shake)
                '  ModClient.WriteMultipleRegisters(2, sendHand)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub
    Private Sub WD2SMLC_1(wdBit As Integer) '             watchDogToSMLC =
        If ModBusConnected = True Then
            Try
                ' ModClient.WriteSingleRegister(2, wdBit)

            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub

    Public Function Calc_AzElRng(Lat As Double) As Double
        Dim vect_rx, vect_ry, vect_rz
        Dim top_s, top_e, top_z

        vect_rx = SatX - ObsX
        vect_ry = SatY - ObsY
        vect_rz = SatZ - ObsZ
        top_s = Math.Sin(Lat * deg2rad) * Math.Cos(ThetaObsPos) * vect_rx + Math.Sin(Lat * deg2rad) * Math.Sin(ThetaObsPos) * vect_ry - Math.Cos(Lat * deg2rad) * vect_rz
        top_e = -Math.Sin(ThetaObsPos) * vect_rx + Math.Cos(ThetaObsPos) * vect_ry
        top_z = Math.Cos(Lat * deg2rad) * Math.Cos(ThetaObsPos) * vect_rx + Math.Cos(Lat * deg2rad) * Math.Sin(ThetaObsPos) * vect_ry + Math.Sin(Lat * deg2rad) * vect_rz
        SatRng = Math.Sqrt(vect_rx * vect_rx + vect_ry * vect_ry + vect_rz * vect_rz)
        If top_s <> 0 Then SatAz = Math.Atan(-top_e / top_s) * dev180_pi
        If (SatRng <> 0) Then SatEl = Math.Asin(top_z / SatRng) * dev180_pi
        If (top_s > 0) Then SatAz = SatAz + 180
        If (top_s < 0) Then SatAz = SatAz + 360
        TxtSatAz.Text = Format(SatAz, "##0.00")
        TxtSatEl.Text = Format(SatEl, "##0.00")
        Return True
    End Function
    Private Sub SoftReset2SMLC()
        tb_AzTrgt.Text = Format(0.0, "##0.00")
        tb_ElTrgt.Text = Format(90.0, "##0.00")
        tb_X_Vel.Text = Format(5.0, "#0.00")
        tb_Y_Vel.Text = Format(5.0, "#0.00")
        tb_X_Trgt.Text = Format(0.0, "#0.00")
        tb_Y_Trgt.Text = Format(0.0, "#0.00")
        If seqNumber < 65534 Then
            seqNumber += 1
        Else
            seqNumber = 0
        End If
        addOneByte(0, antMode)
        addTwoBytes(Val(tb_X_Trgt.Text), 3)
        addTwoBytes(Val(tb_X_Vel.Text), 5)
        addTwoBytes(Val(tb_Y_Trgt.Text), 7)
        addTwoBytes(Val(tb_Y_Vel.Text), 9)
        addTwoBytes(Val(tb_AzTrgt.Text), 11)
        addTwoBytes(Val(tb_ElTrgt.Text), 13)
        addInteger(monthUTC, 22)
        addInteger(dayUTC, 23)
        addInteger(yearUTC, 24)
        addInteger(hourUTC, 25)
        addInteger(minUTC, 26)
        addInteger(secUTC, 27)
        addInteger(msecUTC, 28)
        addInteger(seqNumber, 29)
        If ModBusConnected = True Then
            Try
                ModClient.WriteMultipleRegisters(1, acuData)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub
    Private Sub stow2SMLC()
        '  tb_AzTrgt.Text = Format(0.0, "##0.00")
        '  tb_ElTrgt.Text = Format(90.0, "##0.00")
        '  tb_X_Vel.Text = Format(5.0, "#0.00")
        '  tb_Y_Vel.Text = Format(5.0, "#0.00")
        ' tb_X_Trgt.Text = Format(0.0, "#0.00")
        ' tb_Y_Trgt.Text = Format(0.0, "#0.00")
        X_Calc_Pos = 0.0
        Y_Calc_Pos = 0.0
        If seqNumber < 65534 Then
            seqNumber += 1
        Else
            seqNumber = 0
        End If
        addOneByte(0, antMode)
        addTwoBytes(0.0, 3)
        addTwoBytes(X_Calc_Pos, 3)
        addTwoBytes(5.0, 5)
        addTwoBytes(Y_Calc_Pos, 7)
        addTwoBytes(5.0, 9)
        addTwoBytes(Val(tb_AzTrgt.Text), 11)
        addTwoBytes(Val(tb_ElTrgt.Text), 13)
        addTwoBytes(0.0, 15)
        addInteger(monthUTC, 22)
        addInteger(dayUTC, 23)
        addInteger(yearUTC, 24)
        addInteger(hourUTC, 25)
        addInteger(minUTC, 26)
        addInteger(secUTC, 27)
        addInteger(msecUTC, 28)
        addInteger(seqNumber, 29)
        If ModBusConnected = True Then
            Try
                ModClient.WriteMultipleRegisters(1, acuData)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub
    Private Sub stop2SMLC()
        If seqNumber < 65534 Then
            seqNumber += 1
        Else
            seqNumber = 0
        End If
        addOneByte(0, antMode)
        addTwoBytes(Val(tb_X_Trgt.Text), 3)
        addTwoBytes(Val(tb_X_Vel.Text), 5)
        addTwoBytes(Val(tb_Y_Trgt.Text), 7)
        addTwoBytes(Val(tb_Y_Vel.Text), 9)
        addTwoBytes(Val(tb_AzTrgt.Text), 11)
        addTwoBytes(Val(tb_ElTrgt.Text), 13)
        addTwoBytes(0.0, 15)
        addInteger(monthUTC, 22)
        addInteger(dayUTC, 23)
        addInteger(yearUTC, 24)
        addInteger(hourUTC, 25)
        addInteger(minUTC, 26)
        addInteger(secUTC, 27)
        addInteger(msecUTC, 28)
        addInteger(seqNumber, 29)
        If ModBusConnected = True Then
            Try
                ModClient.WriteMultipleRegisters(1, acuData)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub
    Private Sub GUI_STOW_RCVD()
        antMode = STOW
        activeMode = STOW
        lastCmdSts = 0
        lastCmd = 5
        stow2SMLC()
    End Sub
    Public Sub GUI_BB_RQST_CMD()
        ANT_BB_SEND_CMD(gdAZ_BBordnerAlpha, gdAZ_BBordnerBeta, gdAZ_BBordnerBeta2, gdEL_BBordnerAlpha, gdEL_BBordnerBeta, gdEL_BBordnerBeta2)
    End Sub


    Private Sub GUI_SOFT_RESET()
        antMode = RESET
        activeMode = RESET
        SoftReset2SMLC()
        antMode = STANDBY
        activeMode = STANDBY
        If demoModeRun = True Then
            demoModeRun = False
            DemoStep = 0
        End If
        lastCmdSts = 0
        lastCmd = RESET
        stop2SMLC()
    End Sub

    Private Sub sendAutotrack(xTrgt As Double, xVel As Double, yTrgt As Double, yVel As Double, azTrgt As Double, elTrgt As Double)
        If seqNumber < 65534 Then
            seqNumber += 1
        Else
            seqNumber = 0
        End If
        'TB2.Text = bWatchdog
        addOneByte(0, antMode)
        addInteger(bWatchdog, 1) '
        addTwoBytes(xTrgt, 3)
        addTwoBytes(xVel, 5)
        addTwoBytes(yTrgt, 7)
        addTwoBytes(yVel, 9)
        addTwoBytes(azTrgt, 11)
        addTwoBytes(elTrgt, 13)
        addTwoBytes(0, 15)
        addInteger(monthUTC, 22)
        addInteger(dayUTC, 23)
        addInteger(yearUTC, 24)
        addInteger(hourUTC, 25)
        addInteger(minUTC, 26)
        addInteger(secUTC, 27)
        addInteger(msecUTC, 28)
        addInteger(seqNumber, 29)
        '     Try
        '     ModClient.WriteMultipleRegisters(2, Hand2Shake)
        '   Catch ex As Exception
        '    MessageBox.Show(String.Format("Error: {0}", ex.Message))
        '    End Try
        If ModBusConnected = True Then
            Try
                '     ModClient.WriteMultipleRegisters(2, Hand2Shake)
                ModClient.WriteMultipleRegisters(1, acuData)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error: {0}", ex.Message))
            End Try
        End If
    End Sub
    Private Sub modeSelect(ByVal mode As Integer)
        '   If mode = 1 Then
        If activeMode = DEMO Then
            cb_Demo.Checked = True
            '   cb_Demo.BackColor = Color.Cyan
        Else
            cb_Demo.Checked = False
            '   cb_Demo.BackColor = Color.DarkBlue
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)

        RunDataFlag = False
        LogStop()

    End Sub
    Private Sub btnDemo_Click(sender As Object, e As EventArgs)
        If demoModeRun = False Then
            demoModeRun = True
            DemoStep = 1
            activeMode = DEMO
        End If
    End Sub
    Private Sub connect_GPS()
        Dim SerComm As New SerialPort
        Try
            If SerComm.IsOpen = True Then
                SerComm.Close()
            End If
            With SerComm
                .ParityReplace = &H3B                    ' replace ";" when parity error occurs 
                .PortName = "COM2" '"comboPorts.Text
                .BaudRate = "9600"
                .Parity = Parity.None
                .DataBits = "8" ' 8
                .StopBits = StopBits.One 'CInt(cobStopBits.Text) 'IO.Ports.StopBits.One
                .Handshake = Handshake.None
                .NewLine = vbCrLf       ' NMEA sentences end with CRLF
                .DtrEnable = True       ' Many GPS receivers require DTR enabled
                .RtsEnable = True
                .ReadTimeout = 1000
                '   .Encoding = Encoding.ASCII
                '   AddHandler .DataReceived, AddressOf DoUpdate ' DataReceivedHandler GPS_DataReceived '
            End With
            GpsSerial = SerComm
            GpsSerial.Open()
            comOpen = GpsSerial.IsOpen

            If comOpen = True Then
                tbCommStatus.Text = "PORT OPEN"
                tbCommStatus.ForeColor = Color.Black
                tbCommStatus.BackColor = Color.LightGreen

                '   GpsThread = New Thread(AddressOf DoUpdate)
                '   GpsThread.IsBackground = True
                '  GpsThread.Start()
                ' AddHandler GpsSerial.DataReceived, AddressOf DoUpdate
            Else
                tbCommStatus.Text = "CLOSED"
                tbCommStatus.BackColor = Color.LightYellow
                tbCommStatus.ForeColor = Color.Black
                comOpen = False
            End If
            btnComOpen.Text = "CLOSE"

        Catch ex As Exception
            comOpen = False
            '       MsgBox("Error Open: " & ex.Message)
        End Try
    End Sub
    Public Sub Timing_Init()
        UtcAtLastFix = DateTime.UtcNow
        MonoAtLastFix = Stopwatch.GetTimestamp()
        hasGpsFix = False
    End Sub

    Public Function parseGpsMsg(ByVal msg As String) As Boolean
        Dim bPosRead As Boolean = False
        Dim words() As String = Split(msg, ",")
        Dim SN_hampshire As String
        Dim EW_hampshire As String
        gpsDataRcvd = True
        gpsPortWatchDog = 0
        Select Case words(0)
            Case "$GPGGA", "$GNGGA"
                GpsAltitude = words(9)
                GpsSatellites = words(7)
                bPosRead = True
            Case "$GPRMC", "$GNRMC"
                DecodeGPRMC(msg)
                bPosRead = True
            Case "$GPGLL", "$GNGLL"
                If words(1) <> "" Then
                    LocLatDeg = toDecimal(words(1))
                End If
                SN_hampshire = words(2)
                If SN_hampshire = "S" Then
                    LocLatDeg = -LocLatDeg
                End If
                If words(3) <> "" Then
                    LocLonDeg = toDecimal(words(3))
                End If
                EW_hampshire = words(4)
                If EW_hampshire = "W" Then
                    LocLonDeg = -LocLonDeg
                End If
                GpsUtcTime = words(5)
                Dim dataValid As String = words(6)
                If dataValid = "A" Then
                    GpsDataValid = True
                    'parseUtcTime(msg)
                    'End If
                ElseIf dataValid = "V" Then
                    GpsDataValid = False
                End If
                bPosRead = True
            Case "$GPRMA"
                '  LocLatDeg = toDecimal(words(2))
                ' LocLonDeg = toDecimal(words(4))
                'LogSentence$ = Now & ":" & sentence
                bPosRead = True
        End Select
        processGpsData()
        gpsDataRcvd = False
        Return bPosRead
    End Function

    Public Sub DecodeGPRMC(ByVal msg As String)
        Dim p() = msg.Split(","c)
        If p(2) = "A" Then
            GpsDataValid = True
            ' --- Normalize TIME (HHmmss.fff) -------------------
            Dim timeRaw = p(1)
            If timeRaw.Contains("."c) Then
                Dim t = timeRaw.Split("."c)
                timeRaw = t(0) & "." & t(1).PadRight(3, "0"c).Substring(0, 3)
            Else
                timeRaw &= ".000"
            End If

            ' --- Parse UTC Date + Time -------------------------
            gpsTime = DateTime.ParseExact(timeRaw, "HHmmss.fff", CultureInfo.InvariantCulture)
            utcDate = DateTime.ParseExact(p(9), "ddMMyy", CultureInfo.InvariantCulture)
            gpsDateTime = utcDate.Date + gpsTime.TimeOfDay

            Timing_UpdateGpsFix(gpsDateTime)

            hourGPS = Integer.Parse(timeRaw.Substring(0, 2))
            minGPS = Integer.Parse(timeRaw.Substring(2, 2))
            secGPS = Integer.Parse(timeRaw.Substring(4, 2))
            ' --- Parse coordinates -----------------------------
            LocLatDeg = NmeaToDecimal(p(3), p(4))
            LocLonDeg = NmeaToDecimal(p(5), p(6))
            ' --- Speed & course --------------------------------
            '    SpeedKnots = Double.Parse(p(7), CultureInfo.InvariantCulture)
            ' Course = Double.Parse(p(8), CultureInfo.InvariantCulture)
            '  tbGrndCourse.Text = Course.ToString
            '  tbGrndSpeed.Text = SpeedKnots.ToString
        Else
            ' GPS INVALID
            GpsDataValid = False
            If hasGpsFix Then
                ' Use monotonic UTC
                gpsDateTime = Timing_GetUtcNow()
            Else
                ' First time ever: initialize from system UTC
                UtcAtLastFix = DateTime.UtcNow
                MonoAtLastFix = Stopwatch.GetTimestamp()
                hasGpsFix = True

                gpsDateTime = UtcAtLastFix
            End If
            ' Manual coordinates
            LocLatDeg = Val(TxtLocLat.Text)
            LocLonDeg = Val(TxtLocLon.Text)
            tbGpsValid.Text = "Invalid"
            TxtLocLon.Enabled = True
            TxtLocLat.Enabled = True
            TxtLocAlt.Enabled = True
            lat = Val(TxtLocLat.Text)
            lon = Val(TxtLocLon.Text)
            alt = Val(TxtLocAlt.Text)
        End If
        processGpsData()

    End Sub
    Function ToJulianDate(dt As DateTime) As Double
        Dim year As Integer = dt.Year
        Dim month As Integer = dt.Month

        If month <= 2 Then
            year -= 1
            month += 12
        End If

        Dim A As Integer = year \ 100
        Dim B As Integer = 2 - A + (A \ 4)

        Dim jd As Double =
        Math.Floor(365.25 * (year + 4716)) +
        Math.Floor(30.6001 * (month + 1)) +
        dt.Day + B - 1524.5

        Dim secondsInDay As Double =
        dt.Hour * 3600 +
        dt.Minute * 60 +
        dt.Second +
        dt.Millisecond / 1000.0

        Return jd + secondsInDay / 86400.0
    End Function

    Private Sub processGpsData()
        If Me.InvokeRequired Then
            Me.BeginInvoke(New Action(Of String)(AddressOf processGpsData), Text)
            Return
        End If

        If GpsDataValid = True Then
            TxtLocLon.Text = Format(LocLonDeg, "###0.000")
            TxtLocLat.Text = Format(LocLatDeg, "##0.000")
            If GpsAltitude <> "" Then TxtLocAlt.Text = Format(GpsAltitude / 1000, "####0.000")
            If GpsAltitude <> "" Then LocAltMet = Val(GpsAltitude / 1000)
            '  tbUTC.Text = GpsUtcTime
            lat = LocLatDeg
            lon = LocLonDeg
            alt = LocAltMet
            tbGpsSats.Text = GpsSatellites
            tbGpsValid.Text = "Valid"
            TxtLocLon.Enabled = False
            TxtLocLat.Enabled = False
            TxtLocAlt.Enabled = False
        Else
            GpsDataValid = False
            tbGpsValid.Text = "Invalid"
            TxtLocLon.Enabled = True
            TxtLocLat.Enabled = True
            TxtLocAlt.Enabled = True
            lat = Val(TxtLocLat.Text)
            lon = Val(TxtLocLon.Text)
            alt = Val(TxtLocAlt.Text)
        End If
    End Sub


    Private Sub GPS_DataReceived(sender As Object, e As SerialDataReceivedEventArgs)
        Try
            Dim sp = DirectCast(sender, SerialPort)
            Dim chunk As String = sp.ReadExisting() ' read whatever arrived
            If String.IsNullOrEmpty(chunk) Then Return

            SyncLock bufferLock
                GpsBuffer.Append(chunk)

                ' Accept either CRLF or LF as terminator
                While True
                    Dim full = GpsBuffer.ToString()
                    Dim nlPos = full.IndexOf(vbLf) ' looks for LF (works for CRLF and LF)
                    If nlPos = -1 Then Exit While

                    ' Extract line (remove trailing CR if present)
                    Dim line = full.Substring(0, nlPos).TrimEnd(vbCr)
                    GpsBuffer.Remove(0, nlPos + 1)

                    ' Process line (on threadpool thread)
                    ThreadPool.QueueUserWorkItem(AddressOf parseGpsMsg, line)
                End While
            End SyncLock
        Catch ex As Exception
            ' Avoid crashing the DataReceived thread
            MsgBox("DataReceived error: " & ex.Message)
        End Try
    End Sub


    Public Sub DoUpdate() '(sender As Object, e As SerialDataReceivedEventArgs)
        Dim SerComm As New SerialPort
        Dim offset As Integer = 7
        Dim cntr As Integer = 0
        Dim newID As Byte = 0
        Dim buffer As New StringBuilder()
        '    Dim Gps As String = ""
        Try
            If GpsSerial.IsOpen Then
                If GpsSerial.BytesToRead > 0 Then
                    '   GpsSerial.DiscardInBuffer()
                    Dim incoming As String = GpsSerial.ReadExisting()
                    buffer.Append(incoming)

                    'GpsData = GpsSerial.ReadExisting() '.ReadLine() '
                    '   buffer.Append(GpsData)

                    ' Process complete lines (NMEA ends with CRLF)
                    Dim lineEnd As Integer
                    Do
                        lineEnd = buffer.ToString().IndexOf(vbCrLf)
                        If lineEnd >= 0 Then
                            GpsData = buffer.ToString().Substring(0, lineEnd)
                            buffer.Remove(0, lineEnd + 2) ' remove processed line
                            If GpsData.StartsWith("$GPRMC") Or GpsData.StartsWith("$GNRMC") Or GpsData.StartsWith("$GPGGA") Or GpsData.StartsWith("$GNGGA") Then 'If GpsData.StartsWith("$GPRMC") Then '  "$GPRMC"
                                parseGpsMsg(GpsData)
                            End If
                        End If
                    Loop While lineEnd >= 0
                    GpsSerial.DiscardInBuffer()

                End If
            End If
        Catch ex As TimeoutException
            '     MsgBox(ex.ToString)
            '    MsgBox("Error: Serial Port read timed out.")
        Finally
            ' Do something not stupid

        End Try
    End Sub
    Private Sub NAV_TIMER_Tick(sender As Object, e As EventArgs) Handles NAV_TIMER.Tick

        checkGpsComm()
        If comOpen = True Then
            DoUpdate()
            If GpsDataValid = True Then
                TxtLocLon.Text = Format(LocLonDeg, "###0.000")
                TxtLocLat.Text = Format(LocLatDeg, "##0.000")
                If GpsAltitude <> "" Then TxtLocAlt.Text = Format(GpsAltitude / 1000, "####0.000")
                If GpsAltitude <> "" Then LocAltMet = Val(GpsAltitude / 1000)
                '  tbUTC.Text = GpsUtcTime
                lat = LocLatDeg
                lon = LocLonDeg
                alt = LocAltMet
                tbGpsSats.Text = GpsSatellites
                tbGpsValid.Text = "Valid"
                TxtLocLon.Enabled = False
                TxtLocLat.Enabled = False
                TxtLocAlt.Enabled = False
            End If
        Else
            GpsDataValid = False
        End If
        If GpsDataValid = False Then
            tbGpsValid.Text = "Invalid"
            TxtLocLon.Enabled = True
            TxtLocLat.Enabled = True
            TxtLocAlt.Enabled = True
            lat = Val(TxtLocLat.Text)
            lon = Val(TxtLocLon.Text)
            alt = Val(TxtLocAlt.Text)
        End If
    End Sub
    Private Sub smlcTmr_Tick(sender As Object, e As EventArgs) Handles smlcTmr.Tick
        getUTC()
        If updateSatellite = True Then
            If ModBusConnected = True Then
                Try
                    readRegisters(rxStartReg, rxMsgLen)
                    calcSatPointAngles()
                Catch ex As Exception

                End Try
            End If
        End If

        If activeMode = SUNTRK Then
            doSunTracking()
        End If
        If ModBusConnected = True Then

            If antMode <> TRACKING And activeMode <> SUNTRK Then
                If killWatchdog = False Then
                    WD2SMLC()
                End If
            End If
        End If
    End Sub

    Private Sub btnAntUp_Click(sender As Object, e As EventArgs) Handles btnAntUp.Click
        If antennaStatus = 0 Then
            antennaStatus = 1
        ElseIf antennaStatus < 32768 Then
            antennaStatus = antennaStatus * 2
        End If
        tbAntError.Text = antennaStatus.ToString()
    End Sub

    Private Sub btnAntDn_Click(sender As Object, e As EventArgs) Handles btnAntDn.Click
        If antennaStatus > 2 Then
            antennaStatus = antennaStatus / 2
        ElseIf antennaStatus > 0 Then
            antennaStatus = antennaStatus - 1
        End If
        tbAntError.Text = antennaStatus.ToString()
    End Sub

    Private Sub btnAnt0_Click(sender As Object, e As EventArgs) Handles btnAnt0.Click
        antennaStatus = 0
        tbAntError.Text = antennaStatus.ToString()
    End Sub


    Private Sub btnSysUp_Click(sender As Object, e As EventArgs) Handles btnSysUp.Click
        If systemStatus = 0 Then
            systemStatus = 1
        ElseIf systemStatus < 32768 Then
            systemStatus = systemStatus * 2
        End If
        tbSysError.Text = systemStatus.ToString()
    End Sub

    Private Sub btnSysDn_Click(sender As Object, e As EventArgs) Handles btnSysDn.Click
        If systemStatus > 2 Then
            systemStatus = systemStatus / 2
        ElseIf systemStatus > 0 Then
            systemStatus = 0
        End If
        tbSysError.Text = systemStatus.ToString()
    End Sub

    Private Sub btnSys0_Click(sender As Object, e As EventArgs) Handles btnSys0.Click
        systemStatus = 0
        tbSysError.Text = systemStatus.ToString()
    End Sub
    Public Sub GUI_XY_POINT(xAxisPos As Double, yAxisPos As Double, xAxisVel As Double, yAxisVel As Double)
        antMode = MAN_POINT

        X_Calc_Pos = xAxisPos
        X_Calc_Vel = xAxisVel

        Y_Calc_Pos = yAxisPos

        Y_Calc_Vel = yAxisVel

        ' Dim xyz = azel_to_xyz(azOffset, elOffset)
        ' X_Calc_Pos = X_Calc_Pos + xyz.Item1
        ' Y_Calc_Pos = Y_Calc_Pos + xyz.Item2


        tb_X_Trgt.Text = Format(X_Calc_Pos, "##0.00")
        tb_Y_Trgt.Text = Format(Y_Calc_Pos, "##0.00")

        tb_AzTrgt.Text = Format(0.0, "##0.00")
        tb_ElTrgt.Text = Format(0.0, "##0.00")

        tb_X_Vel.Text = Format(X_Calc_Vel, "##0.00")
        tb_Y_Vel.Text = Format(Y_Calc_Vel, "##0.00")


        If getTravLimits() = 0 Then
            lastCmdSts = 0
            activeMode = MAN_POINT
            send2SMLC()
        Else
            lastCmdSts = 2
            activeMode = STANDBY
        End If
        lastCmd = 14


    End Sub
    Private Function getTravLimits()
        Dim LimitHit As Integer = 0
        If (X_Calc_Pos > dbX_UpTravel_Lim = True) Then
            LimitHit = 1
        End If

        If (X_Calc_Pos < dbX_DnTravel_Lim) = True Then
            LimitHit = 2 + LimitHit
        End If
        If (Y_Calc_Pos > dbY_UpTravel_Lim) = True Then
            LimitHit = 3 + LimitHit
        End If
        If (Y_Calc_Pos < dbY_DnTravel_Lim) = True Then
            LimitHit = 4 + LimitHit
        End If
        Return LimitHit
    End Function
    Private Sub btnMyPoint_Click(sender As Object, e As EventArgs) Handles btnMyPoint.Click
        GUI_XY_POINT(Val(tbXPos.Text), Val(tbYPos.Text), Val(tbX_Vel.Text), Val(tbY_Vel.Text))
    End Sub

    Private Sub btnCalcSun_Click(sender As Object, e As EventArgs) Handles btnCalcSun.Click
        doSunTracking()
        tbSunAz.Text = Format(SolarAzAngle, "##0.000")
        tbSunEl.Text = Format(SolarElAngle, "#0.000")
    End Sub

    Private Sub Label24_Click(sender As Object, e As EventArgs) Handles Label24.Click

    End Sub

    Private Sub btnEnd_Click(sender As Object, e As EventArgs)
        If guiConnected = True Then
            serverTried = False
            guiConnected = False
            GuiControl.guiClient?.Close()
            GuiControl.acuServer.Stop()
            serverCloseCntr = serverWait
        End If
        Application.Exit()
    End Sub

    Private Sub EndBtn_Click(sender As Object, e As EventArgs) Handles EndBtn.Click
        If guiConnected = True Then
            serverTried = False
            guiConnected = False
            GuiControl.guiClient?.Close()
            GuiControl.acuServer.Stop()
            serverCloseCntr = serverWait
        End If
        End
        Application.Exit()
    End Sub

    Private Sub Label65_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TunerTmr_Tick(sender As Object, e As EventArgs) Handles TunerTmr.Tick
        If msgByte = 0 Then
            '  DoTunerUpdate()
            Dim a As Integer = 100
        Else
            '    If msgByte > 0 Then
            Try
                If serCom.IsOpen = True Then
                    serCom.Write(Cmd_Msg_Data, 0, msgLen)
                    msgByte = 0
                    msgLen = 0
                End If
            Catch ex As Exception
                MsgBox("Error Open: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnTuner_Click(sender As Object, e As EventArgs) Handles btnTuner.Click
        gbTuner.Show()
        gbTuner.Location = New Point(150, 50)
        '     Me.Size = New Drawing.Size(1861, 735)
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        gbTuner.Hide()
        gbTuner.Location = New Point(1032, 172)
        '    Me.Size = New Drawing.Size(1048, 735)
    End Sub

    Public Sub readTunerMsg(tunerData() As Byte, numOfBytes As Integer)    'DataReceivedHandler(sender As Object, e As SerialDataReceivedEventArgs)

        Dim offset As Integer = 7
        Dim cntr As Integer = 0
        Dim bytes2read As Integer = numOfBytes
        Dim newID As Byte = 0
        tbMsgID.Text = ""
        tbBytes.Text = ""
        tbBytes.Text = bytes2read.ToString()
        tbMsgID.Text = tunerData(0)
        For cntr = 1 To bytes2read
            tbMsgID.Text = tbMsgID.Text + "," + tunerData(cntr).ToString()
        Next


        If tunerComOpen = True And bytes2read > 0 Then 'And msgByte = 0 Then
            Try
                ' cntr = serCom.Read(TUNER_RX_BUF, 0, bytes2read)
                msgHead = tunerData(0)
                msgID = tunerData(1)
                '  totalReadBytes = getMsgLen(msgID)
                '   For cntr = 0 To bytes2read 'totalReadBytes
                '  msgData(cntr) = serCom.ReadByte()
                '   Next
                totalReadBytes = 0
                If msgID = CN_RPRT Then
                    Tuner_CN_Data_Read(tunerData) 'msgData)
                ElseIf msgID = PARAM_SET Then
                    tbMsgID.Text = ""
                    For cntr = 0 To bytes2read
                        tbMsgID.Text = tbMsgID.Text + "," + tunerData(cntr).ToString
                    Next

                    If tunerData(3) = 1 Then 'msgData
                        tbMsgID.Text = "PARAM SET OK."
                    Else
                        tbMsgID.Text = "PARAM ERROR!"
                    End If
                ElseIf msgID = PARAM_READ Then
                    Tuner_Param_Read_Rtn(tunerData, bytes2read) 'msgData)
                ElseIf msgID = DATA_READ Then
                    Tuner_Data_Read_Rtn(tunerData, bytes2read) 'msgData)
                Else
                    newID = msgID
                    tbMsgID.Text = "Invalid ID: " + msgID.ToString()
                End If
                bytes2read = 0
                serCom.DiscardInBuffer()
            Catch ex As TimeoutException

                MsgBox(ex.ToString)
                MsgBox("Error: Serial Port read timed out.")
            Finally
                ' txtDataToSend = "aB" + vbCr
                ' CmdID = 10 '    If SerialPort1 IsNot Nothing Then SerialPort1.Close()
            End Try
        Else
            serCom.DiscardInBuffer()

        End If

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

    Private Sub btnCommOpen_Click(sender As Object, e As EventArgs) Handles btnCommOpen.Click
        If btnCommOpen.Text = "CLOSE PORT" Then
            Try
                serCom.DiscardInBuffer()
                btnCommOpen.Text = "OPEN PORT"
                tunerComOpen = False
                TunerTmr.Enabled = False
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
                TunerTmr.Enabled = True
                tunerComOpen = serCom.IsOpen
                btnCommOpen.Text = "CLOSE PORT"
            Catch ex As Exception
                tunerComOpen = False
                MsgBox("Error Open: " & ex.Message)
            End Try
        End If
        If tunerComOpen = True Then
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

        Dim cSum As Integer = 0
        Dim cntr As Integer = 0
        msgByte = &HA1
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = 1
        Cmd_Msg_Data(3) = &HF
        '     cSum = 0
        '    For cntr = 0 To 3
        '    cSum = cSum Xor Cmd_Msg_Data(cntr)
        '    Next cntr
        '  Cmd_Msg_Data(3) = cSum '&HFC '
        msgLen = 4
    End Sub

    Private Sub feak()
        msgByte = &HA3
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &HD

        Cmd_Msg_Data(3) = &H1
        Cmd_Msg_Data(4) = &H31
        Cmd_Msg_Data(5) = &H0
        Cmd_Msg_Data(6) = &H96
        Cmd_Msg_Data(7) = &H0
        Cmd_Msg_Data(8) = &H18
        Cmd_Msg_Data(9) = &H6A
        Cmd_Msg_Data(10) = &H0
        Cmd_Msg_Data(11) = &H1
        Cmd_Msg_Data(12) = &HC9
        Cmd_Msg_Data(13) = &HC3
        Cmd_Msg_Data(14) = &H80
        Cmd_Msg_Data(15) = &H5E
        msgLen = 16
        ' ParseSignalStatus(Cmd_Msg_Data, msgLen)
        Tuner_Data_Read_Rtn(Cmd_Msg_Data, 16)
        Dim LockState As Integer = 0

        msgByte = 0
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

        Dim dataLong As ULong
        Dim cSum As Integer = 0
        Dim cntr As Integer = 0
        btnCN.Enabled = True
        btnSignal.Enabled = False
        msgByte = &HAA
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &H2
        Cmd_Msg_Data(3) = &H1
        Cmd_Msg_Data(4) = &H8
        cSum = 0
        For cntr = 0 To 4
            cSum = cSum Xor Cmd_Msg_Data(cntr)
        Next cntr
        Cmd_Msg_Data(4) = cSum '&HFC '
        msgLen = 5
    End Sub

    Private Sub btnParamSet_Click(sender As Object, e As EventArgs) Handles btnParamSet.Click
        Dim dataLong As ULong
        Dim cSum As Integer = 0
        Dim cntr As Integer = 0
        msgByte = &HA0
        Cmd_Msg_Data(0) = CmdID
        Cmd_Msg_Data(1) = msgByte
        Cmd_Msg_Data(2) = &HA
        Cmd_Msg_Data(3) = Val(tbTuneMode.Text)

        dataLong = Val(tbFreq.Text) '* 1000
        byteArray = BitConverter.GetBytes(dataLong) 'Val(TB_RxBand1.Text) * 100)
        Cmd_Msg_Data(4) = byteArray(3)
        Cmd_Msg_Data(5) = byteArray(2)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)
        dataLong = Val(tbRate.Text) '* 1000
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

    Private Sub btnComOpen_Click(sender As Object, e As EventArgs) Handles btnComOpen.Click
        Dim SerComm As New SerialPort
        Dim name = "Sat Location Form"
        If btnComOpen.Text = "OPEN" Then
            Try
                If SerComm.IsOpen = True Then
                    SerComm.Close()
                End If
                With SerComm
                    .ParityReplace = &H3B                    ' replace ";" when parity error occurs 
                    .PortName = "COM2"
                    .BaudRate = "9600"
                    .Parity = Parity.None
                    .DataBits = "8" ' 8
                    .StopBits = StopBits.One 'CInt(cobStopBits.Text) 'IO.Ports.StopBits.One
                    .Handshake = Handshake.None
                    .RtsEnable = False
                    '.ReceivedBytesThreshold = 1             'threshold: one byte in buffer > event is fired 
                    '.NewLine = vbCr         ' CR must be the last char in frame. This terminates the SerialPort.readLine 
                    .ReadTimeout = 1000
                    ' AddHandler .DataReceived, AddressOf DoUpdate ' DataReceivedHandler
                End With
                GpsSerial = SerComm
                GpsSerial.Open()
                comOpen = GpsSerial.IsOpen

                If comOpen = True Then
                    tbCommStatus.Text = "PORT OPEN"
                    tbCommStatus.ForeColor = Color.Black
                    tbCommStatus.BackColor = Color.LightGreen
                Else
                    tbCommStatus.Text = "CLOSED"
                    tbCommStatus.BackColor = Color.LightYellow
                    tbCommStatus.ForeColor = Color.Black
                    comOpen = False
                End If
                btnComOpen.Text = "CLOSE"

            Catch ex As Exception
                comOpen = False
                MsgBox("Error Open: " & ex.Message)
            End Try
        Else
            comOpen = False
            'NAV_TIMER.Enabled = False
            tbCommStatus.Text = "OPEN"
            GpsSerial.DiscardInBuffer()
            GpsSerial.Close()
        End If
    End Sub

End Class
Public Class MyBuffer
        Public data() As Byte
        Public len As Integer
        Public head As Integer
        Public crc As Byte

        ' Equivalent to bufferFrom()
        Public Sub FromArray(input() As Byte, length As Integer)
            data = input
            len = length
            head = 0
            crc = 0
        End Sub
    End Class


