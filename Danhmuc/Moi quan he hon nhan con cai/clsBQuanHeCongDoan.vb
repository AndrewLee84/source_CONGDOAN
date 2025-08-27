Imports System
Imports System.Data
Imports System.Runtime.CompilerServices
Imports System.Data.SqlClient
Public Class clsBQuanHeCongDoan
    ' Events
    Public Event _errorRaise As _errorRaiseEventHandler

    ' Methods
    Public Sub New()
        Me.d = New clsDQuanHeCongDoan
    End Sub
    Public Sub d__error(ByVal message As String)
        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke(message)
        End If
    End Sub

    Public Function LoadDS(ByVal obj As objQuanHeCongDoan) As DataTable
        Return Me.d.LoadDS(obj)
    End Function
    Public Function GoiThuTucLoadDS(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As DataTable
        Return Me.d.GoiThuTucLoadDS(m_sSP_Name, m_listpar)
    End Function
    Public Function GoiThuTuc(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As Boolean
        Return Me.d.GoiThuTuc(m_sSP_Name, m_listpar)
    End Function
    Public Function getTable_CoThamSo(ByVal m_sSP_Name As String, ByVal ParamArray SqlParam As SqlParameter()) As DataTable
        Dim table As DataTable
        table = Me.d.getTable_CoThamSo(m_sSP_Name, SqlParam)
        Return table
    End Function
    Public Function getTable_KhongThamSo(ByVal m_sSP_Name As String) As DataTable
        Dim table As DataTable
        table = Me.d.getTable_KhongThamSo(m_sSP_Name)
        Return table
    End Function
    ' Fields
    Friend WithEvents d As clsDQuanHeCongDoan
    ' Nested Types
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
End Class
