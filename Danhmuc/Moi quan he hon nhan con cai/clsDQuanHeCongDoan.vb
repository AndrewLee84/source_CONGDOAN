Imports Microsoft.VisualBasic.CompilerServices
Imports System
Imports System.Data
Imports System.Windows.Forms
Imports System.Data.SqlClient


Public Class clsDQuanHeCongDoan
    Inherits DALSQL
    Public Function LoadDS(ByVal obj As objQuanHeCongDoan) As DataTable
        Dim table As DataTable
        Try
            'table = Me.getTableSQL(strSQL)

            Dim strSQL As String = ""
            If obj.ChonBang = 1 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50)}
                SqlParam(0).Value = obj.MANV
                table = getTableProcedure("SP_THONGTINDOANVIEN", SqlParam)
            End If
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message)
            table = Nothing
            ProjectData.ClearProjectError()
        End Try
        Return table
    End Function
    Public Function QuoteString(ByVal s As String) As String
        Return s.Replace("'", "''")
    End Function
    Public Function GoiThuTucLoadDS(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As DataTable
        Return Me.getDatasetProcedure(m_sSP_Name, m_listpar).Tables(0)
    End Function
    Public Function GoiThuTuc(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As Boolean
        Return Me.execProc(m_sSP_Name, m_listpar)
    End Function
    Public Function getTable_CoThamSo(ByVal m_sSP_Name As String, ByVal ParamArray SqlParam As SqlParameter()) As DataTable
        Dim table As DataTable
        'Thuc thi cau truy van
        Try
            table = Me.getTableProcedure(m_sSP_Name, SqlParam)
        Catch ex As Exception
            MessageBox.Show(ex.ToString, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return table
    End Function
    'getTableProcedure
    Public Function getTable_KhongThamSo(ByVal m_sSP_Name As String) As DataTable
        Dim table As DataTable
        'Thuc thi cau truy van
        Try
            table = Me.getTableProcedure(m_sSP_Name)
        Catch ex As Exception
            MessageBox.Show(ex.ToString, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return table
    End Function


End Class
