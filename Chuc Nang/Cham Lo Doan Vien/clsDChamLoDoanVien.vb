Imports Microsoft.VisualBasic.CompilerServices
Imports System
Imports System.Data
Imports System.Windows.Forms
Imports System.Data.SqlClient
Public Class clsDChamLoDoanVien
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

    Public Function LoadDS(ByVal obj As objChamLoDoanVien) As DataTable
        Dim table As DataTable
        Dim strSQL As String = ""

        If obj.CHONBANG = 1 Then
            strSQL += "SELECT * FROM CD_THAMHOIDOANVIEN WHERE CD_MANV = N'" & Me.QuoteString(obj.MANV) & "'" & " AND CD_THANGNAM ='" & Me.QuoteString(obj.THANG) & "'"
        End If
        If obj.CHONBANG = 2 Then
            strSQL += "SELECT * FROM CD_HOANCANHDOANVIEN WHERE CD_MANV = N'" & Me.QuoteString(obj.MANV) & "'" & " AND RIGHT(CD_THANGNAM,4) ='" & Me.QuoteString(obj.THANG) & "'"
        End If
        If obj.CHONBANG = 3 Then
            strSQL += "SELECT * FROM CD_QUYTAMLONGVANG WHERE CD_MANV = N'" & Me.QuoteString(obj.MANV) & "'" & " AND RIGHT(CD_THANGNAM,4) ='" & Me.QuoteString(obj.THANG) & "'"
        End If
        If obj.CHONBANG = 4 Then
            strSQL += "SELECT COUNT(CD_MANV) AS TONGSO, SUM(CD_SOTIEN) AS TONGTIEN"
            strSQL += " FROM CD_QUYTAMLONGVANG"
            strSQL += " INNER JOIN ST_NHANVIEN ON CD_QUYTAMLONGVANG.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " LEFT JOIN ST_DONVI ON ST_NHANVIEN.DV_MA = ST_DONVI.DV_MA"
            strSQL += " WHERE CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC) AND CD_SOTIEN <> 0 AND DV_TV = 0"
        End If
        If obj.CHONBANG = 5 Then
            strSQL += "SELECT COUNT(CD_MANV) AS TONGSO,"
            strSQL += " SUM(CASE WHEN CD_NGHEO = 1 THEN 1 ELSE 0 END) AS NGHEO,"
            strSQL += " SUM(CASE WHEN CD_CANNGHEO = 1 THEN 1 ELSE 0 END) AS CANNGHEO,"
            strSQL += " (SELECT COUNT(DT_MA)"
            strSQL += " FROM ST_NHANVIEN"
            strSQL += " INNER JOIN CD_HOANCANHDOANVIEN ON CD_HOANCANHDOANVIEN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " LEFT JOIN ST_DONVI ON ST_NHANVIEN.DV_MA = ST_DONVI.DV_MA"
            strSQL += " WHERE DT_MA = 'KHOME'"
            If obj.NGHEO = True Then
                strSQL += " AND CD_NGHEO = 1"
            ElseIf obj.CANNGHEO = True Then
                strSQL += " AND CD_CANNGHEO = 1"
            Else
                strSQL += ""
            End If
            strSQL += " AND DV_TV = 0 AND RIGHT(CD_THANGNAM,4) ='" & Me.QuoteString(obj.THANG) & "') AS KHOME"
            strSQL += " FROM CD_HOANCANHDOANVIEN"
            strSQL += " INNER JOIN ST_NHANVIEN ON CD_HOANCANHDOANVIEN.CD_MANV = ST_NHANVIEN.NV_Ma"
            strSQL += " LEFT JOIN ST_DANTOC ON ST_NHANVIEN.DT_MA = ST_DANTOC.DT_Ma"
            strSQL += " LEFT JOIN ST_DONVI ON ST_NHANVIEN.DV_MA = ST_DONVI.DV_MA"
            strSQL += " WHERE CD_MANV NOT IN (SELECT NV_Ma FROM ST_NHANVIENTHOIVIEC) AND DV_TV = 0 AND RIGHT(CD_THANGNAM,4) ='" & Me.QuoteString(obj.THANG) & "'"
            If obj.NGHEO = True Then
                strSQL += " AND CD_NGHEO = 1"
            ElseIf obj.CANNGHEO = True Then
                strSQL += " AND CD_CANNGHEO = 1"
            Else
                strSQL += ""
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

    Public Function InsertInfo(ByVal obj As objChamLoDoanVien) As Boolean
        Dim flag As Boolean
        Dim strSQL As String = "BEGIN TRANSACTION" & ChrW(13) & ChrW(10)
        strSQL = (strSQL & "SET TRANSACTION ISOLATION LEVEL SERIALIZABLE" & ChrW(13) & ChrW(10))

        If obj.CHONBANG = 1 Then
            strSQL = ((String.Concat(New String() {strSQL, "insert into CD_THAMHOIDOANVIEN([CD_MANV],[CD_THANGNAM],[CD_MA_TTCD],[CD_TEN_TTCD],[CD_DV_TTCD],[CD_TIENKH],[CD_TIENTS_L1],[CD_TIENTS_L2],[CD_TIENB_BHXH],[CD_TIENB_SAYTHAI],[CD_TIENB_NAMVIEN],[CD_TIENB_PHAUTHUAT],[CD_TIENKHHGD],[CD_TIENDAMTANG],[CD_TIENKHOKHAN],[CD_KYNHAN]) values(N'", obj.MANV, "',N'", obj.THANG, "',N'", obj.m_sMaTTCD, "',N'", obj.TENTTCD, "',N'", obj.DVTTCD, "',N'", obj.TIENKH, "',N'", obj.TIENTSL1, "',N'", obj.TIENTSL2, "',N'", obj.TIENBHXH, "',N'", obj.TIENST, "',N'", obj.TIENNAMVIEN, "',N'", obj.TIENPHAUTHUAT, "',N'", obj.TIENKHHGD, "',N'", obj.TIENDAMTANG, "',N'", obj.TIENKHOKHAN, "',N'"}) & "')" & ChrW(13) & ChrW(10) & "if(@@ERROR<>0)" & ChrW(13) & ChrW(10)) & "ROLLBACK TRANSACTION" & ChrW(13) & ChrW(10) & "COMMIT TRANSACTION")
        End If
        If obj.CHONBANG = 2 Then
            strSQL = ((String.Concat(New String() {strSQL, "insert into CD_HOANCANHDOANVIEN(CD_MANV, CD_THANGNAM, CD_NGHEO, CD_CANNGHEO,CD_Ngayphat,CD_Ghichu) values(N'", Me.QuoteString(obj.MANV), "',N'", Me.QuoteString(obj.THANG), "',N'", Me.QuoteString(obj.NGHEO), "',N'", Me.QuoteString(obj.CANNGHEO), "','", Me.QuoteString(obj.ngayphatqua), "',N'", Me.QuoteString(obj.GHICHU)}) & "')" & ChrW(13) & ChrW(10) & "if(@@ERROR<>0)" & ChrW(13) & ChrW(10)) & "ROLLBACK TRANSACTION" & ChrW(13) & ChrW(10) & "COMMIT TRANSACTION")
        End If
        If obj.CHONBANG = 3 Then
            strSQL = ((String.Concat(New String() {strSQL, "insert into CD_QUYTAMLONGVANG(CD_MANV, CD_THANGNAM, CD_SOTIEN, CD_GHICHU) values(N'", Me.QuoteString(obj.MANV), "',N'", Me.QuoteString(obj.THANG), "',N'", Me.QuoteString(obj.SOTIEN), "',N'", Me.QuoteString(obj.GHICHU)}) & "')" & ChrW(13) & ChrW(10) & "if(@@ERROR<>0)" & ChrW(13) & ChrW(10)) & "ROLLBACK TRANSACTION" & ChrW(13) & ChrW(10) & "COMMIT TRANSACTION")
        End If
        Try
            flag = Me.execSQL(strSQL)
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
            flag = False
            ProjectData.ClearProjectError()
        End Try
        Return flag
    End Function

    Public Function UpdateInfo(ByVal obj As objChamLoDoanVien) As Boolean
        Dim flag As Boolean
        Dim strSQL As String = "BEGIN TRANSACTION" & ChrW(13) & ChrW(10)

        If obj.CHONBANG = 1 Then
            strSQL = "UPDATE CD_THAMHOIDOANVIEN "
            strSQL = strSQL + " SET CD_MA_TTCD = N'" + obj.MATTCD + "',"
            strSQL = strSQL + " CD_TEN_TTCD = N'" + obj.TENTTCD + "',"
            strSQL = strSQL + " CD_DV_TTCD = N'" + obj.DVTTCD + "',"
            strSQL = strSQL + " CD_TIENKH = N'" + obj.TIENKH + "',"
            strSQL = strSQL + " CD_TIENTS_L1 = N'" + obj.TIENTSL1 + "',"
            strSQL = strSQL + " CD_TIENTS_L2 = N'" + obj.TIENTSL2 + "',"
            strSQL = strSQL + " CD_TIENB_BHXH = N'" + obj.TIENBHXH + "',"
            strSQL = strSQL + " CD_TIENB_SAYTHAI = N'" + obj.TIENST + "',"
            strSQL = strSQL + " CD_TIENB_NAMVIEN = N'" + obj.TIENNAMVIEN + "',"
            strSQL = strSQL + " CD_TIENB_PHAUTHUAT = N'" + obj.TIENPHAUTHUAT + "',"
            strSQL = strSQL + " CD_TIENKHHGD = N'" + obj.TIENKHHGD + "',"
            strSQL = strSQL + " CD_TIENDAMTANG = N'" + obj.TIENDAMTANG + "',"
            strSQL = strSQL + " CD_TIENKHOKHAN = N'" + obj.TIENKHOKHAN + "',"
            strSQL = strSQL + " CD_KYNHAN = ''"
            strSQL = strSQL + " WHERE CD_MANV = '" + obj.MANV + "'"
            strSQL = strSQL + " AND CD_THANGNAM = '" + obj.THANG + "'"
        End If
        If obj.CHONBANG = 2 Then
            strSQL = "UPDATE CD_HOANCANHDOANVIEN "
            strSQL = strSQL + " SET CD_NGAYPHAT = N'" + Me.QuoteString(obj.ngayphatqua) + "'"
            strSQL = strSQL + " WHERE CD_MANV = N'" & Me.QuoteString(obj.MANV) & "'" & " AND RIGHT(CD_THANGNAM,4) ='" & Me.QuoteString(obj.THANG) & "'"
        End If

        If obj.CHONBANG = 3 Then
            strSQL = "UPDATE CD_QUYTAMLONGVANG "
            strSQL = strSQL + " SET CD_SOTIEN = N'" + Me.QuoteString(obj.SOTIEN) + "',"
            strSQL = strSQL + " CD_GHICHU = N'" + Me.QuoteString(obj.GHICHU) + "'"
            strSQL = strSQL + " WHERE CD_MANV = '" + Me.QuoteString(obj.MANV) + "'"
            strSQL = strSQL + " AND CD_THANGNAM = '" + Me.QuoteString(obj.THANG) + "'"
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
