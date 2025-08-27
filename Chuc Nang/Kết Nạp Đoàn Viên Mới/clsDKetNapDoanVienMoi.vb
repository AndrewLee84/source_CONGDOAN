Imports System.Data.SqlClient

Public Class clsDKetNapDoanVienMoi
    Inherits DALSQL
    Public Function SQLCMT(ByVal obj As clsObjKetNapDoanVienMoi) As DataTable
        Dim table As DataTable
        If obj.ChonBang = 1 Then
            table = getDatasetProcedure("SP_LOADDANHSACHCHUAKETNAPDOANVIEN_S").Tables(0)
        End If
        If obj.ChonBang = 4 Then
            table = getDatasetProcedure("SP_LOADDANHSACHDAKETNAPDOANVIEN_S").Tables(0)
        End If
        Return table
    End Function
    Public Function GetProcCoThamSo(ByVal obj As clsObjKetNapDoanVienMoi) As DataTable
        Dim table As DataTable
        If obj.ChonBang = 1 Then
            Dim arr As SqlParameter() = {New SqlParameter("@MaNV", SqlDbType.NVarChar, 10)}
            arr(0).Value = obj.MaNV
            table = getTableProcedure(obj.NameProc, arr)
        End If
        Return table
    End Function
    Public Function ThucThiCauLenh(ByVal obj As clsObjKetNapDoanVienMoi) As Boolean
        Dim sql As String
        If obj.ChonBang = 3 Then
            sql = "INSERT INTO CD_CONGDOAN (CD_MANV , CD_SOQD , CD_NGAYVAODOAN, CD_GHICHU) "
            sql = sql + "VALUES( '"
            sql = sql + obj.SoTheInsert + "', '"
            sql = sql + obj.SoQD + "', '"
            sql = sql + obj.NgayVaoDoan + "', N'"
            sql = sql + obj.GhiChu + " ' "
            sql = sql + " )"
        End If
        If obj.ChonBang = 31 Then
            sql = "INSERT INTO CD_LYDOKHONGKETNAP (MANV,LYDO) "
            sql = sql + "VALUES( '"
            sql = sql + obj.MaNV + "', N'"
            sql = sql + obj.GhiChu + " ' "
            sql = sql + " )"
        End If
        If obj.ChonBang = 4 Then
            sql = " UPDATE CD_CONGDOAN  "
            sql = sql + " SET CD_SOQD = '" + obj.SoQD + "' , "
            sql = sql + " CD_NGAYVAODOAN =  '" + obj.NgayVaoDoan + " ', "
            sql = sql + " CD_GHICHU  = N'" + obj.GhiChu + "' "
            sql = sql + "WHERE CD_MANV = '" + obj.MaNV + "' "
        End If
        If obj.ChonBang = 5 Then
            sql = " DELETE CD_CONGDOAN  "
            sql = sql + "WHERE CD_MANV = '" + obj.MaNV + "' "
        End If
        Return execSQL(sql)
    End Function


    Public Function Insert(ByVal obj As clsObjKetNapDoanVienMoi) As Boolean
        Dim Sql As String
        Dim TABLE_CHECK As DataTable
        If obj.LyDoChuaKetNap.Length < 201 Then
            Try
                Dim SQL_CHECK As String
                SQL_CHECK = " SELECT * FROM CD_LYDOKHONGKETNAP  "
                SQL_CHECK = SQL_CHECK + " WHERE MANV =  " & obj.MaNV
                TABLE_CHECK = Me.getTableSQL(SQL_CHECK)
                If TABLE_CHECK.Rows.Count > 0 Then
                    Sql = " UPDATE CD_LYDOKHONGKETNAP "
                    Sql = Sql + "SET LYDO =  N'" & obj.LyDoChuaKetNap &"'"
                    Sql = Sql + " WHERE MANV =  '" & obj.MaNV & "' "

                Else
                    Sql = "INSERT INTO CD_LYDOKHONGKETNAP (MANV ,LYDO) VALUES ( "
                    Sql = Sql + "'" & obj.MaNV & "',"
                    Sql = Sql + "N'" & obj.LyDoChuaKetNap & "'"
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
End Class
