Public Class obj_DSNQSN
    Public Overridable Function Setnull() As Boolean
        Dim flag As Boolean
        Me.ChonBang = 0
        Return flag
    End Function
    Public Overridable Function setvalue(ByVal m_ChonTable As Integer) As Boolean
        Me.ChonBang = m_sChonTable
        Return False
    End Function
    Public Property NBD() As String
        Get
            Return Me.m_sNBD
        End Get
        Set(ByVal Value As String)
            Me.m_sNBD = Value
        End Set
    End Property
    Public Property NKT() As String
        Get
            Return Me.m_sNKT
        End Get
        Set(ByVal Value As String)
            Me.m_sNKT = Value
        End Set
    End Property
    Public Property dNBD() As Integer
        Get
            Return Me.m_dNBD
        End Get
        Set(ByVal Value As Integer)
            Me.m_dNBD = Value
        End Set
    End Property
    Public Property dNKT() As Integer
        Get
            Return Me.m_dNKT
        End Get
        Set(ByVal Value As Integer)
            Me.m_dNKT = Value
        End Set
    End Property
    Public Property mNBD() As Integer
        Get
            Return Me.m_mNBD
        End Get
        Set(ByVal Value As Integer)
            Me.m_mNBD = Value
        End Set
    End Property
    Public Property mNKT() As Integer
        Get
            Return Me.m_mNKT
        End Get
        Set(ByVal Value As Integer)
            Me.m_mNKT = Value
        End Set
    End Property
    Public Property ChonBang() As Integer
        Get
            Return Me.m_sChonTable
        End Get
        Set(ByVal Value As Integer)
            Me.m_sChonTable = Value
        End Set
    End Property
    Public Property MANV As String
        Get
            Return s_MaNV
        End Get
        Set(value As String)
            Me.s_MaNV = value
        End Set
    End Property
    Public Property Nam As String
        Get
            Return s_Nam
        End Get
        Set(value As String)
            Me.s_Nam = value
        End Set
    End Property
    Public Property AO_VP() As String
        Get
            Return s_AO_VP
        End Get
        Set(ByVal value As String)
            Me.s_AO_VP = value
        End Set
    End Property

    Public Property AO_CB() As String
        Get
            Return s_AO_CB
        End Get
        Set(ByVal value As String)
            Me.s_AO_CB = value
        End Set
    End Property

    Public Property AO_CN() As String
        Get
            Return s_AO_CN
        End Get
        Set(ByVal value As String)
            Me.s_AO_CN = value
        End Set
    End Property

    Public Property AO_SQ() As String
        Get
            Return s_AO_SQ
        End Get
        Set(ByVal value As String)
            Me.s_AO_SQ = value
        End Set
    End Property

    Public Property AO_KCS() As String
        Get
            Return s_AO_KCS
        End Get
        Set(ByVal value As String)
            Me.s_AO_KCS = value
        End Set
    End Property

    Public Property TM_CD() As String
        Get
            Return s_TM_CD
        End Get
        Set(ByVal value As String)
            Me.s_TM_CD = value
        End Set
    End Property

    Public Property AO_VC() As String
        Get
            Return s_AO_VC
        End Get
        Set(ByVal value As String)
            Me.s_AO_VC = value
        End Set
    End Property

    Public Property AO_TC() As String
        Get
            Return s_AO_TC
        End Get
        Set(ByVal value As String)
            Me.s_AO_TC = value
        End Set
    End Property

    Public Property AO_YTE() As String
        Get
            Return s_AO_YTE
        End Get
        Set(ByVal value As String)
            Me.s_AO_YTE = value
        End Set
    End Property

    Public Property AO_NAUAN() As String
        Get
            Return s_AO_NAUAN
        End Get
        Set(ByVal value As String)
            Me.s_AO_NAUAN = value
        End Set
    End Property

    Public Property AO_TRANGTINH() As String
        Get
            Return s_AO_TRANGTINH
        End Get
        Set(ByVal value As String)
            Me.s_AO_TRANGTINH = value
        End Set
    End Property

    Public Property GhiChu As String
        Get
            Return s_GhiChu
        End Get
        Set(value As String)
            Me.s_GhiChu = value
        End Set
    End Property


    Public s_MaNV As String
    Public s_Nam As String
    Public s_GhiChu As String
    Public s_AO_VP As String
    Public s_AO_CB As String
    Public s_AO_CN As String
    Public s_AO_SQ As String
    Public s_AO_KCS As String
    Public s_TM_CD As String
    Public s_AO_VC As String
    Public s_AO_TC As String
    Public s_AO_YTE As String
    Public s_AO_NAUAN As String
    Public s_AO_TRANGTINH As String
    Public m_sDV As String
    Public m_sNBD As String
    Public m_sNKT As String
    Public m_dNBD As Integer
    Public m_dNKT As Integer
    Public m_mNBD As Integer
    Public m_mNKT As Integer
    Public m_sChonTable As Integer
End Class
