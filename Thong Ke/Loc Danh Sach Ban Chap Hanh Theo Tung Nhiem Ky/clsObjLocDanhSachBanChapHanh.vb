Public Class clsObjLocDanhSachBanChapHanh
    Private s_TuNgay As String
    Private s_DenNgay As String
    Private i_ChonBang As Integer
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
    Public Property ChonBang As Integer
        Get
            Return i_ChonBang
        End Get
        Set(ByVal value As Integer)
            Me.i_ChonBang = value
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
