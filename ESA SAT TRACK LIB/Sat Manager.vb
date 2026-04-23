Imports System.IO
Imports System.Net
Imports EasyModbus
Imports OrbitMath
'Imports Sgp4Lib   ' Example: a .NET SGP4 library
Imports SGPdotNET
'Imports System.IO
Imports SGPdotNET.CoordinateSystem
Imports SGPdotNET.Observation
Imports SGPdotNET.Propogation
Imports SGPdotNET.TLE
Imports SGPdotNET.Util


Public Class Satellite_Manager
    Public theseSatellites As Dictionary(Of String, newSatellite)
    Private observerLocation As GeodeticCoordinate



    ' Method to check if a satellite is visible.
    Public Function IsSatelliteVisible(satelliteName As String) As Boolean
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As newSatellite = theseSatellites(satelliteName)
            Dim localTime As DateTime = DateTime.Now
            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)


            Dim latitude As New Angle() ' latitude In degrees
            Dim longitude As New Angle() ' Longitude in degrees
            Dim altitude As Double = alt ' Altitude in kilometers
            latitude = lat
            longitude = lon
            altitude = alt
            Dim groundStation As New GeodeticCoordinate(latitude, longitude, altitude)

            '  Dim groundStation As New GroundStation(observerLocation)



            ' Convert local time to UTC.
            Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
            localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
            Dim utcNow = Timing_GetUtcNow()
            Dim eci As EciCoordinate = satellite.Predict(utcNow)


            ' Check if the satellite is visible from the ground station at the specified time.
            '  Return groundStation.IsVisible(eci, Angle.Zero, utcTime) ' Now including the time parameter
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

    ' Method to calculate the ECI coordinates of a satellite.
    Public Function CalculateECICoordinates(satelliteName As String, TLELine1 As String, TLELine2 As String) As EciCoordinate
        Dim localtime As DateTime = DateTime.Now
        ' Check if the satellite exists in the dictionary.

        Dim tle As New Tle(satelliteName, TLELine1, TLELine2)
        Dim satellite As New Satellite(tle)

        ' Convert local time to UTC.
        Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
        localtime = DateTime.SpecifyKind(localtime, DateTimeKind.Unspecified)
        Dim utcNow = Timing_GetUtcNow()
        '       Dim utcTime As DateTime = Timing_GetUtcNow()
        Dim eci As EciCoordinate = satellite.Predict(utcNow)

        ' Return the ECI coordinates.
        Return eci

    End Function

    ' Method to calculate the declination of a satellite.
    Public Function CalculateDeclination(satelliteName As String, TLELine1 As String, TLELine2 As String) As Double
        Dim localTime As DateTime = DateTime.Now
        Dim eci As EciCoordinate = CalculateECICoordinates(satelliteName, TLELine1, TLELine2)
        ' Use the Length property instead of Distance.
        Dim declination As Double = Math.Asin(eci.Position.Z / eci.Position.Length)
        ' Convert from radians to degrees.
        Return declination * (180 / Math.PI)
    End Function

    ' Method to calculate the altitude of a satellite.
    Public Function CalculateAltitude(satelliteName As String, TLELine1 As String, TLELine2 As String) As Double
        Dim localTime As DateTime = DateTime.Now
        Dim eci As EciCoordinate = CalculateECICoordinates(satelliteName, TLELine1, TLELine2)
        Const earthRadius As Double = 6371 ' Earth's radius in kilometers.
        ' Use the Length property instead of Distance.
        Dim altitude As Double = eci.Position.Length - earthRadius
        Return altitude
    End Function

    ' Method to calculate the azimuth of a satellite.
    Public Function CalculateAzimuth(satelliteName As String, TLELine1 As String, TLELine2 As String, utc As DateTime) As Double
        Dim tle As New Tle(satelliteName, TLELine1, TLELine2)
        Dim satellite As New Satellite(tle)
        utc = DateTime.SpecifyKind(utc, DateTimeKind.Utc)
        ' If localTime is not already UTC, convert it to UTC.
        Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)

        ' Predict the satellite's position at the given UTC time.
        Dim eci As EciCoordinate = satellite.Predict(utc)


        Dim latitude As New Angle() ' latitude In degrees
        Dim longitude As New Angle() ' Longitude in degrees
        Dim altitude As Double = alt ' Altitude in kilometers
        latitude = lat
        longitude = lon
        altitude = alt
        Dim groundStation As New GeodeticCoordinate(latitude, longitude, altitude)

        ' Calculate the topocentric observation from the observer's location.
        ' Dim topObs As TopocentricObservation = observerLocation.Observe(eci, utc)
        Dim topObs As TopocentricObservation = groundStation.Observe(eci, utc)

        ' Return the azimuth in degrees.
        Return topObs.Azimuth.Degrees

    End Function

    ' Method to calculate the elevation of a satellite relative to a ground station.
    Public Function CalculateElevation(satelliteName As String, TLELine1 As String, TLELine2 As String, utc As DateTime) As Double
        utc = DateTime.SpecifyKind(utc, DateTimeKind.Utc)
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName, TLELine1, TLELine2, utc)
        Return topocentricObservation.Elevation.Degrees
    End Function

    ' Method to calculate the range to a satellite from a ground station.
    Public Function CalculateRange(satelliteName As String, TLELine1 As String, TLELine2 As String, utc As DateTime) As Double
        Dim utcNow = Timing_GetUtcNow()
        utcNow = DateTime.SpecifyKind(utc, DateTimeKind.Utc)
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName, TLELine1, TLELine2, utcNow)
        Return topocentricObservation.Range
    End Function

    ' Method to calculate the velocity (range rate) of a satellite relative to a ground station.
    Public Function CalculateVelocity(satelliteName As String, TLELine1 As String, TLELine2 As String, utc As DateTime) As Double
        Dim utcNow = Timing_GetUtcNow()
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName, TLELine1, TLELine2, utcNow)
        Return topocentricObservation.RangeRate
    End Function

    ' Helper method to get the topocentric observation.
    Private Function GetTopocentricObservation(satelliteName As String, TLELine1 As String, TLELine2 As String, utc As DateTime) As TopocentricObservation
        Dim localtime As DateTime = DateTime.Now
        Dim utcNow = Timing_GetUtcNow()
        utcNow = DateTime.SpecifyKind(utc, DateTimeKind.Utc)
        ' Parse the TLE data.
        Dim tle As New Tle(satelliteName, TLELine1, TLELine2)
        Dim satellite As New Satellite(tle)

        Dim latitude As New Angle() ' latitude In degrees
        Dim longitude As New Angle() ' Longitude in degrees
        Dim altitude As Double = alt ' Altitude in kilometers
        latitude = lat
        longitude = lon
        altitude = alt
        Dim observerLocation As New GeodeticCoordinate(latitude, longitude, altitude)
        Dim groundStation As New GroundStation(observerLocation)

        ' Convert local time to UTC.
        Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
        localtime = DateTime.SpecifyKind(localtime, DateTimeKind.Unspecified)
        Return groundStation.Observe(satellite, utcNow)
    End Function


    Public Function JulianDate(dt As DateTime) As Double
        dt = dt.ToUniversalTime()
        Dim y = dt.Year
        Dim m = dt.Month
        Dim d = dt.Day + (dt.Hour + dt.Minute / 60.0 + dt.Second / 3600.0) / 24.0

        If m <= 2 Then
            y -= 1
            m += 12
        End If

        Dim A = Math.Floor(y / 100)
        Dim B = 2 - A + Math.Floor(A / 4)

        Return Math.Floor(365.25 * (y + 4716)) +
               Math.Floor(30.6001 * (m + 1)) +
               d + B - 1524.5
    End Function

    Public Function myGMST(dt As DateTime) As Double
        Dim JD = JulianDate(dt)
        Dim T = (JD - 2451545.0) / 36525.0
        Dim coeff As Double = 3155760000

        Dim gmstSec = 67310.54841 + (coeff + 8640184.812866) * T + 0.093104 * T * T - 0.0000062 * T * T * T

        gmstSec = gmstSec Mod 86400
        If gmstSec < 0 Then gmstSec += 86400

        Return gmstSec * Math.PI / 43200.0
    End Function
    Public Function ECItoECEF(v As Vector3, gmst As Double) As Vector3
        Dim cosT = Math.Cos(gmst)
        Dim sinT = Math.Sin(gmst)

        Return New Vector3(
            v.X * cosT + v.Y * sinT,
           -v.X * sinT + v.Y * cosT,
            v.Z
        )
    End Function

    Public Function ECEFtoGeodetic(v As Vector3) As (Lat As Double, Lon As Double, Alt As Double)
        Const a As Double = 6378.137
        Const e2 As Double = 0.00669437999

        Dim lon = Math.Atan2(v.Y, v.X)
        Dim r = Math.Sqrt(v.X * v.X + v.Y * v.Y)

        Dim lat = Math.Atan2(v.Z, r)
        Dim prev As Double

        Do
            prev = lat
            Dim sinLat = Math.Sin(lat)
            Dim N = a / Math.Sqrt(1 - e2 * sinLat * sinLat)
            lat = Math.Atan2(v.Z + e2 * N * sinLat, r)
        Loop While Math.Abs(lat - prev) > 0.0000000001

        Dim sinL = Math.Sin(lat)
        Dim Nf = a / Math.Sqrt(1 - e2 * sinL * sinL)
        Dim alt = r / Math.Cos(lat) - Nf

        Return (lat * 180 / Math.PI, lon * 180 / Math.PI, alt)
    End Function

    Public Function CalculateSatellitePasses(satelliteName As String, Optional minimumElevation As Double = 5.0) As List(Of SatellitePass)
        ' Check if the satellite exists in the dictionary.
        Dim thisSatellite As newSatellite =
            SatCatalog.FirstOrDefault(Function(s) s.Name = satelliteName)

        If thisSatellite IsNot Nothing Then

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)
            ' Dim groundStation As New GroundStation(observerLocation)
            Dim latitude As New Angle() ' latitude In degrees
            Dim longitude As New Angle() ' Longitude in degrees
            Dim altitude As Double ' Altitude in kilometers
            latitude = LocLatDeg
            longitude = LocLonDeg
            altitude = LocAltMet
            Dim observerLocation As New GeodeticCoordinate(latitude, longitude, altitude)
            Dim groundStation As New GroundStation(observerLocation)
            ' Convert local time to UTC and set the observation window.
            Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
            Dim localTime As DateTime = DateTime.Now()
            localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
            Dim startTimeUtc As DateTime = TimeZoneInfo.ConvertTimeToUtc(localTime.AddHours(-1), timeZoneInfo)
            Dim endTimeUtc As DateTime = startTimeUtc.AddHours(26)
            Dim thisObservation As TopocentricObservation
            ' Initialize the pass number counter.
            Dim passNum As Integer = 0

            ' Create a new list for satellite passes with local times.
            Dim satellitePasses As New List(Of SatellitePass)

            ' Loop through the prediction window in one-minute intervals.
            Dim thisCurrentTime As DateTime = startTimeUtc
            While thisCurrentTime < endTimeUtc
                ' Observe the satellite at the current time.

                Try
                    thisObservation = groundStation.Observe(satellite, thisCurrentTime)
                    ' Check if the satellite's elevation is above the minimum threshold.
                    If thisObservation.Elevation.Degrees > minimumElevation Then
                        ' Record the rise time and initialize variables for maximum elevation and elevation data.
                        Dim riseTime As DateTime = thisCurrentTime
                        Dim maxElevation As Double = Double.MinValue

                        ' Continue observing the satellite until it sets or the prediction window ends.
                        While thisObservation.Elevation.Degrees > minimumElevation And thisCurrentTime < endTimeUtc
                            ' Update the maximum elevation if necessary.
                            If thisObservation.Elevation.Degrees > maxElevation Then
                                maxElevation = thisObservation.Elevation.Degrees
                            End If
                            ' Increment the current time by one second if the elevation is within 5 degrees of 0, else by one minute.
                            If Math.Abs(thisObservation.Elevation.Degrees) <= 5 Then
                                thisCurrentTime = thisCurrentTime.AddSeconds(1)
                            Else
                                thisCurrentTime = thisCurrentTime.AddMinutes(1)
                            End If
                            ' Observe the satellite again at the new time.
                            thisObservation = groundStation.Observe(satellite, thisCurrentTime)
                        End While
                        ' Record the set time.
                        Dim setTime As DateTime = thisCurrentTime

                        ' Add the pass to the list if it ends after the current time.
                        If setTime > startTimeUtc Then
                            ' Create a new satellite pass object with the observed data.
                            Dim satellitePass As New SatellitePass(satellite, TimeZoneInfo.ConvertTimeFromUtc(riseTime, timeZoneInfo), TimeZoneInfo.ConvertTimeFromUtc(setTime, timeZoneInfo), maxElevation, thisObservation.ReferencePosition)
                            ' Add the satellite pass to the list.
                            satellitePasses.Add(satellitePass)
                            ' Increment the pass number for the next pass.
                            passNum += 1
                        End If
                    Else
                        ' Increment the current time by one second if the elevation is within 5 degrees of 0, else by one minute.
                        If Math.Abs(thisObservation.Elevation.Degrees) <= 5 Then
                            thisCurrentTime = thisCurrentTime.AddSeconds(1)
                        Else
                            thisCurrentTime = thisCurrentTime.AddMinutes(1)
                        End If
                    End If

                Catch ex As SGPdotNET.Exception.DecayedException
                    ' Satellite decayed → skip it
                    ' Optionally log:
                    MsgBox("Decayed satellite: " & thisSatellite.Name)
                    '     satDecayed = True
                    Return New List(Of SatellitePass)()
                End Try
            End While

            ' Return the list of satellite passes with local times.
            Return satellitePasses
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

    Public Structure Vector3
        Public X As Double
        Public Y As Double
        Public Z As Double

        Sub New(x As Double, y As Double, z As Double)
            Me.X = x
            Me.Y = y
            Me.Z = z
        End Sub
    End Structure


End Class
Public Class SGP4Satellite

    Private Incl As Double
    Private RAAN As Double
    Private Ecc As Double
    Private ArgPer As Double
    Private M0 As Double
    Private N0 As Double
    Private EpochJD As Double

    Public Sub New(tle1 As String, tle2 As String)

        Incl = CDbl(tle2.Substring(8, 8)) * Math.PI / 180
        RAAN = CDbl(tle2.Substring(17, 8)) * Math.PI / 180
        Ecc = CDbl("0." & tle2.Substring(26, 7))
        ArgPer = CDbl(tle2.Substring(34, 8)) * Math.PI / 180
        M0 = CDbl(tle2.Substring(43, 8)) * Math.PI / 180
        N0 = CDbl(tle2.Substring(52, 11)) * 2 * Math.PI / 86400.0

        Dim year = 2000 + Integer.Parse(tle1.Substring(18, 2))
        Dim day = CDbl(tle1.Substring(20, 12))
        EpochJD = JulianDate(New DateTime(year, 1, 1).AddDays(day - 1))
    End Sub
    Public Function JulianDate(dt As DateTime) As Double
        dt = dt.ToUniversalTime()
        Dim y = dt.Year
        Dim m = dt.Month
        Dim d = dt.Day + (dt.Hour + dt.Minute / 60.0 + dt.Second / 3600.0) / 24.0

        If m <= 2 Then
            y -= 1
            m += 12
        End If

        Dim A = Math.Floor(y / 100)
        Dim B = 2 - A + Math.Floor(A / 4)

        Return Math.Floor(365.25 * (y + 4716)) +
               Math.Floor(30.6001 * (m + 1)) +
               d + B - 1524.5
    End Function



End Class

Public Class newSatellite
    Public Name As String
    Public TLELine1 As String
    Public TLELine2 As String
    Public TLELine3 As String
    Public TLEDataDate As DateTime
    Public Property NextAOS As DateTime?
    Public Property NextLOS As DateTime?
    Public Property MaxElevation As Double

    Public ReadOnly Property NoradID As String
        Get
            ' The NORAD ID is the 5-digit number in the second line of the TLE data.
            ' It starts at the 3rd character and is 5 characters long.
            Return TLELine2.Substring(2, 5)
        End Get
    End Property
End Class
Public Class allSatellites
    Public Name As String
    Public TLELine1 As String
    Public TLELine2 As String
    Public TLELine3 As String
    Public TLEDataDate As DateTime
    Public ReadOnly Property NoradID As String
        Get
            ' The NORAD ID is the 5-digit number in the second line of the TLE data.
            ' It starts at the 3rd character and is 5 characters long.
            Return TLELine2.Substring(2, 5)
        End Get
    End Property
End Class
Public Structure SatellitePass
    Public Property Satellite As Satellite
    Public Property Start As DateTime
    Public Property [End] As DateTime
    Public Property MaxElevation As Angle
    Public Property ReferencePosition As Coordinate

    Public Sub New(satellite As Satellite, start As DateTime, [end] As DateTime, maxElevation As Angle, referencePosition As Coordinate)
        Me.Satellite = satellite
        Me.Start = start
        Me.End = [end]
        Me.MaxElevation = maxElevation
        Me.ReferencePosition = referencePosition
    End Sub
End Structure