Imports System
Imports System.Data
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class clsDThongKeDanhSachCB_CNVBiKyLuat
    Inherits DALSQL

    Public Function QuoteString(ByVal s As String) As String
        Return s.Replace("'", "''")
    End Function

    Public Function LoadDS(ByVal obj As objThongKeDanhSachCB_CNVBiKyLuat) As DataTable
        Dim table As DataTable
        Dim strSQL As String = ""

        If obj.ChonBang = 1 Then
            strSQL = ("SELECT STT='',ST_DONVI.X_MA_ AS XUONG ,")
            strSQL = strSQL + " KT = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T"
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA"
            strSQL = strSQL + " WHERE T.KL_MA='KT'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + "  ),"
            strSQL = strSQL + " KTBVB = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='KTBVB'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " ),"
            strSQL = strSQL + " KDTGNL = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='KDTGNL'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " ),"
            strSQL = strSQL + " CCTVMLTG = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='CCTVMLTG'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " ),"
            strSQL = strSQL + " DCCT = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='DCCT'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " ),"
            strSQL = strSQL + " CC = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='CC'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " ),"
            strSQL = strSQL + " ST = ("
            strSQL = strSQL + " SELECT COUNT(NV_MA) FROM ST_NHANVIENKYLUAT AS T "
            strSQL = strSQL + " INNER JOIN ST_DONVI AS DV ON T.DV_MA = DV.DV_MA "
            strSQL = strSQL + " WHERE T.KL_MA='ST'"
            strSQL = strSQL + " AND DV.X_MA_ = ST_DONVI.X_MA_"
            strSQL = strSQL + " AND T.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " )"
            strSQL = strSQL + " FROM ST_NHANVIEN INNER JOIN ST_NHANVIENKYLUAT ON ST_NHANVIEN.NV_MA = ST_NHANVIENKYLUAT.NV_MA"
            strSQL = strSQL + " INNER JOIN ST_DONVI ON ST_NHANVIEN.DV_MA = ST_DONVI.DV_MA"
            strSQL = strSQL + " WHERE ST_NHANVIEN.NV_MA NOT IN (SELECT NV_MA FROM ST_NHANVIENTHOIVIEC)"
            strSQL = strSQL + " AND ST_NHANVIEN.DV_MA NOT IN ('NV','NV01')"
            strSQL = strSQL + " AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + " GROUP BY"
            strSQL = strSQL + " ST_DONVI.X_MA_"
        End If
        If obj.ChonBang = 2 Then
            strSQL = (" SELECT STT='',")
            strSQL = strSQL + " ST_NHANVIEN.NV_TEN AS TEN,"
            strSQL = strSQL + " ST_NHANVIEN.NV_MA AS MA,"
            strSQL = strSQL + " ST_NHANVIEN.DV_MA AS DV,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_Ngaybatdau AS NGAYBATDAU,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_Ngayketthuc AS NGAYKETTHUC,"
            strSQL = strSQL + " SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='KTBVB' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "') THEN 1 ELSE 0 END) as SOLAN,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " FROM ST_NHANVIEN INNER JOIN ST_NHANVIENKYLUAT ON ST_NHANVIEN.NV_MA = ST_NHANVIENKYLUAT.NV_MA"
            strSQL = strSQL + " WHERE ST_NHANVIEN.NV_MA NOT IN (SELECT NV_MA FROM ST_NHANVIENTHOIVIEC)"
            strSQL = strSQL + " AND ST_NHANVIEN.DV_MA NOT IN ('NV','NV01')"
            strSQL = strSQL + " AND ST_NHANVIENKYLUAT.KL_MA ='KTBVB'"
            strSQL = strSQL + " GROUP BY ST_NHANVIEN.NV_TEN ,ST_NHANVIEN.NV_MA ,ST_NHANVIEN.DV_MA ,ST_NHANVIENKYLUAT.KL_Ngaybatdau ,ST_NHANVIENKYLUAT.KL_Ngayketthuc ,ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " HAVING SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='KTBVB' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "') THEN 1 ELSE 0 END) >= 1"
        End If

        If obj.ChonBang = 3 Then
            '' KDTGNL GOM :KDTGNL + CCTVMLTG + CC
            strSQL = (" SELECT stt='',ST_NHANVIEN.NV_TEN AS TEN,")
            strSQL = strSQL + "ST_NHANVIEN.NV_MA AS MA,"
            strSQL = strSQL + "ST_NHANVIEN.DV_MA AS DV,"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_Ngaybatdau AS NGAYBATDAU,"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_Ngayketthuc AS NGAYKETTHUC,"
            strSQL = strSQL + "SOLAN = (SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='KTKDTGNL' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + ") THEN 1 ELSE 0 END)"
            strSQL = strSQL + " + SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='CCTVMLTG' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "'"
            strSQL = strSQL + ") THEN 1 ELSE 0 END)"
            strSQL = strSQL + " + SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='CC' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "' "
            strSQL = strSQL + " ) THEN 1 ELSE 0 END)),"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " FROM ST_NHANVIEN INNER JOIN ST_NHANVIENKYLUAT ON ST_NHANVIEN.NV_MA = ST_NHANVIENKYLUAT.NV_MA"
            strSQL = strSQL + " WHERE ST_NHANVIEN.NV_MA NOT IN (SELECT NV_MA FROM ST_NHANVIENTHOIVIEC)"
            strSQL = strSQL + " AND ST_NHANVIEN.DV_MA NOT IN ('NV','NV01')"
            strSQL = strSQL + " AND ST_NHANVIENKYLUAT.KL_MA IN ('KTKDTGNL','CCTVMLTG','CC')"
            strSQL = strSQL + " GROUP BY ST_NHANVIEN.NV_TEN ,ST_NHANVIEN.NV_MA ,ST_NHANVIEN.DV_MA ,"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_Ngaybatdau ,"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_Ngayketthuc ,"
            strSQL = strSQL + "ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " HAVING (SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='KTKDTGNL' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "' "
            strSQL = strSQL + ") THEN 1 ELSE 0 END) >= 1"
            strSQL = strSQL + "OR "
            strSQL = strSQL + "SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='CCTVMLTG' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "' "
            strSQL = strSQL + ") THEN 1 ELSE 0 END) >=1 OR "
            strSQL = strSQL + "SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='CC' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "' "
            strSQL = strSQL + " ) THEN 1 ELSE 0 END)>=1)"
        End If
        If obj.ChonBang = 4 Then
            strSQL = (" SELECT STT='',")
            strSQL = strSQL + " ST_NHANVIEN.NV_TEN AS TEN,"
            strSQL = strSQL + " ST_NHANVIEN.NV_MA AS MA,"
            strSQL = strSQL + " ST_NHANVIEN.DV_MA AS DV,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_Ngaybatdau AS NGAYBATDAU,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_Ngayketthuc AS NGAYKETTHUC,"
            strSQL = strSQL + " SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='ST' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "') THEN 1 ELSE 0 END) as SOLAN,"
            strSQL = strSQL + " ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " FROM ST_NHANVIEN INNER JOIN ST_NHANVIENKYLUAT ON ST_NHANVIEN.NV_MA = ST_NHANVIENKYLUAT.NV_MA"
            strSQL = strSQL + " WHERE ST_NHANVIEN.NV_MA NOT IN (SELECT NV_MA FROM ST_NHANVIENTHOIVIEC)"
            strSQL = strSQL + " AND ST_NHANVIEN.DV_MA NOT IN ('NV','NV01')"
            strSQL = strSQL + " AND ST_NHANVIENKYLUAT.KL_MA ='ST'"
            strSQL = strSQL + " GROUP BY ST_NHANVIEN.NV_TEN ,ST_NHANVIEN.NV_MA ,ST_NHANVIEN.DV_MA ,ST_NHANVIENKYLUAT.KL_Ngaybatdau ,ST_NHANVIENKYLUAT.KL_Ngayketthuc ,ST_NHANVIENKYLUAT.KL_LYDO"
            strSQL = strSQL + " HAVING SUM(CASE WHEN (ST_NHANVIENKYLUAT.KL_MA ='ST' AND ST_NHANVIENKYLUAT.KL_Ngaybatdau BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "') THEN 1 ELSE 0 END) >= 1"
        End If
        'Thuc thi cau truy van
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
    Public Function GoiThuTuc(ByVal m_sSP_Name As String, ByVal m_listpar As ArrayList)
        Me.execProc(m_sSP_Name, m_listpar)
    End Function
    Public Function UpdateInfo(ByVal obj As objThongKeDanhSachCB_CNVBiKyLuat) As Boolean
        Dim flag As Boolean
        Dim strSQL As String = "BEGIN TRANSACTION" & ChrW(13) & ChrW(10)

        'If obj.ChonBang = 1 Then
        '    strSQL = ((((strSQL & "SET TRANSACTION ISOLATION LEVEL SERIALIZABLE" & ChrW(13) & ChrW(10)) & String.Concat(New String() {"update ST_NHANVIEN set TEN_TAIWAN =N'", Me.QuoteString(obj.TENTAIWAN), "' where NV_MA=N'", Me.QuoteString(obj.MA)}) & "'" & ChrW(13) & ChrW(10)) & "if(@@ERROR<>0)" & ChrW(13) & ChrW(10)) & "ROLLBACK TRANSACTION" & ChrW(13) & ChrW(10) & "COMMIT TRANSACTION")
        'End If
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
