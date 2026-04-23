Public Class SignalReport
    Private packedValue As UShort

    Public Property Cnrx10 As Short
        Get
            Dim val = packedValue And &H3FF
            If (val And &H200) <> 0 Then val = val Or &HFC00
            Return CShort(val)
        End Get
        Set(value As Short)
            If value < -512 OrElse value > 511 Then Throw New ArgumentOutOfRangeException()
            packedValue = CUShort((packedValue And Not &H3FF) Or (value And &H3FF))
        End Set
    End Property

    Public Property Reserved As Integer
        Get
            Return (packedValue >> 10) And &H1F
        End Get
        Set(value As Integer)
            If value < 0 OrElse value > 31 Then Throw New ArgumentOutOfRangeException()
            packedValue = CUShort((packedValue And Not &H7C00) Or ((value And &H1F) << 10))
        End Set
    End Property

    Public Property DemodLocked As Boolean
        Get
            Return ((packedValue >> 15) And 1) = 1
        End Get
        Set(value As Boolean)
            packedValue = CUShort((packedValue And Not &H8000) Or (If(value, &H8000, 0)))
        End Set
    End Property

    Public Property PackedSignalReport As UShort
        Get
            Return packedValue
        End Get
        Set(value As UShort)
            packedValue = value
        End Set
    End Property
End Class

