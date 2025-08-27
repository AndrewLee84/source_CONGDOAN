Imports System
Imports System.Data
Imports System.Runtime.CompilerServices
Imports System.Data.SqlClient
Public Class clsBChamLoDoanVien
    Public Event _errorRaise As _errorRaiseEventHandler
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
    Friend WithEvents d As clsDChamLoDoanVien

    Public Sub d__error(ByVal message As String)
        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke(message)
        End If
    End Sub

    Public Sub New()
        Me.d = New clsDChamLoDoanVien
    End Sub

    Public Function getTableProcedure(ByVal m_sSP_Name As String)
        Return Me.d.getTable(m_sSP_Name)
    End Function

    Public Function getTableProcedure_CoThamSo(ByVal m_sSP_Name As String, ByVal ParamArray SqlParam As SqlParameter()) As DataTable
        Return Me.d.getTable_CoThamSo(m_sSP_Name, SqlParam)
    End Function

    Public Function LoadDS(ByVal obj As objChamLoDoanVien) As DataTable
        Return Me.d.LoadDS(obj)
    End Function

    Public Function GoiThuTuc(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As Boolean
        Return Me.d.GoiThuTuc(m_sSP_Name, m_listpar)
    End Function

    Public Function InsertInfo(ByVal obj As objChamLoDoanVien) As Boolean
        Return Me.d.InsertInfo(obj)

        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke("Kh" & ChrW(244) & "ng t" & ChrW(7891) & "n t" & ChrW(7841) & "i m" & ChrW(227) & " ng" & ChrW(224) & "y ngh" & ChrW(7881) & " n" & ChrW(224) & "y. Kh" & ChrW(244) & "ng s" & ChrW(7917) & "a " & ChrW(273) & ChrW(432) & ChrW(7907) & "c.")
        End If
        Return False
    End Function

    Public Function UpdateInfo(ByVal obj As objChamLoDoanVien) As Boolean
        Return Me.d.UpdateInfo(obj)

        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke("Kh" & ChrW(244) & "ng t" & ChrW(7891) & "n t" & ChrW(7841) & "i m" & ChrW(227) & " ng" & ChrW(224) & "y ngh" & ChrW(7881) & " n" & ChrW(224) & "y. Kh" & ChrW(244) & "ng s" & ChrW(7917) & "a " & ChrW(273) & ChrW(432) & ChrW(7907) & "c.")
        End If
        Return False
    End Function
End Class
