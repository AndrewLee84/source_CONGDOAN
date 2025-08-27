Imports System.Data.SqlClient

Public Class clsDKyLuatDoanVien
    Inherits DALSQL
    Public Function ThucThiThuTuc(ByVal obj As clsObjKyLuatDoanVien) As DataTable
        Dim table As DataTable
        If obj.ChonBang = 1 Then
            Dim arr As SqlParameter() = {New SqlParameter("@NAM", SqlDbType.NVarChar, 15)}
            arr(0).Value = obj.TuNgay

            table = getTableProcedure(obj.TenThuTuc, arr)
        End If
        Return table
    End Function

    Public Function ThuThiCauLenh(ByVal obj As clsObjKyLuatDoanVien) As DataSet
        Dim sql As String
        If obj.ChonBang = 2 Then
            sql = "SELECT KL_MANV FROM CD_KYLUATDOANVIEN WHERE KL_MANV = " + obj.MaNV
        End If
        Return getDatasetSQL(sql)
    End Function
    Public Function ThucThiCauLenh_U_I_D(ByVal obj As clsObjKyLuatDoanVien) As Boolean
        Dim sql As String
        If obj.ChonBang = 3 Then
            sql = "UPDATE CD_KYLUATDOANVIEN SET KL_NGAYKYLUAT =  '" + obj.NgayKyLuat + "', "
            sql = sql + " KL_MUCDOKYLUAT = N'" + obj.MucDoKyLuat + "', "
            sql = sql + " KL_GHICHU = N'" + obj.GhiChu + "'"
            sql = sql + "WHERE KL_MANV = " + obj.MaNV
        End If
        If obj.ChonBang = 4 Then
            If obj.MaNV <> "" And obj.NgayKyLuat <> "" Then
                sql = "INSERT INTO CD_KYLUATDOANVIEN (KL_MANV, KL_NGAYKYLUAT ,KL_MUCDOKYLUAT,KL_GHICHU) VALUES "
                sql = sql + "( '"
                sql = sql + obj.MaNV + "' ,'"
                sql = sql + obj.NgayKyLuat + "', N'"
                sql = sql + obj.MucDoKyLuat + "', N'"
                sql = sql + obj.GhiChu + "')"
            End If
        End If
        If obj.ChonBang = 5 Then
            sql = "DELETE CD_KYLUATDOANVIEN WHERE KL_MANV = '"
            sql = sql + obj.MaNV + "'"
        End If
        Return execSQL(sql)
    End Function
End Class
