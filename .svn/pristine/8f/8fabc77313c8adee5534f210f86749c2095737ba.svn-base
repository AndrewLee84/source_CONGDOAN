Imports Microsoft.VisualBasic.CompilerServices
Imports System
Imports System.Data
Imports System.Windows.Forms
Imports System.Data.SqlClient
Imports System.Collections
Imports System.ComponentModel
Imports System.Configuration
Imports System.Runtime.CompilerServices
Imports System.IO

Public Class clsDBCHDCongDoan
    Inherits DALSQL
    Public Function Load(ByVal obj As objBCHDCongDoan) As DataTable
        Dim table As DataTable
        Try
            If obj.CHONBANG = 1 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAM", SqlDbType.VarChar, 7)}
                SqlParam(0).Value = obj.THANGNAM

                table = getTableProcedure("CD_HOATDONGCONGDOAN_THANGNAM_S", SqlParam)
            End If

            If obj.CHONBANG = 2 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAM", SqlDbType.NVarChar, 7)}
                SqlParam(0).Value = obj.THANGNAM
                table = getTableProcedure("CD_HOATDONGCONGDOAN_INSERT_S", SqlParam)
            End If

            If obj.CHONBANG = 3 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAMBD", SqlDbType.NVarChar, 7), _
                                                  New SqlParameter("@HDCD_THANGNAMKT", SqlDbType.NVarChar, 7)}
                SqlParam(0).Value = obj.THANGNAMBATDAU
                SqlParam(1).Value = obj.THANGNAMKETTHUC
                table = getTableProcedure("CD_HOATDONGCONGDOAN_THANGNAM_BDKT_S", SqlParam)
            End If

            If obj.CHONBANG = 4 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAM", SqlDbType.VarChar, 4)}
                SqlParam(0).Value = obj.NAM
                table = getTableProcedure("CD_NGUONQUYCONGDOAN_NAM_S", SqlParam)

            End If
            If obj.CHONBANG = 5 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAM", SqlDbType.VarChar, 4)}
                SqlParam(0).Value = obj.NAM
                table = getTableProcedure("CD_NGUONQUYCONGDOAN_INSERT_S", SqlParam)

            End If

            If obj.CHONBANG = 6 Then
                Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAMBATDAU", SqlDbType.NVarChar, 4), _
                                                  New SqlParameter("@NQCD_NAMKETTHUC", SqlDbType.NVarChar, 4)}
                SqlParam(0).Value = obj.NAMBATDAU
                SqlParam(1).Value = obj.NAMKETTHUC
                table = getTableProcedure("CD_NGUONQUYCONGDOAN_THANGNAM_BDKT_S", SqlParam)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.ToString, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return table
    End Function
    Public Sub DocFile(ByVal obj As objBCHDCongDoan)
        Dim fileName As String = String.Empty
        Dim content As Byte() = Nothing
        Dim sqlDataReader As SqlDataReader = Nothing
        Dim flag As Boolean
        Dim stream As FileStream = Nothing
        Dim oSql As New SqlCommand

        Dim info As New DirectoryInfo((Application.StartupPath & "\" & "\Temp"))


        If frmBCHDCongDoan.bChonBCHDCD Then
            Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAM", SqlDbType.VarChar, 7)}
            SqlParam(0).Value = obj.THANGNAM

            Try
                oSql = Me.RunSqlCommand("CD_HOATDONGCONGDOAN_DOCFILE", SqlParam)
                sqlDataReader = oSql.ExecuteReader()
                While sqlDataReader.Read()
                    fileName = DirectCast(sqlDataReader.GetString(0), String)
                    If IsDBNull(sqlDataReader.GetValue(1)) Then
                        MessageBox.Show("Không thể đọc nội dung file này, hãy kiểm tra file và đường dẫn.", "Thông báo lỗi file", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        content = DirectCast(sqlDataReader.GetValue(1), Byte())
                    End If
                    Exit While
                End While
                'đóng kết nối lại nếu đang kết nối còn đang mở
                If (Me.conn.State = ConnectionState.Open) Then
                    Me.conn.Close()
                End If
                sqlDataReader.Close()

            Catch ex As Exception
                MessageBox.Show("Lỗi đọc file " & obj.TENFILE & " từ database.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Finally
            End Try
        End If

        If frmBCHDCongDoan.bChonBCHDCD = False Then
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAM", SqlDbType.VarChar, 4)}
            SqlParam(0).Value = obj.NAM

            Try
                oSql = Me.RunSqlCommand("CD_NGUONQUYCONGDOAN_DOCFILE", SqlParam)
                sqlDataReader = oSql.ExecuteReader()
                While sqlDataReader.Read()
                    fileName = DirectCast(sqlDataReader.GetString(0), String)
                    If IsDBNull(sqlDataReader.GetValue(1)) Then
                        MessageBox.Show("Không thể đọc nội dung file này, hãy kiểm tra file và đường dẫn.", "Thông báo lỗi file", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        content = DirectCast(sqlDataReader.GetValue(1), Byte())
                    End If
                    Exit While
                End While
                'đóng kết nối lại nếu đang kết nối còn đang mở
                If (Me.conn.State = ConnectionState.Open) Then
                    Me.conn.Close()
                End If
                sqlDataReader.Close()

            Catch ex As Exception
                MessageBox.Show("Lỗi đọc file " & obj.TENFILE & " từ database.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Finally
            End Try
        End If
        ''xử lý sau khi đọc file từ datatabase 
        Try
            If Not info.Exists Then
                info.Create()
            End If
            If System.IO.File.Exists(info.ToString() & "\" & fileName) = True Then
                System.IO.File.Delete(info.ToString() & "\" & fileName) ''xoá nếu có trong thư mục người dùng (lần xem trước đó)
            End If

            Dim fs As New FileStream(info.ToString() & "\" & fileName, FileMode.CreateNew)
            If fs.CanWrite() Then
                fs.Write(content, 0, System.Convert.ToInt32(content.Length))
                fs.Seek(0, SeekOrigin.Begin)
                fs.Close()
            Else
                fs.Close()
            End If
            Dim psi As New ProcessStartInfo(info.ToString() & "\" & fileName)
            Process.Start(psi)
            frmBCHDCongDoan.SendToBack()
        Catch ex As Exception
            ' MessageBox.Show("File " & obj.TENFILE & " hiện đang mở", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '' tự mở nếu đã mở rồi
            Process.GetCurrentProcess().Close()
            Dim psi As New ProcessStartInfo(info.ToString() & "\" & fileName)
            Process.Start(psi)
            frmBCHDCongDoan.SendToBack()
        Finally
        End Try
    End Sub
    Public Function InsertInfo_BC(ByVal obj As objBCHDCongDoan) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAM", SqlDbType.VarChar, 7), _
                                                New SqlParameter("@HDCD_TENFILE", SqlDbType.NVarChar, 500), _
                                                New SqlParameter("@HDCD_NOIDUNG", SqlDbType.Binary), _
                                                New SqlParameter("@HDCD_GHICHU", SqlDbType.NVarChar, 500)}
            SqlParam(0).Value = obj.THANGNAM
            SqlParam(1).Value = obj.TENFILE
            If obj.NOIDUNG Is Nothing Then
                SqlParam(2).Value = DBNull.Value
            Else
                SqlParam(2).Value = obj.NOIDUNG
            End If


            SqlParam(3).Value = obj.GHICHU


            table = getTableProcedure("CD_HOATDONGCONGDOAN_I", SqlParam)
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
    Public Function InsertInfo_Quy(ByVal obj As objBCHDCongDoan) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAM", SqlDbType.VarChar, 4), _
                                                New SqlParameter("@NQCD_TENFILE", SqlDbType.NVarChar, 500), _
                                                New SqlParameter("@NQCD_NOIDUNG", SqlDbType.Binary), _
                                                New SqlParameter("@NQCD_GHICHU", SqlDbType.NVarChar, 500)}
            SqlParam(0).Value = obj.NAM
            SqlParam(1).Value = obj.TENFILE
            If obj.NOIDUNG Is Nothing Then
                SqlParam(2).Value = DBNull.Value
            Else
                SqlParam(2).Value = obj.NOIDUNG
            End If


            SqlParam(3).Value = obj.GHICHU


            table = getTableProcedure("CD_NGUONQUYCONGDOAN_I", SqlParam)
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
    Public Function UpdateInfo_BC(ByVal obj As objBCHDCongDoan) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@HDCD_THANGNAM", SqlDbType.VarChar, 7), _
                                              New SqlParameter("@HDCD_TENFILE", SqlDbType.NVarChar, 50), _
                                              New SqlParameter("@HDCD_NOIDUNG", SqlDbType.Binary), _
                                              New SqlParameter("@HDCD_GHICHU", SqlDbType.NVarChar, 50)}
            SqlParam(0).Value = obj.THANGNAM
            SqlParam(1).Value = obj.TENFILE
            If obj.NOIDUNG Is Nothing OrElse obj.NOIDUNG.Length = 0 Then
                SqlParam(2).Value = DBNull.Value
            Else
                SqlParam(2).Value = obj.NOIDUNG
            End If

            SqlParam(3).Value = obj.GHICHU

            table = getTableProcedure("CD_HOATDONGCONGDOAN_U", SqlParam)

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
    Public Function UpdateInfo_Quy(ByVal obj As objBCHDCongDoan) As Boolean
        Dim flag As Boolean
        Dim table As DataTable
        Try
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NQCD_NAM", SqlDbType.VarChar, 4), _
                                                New SqlParameter("@NQCD_TENFILE", SqlDbType.NVarChar, 500), _
                                                New SqlParameter("@NQCD_NOIDUNG", SqlDbType.Binary), _
                                                New SqlParameter("@NQCD_GHICHU", SqlDbType.NVarChar, 500)}
            SqlParam(0).Value = obj.NAM
            SqlParam(1).Value = obj.TENFILE
            If obj.NOIDUNG Is Nothing OrElse obj.NOIDUNG.Length = 0 Then
                SqlParam(2).Value = DBNull.Value
            Else
                SqlParam(2).Value = obj.NOIDUNG
            End If

            SqlParam(3).Value = obj.GHICHU

            table = getTableProcedure("CD_NGUONQUYCONGDOAN_U", SqlParam)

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
