Imports System.Data.SqlClient

Public Class clsDMoiQuanHeHonNhanConCai
    Inherits DALSQL

    Public Function LoadDataParameter(ByVal obj As clsObjMoiQuanHeHonNhanConCai) As DataTable
        Dim table As DataTable
        Dim parameter As SqlParameter() = {New SqlParameter("@TUNGAY", SqlDbType.NVarChar, 50), _
                                           New SqlParameter("@DENNGAY", SqlDbType.NVarChar, 50)}
        parameter(0).Value = obj.TuNgay
        parameter(1).Value = obj.DenNgay
        table = getTableProcedure(obj.TenProc, parameter)
        Return table

    End Function



End Class
