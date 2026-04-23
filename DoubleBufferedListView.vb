Public Class DoubleBufferedListView
    Inherits ListView
    Public Sub New()
        ' Enable double buffering and set redraw options
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint, True)
        Me.UpdateStyles()
    End Sub
End Class
