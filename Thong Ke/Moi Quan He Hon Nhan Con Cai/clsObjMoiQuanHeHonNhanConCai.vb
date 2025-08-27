Public Class clsObjMoiQuanHeHonNhanConCai
    Private s_TuNgay As String
    Private s_DenNgay As String
    Private s_TenProc As String

    Public Property TuNgay As String
        Get
            Return s_TuNgay
        End Get
        Set(ByVal value As String)
            Me.s_TuNgay = value
        End Set
    End Property
    Public Property DenNgay As String
        Get
            Return s_DenNgay
        End Get
        Set(ByVal value As String)
            Me.s_DenNgay = value
        End Set
    End Property
    Public Property TenProc As String
        Get
            Return s_TenProc
        End Get
        Set(ByVal value As String)
            Me.s_TenProc = value
        End Set
    End Property

End Class
