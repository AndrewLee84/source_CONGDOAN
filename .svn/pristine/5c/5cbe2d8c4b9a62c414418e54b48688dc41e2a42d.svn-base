Imports Microsoft.VisualBasic.CompilerServices
Imports System
Imports System.Data
Imports System.Windows.Forms
Imports System.Data.SqlClient
Public Class clsDCapNhatHoSoDoanVien
    Inherits DALSQL

    Public Function QuoteString(ByVal s As String) As String
        Return s.Replace("'", "''")
    End Function

    Public Function getTable(ByVal m_sSP_Name As String)
        Dim table As DataTable
        'Thuc thi cau truy van
        Try
            table = Me.getTableProcedure(m_sSP_Name)
        Catch ex As Exception
            MessageBox.Show(ex.ToString, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return table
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

    Public Function LoadDS(ByVal obj As objCapNhatHoSoDoanVien) As DataTable
        Dim table As DataTable
        Dim strSQL As String = ""

        If obj.CHONBANG = 1 Then
            strSQL += "SELECT * FROM CD_CONGDOAN WHERE CD_MANV = N'" & Me.QuoteString(obj.MANV) & "'"
            strSQL += "AND CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
            'strSQL += "SELECT * FROM IT_CONGDOAN WHERE SOTHE = N'" & Me.QuoteString(obj.MANV) & "'"
            'strSQL += "AND SOTHE NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
        End If
        If obj.CHONBANG = 2 Then
            strSQL += "SELECT NAM = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 1 THEN 1 ELSE 0 END)"
            strSQL += " ,NU = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 0 THEN 1 ELSE 0 END)"
            strSQL += " FROM CD_CONGDOAN INNER JOIN ST_NHANVIEN ON CD_CONGDOAN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " WHERE CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
            'strSQL += " FROM IT_CONGDOAN INNER JOIN ST_NHANVIEN ON IT_CONGDOAN.SOTHE = ST_NHANVIEN.NV_Ma"
            'strSQL += " WHERE SOTHE NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
        End If
        If obj.CHONBANG = 3 Then
            strSQL += "SELECT NAM = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 1 THEN 1 ELSE 0 END)"
            strSQL += " ,NU = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 0 THEN 1 ELSE 0 END)"
            strSQL += " FROM CD_CONGDOAN INNER JOIN ST_NHANVIEN ON CD_CONGDOAN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " WHERE CD_CONGDOAN.CD_NGAYVAODOAN >= '" & obj.TUNGAY & "' AND CD_CONGDOAN.CD_NGAYVAODOAN <= '" & obj.DENNGAY & "'"
            strSQL += " AND CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
            'strSQL += " FROM IT_CONGDOAN INNER JOIN ST_NHANVIEN ON IT_CONGDOAN.SOTHE = ST_NHANVIEN.NV_Ma"
            'strSQL += " WHERE IT_CONGDOAN.NGAYVAOCD >= '" & obj.TUNGAY & "' AND IT_CONGDOAN.NGAYVAOCD <= '" & obj.DENNGAY & "'"
            'strSQL += " AND SOTHE NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
        End If
        If obj.CHONBANG = 4 Then
            strSQL += "SELECT TONGSO = COUNT(*)"
            strSQL += " ,NAM = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 1 THEN 1 ELSE 0 END)"
            strSQL += " ,NU = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 0 THEN 1 ELSE 0 END)"
            strSQL += " FROM CD_CONGDOAN INNER JOIN ST_NHANVIEN ON CD_CONGDOAN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " WHERE CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
            If obj.FLAG = False Then
                strSQL += " AND NV_THOIVIEC = 1"
            Else
                strSQL += " AND NV_THOIVIEC = 0"
            End If
        End If
        If obj.CHONBANG = 5 Then
            strSQL += "SELECT TONGSO = COUNT(*)"
            strSQL += " ,NAM = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 1 THEN 1 ELSE 0 END)"
            strSQL += " ,NU = SUM(CASE WHEN ST_NHANVIEN.NV_GioiTinh = 0 THEN 1 ELSE 0 END)"
            strSQL += " FROM CD_CONGDOAN INNER JOIN ST_NHANVIEN ON CD_CONGDOAN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " WHERE CD_CONGDOAN.CD_NGAYVAODOAN >= '" & obj.TUNGAY & "' AND CD_CONGDOAN.CD_NGAYVAODOAN <= '" & obj.DENNGAY & "'"
            strSQL += " AND CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC WHERE YEAR(TV_NgayThoiViec) <= 2016)"
            If obj.FLAG = False Then
                strSQL += " AND NV_THOIVIEC = 1"
            Else
                strSQL += " AND NV_THOIVIEC = 0"
            End If
        End If
        Try
            table = Me.getTableSQL(strSQL)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message)
            table = Nothing
            ProjectData.ClearProjectError()
        End Try
        Return table
    End Function

    Public Function UpdateInfo(ByVal obj As objCapNhatHoSoDoanVien) As Boolean
        Dim flag As Boolean
        Dim strSQL As String = "BEGIN TRANSACTION" & ChrW(13) & ChrW(10)

        If obj.CHONBANG = 1 Then
            strSQL = "UPDATE CD_CONGDOAN "
            strSQL = strSQL + " SET CD_SOQD = N'" + Me.QuoteString(obj.SOQD) + "',"
            If obj.NGAYBONHIEM = "NULL" Then
                strSQL = strSQL + " CD_NGAYBONHIEM = " + Me.QuoteString(obj.NGAYBONHIEM) + ","
            Else
                strSQL = strSQL + " CD_NGAYBONHIEM = '" + Me.QuoteString(obj.NGAYBONHIEM) + "',"
            End If
            strSQL = strSQL + " CD_CHINHTRI = N'" + Me.QuoteString(obj.CHINHTRI) + "',"
            strSQL = strSQL + " CD_CHUYENDEN = N'" + Me.QuoteString(obj.CHUYENDEN) + "',"
            strSQL = strSQL + " CD_CHUYENDI = N'" + Me.QuoteString(obj.CHUYENDI) + "',"
            strSQL = strSQL + " CD_CHUCVUDOAN = N'" + Me.QuoteString(obj.CHUCVUCD) + "',"
            strSQL = strSQL + " CD_THEDOAN = N'" + Me.QuoteString(obj.THEDOAN) + "',"
            'strSQL = strSQL + " CD_NGAYVAODOAN = N'" + Me.QuoteString(obj.NGAYVAOCD) + "',"
            strSQL = strSQL + " CD_NOIVAODOAN = N'" + Me.QuoteString(obj.NOIVAODOAN) + "',"
            strSQL = strSQL + " CD_CHUCVUDANG = N'" + Me.QuoteString(obj.CHUCVUDANG) + "',"
            strSQL = strSQL + " CD_THEDANG = N'" + Me.QuoteString(obj.THEDANG) + "',"
            If obj.NGAYVAODANG = "NULL" Then
                strSQL = strSQL + " CD_NGAYVAODANG = " + Me.QuoteString(obj.NGAYVAODANG) + ","
            Else
                strSQL = strSQL + " CD_NGAYVAODANG = '" + Me.QuoteString(obj.NGAYVAODANG) + "',"
            End If
            strSQL = strSQL + " CD_NOIVAODANG = N'" + Me.QuoteString(obj.NOIVAODANG) + "',"
            strSQL = strSQL + " CD_GHICHU = N'" + Me.QuoteString(obj.GHICHU) + "'"
            strSQL = strSQL + " WHERE CD_MANV = '" + Me.QuoteString(obj.MANV) + "'"
            strSQL = strSQL + " AND CD_NGAYVAODOAN = '" + Me.QuoteString(obj.NGAYVAOCD) + "'"
        End If
        Try
            flag = Me.execSQL(strSQL)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message)
            flag = False
            ProjectData.ClearProjectError()
        End Try
        Return flag
    End Function

End Class
