Imports System
Imports System.Data
Imports System.Runtime.CompilerServices
Public Class clsBKhenThuongDoanVien
    ' Events
    Public Event _errorRaise As _errorRaiseEventHandler
    ' Methods
    Public Sub New()
        Me.d = New clsDKhenThuongDoanVien
    End Sub
    Public Function GoiThuTuc(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As Boolean
        Return Me.d.GoiThuTucTS(m_sSP_Name, m_listpar)
    End Function
    Public Function Load(ByVal obj As objKhenThuongDoanVien) As DataTable
        Return Me.d.Load(obj)
    End Function
    Public Sub d__error(ByVal message As String)
        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke(message)
        End If
    End Sub
    Public Function UpdateInfo_TS(ByVal obj As objKhenThuongDoanVien) As Boolean
        Return Me.d.UpdateInfo_TS(obj)
    End Function
    Public Function UpdateInfo(ByVal obj As objKhenThuongDoanVien) As DataTable
        Return Me.d.UpdateInfo(obj)
    End Function
    Public Function DeleteInfo(ByVal obj As objKhenThuongDoanVien) As Boolean
        Return Me.d.DeleteInfo(obj)
    End Function
    Public Function InsertInfo_SoThe(ByVal obj As objKhenThuongDoanVien) As DataTable
        Return Me.d.InsertInfo_SoThe(obj)
    End Function
    Public Function InsertInfo(ByVal obj As objKhenThuongDoanVien) As Boolean

        Return Me.d.InsertInfo(obj)

        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke(ChrW(272) & ChrW(227) & " t" & ChrW(7891) & "n t" & ChrW(7841) & "i m" & ChrW(227) & " ng" & ChrW(224) & "y ngh" & ChrW(7881) & " n" & ChrW(224) & "y. Kh" & ChrW(244) & "ng th" & ChrW(234) & "m " & ChrW(273) & ChrW(432) & ChrW(7907) & "c.")
        End If
        Return False
    End Function
    ' Fields
    Friend WithEvents d As clsDKhenThuongDoanVien
    ' Nested Types
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
End Class
