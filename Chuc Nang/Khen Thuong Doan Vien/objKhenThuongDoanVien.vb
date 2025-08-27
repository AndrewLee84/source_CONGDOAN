Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports System
Public Class objKhenThuongDoanVien
    Dim flag As Boolean
    Public Function Setnull() As Boolean
        Dim flag As Boolean
        Me.ChonBang = 0
        Me.SOTHE = ""
        Me.NAMDATDANHHIEU = ""
        Return flag
    End Function
    Public Property SOTHE() As String
        Get
            Return Me.m_sSOTHE
        End Get
        Set(ByVal Value As String)
            Me.m_sSOTHE = Value
        End Set
    End Property
    Public Property CHONBANG() As Integer
        Get
            Return Me.m_sChonTable
        End Get
        Set(ByVal Value As Integer)
            Me.m_sChonTable = Value
        End Set
    End Property
    Public Property NAM() As String
        Get
            Return Me.m_sNam
        End Get
        Set(ByVal Value As String)
            Me.m_sNam = Value
        End Set
    End Property
    Public Property NAMBD() As String
        Get
            Return Me.m_sNambd
        End Get
        Set(ByVal Value As String)
            Me.m_sNambd = Value
        End Set
    End Property
    Public Property NAMKT() As String
        Get
            Return Me.m_sNamkt
        End Get
        Set(ByVal Value As String)
            Me.m_sNamkt = Value
        End Set
    End Property
    Public Property NAMDATDANHHIEU() As String
        Get
            Return Me.m_sNamDatDanhHieu
        End Get
        Set(ByVal Value As String)
            Me.m_sNamDatDanhHieu = Value
        End Set
    End Property
    Public Property DANHHIEU() As String
        Get
            Return Me.m_sDanhHieu
        End Get
        Set(ByVal Value As String)
            Me.m_sDanhHieu = Value
        End Set
    End Property
    Public Property NGUOITAO() As String
        Get
            Return Me.m_sNGUOITAO
        End Get
        Set(ByVal Value As String)
            Me.m_sNGUOITAO = Value
        End Set
    End Property
    Public Property NGAYTAO() As String
        Get
            Return Me.m_sNGAYTAO
        End Get
        Set(ByVal Value As String)
            Me.m_sNGAYTAO = Value
        End Set
    End Property
    Public m_sSOTHE As String
    Public m_sNamDatDanhHieu As String
    Public m_sDanhHieu As String
    Public m_sNambd As String
    Public m_sNamkt As String
    Public m_sNam As String

    Public m_sNGAYTAO As String
    Public m_sNGUOITAO As String
    Public m_sChonTable As Integer
End Class
