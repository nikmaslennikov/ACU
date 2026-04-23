Imports Microsoft.VisualBasic.Devices

Module TunerFunc
    Public Function getMsgLen(ByVal msgID As Byte) As UInt16

        Dim byteCount As Int16 = 0
        Select Case msgID
            Case PARAM_SET
                byteCount = 3
            Case PARAM_READ
                byteCount = 10 '12
            Case DATA_READ
                byteCount = 13 '15
            Case CN_RPRT
                byteCount = 5

        End Select
        Return byteCount
    End Function

    Public Sub Tuner_CN_Data_Read(ByVal data() As Byte)
        Dim myByte As Byte = 49 '// Read from file
        Dim mask As Int16 = 1 ' // Bit mask
        Dim bits(16) As UInt16
        Dim i As Integer = 0
        Dim cntr As Integer = 0
        Dim twoByteVal As UInt16 = 0
        Dim CN_1 As UInt16 = data(3)
        Dim CN_0 As UInt16 = data(3)

        twoByteVal = (CN_1 << 8) + (CN_0 And &HFF)

        ' Extract the bits
        For i = 7 To i > 0 Step -1
            '// Mask each bit in the byte And store it
            bits(i) = (CN_1 >> i) And mask
        Next i
        If bits(6) > 0 Then
            rxLock = 1
            MainForm.tb_Lock.Text = "Locked"
        Else
            rxLock = 0
            MainForm.tb_Lock.Text = "Unlocked"
        End If

        For i = 9 To i >= 0 Step -1
            ' Mask each bit in the byte And store it
            bits(i) = (twoByteVal >> i) And mask
        Next
        CN_Value = 0
        i = 0
        For cntr = 0 To 9 Step 1
            CN_Value = CN_Value + bits(cntr) * (cntr ^ 2)
        Next

        If tuneMode = 0 Then
            If (CN_Value > 512) Then
                CN_Value -= 1024
            End If
            SignalValue = CN_Value / 10
            MainForm.tbCNR.Text = SignalValue.ToString()
            MainForm.tbCNR.BackColor = Color.Yellow
            MainForm.tbSNR.BackColor = Color.White
            MainForm.tbSNR.Text = ""

        Else
            SignalValue = CN_Value / (-10)
            MainForm.tbCNR.Text = ""
            MainForm.tbSNR.Text = SignalValue.ToString()
            MainForm.tbSNR.BackColor = Color.Yellow
            MainForm.tbCNR.BackColor = Color.White

        End If



    End Sub
    Public Sub Tuner_Param_Read_Rtn(ByVal data() As Byte, msgLen As Integer)
        MainForm.tbMsgID.Text = data(0) ''""
        For cntr = 1 To msgLen
            MainForm.tbMsgID.Text = MainForm.tbMsgID.Text + "," + data(cntr).ToString
        Next
        tunerMode = data(3) And &HFF
        tunerFreq = (CLng(data(4)) << 24) + (CLng(data(5)) << 16) + (CLng(data(6) << 8)) + data(7)
        tunerRate = (CLng(data(8)) << 24) + (CLng(data(9)) << 16) + (CLng(data(10) << 8)) + data(11)
        If tunerMode = 0 Then
            MainForm.tbModeRead.Text = "DVB S/S2/S2X"
        ElseIf tunerMode = 1 Then
            MainForm.tbModeRead.Text = "Beacon"
        Else
            MainForm.tbModeRead.Text = "Unknown"
        End If

        '   MainForm.tbModeRead.Text = tunerRate.ToString
        MainForm.tbFreqRead.Text = tunerFreq.ToString
        MainForm.tbRateRead.Text = tunerRate.ToString
    End Sub
    Private rawValue As Short  ' 16-bit container

    ' Property to get/set the 10-bit signed field
    Public Property Cnrx10 As Short
        Get
            Dim masked As Integer = rawValue And &H3FF  ' Mask lower 10 bits
            If (masked And &H200) <> 0 Then
                ' Negative value (sign bit is set)
                masked = masked Or &HFC00  ' Sign-extend to 16 bits
            End If
            Return CShort(masked)
        End Get
        Set(value As Short)
            If value < -512 OrElse value > 511 Then
                Throw New ArgumentOutOfRangeException("Cnrx10 must be between -512 and 511")
            End If
            ' Mask to 10 bits
            Dim masked As Integer = value And &H3FF
            rawValue = CShort((rawValue And Not &H3FF) Or masked)
        End Set
    End Property

    Public Sub Tuner_Data_Read_Rtn(ByVal data() As Byte, msgLen As Integer)
        Dim LockState As Integer = 0
        Dim DVB_CNR As Short = 0
        Dim BeaconPwr As UShort = 0
        Dim SignalStrength As Short = 0
        Dim SignalFreq As UInt32 = 0
        Dim SymbolRate As UInt32 = 0

        MainForm.tbMsgID.Text = data(0) ''""
        For cntr = 1 To msgLen
            MainForm.tbMsgID.Text = MainForm.tbMsgID.Text + "," + data(cntr).ToString
        Next

        '  SignalStatus.Locked = ReadU8(Buffer)
        '   SignalStatus.PackedCNR = ReadU16()

        LockState = data(3) And &HFF
        LockState = (LockState And 1) = 1
        If LockState = 0 Then
            MainForm.tbLockState.Text = "0"
        Else
            MainForm.tbLockState.Text = "1"
        End If




        If tunerMode = 0 Then

            DVB_CNR = data(4) * 256 + data(5)  'And &HFF
            '  Dim val As Int16 = DVB_CNR And &H3FF
            ' If (val And &H200) <> 0 Then val = val Or &HFC00 ' Sign-extend
            '  DVB_CNR = CShort(val)
            BeaconPwr = 0.0
        Else
            DVB_CNR = 0.0
            BeaconPwr = data(4) * 256 + data(5) ' And &HFF)
            ' Dim val_1 As UInt16 = BeaconPwr And &H3FF
            ' If (val_1 And &H200) <> 0 Then val_1 = val_1 Or &HFC00 ' Sign-extend
            ' BeaconPwr = CShort(val_1)
        End If
        SignalStrength = data(6) ' * 256 + data(7) 'And &HFF
        SignalFreq = (CLng(data(8)) << 16) + (CLng(data(9)) << 8) + (data(10) And &HFF)
        SymbolRate = (CLng(data(11)) << 24) + (CLng(data(12)) << 16) + (CLng(data(13)) << 8) + (data(14) And &HFF)

        Dim val_2 As UInt16 = SignalStrength And &H3FF
        If (val_2 And &H200) <> 0 Then val_2 = val_2 Or &HFC00 ' Sign-extend
        SignalStrength = CShort(val_2)
        If SignalStrength > 128 Then
            SignalStrength = SignalStrength - 255
        End If



        MainForm.tbDVB.Text = (DVB_CNR * 0.125).ToString()
        MainForm.tbBeacon.Text = (BeaconPwr * 0.1).ToString()
        MainForm.tbSignal.Text = (SignalStrength * 0.1).ToString()
        MainForm.tbFreqKHz.Text = SignalFreq.ToString
        MainForm.tbSymbolRate.Text = SymbolRate.ToString

        '  MainForm.tbDVB.Text = ((DVB_CNR >> 6) * 10).ToString()
        '   MainForm.tbBeacon.Text = ((BeaconPwr >> 6) * -10).ToString()
        '   MainForm.tbSignal.Text = ((SignalStrength >> 6) * -10).ToString()
        '   MainForm.tbFreqKHz.Text = SignalFreq.ToString
        '    MainForm.tbSymbolRate.Text = SymbolRate.ToString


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
        If sum1 < 0 Then sum1 = sum1 + 65536
        Y = sum1 / 256

        csumbyte2 = CByte(Y - 0.5) 'System.Convert.ToByte(Y - 0.5) 'CByte(Y - 0.5)
        z = (Y - csumbyte2) 'Format(, "##0.0000")
        z = (z * 256) ' - 0.5
        If z > 255 Then
            z = 255
        End If

        csumbyte3 = CByte(z - 0.5)
        csumbyte3 = System.Convert.ToByte(z)
    End Sub
    Public Function FletcherCheckSum(ByVal payload As Byte(), ByVal size As Integer) As UInt16
        Dim sum(2) As UInt16
        Dim indx As Integer
        For indx = 0 To size - 1
            sum(0) = (sum(0) + payload(indx)) Mod (255)
            sum(1) = (sum(1) + sum(0)) Mod (255)
        Next
        Return (sum(1) << 8) Or sum(0)

        '   Dim checksum As Byte = 0
        '  For i As Integer = 0 To size - 1
        ' CHECKSUM = (CInt(checksum) + payload(i)) Mod 256
        '  Next
        '  If checksum = 0 Then
        ' Return 0
        '  Else
        ' Return CByte(256 - checksum)
        ' End If

    End Function

    Public Function ReadU8(buffer As MyBuffer) As Byte
        Dim head As Integer = buffer.head
        If head < buffer.len Then
            Dim datum As Byte = buffer.data(head)
            buffer.head += 1
            buffer.crc = CByte(buffer.crc Xor datum)
            Return datum
        End If
        Return &H0
    End Function
    Public Function ReadU16(buffer As MyBuffer) As UShort
        Dim high As Byte = ReadU8(buffer)
        Dim low As Byte = ReadU8(buffer)
        Return CUShort((high << 8) Or low)
    End Function

    Public Function ReadU32(buffer As MyBuffer) As UInteger
        Dim high As UShort = ReadU16(buffer)
        Dim low As UShort = ReadU16(buffer)
        Return CUInt((high << 16) Or low)
    End Function
    Public Sub ParseSignalStatus(data() As Byte, len As Integer)
        Dim buffer As New MyBuffer()
        buffer.FromArray(data, len)

        If ReadU8(buffer) = &HAF AndAlso ReadU8(buffer) = &HA3 Then
            Dim length As Byte = ReadU8(buffer)
            Dim expectedLength As Integer = 1 + 1 + 2 + 1 + 4 + 4 '+ 1  ' Total bytes: header + fields + CRC

            If length = expectedLength Then
                Dim signalStatus As New SignalStatus()
                signalStatus.Locked = ReadU8(buffer)
                signalStatus.PackedCNR = ReadU16(buffer)
                ' signalStatus.StrengthX10 = ReadU8(buffer) 'CByte
                signalStatus.FrequencyKHz = ReadU32(buffer)
                signalStatus.SymbolRate = ReadU32(buffer)
                ReadU8(buffer) ' trailing CRC byte

                '    If buffer.crc = 0 Then
                '  Console.WriteLine("locked: {0} demodLocked: {1} CNR: {2:F1} dB strength: {3:F1} dBm frequency: {4} KHz symbol rate: {5} bps",
                'signalStatus.Locked,
                'If (signalStatus.DemodLocked, 1, 0)Then,
                '    0.125 * signalStatus.Cnrx80,
                '     0.1 * signalStatus.StrengthX10,
                'signalStatus.FrequencyKHz,
                'signalStatus.SymbolRate)

                MainForm.tbDVB.Text = (0.125 * signalStatus.PackedCNR).ToString()
                MainForm.tbBeacon.Text = signalStatus.StrengthX10.ToString()
                MainForm.tbSignal.Text = (0.1 * signalStatus.Cnrx80).ToString()
                MainForm.tbFreqKHz.Text = signalStatus.FrequencyKHz.ToString
                    MainForm.tbSymbolRate.Text = signalStatus.SymbolRate.ToString

                '    End If

            End If
        End If
    End Sub

End Module
