Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports System
Public Class objLapDSDoanPhi
    Dim flag As Boolean
    Public Function Setnull() As Boolean
        Dim flag As Boolean
        Me.ChonBang = 0
        Me.SOTHE = ""
        Me.DONVI = ""
        Me.THANGNAM = ""
        Me.TIENDOANPHI = 0
        Me.TIENKHAC = 0
        Return flag
    End Function

    Public Function setvalue(ByVal sothe As String, ByVal thangnam As String, ByVal donvi As String, ByVal tiendp As String, ByVal tienkhac As String) As Boolean
        Dim flag As Boolean
        Me.SOTHE = sothe
        Me.THANGNAM = thangnam
        Me.DONVI = donvi
        Me.TIENDOANPHI = tiendp
        Me.TIENKHAC = tienkhac

        Return flag
    End Function
    Public Property DONVI() As String
        Get
            Return Me.m_sDonvi
        End Get
        Set(ByVal Value As String)
            Me.m_sDonvi = Value
        End Set
    End Property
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
     
    Public Property THANGNAM() As String
        Get
            Return Me.m_sThangNam
        End Get
        Set(ByVal Value As String)
            Me.m_sThangNam = Value
        End Set
    End Property
   
    Public Property TIENDOANPHI() As String
        Get
            Return Me.m_sTIENDOANPHI
        End Get
        Set(ByVal Value As String)
            Me.m_sTIENDOANPHI = Value
        End Set
    End Property
    Public Property TIENKHAC() As String
        Get
            Return Me.m_sTIENKHAC
        End Get
        Set(ByVal Value As String)
            Me.m_sTIENKHAC = Value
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
    Public m_sThangNam As String
    Public m_sDonvi As String


    Public m_sTIENDOANPHI As String
    Public m_sNGAYTAO As String
    Public m_sNGUOITAO As String
    Public m_sTIENKHAC As String
    Public m_sChonTable As Integer

End Class
