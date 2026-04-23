Public Class SignalStatus
    ' Raw backing field for packedCNR (2 bytes)
    Private packedCNRValue As UShort

    Public Property Locked As Byte
    Public Property StrengthX10 As SByte
    Public Property FrequencyKHz As UInteger
    Public Property SymbolRate As UInteger

    ' Packed bit-field: cnrx80 (10 bits), demodLocked (1 bit)
    Public Property Cnrx80 As Short
        Get
            Dim val = packedCNRValue And &H3FF
            If (val And &H200) <> 0 Then val = val Or &HFC00 ' Sign-extend
            Return CShort(val)
        End Get
        Set(value As Short)
            If value < -512 OrElse value > 511 Then Throw New ArgumentOutOfRangeException()
            packedCNRValue = CUShort((packedCNRValue And Not &H3FF) Or (value And &H3FF))
        End Set
    End Property

    Public Property DemodLocked As Boolean
        Get
            Return ((packedCNRValue >> 10) And 1) = 1
        End Get
        Set(value As Boolean)
            packedCNRValue = CUShort((packedCNRValue And Not &H400) Or (If(value, &H400, 0)))
        End Set
    End Property

    ' Optional: expose packedCNR directly
    Public Property PackedCNR As UShort
        Get
            Return packedCNRValue
        End Get
        Set(value As UShort)
            packedCNRValue = value
        End Set
    End Property
End Class

