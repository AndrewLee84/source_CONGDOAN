''====== Người tạo : Gấm
''====== Ngày tạo: 28/11/2018
Public Class objQuanHeCongDoan
    Public Overridable Function SetnullQH() As Boolean
        Dim flag As Boolean
        Me.ChonBang = 0
        Me.MANV = ""
        Me.MAQH = ""
        Me.TENQH = ""
        Me.CHONNAMSINH = 0
        Me.COLAMVIEC = 0
        Me.LOP = ""
        Me.NOIHOC = ""
        Me.GHICHU = ""
        Return flag
    End Function

    Public Overridable Function setvalueQH(ByVal p_sMANV As String, ByVal p_sMAQH As String, ByVal p_iSTT As Integer, ByVal p_sTENQH As String, ByVal p_sNGAYSINHQH As String, ByVal p_schonnamsinh As Integer, ByVal p_sSOTHEQH As String, ByVal p_iCOLAMVIEC As Integer, ByVal p_sLOP As String, ByVal p_sNOIHOC As String, ByVal p_sGHICHU As String) As Boolean
        Me.MANV = p_sMANV
        Me.MAQH = p_sMAQH
        Me.STT = p_iSTT
        Me.TENQH = p_sTENQH
        Me.NGAYSINHQH = p_sNGAYSINHQH
        Me.CHONNAMSINH = p_schonnamsinh
        Me.SOTHEQH = p_sSOTHEQH
        Me.COLAMVIEC = p_iCOLAMVIEC
        Me.LOP = p_sLOP
        Me.NOIHOC = p_sNOIHOC
        Me.GHICHU = p_sGHICHU
        'If pgioitinh = True Then
        '    m_bGioitinh = 1
        'Else
        '    m_bGioitinh = 0
        'End If

        'If pcolamviec = True Then
        '    m_sCLV = 0
        'Else
        '    m_sCLV = 1
        'End If
        ' Me.ChonBang = m_sChonTable
        Return False
    End Function

    Public Property ChonBang() As Integer
        Get
            Return Me.m_sChonTable
        End Get
        Set(ByVal Value As Integer)
            Me.m_sChonTable = Value
        End Set
    End Property

    Public Property MANV() As String
        Get
            Return Me.m_sMaNV
        End Get
        Set(ByVal Value As String)
            Me.m_sMaNV = Value
        End Set
    End Property

    Public Property MAQH() As String
        Get
            Return Me.m_sMaQH
        End Get
        Set(ByVal Value As String)
            Me.m_sMaQH = Value
        End Set
    End Property
    Public Property STT() As Integer
        Get
            Return Me.m_iSTT
        End Get
        Set(ByVal Value As Integer)
            Me.m_iSTT = Value
        End Set
    End Property

    Public Property TENQH() As String
        Get
            Return Me.m_sTenQH
        End Get
        Set(ByVal Value As String)
            Me.m_sTenQH = Value
        End Set
    End Property

    Public Property NGAYSINHQH() As String
        Get
            Return Me.m_sNgaySinhQH
        End Get
        Set(ByVal Value As String)
            Me.m_sNgaySinhQH = Value
        End Set
    End Property

    Public Property CHONNAMSINH() As Integer
        Get
            Return Me.m_bChonNamSinhQH
        End Get
        Set(ByVal Value As Integer)
            Me.m_bChonNamSinhQH = Value
        End Set
    End Property

    Public Property SOTHEQH() As String
        Get
            Return Me.m_sSoThe
        End Get
        Set(ByVal Value As String)
            Me.m_sSoThe = Value
        End Set
    End Property

    Public Property COLAMVIEC() As Integer
        Get
            Return Me.m_sCoLamViec
        End Get
        Set(ByVal Value As Integer)
            Me.m_sCoLamViec = Value
        End Set
    End Property
    Public Property LOP() As String
        Get
            Return Me.m_sLop
        End Get
        Set(ByVal Value As String)
            Me.m_sLop = Value
        End Set
    End Property
    Public Property NOIHOC() As String
        Get
            Return Me.m_sNoiHoc
        End Get
        Set(ByVal Value As String)
            Me.m_sNoiHoc = Value
        End Set
    End Property
    Public Property GHICHU() As String
        Get
            Return Me.m_sGhiChu
        End Get
        Set(ByVal Value As String)
            Me.m_sGhiChu = Value
        End Set
    End Property



    ' Fields HO SO NHAN VIEN QUAN HE
    Public m_sMaNV As String
    Public m_sMaQH As String
    Public m_iSTT As Integer
    Public m_sTenQH As String
    Public m_sNgaySinhQH As String
    Public m_bChonNamSinhQH As Integer
    Public m_sSoThe As String
    Public m_sCoLamViec As Integer
    Public m_sLop As String
    Public m_sNoiHoc As String
    Public m_sGhiChu As String
    Public m_sChonTable As String
End Class
