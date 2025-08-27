Public Class objChamLoDoanVien
    Public m_sMaNV As String
    Public m_sThang As String
    Public m_dSoTien As String
    Public m_sLyDo As String
    Public m_sGhiChu As String
    Public m_sChonBang As Integer
    Public m_bNgheo As Boolean
    Public m_bCanNgheo As Boolean
    Public m_sMaTTCD As String
    Public m_sTenTTCD As String
    Public m_sDVTTCD As String
    Public m_sTienKH As String
    Public m_sTienTSL1 As String
    Public m_sTienTSL2 As String
    Public m_sTienBHXH As String
    Public m_sTienST As String
    Public m_sTienNamVien As String
    Public m_sTienPhauThuat As String
    Public m_sTienKHHGD As String
    Public m_sTienDamTang As String
    Public m_sTienKhoKhan As String
    Public m_sKyNhan As String
    Public m_sngayphatqua As String


    Public Property MANV() As String
        Get
            Return Me.m_sMaNV
        End Get
        Set(ByVal value As String)
            Me.m_sMaNV = value
        End Set
    End Property

    Public Property THANG() As String
        Get
            Return Me.m_sThang
        End Get
        Set(ByVal value As String)
            Me.m_sThang = value
        End Set
    End Property

    Public Property SOTIEN() As String
        Get
            Return Me.m_dSoTien
        End Get
        Set(ByVal value As String)
            Me.m_dSoTien = value
        End Set
    End Property

    Public Property LYDO() As String
        Get
            Return Me.m_sLyDo
        End Get
        Set(ByVal value As String)
            Me.m_sLyDo = value
        End Set
    End Property

    Public Property GHICHU() As String
        Get
            Return Me.m_sGhiChu
        End Get
        Set(ByVal value As String)
            Me.m_sGhiChu = value
        End Set
    End Property

    Public Property ngayphatqua() As String
        Get
            Return Me.m_sngayphatqua
        End Get
        Set(ByVal value As String)
            Me.m_sngayphatqua = value
        End Set
    End Property

    Public Property CHONBANG() As Integer
        Get
            Return Me.m_sChonBang
        End Get
        Set(ByVal value As Integer)
            Me.m_sChonBang = value
        End Set
    End Property

    Public Property NGHEO() As Boolean
        Get
            Return Me.m_bNgheo
        End Get
        Set(ByVal value As Boolean)
            Me.m_bNgheo = value
        End Set
    End Property

    Public Property CANNGHEO() As Boolean
        Get
            Return Me.m_bCanNgheo
        End Get
        Set(ByVal value As Boolean)
            Me.m_bCanNgheo = value
        End Set
    End Property

    Public Property MATTCD() As String
        Get
            Return Me.m_sMaTTCD
        End Get
        Set(ByVal value As String)
            Me.m_sMaTTCD = value
        End Set
    End Property

    Public Property TENTTCD() As String
        Get
            Return Me.m_sTenTTCD
        End Get
        Set(ByVal value As String)
            Me.m_sTenTTCD = value
        End Set
    End Property

    Public Property DVTTCD() As String
        Get
            Return Me.m_sDVTTCD
        End Get
        Set(ByVal value As String)
            Me.m_sDVTTCD = value
        End Set
    End Property


    Public Property TIENKH() As String
        Get
            Return Me.m_sTienKH
        End Get
        Set(ByVal value As String)
            Me.m_sTienKH = value
        End Set
    End Property

    Public Property TIENTSL1() As String
        Get
            Return Me.m_sTienTSL1
        End Get
        Set(ByVal value As String)
            Me.m_sTienTSL1 = value
        End Set
    End Property

    Public Property TIENTSL2() As String
        Get
            Return Me.m_sTienTSL2
        End Get
        Set(ByVal value As String)
            Me.m_sTienTSL2 = value
        End Set
    End Property

    Public Property TIENBHXH() As String
        Get
            Return Me.m_sTienBHXH
        End Get
        Set(ByVal value As String)
            Me.m_sTienBHXH = value
        End Set
    End Property

    Public Property TIENST() As String
        Get
            Return Me.m_sTienST
        End Get
        Set(ByVal value As String)
            Me.m_sTienST = value
        End Set
    End Property

    Public Property TIENNAMVIEN() As String
        Get
            Return Me.m_sTienNamVien
        End Get
        Set(ByVal value As String)
            Me.m_sTienNamVien = value
        End Set
    End Property

    Public Property TIENPHAUTHUAT() As String
        Get
            Return Me.m_sTienPhauThuat
        End Get
        Set(ByVal value As String)
            Me.m_sTienPhauThuat = value
        End Set
    End Property

    Public Property TIENKHHGD() As String
        Get
            Return Me.m_sTienKHHGD
        End Get
        Set(ByVal value As String)
            Me.m_sTienKHHGD = value
        End Set
    End Property

    Public Property TIENDAMTANG() As String
        Get
            Return Me.m_sTienDamTang
        End Get
        Set(ByVal value As String)
            Me.m_sTienDamTang = value
        End Set
    End Property

    Public Property TIENKHOKHAN() As String
        Get
            Return Me.m_sTienKhoKhan
        End Get
        Set(ByVal value As String)
            Me.m_sTienKhoKhan = value
        End Set
    End Property

    Public Property KYNHAN() As String
        Get
            Return Me.m_sKyNhan
        End Get
        Set(ByVal value As String)
            Me.m_sKyNhan = value
        End Set
    End Property

    Public Overridable Function SetNull() As Boolean
        Dim flag As Boolean
        Me.MANV = ""
        Me.THANG = ""
        Me.SOTIEN = 0
        Me.LYDO = ""
        Me.GHICHU = ""
        Me.CHONBANG = 0
        Me.NGHEO = False
        Me.CANNGHEO = False
        Return flag
    End Function

    Public Overridable Function SetValue(ByVal manv As String, ByVal thang As String, ByVal sotien As String, ByVal lydo As String, ByVal ghichu As String, ByVal chonbang As Integer, ByVal ngheo As Boolean, ByVal canngheo As Boolean) As Boolean
        Me.MANV = manv
        Me.THANG = thang
        Me.SOTIEN = sotien
        Me.LYDO = lydo
        Me.GHICHU = ghichu
        Me.CHONBANG = chonbang
        Me.NGHEO = ngheo
        Me.CANNGHEO = canngheo
        Return False
    End Function
End Class
