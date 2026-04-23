Imports System.Windows.Forms.AxHost
Imports SGPdotNET.Util

Module BBordner
    'TRACKER VARIABLES
    Public velMode As Boolean = False
    Public Const AZIMUTH As Integer = 1
    Public Const ELEVATION As Integer = 2
    Public Const ONE_POINT As Integer = 1
    Public Const TWO_POINT As Integer = 2
    Public gd_X_FilterVelDeg As Double = 0.0
    Public gd_Y_FilterVelDeg As Double = 0.0

    Public gbAZ_BBordnerFirstPoint As Boolean = True
    Public gbAZ_BBordnerSecondPoint As Boolean = False
    Public gbEL_BBordnerFirstPoint As Boolean = True
    Public gbEL_BBordnerSecondPoint As Boolean = False
    Public gdAzDeltaTime As Double
    Public gdElDeltaTime As Double
    Public gdAZ_BBordnerAngleS As Double
    Public gdAZ_BBordnerVelS As Double
    Public gdAZ_TrackFilterVelP As Double
    Public gdAZ_TrackFilterAccS As Double
    Public gdAzBetaVel As Double
    Public gdAzBeta2Vel As Double

    Public gdAZ_BBordnerAngleP As Double

    Public gdAZ_BBordnerAlpha As Double = 0.7 ' 0.5 'Nik 05.01.20250.5 ' 0.7 NIK
    Public gdAZ_BBordnerBeta As Double = 0.4 ' 0.4 '0.5 
    Public gdAZ_BBordnerBeta2 As Double = 0.2 '0.166667;
    ' Public gdAZ_BBordnerGamma As Double = 0.5 '0.3 '1.28;

    Public gdAZ_BBordnerOldTime As Double
    Public gdEL_BBordnerAngleS As Double
    Public gdEL_BBordnerVelS As Double
    Public gdEL_BBordnerAngleP As Double
    Public gdElBetaVel As Double
    Public gdElBeta2Vel As Double

    Public gdEL_BBordnerAlpha As Double = 0.7 '1.2 '0.6 ' Nik 05.01.20250.5 '0.7 'predict angle
    Public gdEL_BBordnerBeta As Double = 0.4 '0.5 '0.5 '0.85 '0.5 '//0.736364;
    Public gdEL_BBordnerBeta2 As Double = 0.2 ' 0.2 ' 0.32 ' 0.28 '0.16 '6667
    '  Public gdEL_BBordnerGamma As Boolean = 0.3 '0.3 ' 0.3



    ' Public gdAZ_BBordnerAlpha As Double = 0.4 'Nik 05.01.20250.5 ' 0.7 NIK
    ' Public gdAZ_BBordnerBeta As Double = 0.4 '0.5 '0.61
    ' Public gdAZ_BBordnerBeta2 As Double = 0.03 '0.166667;
    ' Public gdAZ_BBordnerGamma As Double = 0.3 '1.28;

    ' Public gdEL_BBordnerAlpha As Double = 0.6 ' 0.3S, 0.5 s
    ' Public gdEL_BBordnerBeta As Double = 0.5
    ' Public gdEL_BBordnerBeta2 As Double = 0.07 '0.3 ng , 0.07 better
    ' Public gdEL_BBordnerGamma As Boolean = 0.3


    'Public gdBBordnerBeta2 = 0.3
    Public gdEL_BBordnerOldTime As Double
    Public DeltaAZ As Double = 0.0
    Public DeltaEL As Double = 0.0
    Public gdDeltaAZAng As Double
    Public gdDeltaAZPedAng As Double
    Public gdDeltaELAng As Double
    Public gdDeltaELPedAng As Double
    Public gdElTargetRad As Double


    Public Sub InitBBordner(ByVal axis As Integer, ByVal dataPoint As Integer, ByVal TimeM As Double, ByVal NewAngle As Double)

        If axis = AZIMUTH Then

            If (dataPoint = 1) Then

                gdAZ_BBordnerOldTime = TimeM
                gdAZ_BBordnerAngleP = NewAngle
                gdAZ_BBordnerAngleS = NewAngle
                gbAZ_BBordnerFirstPoint = False
                gbAZ_BBordnerSecondPoint = True
                gdAZ_BBordnerVelS = 0.0
                gdAZ_TrackFilterAccS = 0.0

            ElseIf (dataPoint = 2) Then

                'reduce filter ringing by initializing the VelS parameter
                gbAZ_BBordnerSecondPoint = False
                'gdAZ_BBordnerVelS = (NewAngle - gdAZ_BBordnerAngleP)/(TimeM - gdAZ_BBordnerOldTime);
                gdAZ_BBordnerAngleP = NewAngle
                gdAZ_BBordnerAngleS = NewAngle
                gdAZ_BBordnerOldTime = TimeM
            End If

        Else

            gdEL_BBordnerOldTime = TimeM
            gdEL_BBordnerAngleP = NewAngle
            gdEL_BBordnerAngleS = NewAngle
            gbEL_BBordnerFirstPoint = False
            gdEL_BBordnerVelS = 0
        End If


    End Sub
    Public Function BBeta(g As Double) As Double
        ' Return (2 * g - g * g) / (2 - g)
        Return (g * g) / (2 - g)
    End Function

    Public Sub RunBBordner(ByVal axis As Double, ByVal TimeM As Double, ByVal AngleM As Double, ByVal PedPos As Double)
        If axis = AZIMUTH Then
            ' === TIME AND ERRORS ===
            Dim dt As Double = TimeM - gdAZ_BBordnerOldTime
            If dt <= 0 Then Exit Sub
            Dim err As Double = AngleM - gdAZ_BBordnerAngleP
            Dim pedErr As Double = AngleM - PedPos
            ' === MAX VELOCITY LOGIC ===
            Dim maxVel As Double
            If Math.Abs(pedErr) > 2.0 Then
                maxVel = ant_default_velocity
            Else
                maxVel = 2.0
            End If
            ' === TRUE BENEDICT–BORDNER BETA ===
            '  gdAZ_BBordnerBeta = BBeta(gdAZ_BBordnerAlpha)
            MainForm.tbAzB3.Text = gdAZ_BBordnerBeta
            ' === POSITION UPDATE (ALPHA) ===
            gdAZ_BBordnerAngleS = gdAZ_BBordnerAngleP + gdAZ_BBordnerAlpha * err
            ' === VELOCITY UPDATE (BETA + BETA2) ===
            Dim vel1 As Double = gdAZ_BBordnerBeta * err / dt
            Dim vel2 As Double = gdAZ_BBordnerBeta2 * pedErr / dt
            gdAZ_BBordnerVelS += (vel1 + vel2)
            ' === LIMIT VELOCITY ===
            If gdAZ_BBordnerVelS > maxVel Then gdAZ_BBordnerVelS = maxVel
            If gdAZ_BBordnerVelS < -maxVel Then gdAZ_BBordnerVelS = -maxVel
            ' === PREDICT NEXT POSITION ===
            gdAZ_BBordnerAngleP = gdAZ_BBordnerAngleS + gdAZ_BBordnerVelS * dt
            gdAZ_BBordnerOldTime = TimeM
        ElseIf axis = ELEVATION Then
            ' === TIME AND ERRORS ===
            Dim dt As Double = TimeM - gdEL_BBordnerOldTime
            If dt <= 0 Then Exit Sub
            Dim err As Double = AngleM - gdEL_BBordnerAngleP
            Dim pedErr As Double = AngleM - PedPos
            ' === MAX VELOCITY LOGIC ===
            Dim maxVel As Double
            If Math.Abs(pedErr) > 2.0 Then
                maxVel = ant_default_velocity
            Else
                maxVel = 2.0
            End If
            ' === TRUE BENEDICT–BORDNER BETA ===
            '   gdEL_BBordnerBeta = BBeta(gdEL_BBordnerAlpha)
            MainForm.tbElB3.Text = gdEL_BBordnerBeta
            ' === POSITION UPDATE (ALPHA) ===
            gdEL_BBordnerAngleS = gdEL_BBordnerAngleP + gdEL_BBordnerAlpha * err
            ' === VELOCITY UPDATE (BETA + BETA2) ===
            Dim vel1 As Double = gdEL_BBordnerBeta * err / dt
            Dim vel2 As Double = gdEL_BBordnerBeta2 * pedErr / dt
            gdEL_BBordnerVelS += (vel1 + vel2)
            ' === LIMIT VELOCITY ===
            If gdEL_BBordnerVelS > maxVel Then gdEL_BBordnerVelS = maxVel
            If gdEL_BBordnerVelS < -maxVel Then gdEL_BBordnerVelS = -maxVel
            ' === PREDICT NEXT POSITION ===
            gdEL_BBordnerAngleP = gdEL_BBordnerAngleS + gdEL_BBordnerVelS * dt
            gdEL_BBordnerOldTime = TimeM
        End If
    End Sub

    Public Function ManageTrackFilter(ByVal axis As Integer, ByVal f_pnt_ang As Double, ByVal d_ped_position As Double) As Double

        Dim dBBordnerTimeSec As Double = Microsoft.VisualBasic.DateAndTime.Timer

        If (axis = AZIMUTH) Then

            If (gbAZ_BBordnerFirstPoint) Then

                InitBBordner(axis, ONE_POINT, dBBordnerTimeSec, f_pnt_ang)

            ElseIf (gbAZ_BBordnerSecondPoint) Then

                InitBBordner(axis, TWO_POINT, dBBordnerTimeSec, f_pnt_ang)

            Else 'if Not first point

                RunBBordner(axis, dBBordnerTimeSec, f_pnt_ang, d_ped_position)

            End If
            Return gdAZ_BBordnerVelS
        Else

            If (gbEL_BBordnerFirstPoint) Then

                InitBBordner(axis, ONE_POINT, dBBordnerTimeSec, f_pnt_ang)

            Else '//if Not first point

                RunBBordner(axis, dBBordnerTimeSec, f_pnt_ang, d_ped_position)
            End If

            Return gdEL_BBordnerVelS
        End If

        Return (0.0)

    End Function





End Module
