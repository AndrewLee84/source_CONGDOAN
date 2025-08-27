Imports System
Imports System.Data
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class clsD_DSNQSN
    Inherits DALSQL

    Public Function QuoteString(ByVal s As String) As String
        Return s.Replace("'", "''")
    End Function

    Public Function Insert(ByVal obj As obj_DSNQSN) As Boolean
        Dim Sql As String
        Dim TABLE_CHECK As DataTable
        If obj.AO_VP.Length < 51 And obj.AO_CB.Length < 51 And obj.AO_CN.Length < 51 And obj.AO_SQ.Length < 51 And obj.AO_KCS.Length < 51 And obj.TM_CD.Length < 51 And obj.AO_VC.Length < 51 And obj.AO_TC.Length < 51 And obj.AO_YTE.Length < 51 And obj.AO_NAUAN.Length < 51 And obj.AO_TRANGTINH.Length < 51 And obj.GhiChu.Length < 201 Then
            Try
                Dim SQL_CHECK As String
                SQL_CHECK = " SELECT * FROM CD_QUASINHNHAT  "
                SQL_CHECK = SQL_CHECK + " WHERE MANV =  " & obj.MANV
                SQL_CHECK = SQL_CHECK + " AND NAM_SINHNHAT = " & obj.Nam
                TABLE_CHECK = Me.getTableSQL(SQL_CHECK)
                If TABLE_CHECK.Rows.Count > 0 Then
                    Sql = " UPDATE CD_QUASINHNHAT "
                    Sql = Sql + " SET AO_VP =  N'" & obj.AO_VP
                    Sql = Sql + "',AO_CB =  N'" & obj.AO_CB
                    Sql = Sql + "',AO_CN =  N'" & obj.AO_CN
                    Sql = Sql + "',AO_SQ =  N'" & obj.AO_SQ
                    Sql = Sql + "',AO_KCS =  N'" & obj.AO_KCS
                    Sql = Sql + "',TM_CD =  N'" & obj.TM_CD
                    Sql = Sql + "',AO_VC =  N'" & obj.AO_VC
                    Sql = Sql + "',AO_TC =  N'" & obj.AO_TC
                    Sql = Sql + "',AO_YTE =  N'" & obj.AO_YTE
                    Sql = Sql + "',AO_NAUAN =  N'" & obj.AO_NAUAN
                    Sql = Sql + "',AO_TRANGTINH =  N'" & obj.AO_TRANGTINH
                    Sql = Sql + "',GHICHU =  N'" & obj.GhiChu & "'"
                    Sql = Sql + " WHERE MANV =  '" & obj.MANV & "' "
                    Sql = Sql + " AND NAM_SINHNHAT = '" & obj.Nam & "'"
                Else
                    Sql = "INSERT INTO CD_QUASINHNHAT (MANV , NAM_SINHNHAT, AO_VP, AO_CB, AO_CN, AO_SQ, AO_KCS, TM_CD, AO_VC, AO_TC, AO_YTE, AO_NAUAN, AO_TRANGTINH, GHICHU) VALUES ( "
                    Sql = Sql + "'" & obj.MANV & "',"
                    Sql = Sql + "'" & obj.Nam & "',"
                    Sql = Sql + "N'" & obj.AO_VP & "',"
                    Sql = Sql + "N'" & obj.AO_CB & "',"
                    Sql = Sql + "N'" & obj.AO_CN & "',"
                    Sql = Sql + "N'" & obj.AO_SQ & "',"
                    Sql = Sql + "N'" & obj.AO_KCS & "',"
                    Sql = Sql + "N'" & obj.TM_CD & "',"
                    Sql = Sql + "N'" & obj.AO_VC & "',"
                    Sql = Sql + "N'" & obj.AO_TC & "',"
                    Sql = Sql + "N'" & obj.AO_YTE & "',"
                    Sql = Sql + "N'" & obj.AO_NAUAN & "',"
                    Sql = Sql + "N'" & obj.AO_TRANGTINH & "',"
                    Sql = Sql + "N'" & obj.GhiChu & "'"
                    Sql = Sql + ")"
                End If


            Catch ex As Exception
                MessageBox.Show("Lỗi insert", "Err", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            execSQL(Sql)
        Else
            MessageBox.Show("Số ký tự vượt quá giới hạn cho phép", "Err", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If



    End Function

    Public Function LoadDS(ByVal obj As obj_DSNQSN) As DataTable
        Dim table As DataTable
        Dim strSQL As String = ""
        If obj.ChonBang = 1 Then
            strSQL = ("select STT='',NV.NV_TEN AS HOTEN,NV.DV_MA AS DONVI,CD.CD_MANV AS SOTHE,")
            strSQL = strSQL + " NAM = CASE WHEN nv.NV_GioiTinh = 1 THEN 'X' ELSE '' END,"
            strSQL = strSQL + " NU = CASE WHEN nv.NV_GioiTinh = 0 THEN 'X' ELSE '' END,"
            strSQL = strSQL + " (CONVERT(NVARCHAR(10),nv.NV_Ngaysinh ,103)) AS NGAYSINH,"
            strSQL = strSQL + " CVU.CVU_Ten AS CHUCVUCTY,CD.CD_CHUCVUDOAN AS CHUCVUCD,(CONVERT(NVARCHAR(10),NV.NV_Ngayvao,103)) AS NGAYVAOCTY,"
            strSQL = strSQL + " (CONVERT(NVARCHAR(10), CD.CD_NGAYVAODOAN ,103)) AS NGAYVAOCD,QSN.AO_VP,QSN.AO_CB,QSN.AO_CN,QSN.AO_SQ,QSN.AO_KCS,QSN.TM_CD,QSN.AO_VC,QSN.AO_TC,QSN.AO_YTE,QSN.AO_NAUAN,QSN.AO_TRANGTINH, QSN.GHICHU "
            strSQL = strSQL + " FROM CD_CONGDOAN CD "
            strSQL = strSQL + " INNER JOIN ST_NHANVIEN NV ON CD.CD_MANV = NV.NV_MA "
            strSQL = strSQL + " INNER JOIN ST_DONVI DV ON NV.DV_MA = DV.DV_MA "

            strSQL = strSQL + " LEFT JOIN ST_CHUCVU CVU ON CVU.CVU_Ma = NV.CVU_MA LEFT JOIN CD_QUASINHNHAT AS QSN ON NV.NV_Ma = QSN.MANV "
            strSQL = strSQL + " left join "
            strSQL = strSQL + " ( "
            strSQL = strSQL + " select MANV , max(NAM_SINHNHAT) as NAM_MAX "
            strSQL = strSQL + " from CD_QUASINHNHAT "
            strSQL = strSQL + " group by manv "
            strSQL = strSQL + " ) as  QUASN_MAX on QUASN_MAX.MANV = QSN.MANV and QUASN_MAX.NAM_MAX = QSN.NAM_SINHNHAT "
            strSQL = strSQL + " WHERE "
            strSQL = strSQL + " NV.DV_MA NOT IN ('T','T01','T01ST','T02','T02ST','T03','T03ST','T05','T06','T07','TST', 'B_T', 'B_T01', 'B_T01ST', 'B_T02', 'B_TST') AND"
            strSQL = strSQL + "  NV.NV_THOIVIEC = 0 AND"
            strSQL = strSQL + " MONTH(NV.NV_Ngaysinh) >= '" & Me.QuoteString(obj.mNBD) & "' and"
            strSQL = strSQL + " MONTH(NV.NV_Ngaysinh) <= '" & Me.QuoteString(obj.mNKT) & "'"
            strSQL = strSQL + "  and "
            strSQL = strSQL + "  ( "
            strSQL = strSQL + "  QSN.MANV = QUASN_MAX.MANV "
            strSQL = strSQL + " or "
            strSQL = strSQL + "  QSN.MANV is NULL "
            strSQL = strSQL + "  )"
            strSQL = strSQL + " order by NV_MA"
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
End Class
