Imports System.Reflection
Imports System.Net.Sockets
Imports System.Text
Imports System.Threading
Public Class Satellite_Tracker_Antenna_Manager
    Public Property StateIndex As Integer
    Public Property PositionAzDeg As Single
    Public Property PositionElDeg As Single
    Public Property PositionClDeg As Single
    Public Property VelocityAzDSec As Single
    Public Property VelocityElDSec As Single
    Public Property VelocityClDSec As Single
    Public Property AccelAzDSec2 As Single
    Public Property TargetAzDeg As Single
    Public Property TargetElDeg As Single
    Public Property TargetClDeg As Single
    Public Property MotorAzAmps As Single
    Public Property MotorElAmps As Single
    Public Property MotorClAmps As Single
    Public Property TargetErrorAzDeg As Single
    Public Property TargetErrorElDeg As Single
    Public Property TargetErrorClDeg As Single
    Public Property SensorYTiltRawDeg As Single
    Public Property SensorYTiltElDeg As Single
    Public Property SensorXTiltRawDeg As Single
    Public Property SensorXTiltClDeg As Single
    Public Property SensorZRateDSec As Single
    Public Property SensorYRateDSec As Single
    Public Property SensorXRateDSec As Single
    Public Property RefErrorAzDeg As Single
    Public Property RefErrorElDeg As Single
    Public Property RefErrorClDeg As Single
    Public Property ZeroBiasAzDSec As Single
    Public Property ZeroBiasElDSec As Single
    Public Property ZeroBiasClDSec As Single
    Public Property RawAGC As Integer
    Public Property DisplayAGC As Integer
    Public Property BackgroundAGC As Integer
    Public Property Threshold As Integer
    Public Property DishScanDegree As Single
    Public Property DishScanLeftRight As Integer
    Public Property DishScanTopBottom As Integer
    Public Property PointingErrorDeg As Single
    Public Property HeadingDeg As Single
    Public Property LinPolAngleTargetDeg As Single
    Public Property LinPolAnglePosDeg As Single
    Public Property LinPolAngleCount As Integer
    Public Property LinPolAngleHomeFlag As Integer
    Public Property CircPolAngleTargetDeg As Single
    Public Property CircPolAnglePosDeg As Single
    Public Property CircPolAngleCount As Integer
    Public Property CircPolAngleHomeFlag As Integer
    Public Property SatLostCounter As Integer
    Public Property ElJointAngle As Single
    Public Property ClJointAngle As Single
    Public Property ElRawEnc As Integer
    Public Property ClRawEnc As Integer
    Public Property SensorZEncRawDeg As Single
    Public Property SensorZEncRelDeg As Single
    Public Property SensorZEncTotalDeg As Single
    Public Property SensorZEncABSTotalDeg As Single
    Public Property SatelliteFreq As Single
    Public Property ReceiverFreq As Single
    Public Property AntennaLatitudeDeg As Single
    Public Property AntennaLongitudeDeg As Single
    Public Property TargetErrIntAzDeg As Single
    Public Property TargetErrIntElDeg As Single
    Public Property TargetErrIntClDeg As Single
    Public Property VelTargetAzDSec As Single
    Public Property VelTargetElDSec As Single
    Public Property VelTargetClDSec As Single
    Public Property AzTrackingDeltaDeg As Single
    Public Property ElTrackingDeltaDeg As Single
    Public Property ClTrackingDeltaDeg As Single
    Public Property DopplerFreqkHz As Single
    Public Property PositionShipRelDeg As Single
    Public Property PositionShipElDeg As Single
    Public Property SensorZEncRawABSDeg As Single
    Public Property SensorZEncRelABSDeg As Single
    Public Property GPSTimeSec As Integer
    Public Property UNIXTimeSec As Integer
    Public Property SGpsDateTimeulSec As Integer
    Public Property SGpsDateTimefMs As Single
    Public Property HwTaskTimemSec As Single
    Public Property PassLogTimemSec As Single
    Public Property TrackerUpdate0mSec As Single
    Public Property JulianDayErrorSec As Single
    Public Property BB_Switches As Integer
    Public Property ControlFlags2 As Integer
    Public Property ElRawEncHomeOffset As Integer
    Public Property ClRawEncHomeOffset As Integer

    Private client As TcpClient
    Private stream As NetworkStream
    Private shouldStop As Boolean
    Private thisThread As Thread

    Public Sub Setup(IPAddress As String, Port As Integer)
        If client IsNot Nothing Then
            CloseConnection()
        End If

        client = New TcpClient(IPAddress, Port)
        stream = client.GetStream()
    End Sub

    Public Function IsConnected() As Boolean
        Return client IsNot Nothing AndAlso client.Connected
    End Function

    Public Sub StartUpdating()
        shouldStop = False
        thisThread = New Thread(Sub() UpdateProperties())
        thisThread.Start()
    End Sub

    Public Sub StopUpdating()
        shouldStop = True
        If thisThread IsNot Nothing Then
            thisThread.Join()
        End If
    End Sub

    Public Sub UpdateProperties()
        While Not shouldStop
            Dim rawData As String = ReceiveData()
            Dim data As Satellite_Tracker_Antenna_Manager = ParseData(rawData)

            If data Is Nothing Then
                Continue While
            End If

            Dim properties As PropertyInfo() = GetType(Satellite_Tracker_Antenna_Manager).GetProperties()
            For Each prop As PropertyInfo In properties
                prop.SetValue(Me, prop.GetValue(data))
            Next
        End While
    End Sub

    Public Function ReceiveData() As String
        Dim bytes(client.ReceiveBufferSize) As Byte
        stream.Read(bytes, 0, CInt(client.ReceiveBufferSize))

        Dim rawdata As String = Encoding.UTF8.GetString(bytes)

        Return rawdata
    End Function

    Public Sub CloseConnection()
        If client IsNot Nothing Then
            stream.Close()
            client.Close()
            client = Nothing
            stream = Nothing
        End If
    End Sub

    Public Function ParseData(rawData As String) As Satellite_Tracker_Antenna_Manager
        Try
            ' Trim off the start and end of the raw data
            Dim startIndex As Integer = rawData.IndexOf(":") + 1
            Dim endIndex As Integer = rawData.IndexOf("END_DATA_MSG")
            Dim trimmedData As String = rawData.Substring(startIndex, endIndex - startIndex)

            ' Chunk the data into 4-byte segments and then reverse each chunk
            Dim chunks As New List(Of String)
            For i As Integer = 0 To trimmedData.Length - 1 Step 8
                Dim chunk As String = trimmedData.Substring(i, 8)
                chunks.Add(New String(chunk.Reverse().ToArray()))
            Next

            ' Create a new SatelliteData object
            Dim data As New Satellite_Tracker_Antenna_Manager()

            ' Use reflection to get the properties of the SatelliteData class
            Dim properties As PropertyInfo() = GetType(Satellite_Tracker_Antenna_Manager).GetProperties()

            ' Iterate over the chunks and the properties together
            For i As Integer = 0 To Math.Min(chunks.Count, properties.Length) - 1
                ' Convert the chunk from hex to the appropriate data type
                Dim value As Object
                If properties(i).PropertyType Is GetType(Integer) Then
                    value = Convert.ToInt32(chunks(i), 16)
                ElseIf properties(i).PropertyType Is GetType(Single) Then
                    Dim intVal As Integer = Convert.ToInt32(chunks(i), 16)
                    value = BitConverter.ToSingle(BitConverter.GetBytes(intVal), 0)
                Else
                    ' Add other data types as needed
                    Continue For
                End If

                ' Set the property value
                properties(i).SetValue(data, value)
            Next

            Return data
        Catch ex As Exception
            ' Do nothing and wait for the next call with new data
            Return Nothing
        End Try
    End Function
End Class


