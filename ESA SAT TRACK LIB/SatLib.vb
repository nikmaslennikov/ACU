Module SatLib
    Public Const EarthRad = 62345
    Public Const km2mi = 0.621371        'km to miles
    'Public Const deg2rad = 0.0174532925199433    'Degrees to radians
    'Public Const pi = 3.14159265358979        'Pi
    Public Const pio2 = 1.5707963267949     'Pi/2
    Public Const x3pio2 = 4.71238898038469    '3*Pi/2
    Public Const e6a = 0.000001
    Public Const tothrd = 0.666666666666667       '2/3
    Public Const xj2 = 0.0010826158        'J2 Harmonic (WGS '72)
    Public Const xj3 = -0.00000253881    'J3 Harmonic (WGS '72)
    Public Const xj4 = -0.00000165597  'J4 Harmonic (WGS '72)
    Public Const xke = 0.0743669161
    Public Const xkmper = 6378.135        'WGS 84 Earth radius km
    Public Const xmnpda = 1440.0#           ' Minutes per day
    Public Const ae = 1
    Public Const ck2 = 0.0005413079
    Public Const ck4 = 0.0000006209887
    Public Const f = 0.00335281066474748 'Flattening factor
    Public Const ge = 398600.8    'Earth gravitational constant (WGS '72)
    Public Const S = 1.012229
    Public Const qoms2t = 0.000000001880279
    Public Const secday = 86400      'Seconds per day
    Public Const omega_E = 1.00273790934   ' Earth rotations/siderial day
    Public Const omega_ER = 6.3003879   ' Earth rotations, rads/siderial day
    Public Const dev180_pi = 57.2957795
    Public Const pi = 3.141592653589
    Public Const pi_180 = 3.141592653589 / 180  'to convert a degree into radians
    Public Const c180_pi = 180 / 3.141592653589 'to convert rad into deg
    Public Const two_32 = 0.0000000838
    Public delta_et As Double
    Public GPS_OK As Integer
    Public jdoy As Double
    Public DayOfYear As Integer
    Public Instring As String
    Public DirName, file_open, tmr_cntr
    Public theta As Double
    Public ret_val
    Public jdate As Double
    Public jd As Double
    Public modul As Double
    Public ObsPos_X As Double
    Public ObsPos_Y As Double
    Public ObsPos_Z As Double
    Public GMST_deg
    Public Const Re = 6378.137 '6356.751
    Public ThetaPos
    'Public ThetaObsPos
    'Public ThetaSatPos
    'Public SatPos_X As Double
    'Public SatPos_Y As Double
    'Public SatPos_Z As Double
    Public SatAz As Double
    Public SatEl As Double
    'Public SatRng As Double
    Public C1 As Double
    Public S1 As Double
    Public AzOff As Double
    Public ElOff As Double
    Public ArcSinG
    Public RollAng As Double
    Public PitchAng As Double
    Public YawAng As Double
    Public Sent As Integer
    Public AzPosBAMS As Double
    Public ElPosBams As Double
    Public AutoOk As Integer
    Public LocLong As Double
    Public LocLat As Double
    Public LocAlt As Double
    Public Mode
    Public BitStatus As Integer
    Public solar_vector_x
    Public solar_vector_y
    Public solar_vector_z
    Public solar_vector_w
End Module
