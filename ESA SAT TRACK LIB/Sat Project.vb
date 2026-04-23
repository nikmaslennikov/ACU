Imports System.Collections.ObjectModel
Imports System.IO
Imports Newtonsoft.Json
Imports SGPdotNET.CoordinateSystem
Imports SGPdotNET.Util

Public Class Satellite_Tracker_Project
    Public Property TleDataPath As String
    Public Property ObserverLocationListPath As String
    Public Property ObserverLocationNameSelection As String
    Public Property AntennaIP As String
    Public Property AntennaPort As Integer
    Public Property CLIIPAddress As String
    Public Property CLIPort As Integer
    Public Property SatellitesToObserve As List(Of String)
    Public Property SatelliteToTrack As String
    Public Property ProjectName As String
    Public Property ObserverGeoLocation As GeodeticCoordinate
    Public Property ObserverTimeZoneID As String

    Public Property AutoDST As Boolean

    Public Property UTCOffset As String

    Private ReadOnly dataFolder As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataTLE")
    Private ReadOnly fileExtension As String = ".rtp"

    Public Sub New()
        ' Initialize the list of satellites
        SatellitesToObserve = New List(Of String)()
        AntennaIP = "255.255.255.255"
        AntennaPort = 65535
        CLIIPAddress = "255.255.255.255"
        CLIPort = 23
    End Sub
    Public Sub Load(ByVal path As String)
        ' Read the JSON data from the file
        Dim jsonData As String = File.ReadAllText(path)

        ' Deserialize the JSON data to a RoboTrackerProject object
        Dim loadedProject As Satellite_Tracker_Project = JsonConvert.DeserializeObject(Of Satellite_Tracker_Project)(jsonData)

        ' Copy the loaded data to this project
        Me.TleDataPath = loadedProject.TleDataPath
        Me.ObserverLocationListPath = loadedProject.ObserverLocationListPath
        Me.ObserverLocationNameSelection = loadedProject.ObserverLocationNameSelection
        Me.AntennaIP = loadedProject.AntennaIP
        Me.AntennaPort = loadedProject.AntennaPort
        Me.CLIIPAddress = loadedProject.CLIIPAddress
        Me.CLIPort = loadedProject.CLIPort
        Me.SatellitesToObserve = loadedProject.SatellitesToObserve
        Me.SatelliteToTrack = loadedProject.SatelliteToTrack
        Me.ProjectName = loadedProject.ProjectName
        Me.AutoDST = loadedProject.AutoDST
        Me.UTCOffset = GetUtcOffset(Me.ObserverTimeZoneID, Me.AutoDST)
    End Sub
    ' Method to get the GeodeticCoordinates and timeZoneID from a file.

    Public Function GetUtcOffset(timeZoneId As String, autoDST As Boolean) As String
        If String.IsNullOrEmpty(timeZoneId) Then
            Return "XX:XX"
        End If

        Dim timeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
        Dim currentTime As DateTime = DateTime.Now

        ' Apply DST if necessary
        If autoDST AndAlso timeZone.IsDaylightSavingTime(currentTime) Then
            currentTime = currentTime.AddHours(1)
        End If

        Dim offset As TimeSpan = timeZone.GetUtcOffset(currentTime)
        Dim offsetStr As String = (If(offset < TimeSpan.Zero, "-", "+")) & offset.ToString("hh\:mm")
        Return offsetStr
    End Function
End Class

