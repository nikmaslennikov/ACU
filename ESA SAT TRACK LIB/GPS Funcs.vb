Imports System.Globalization
Imports Microsoft.VisualBasic.Devices

Module GPS_Funcs

    ' Function to parse NMEA data
    Sub ParseNMEAData(data As String)
        If data.StartsWith("$GPGGA") Then
            ' Parse GGA sentence
            Dim parts() As String = data.Split(","c)
            Dim latitude As String = parts(2)
            Dim longitude As String = parts(4)

        End If
        ' Add more parsing logic for other NMEA sentences as needed
    End Sub
    Public Function toDecimal(ByVal Pos As String) As Double
        'Pos="5601.0318"
        'Degrees: 56, Minutes: 010318
        'Berechnung: Decimal Degrees = Degrees + Minutes/60

        'PosDb: 56.010318
        Dim PosDb As Double = Pos 'CType(Replace(Pos, ".", ","), Double) 'Replace . with , (Used in german doubles)
        'Deg: 56

        Dim Deg As Double = Math.Floor(PosDb / 100)

        Dim DecPos As Double = Math.Round(Deg + ((PosDb - (Deg * 100)) / 60), 3)
        Return DecPos '=56.0172

    End Function
    Public Function NmeaToDecimal(value As String, dir As String) As Double
        If String.IsNullOrEmpty(value) Then Return 0
        Dim v = Double.Parse(value, CultureInfo.InvariantCulture)
        Dim deg = Math.Floor(v / 100)
        Dim min = v - (deg * 100)
        Dim dec = deg + (min / 60)
        If dir = "S" OrElse dir = "W" Then dec = -dec
        Return dec
    End Function


End Module

