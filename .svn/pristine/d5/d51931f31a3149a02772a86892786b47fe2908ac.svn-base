Imports Microsoft.VisualBasic.CompilerServices
Imports System
Imports System.Data
Imports System.Windows.Forms
Imports System.Data.SqlClient
Imports System.Collections
Imports System.ComponentModel
Imports System.Configuration
Imports System.Runtime.CompilerServices
Public Class clsDLapDSDoanPhi
    Inherits DALSQL
    Public Function Load(ByVal obj As objLapDSDoanPhi) As DataTable
        Dim table As DataTable
        Try
            If obj.CHONBANG = 1 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.NVarChar, 7)}
                SqlParam(0).Value = obj.THANGNAM

                table = getTableProcedure("CD_DANHSACHDOANPHI_S", SqlParam)
            End If

            If obj.CHONBANG = 2 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.NVarChar, 7)}
                SqlParam(0).Value = obj.THANGNAM

                table = getTableProcedure("CD_KIEMTRADANHSACHDOANPHI_S", SqlParam)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.ToString, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return table
    End Function

    Public Function GoiThuTucTS(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList) As Boolean
        Return Me.execProc(m_sSP_Name, m_listpar)
    End Function
    Public Function InsertInfo(ByVal obj As objLapDSDoanPhi) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.VarChar, 7), _
                                                New SqlParameter("@DP_TIEN", SqlDbType.Float), _
                                                New SqlParameter("@DP_THUKHAC", SqlDbType.Float)}
            SqlParam(0).Value = obj.THANGNAM
            SqlParam(1).Value = obj.TIENDOANPHI
            SqlParam(2).Value = obj.TIENKHAC

            table = getTableProcedure("CD_LAPDANHSACHDOANPHI_I", SqlParam)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            flag = False
            ProjectData.ClearProjectError()
        End Try

        If table Is Nothing OrElse table.Rows.Count <= 0 Then
            flag = False
        Else
            If table.Rows(0).Item(0).ToString() = "1" Then
                flag = True
            Else
                flag = False
            End If
        End If
        Return flag
    End Function
    Public Function UpdateInfo_TS(ByVal obj As objLapDSDoanPhi) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.VarChar, 7)}
            SqlParam(0).Value = obj.THANGNAM

            table = getTableProcedure("CD_LAPDANHSACHDOANPHI_CAPNHATTS", SqlParam)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            flag = False
            ProjectData.ClearProjectError()
        End Try

        If table Is Nothing OrElse table.Rows.Count <= 0 Then
            flag = False
        Else
            If table.Rows(0).Item(0).ToString() = "1" Then
                flag = True
            Else
                flag = False
            End If
        End If
        Return flag
    End Function
    Public Function InsertInfo_SoThe(ByVal obj As objLapDSDoanPhi) As DataTable
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.VarChar, 7), _
                                              New SqlParameter("@DP_MANV", SqlDbType.NVarChar, 50), _
                                              New SqlParameter("@DP_TIEN", SqlDbType.Float), _
                                              New SqlParameter("@DP_THUKHAC", SqlDbType.Float)}
            SqlParam(0).Value = obj.THANGNAM
            SqlParam(1).Value = obj.SOTHE
            SqlParam(2).Value = obj.TIENDOANPHI
            SqlParam(3).Value = obj.TIENKHAC

            table = getTableProcedure("CD_LAPDANHSACHDOANPHI_I_SOTHE", SqlParam)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            table = Nothing
            ProjectData.ClearProjectError()
        End Try
        Return table
    End Function
    Public Function UpdateInfo(ByVal obj As objLapDSDoanPhi) As DataTable
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.VarChar, 7), _
                                              New SqlParameter("@DP_MANV", SqlDbType.NVarChar, 50), _
                                              New SqlParameter("@DP_TIEN", SqlDbType.Float), _
                                              New SqlParameter("@DP_THUKHAC", SqlDbType.Float)}
            SqlParam(0).Value = obj.THANGNAM
            SqlParam(1).Value = obj.SOTHE
            SqlParam(2).Value = obj.TIENDOANPHI
            SqlParam(3).Value = obj.TIENKHAC

            table = getTableProcedure("CD_LAPDANHSACHDOANPHI_U", SqlParam)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            table = Nothing
            ProjectData.ClearProjectError()
        End Try
        Return table
    End Function
    Public Function DeleteInfo(ByVal obj As objLapDSDoanPhi) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@DP_THANGNAM", SqlDbType.VarChar, 7)}
            SqlParam(0).Value = obj.THANGNAM


            table = getTableProcedure("CD_LAPDANHSACHDOANPHI_D", SqlParam)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            flag = False
            ProjectData.ClearProjectError()
        End Try

        If table Is Nothing OrElse table.Rows.Count <= 0 Then
            flag = False
        Else
            If table.Rows(0).Item(0).ToString() = "1" Then
                flag = True
            Else
                flag = False
            End If
        End If
        Return flag
    End Function
End Class
