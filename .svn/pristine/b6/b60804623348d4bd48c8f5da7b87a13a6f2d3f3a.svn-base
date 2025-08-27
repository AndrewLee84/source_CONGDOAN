Imports System.Data.SqlClient

Public Class clsDLocDanhSachBanChapHanh
    Inherits DALSQL
    Public Function LoaData(ByVal obj As clsObjLocDanhSachBanChapHanh) As DataTable
        Dim table As DataTable
        If obj.ChonBang = 1 Then
            Dim parameter As SqlParameter() = {New SqlParameter("@TUNGAY", SqlDbType.NVarChar, 50), _
                                               New SqlParameter("@DENNGAY", SqlDbType.NVarChar, 50)}
            parameter(0).Value = obj.TuNgay
            parameter(1).Value = obj.DenNgay
            table = getTableProcedure(obj.TenProc, parameter)
        End If
        Return table
    End Function
End Class
