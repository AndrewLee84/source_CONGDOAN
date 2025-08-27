''====== Người tạo : Gấm
''====== Ngày tạo: 22/12/2018
Public Class objConDoanVienHocGioi
    Public Overridable Function SetnullQH() As Boolean
        Dim flag As Boolean
        Me.MANV = ""
        Me.MAQH = ""
        Me.NAM = 0
        Me.LOP = ""
        Me.NOIHOC = ""
        Me.GHICHU = ""
        Return flag
    End Function
    Public Overridable Function setvalueQH(ByVal p_sMANV As String, ByVal p_sMAQH As String, ByVal p_iSTT As Integer, ByVal p_nam As Integer, ByVal p_sLOP As String, ByVal p_sNOIHOC As String, ByVal p_sGHICHU As String) As Boolean
        Me.MANV = p_sMANV
        Me.MAQH = p_sMAQH
        Me.STT = p_iSTT
        Me.NAM = p_nam
        Me.LOP = p_sLOP
        Me.NOIHOC = p_sNOIHOC
        Me.GHICHU = p_sGHICHU

        Return False
    End Function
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
    Public Property NAM() As Integer
        Get
            Return Me.i_iNAM
        End Get
        Set(ByVal Value As Integer)
            Me.i_iNAM = Value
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
    Public i_iNAM As Integer
    Public m_sLop As String
    Public m_sNoiHoc As String
    Public m_sGhiChu As String

End Class
