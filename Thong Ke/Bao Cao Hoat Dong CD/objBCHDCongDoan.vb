Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports System
Public Class objBCHDCongDoan
    Dim flag As Boolean
    Public Function Setnull() As Boolean
        Dim flag As Boolean
        Me.ChonBang = 0
      
        Me.THANGNAM = ""
        Me.MAFILE = ""
        Me.TENFILE = ""
        Me.GHICHU = ""
        Me.NGAYLAP = Now().Date.ToString()
        'Me.NOIDUNG = DBNull.Value
        Return flag
    End Function
    Public Property KT_THAYDOINOIDUNG() As Integer
        Get
            Return Me.m_iKiemTraThayDoiNoiDung
        End Get
        Set(ByVal Value As Integer)
            Me.m_iKiemTraThayDoiNoiDung = Value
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
    'Public Function setvalue(ByVal sothe As String, ByVal thangnam As String, ByVal donvi As String, ByVal tiendp As String, ByVal tienkhac As String) As Boolean
    '    Dim flag As Boolean


    '    Return flag
    'End Function

    Public Property MAFILE() As String
        Get
            Return Me.m_sMaFile
        End Get
        Set(ByVal Value As String)
            Me.m_sMaFile = Value
        End Set
    End Property
    Public Property TENFILE() As String
        Get
            Return Me.m_sTenFile
        End Get
        Set(ByVal Value As String)
            Me.m_sTenFile = Value
        End Set
    End Property
    Public Property NOIDUNG() As Byte()
        Get
            Return Me.m_sNoiDung
        End Get
        Set(ByVal Value As Byte())
            Me.m_sNoiDung = Value
        End Set
    End Property
    Public Property NGAYLAP() As String
        Get
            Return Me.m_sNgaylap
        End Get
        Set(ByVal Value As String)
            Me.m_sNgaylap = Value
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
    Public Property NAMBATDAU() As String
        Get
            Return Me.m_sNamBD
        End Get
        Set(ByVal Value As String)
            Me.m_sNamBD = Value
        End Set
    End Property
    Public Property NAMKETTHUC() As String
        Get
            Return Me.m_sNamKT
        End Get
        Set(ByVal Value As String)
            Me.m_sNamKT = Value
        End Set
    End Property
    Public Property THANGNAM() As String
        Get
            Return Me.m_sThangNam
        End Get
        Set(ByVal Value As String)
            Me.m_sThangNam = Value
        End Set
    End Property
    Public Property THANGNAMBATDAU() As String
        Get
            Return Me.m_sThangNambd
        End Get
        Set(ByVal Value As String)
            Me.m_sThangNambd = Value
        End Set
    End Property
    Public Property THANGNAMKETTHUC() As String
        Get
            Return Me.m_sThangNamkt
        End Get
        Set(ByVal Value As String)
            Me.m_sThangNamkt = Value
        End Set
    End Property
    Public Property GHICHU() As String
        Get
            Return Me.m_sGhichu
        End Get
        Set(ByVal Value As String)
            Me.m_sGhichu = Value
        End Set
    End Property
    Public m_sMaFile As String
    Public m_sTenFile As String
    Public m_sNgaylap As String
    Public m_sThangNam As String
    Public m_sChonTable As Integer
    Public m_sGhichu As String
    Public m_sNoiDung As Byte()
    Public m_iKiemTraThayDoiNoiDung As Integer
    Public m_sThangNambd As String
    Public m_sThangNamkt As String
    Public m_sNam As String
    Public m_sNamBD As String
    Public m_sNamKT As String
   
End Class
