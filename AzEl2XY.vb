Imports Windows.Win32.System

Module AzEl2XY
    Function Kvector(AZ As Double, EL As Double) As Double()
        Dim x As Double, y As Double, z As Double
        Dim xyz(2) As Double
        Dim azRad As Double, elRad As Double
        Const EPS As Double = 0.0000000001
        'The Kvector is the pointing vector in AZ/EL antenna
        ' Degrees -> radians
        azRad = AZ * Math.PI / 180.0
        elRad = EL * Math.PI / 180.0
        ' Axes: x=North, y=West, z=Up; AZ clockwise from North
        x = Math.Cos(elRad) * Math.Cos(azRad)       ' North
        y = -Math.Cos(elRad) * Math.Sin(azRad)      ' West (negative of East component)
        z = Math.Sin(elRad)                    ' Up
        xyz(0) = x
        xyz(1) = y
        xyz(2) = z
        ' Clean up tiny floating-point errors
        If Math.Abs(xyz(0)) < EPS Then xyz(0) = 0
        If Math.Abs(xyz(1)) < EPS Then xyz(1) = 0
        If Math.Abs(xyz(2)) < EPS Then xyz(2) = 0
        Return xyz
    End Function

    Function Xvector(AZ As Double, EL As Double) As Double()
        Dim k(2) As Double
        k = Kvector(AZ, EL)
        Dim xvec(2) As Double
        Dim norm As Double
        Const EPS As Double = 0.0000000001

        ' Project onto YZ plane
        xvec(0) = 0
        xvec(1) = k(1) ' y-component
        xvec(2) = k(2)  ' z-component
        ' Normalize
        norm = Math.Sqrt(xvec(1) ^ 2 + xvec(2) ^ 2)
        If norm <> 0 Then
            xvec(1) = xvec(1) / norm
            xvec(2) = xvec(2) / norm
        End If

        ' Clean up tiny floating-point errors
        If Math.Abs(xvec(1)) < EPS Then xvec(1) = 0
        If Math.Abs(xvec(2)) < EPS Then xvec(2) = 0
        ' Return as array
        Return xvec
    End Function

    Function Xangle(AZ As Double, EL As Double) As Double
        Dim xvec() As Double = Xvector(AZ, EL)         ' Get Xvector (projected onto YZ plane)
        Dim angleRad As Double
        ' Compute angle to +Z axis using y and z components
        If xvec(2) = 0 Then
            ' Avoid division by zero
            If xvec(1) > 0 Then
                angleRad = Math.PI / 2
            ElseIf xvec(1) < 0 Then
                angleRad = -Math.PI / 2
            Else
                angleRad = 0
            End If
        Else
            angleRad = Math.Atan(xvec(1) / xvec(2))
            ' Adjust for quadrant
            If xvec(2) < 0 Then
                angleRad = angleRad + Math.PI
            End If
        End If
        ' Convert radians to degrees
        Xangle = (angleRad * 180.0 / Math.PI)
    End Function

    Function Yangle(AZ As Double, EL As Double) As Double
        Dim kvec() As Double
        Dim xvec() As Double
        Dim dotProd As Double
        Dim angleRad As Double
        ' Get Kvector and Xvector
        kvec = Kvector(AZ, EL)
        xvec = Xvector(AZ, EL)
        ' Compute dot product
        dotProd = kvec(0) * xvec(0) + kvec(1) * xvec(1) + kvec(2) * xvec(2)
        ' Clamp dotProd to [-1,1] to avoid rounding errors
        If dotProd > 1.0 Then dotProd = 1.0
        If dotProd < -1.0 Then dotProd = -1.0
        ' Compute angle in radians
        angleRad = Math.Acos(dotProd)
        ' Convert to degrees
        Yangle = angleRad * 180.0 / Math.PI
        ' Make negative if kvec(0) < 0
        If kvec(0) < 0 Then Yangle = -Yangle
    End Function
End Module
