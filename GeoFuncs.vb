Imports System.IO
Imports System.Net
Imports System.Reflection

Module GeoFuncs
    Public jd1
    Public Az_Trgt As Double
    Public El_Trgt As Double
    Public X_Trgt As Double
    Public Y_Trgt As Double
    Public ThetaGJD As Double
    Public SkewAng As Double
    Public Const Pi = 3.14159265358979
    Public Const deg2rad = 3.14159265358979 / 180
    Public Const Re = 6378.135
    ' Public Const dev180_pi = 57.2957795
    Public Const secday = 86400.0#
    Public Const omega_E = 1.00273790934
    Public Const pio2 = 1.5707963267949

    Public ThetaObsPos As Double
    Public ThetaSatPos As Double
    Public ObsX As Double
    Public ObsY As Double
    Public ObsZ As Double
    Public SatX As Double
    Public SatY As Double
    Public SatZ As Double
    Public SatRng As Double
    'Public SatAz As Double
    ' Public SatEl As Double
    Public jd As Double
    Public Az_Off As Double
    Public El_Off As Double
    Public Function Calc_My_Position(Lon As Double, Lat As Double, alt As Double, theta As Double)
        Dim R As Double
        ' This function calculates local position based on local latitude, longitude and altitude
        ThetaObsPos = theta + Lon * deg2rad
        R = (Re + alt) * Math.Cos(Lat * deg2rad)
        ObsX = R * Math.Cos(ThetaObsPos)
        ObsY = R * Math.Sin(ThetaObsPos)
        ObsZ = (Re + alt) * Math.Sin(Lat * deg2rad)
        Return True
    End Function
    Public Function Calc_Sat_Position(Lon As Double, Lat As Double, alt As Double, theta As Double)
        Dim R
        ThetaSatPos = theta + Lon * deg2rad
        R = (Re + alt) * Math.Cos(Lat * deg2rad)
        SatX = R * Math.Cos(ThetaSatPos)
        SatY = R * Math.Sin(ThetaSatPos)
        SatZ = (Re + alt) * Math.Sin(Lat * deg2rad)
    End Function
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
        SatAzTrgt = Format(SatAz, "##0.00")
        SatElTrgt = Format(SatEl, "##0.00")
        Return True
    End Function

    Public Function Calc_X_Y_Offset(sat_X As Double, sat_Y As Double, f_yaw As Double, f_pitch As Double, f_roll As Double)

        Dim X, Y, R, SatX, SatY As Double
        Dim xY, yY, zY As Double '           /* after yaw */
        Dim xP, yP, zP As Double '           /* after pitch */
        Dim xR, yR, zR As Double '           /* after roll */
        Dim X_Input As Double = sat_X
        ' /* p - radius of each rotation, g - angle before rotation */
        Dim p, g
        X = f_yaw * deg2rad
        Y = f_pitch * deg2rad
        R = f_roll * deg2rad
        SatX = sat_X * deg2rad
        SatY = sat_Y * deg2rad
        'After plane yaw:
        If f_yaw <> 0.0 Then SatX = SatX - X ' /* SatEl stays the same */ was -
        xY = Format(normalize(Math.Cos(SatY) * Math.Cos(SatX)), "#0.000000")
        yY = Format(normalize(Math.Cos(SatY) * Math.Sin(SatX)), "#0.000000")
        zY = Format(normalize(-Math.Sin(SatY)), "#0.000000")
        'After plane pitch
        p = Math.Sqrt(0.9714145)
        p = Math.Sqrt(xY * xY + zY * zY)
        g = Math.Atan2(-zY, xY)
        xP = normalize(p * Math.Cos(g - Y))
        yP = yY
        zP = normalize(-p * Math.Sin(g - Y))
        'After plane roll
        p = Math.Sqrt(yP * yP + zP * zP)
        g = Math.Atan2(zP, yP)
        xR = xP
        yR = normalize(p * Math.Cos(g - R))
        zR = normalize(p * Math.Sin(g - R))
        X_Trgt = Math.Atan2(yR, xR) / deg2rad 'Math.Atan2
        If f_yaw = 0 Then X_Trgt = X_Input
        Y_Trgt = Math.Asin(-zR) / deg2rad

    End Function
    Public Function Calc_AzEl_Offset(sat_az As Double, sat_el As Double, f_yaw As Double, f_pitch As Double, f_roll As Double)

        Dim Az, El, R, SatAz, SatEl As Double
        Dim xY, yY, zY As Double '           /* after yaw */
        Dim xP, yP, zP As Double '           /* after pitch */
        Dim xR, yR, zR As Double '           /* after roll */
        Dim AzInput As Double = sat_az
        ' /* p - radius of each rotation, g - angle before rotation */
        Dim p, g
        Az = f_yaw * deg2rad
        El = f_pitch * deg2rad
        R = f_roll * deg2rad
        SatAz = sat_az * deg2rad
        SatEl = sat_el * deg2rad
        'After plane yaw:
        If f_yaw <> 0.0 Then SatAz = SatAz - Az ' /* SatEl stays the same */ was -
        xY = Format(normalize(Math.Cos(SatEl) * Math.Cos(SatAz)), "#0.000000")
        yY = Format(normalize(Math.Cos(SatEl) * Math.Sin(SatAz)), "#0.000000")
        zY = Format(normalize(-Math.Sin(SatEl)), "#0.000000")
        'After plane pitch
        p = Math.Sqrt(0.9714145)
        p = Math.Sqrt(xY * xY + zY * zY)
        g = Math.Atan2(-zY, xY)
        xP = normalize(p * Math.Cos(g - El))
        yP = yY
        zP = normalize(-p * Math.Sin(g - El))
        'After plane roll
        p = Math.Sqrt(yP * yP + zP * zP)
        g = Math.Atan2(zP, yP)
        xR = xP
        yR = normalize(p * Math.Cos(g - R))
        zR = normalize(p * Math.Sin(g - R))
        Az_Trgt = Math.Atan2(yR, xR) / deg2rad 'Math.Atan2
        If f_yaw = 0 Then Az_Trgt = AzInput
        El_Trgt = Math.Asin(-zR) / deg2rad

    End Function
    Public Function normalize(f_val As Double)
        If (f_val > -0.00001 And f_val < 0.00001) Then
            normalize = 0
        Else
            normalize = f_val
        End If
    End Function

    ' ASin(x) = Atan2(x, Sqr(1 - x * x))
    ' ACos(x) = Atan2(Sqr(1 - x * x), x)
    Public Function skew_angle_calc(sat_lon As Double, loc_lon As Double, loc_lat As Double, yaw As Double, pitch As Double, roll As Double)
        Dim base_skew
        Dim teta
        Dim y, z, offset_ang, p_skew, r_skew
        teta = 0
        base_skew = 0
        teta = loc_lon - sat_lon
        y = Math.Cos(loc_lat * deg2rad) * Math.Sin(teta * deg2rad)
        z = Math.Sin(loc_lat * deg2rad)
        base_skew = (Math.Atan(y / z) / deg2rad)
        offset_ang = yaw - 180
        p_skew = Math.Atan((Math.Sin(pitch * deg2rad) * -Math.Sin(offset_ang * deg2rad)) / Math.Cos(pitch * deg2rad)) / deg2rad
        r_skew = Math.Atan((Math.Sin(roll * deg2rad) * Math.Cos(offset_ang * deg2rad)) / Math.Cos(roll * deg2rad)) / deg2rad
        SkewAng = base_skew + p_skew + r_skew
        ' Sat_Main_Form.tbSkew.Text = Format(SkewAng, "##0.0")
    End Function
    Public Function delta_et(year As Double)
        delta_et = 26.465 + 0.747622 * (year - 1950) + 1.886913 * Math.Sin(twopi * (year - 1975) / 33)
    End Function

    Public Function Calc_AzEl_Offset(Yaw As Double, Pitch As Double, Roll As Double)
        Dim X, Y, z As Double    'coordinats of the vector YawPitchRoll in XYZ coord. system
        Dim x2a, y2a, z2 As Double 'coordinats of the new vector (after Roll)
        Dim p As Double         'projection length of the vector onto YZ plane
        Dim Ang_pY As Double      'angle betwin vector p and Y axis
        Dim temp As Double      'temp var for calc
        Dim TempYaw
        Dim TempPitch
        Dim TempRoll
        TempYaw = Yaw
        TempPitch = Pitch
        TempRoll = Roll
        If Yaw > 90 Then Yaw = Yaw - 180
        If Pitch > 90 Then Pitch = Pitch - 180
        If Roll > 90 Then Roll = Roll - 180
        If Yaw < 0 And Yaw > -90 Then Yaw = Yaw + 180
        If Pitch < 0 And Pitch > -90 Then Pitch = Pitch + 180
        'If Roll < 0 And Roll > -90 Then Roll = Roll + 180
        '1. get values and calc coordinates of the vector

        If Pitch = 90 Then Pitch = 89.999
        If Pitch = -90 Then Pitch = -89.999
        If Roll = 90 Then Roll = 89.999
        If Roll = -90 Then Roll = -89.999
        If Yaw = 90 Then Yaw = 89.999
        If Yaw = -90 Then Yaw = -89.999
        X = Math.Cos(Yaw * (Math.PI / 180)) * Math.Cos(Pitch * (Math.PI / 180))
        ' x = Format(x, "0.0000")
        'frmMain.xt.Text = Format(X, "0.0000")
        ' If x < 0.00001 Then x = 0
        Y = Math.Sin(Yaw * (Math.PI / 180)) * Math.Cos(Pitch * (Math.PI / 180))
        ' frmMain.yt.Text = Format(Y, "0.0000")
        ' If y < 0.00001 Then y = 0
        z = Math.Sin(Pitch * (Math.PI / 180))
        'frmMain.zt.Text = Format(z, "0.0000")
        ' If z < 0.00001 Then z = 0
        '2. calc new coordinates x2a,y2,z2
        x2a = X 'becouse Roll is around axis X
        'frmMain.x2t.Text = Format(x2a, "0.0000")
        p = Math.Sqrt(Y * Y + z * z) 'orig. projection length of the vector onto YZ plane
        'frmMain.pt.Text = Format(p, "0.0000")
        If p <> 0 Then
            temp = Math.Asin(z / p)
        Else
            temp = 0
        End If
        Ang_pY = ArcSinG * c180_pi    'angle betwin p and Y axis
        ' frmMain.gt.Text = Format(Ang_pY, "0.0000")
        'during Roll, p rotates around X axis to the new angle (Ang_pY + Roll) with Y axis
        y2a = p * Math.Cos((Ang_pY + Roll) * (Math.PI / 180)) 'new y coordinat
        'If y2a < 0.0001 Then y = 0
        'frmMain.y2t.Text = Format(y2a, "0.0000")
        z2 = p * Math.Sin((Ang_pY + Roll) * (Math.PI / 180)) 'new z coordinat
        ' If z2 < 0.0001 Then z2 = 0
        'frmMain.z2t.Text = Format(z2, "0.0000")
        '3. Calc AzOff and ElOff
        If x2a <> 0 Then
            temp = y2a / x2a
        Else
            temp = 0
        End If
        If TempYaw > 90 Then
            Az_Off = Pi * c180_pi + Math.Atan(temp) * c180_pi
        ElseIf TempYaw < -89.999 Then
            Az_Off = Math.Atan(temp) * c180_pi - 180
        Else
            Az_Off = Math.Atan(temp) * c180_pi
        End If
        'frmMain.A2.Text = AzOff
        temp = Math.Asin(z2)
        If Pitch > 90 Then
            El_Off = 180 - ArcSinG * c180_pi
        ElseIf Pitch < -90 Then
            El_Off = ArcSinG * c180_pi - 180
        Else
            El_Off = ArcSinG * c180_pi
        End If
        'frmMain.E2.Text = ElOff
    End Function

    Public Function ThetaG_JD(jd As Double) As Double
        Dim UT, TU, GMST
        UT = (jd + 0.5) - Int(jd)
        jd = jd - UT
        TU = (jd - 2451545) / 36525
        GMST = 24110.54841 + TU * (8640184.812866 + TU * (0.093104 - TU * 0.0000062))
        GMST = GMST + secday * omega_E * UT Mod secday
        Return ThetaGJD = (twopi * GMST / secday)
    End Function

End Module
