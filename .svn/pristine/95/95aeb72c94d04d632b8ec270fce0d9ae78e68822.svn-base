''====== Người tạo : Gấm
''====== Ngày tạo: 18/12/2018
Public Class objHoTroTrungThu

    Public Overridable Function SetnullHTTRUNGTHU() As Boolean
        Dim flag As Boolean

        Me.MANV = ""
        Me.MAQH = ""
        Me.SOTIEN = 0
        Me.NAM = Now.Year
        Return flag
    End Function
    Public Overridable Function setvalueHTTRUNGTHU(ByVal p_sMANV As String, ByVal p_sMAQH As String, ByVal p_iSTT As Integer, ByVal p_fSotien As Double, ByVal p_iNam As Integer) As Boolean
        Me.MANV = p_sMANV
        Me.MAQH = p_sMAQH
        Me.STT = p_iSTT
        Me.SOTIEN = p_fSotien
        Me.NAM = p_iNam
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
            Return Me.m_iNam
        End Get
        Set(ByVal Value As Integer)
            Me.m_iNam = Value
        End Set
    End Property
    Public Property SOTIEN() As Double
        Get
            Return Me.m_fSoTien
        End Get
        Set(ByVal Value As Double)
            Me.m_fSoTien = Value
        End Set
    End Property

    ' Fields HO TRO TRUNG THU
    Public m_sMaNV As String
    Public m_sMaQH As String
    Public m_iSTT As Integer
    Public m_iNam As Integer
    Public m_fSoTien As Double
End Class
