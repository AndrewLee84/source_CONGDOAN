Imports System
Imports System.Data
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class clsD_DSDV
    Inherits DALSQL

    Public Function QuoteString(ByVal s As String) As String
        Return s.Replace("'", "''")
    End Function

    Public Function LoadDS(ByVal obj As obj_DSDV) As DataTable
        Dim table As DataTable
        Dim strSQL As String = ""
        If obj.ChonBang = 1 Then
            strSQL = ("select STT = '',NV.NV_TEN AS HOTEN,NV.DV_MA AS DONVI,CD.CD_MANV AS SOTHE,CD.CD_SOQD AS SOQD,DT.DT_Ten AS DANTOC,")
            strSQL = strSQL + " NAM = CASE WHEN nv.NV_GioiTinh = 1 THEN 'X' ELSE '' END,"
            strSQL = strSQL + " NU = CASE WHEN nv.NV_GioiTinh = 0 THEN 'X' ELSE '' END,"
            strSQL = strSQL + " (CONVERT(NVARCHAR(10),nv.NV_Ngaysinh ,103)) AS NGAYSINH,CD.CD_CHUCVUDANG AS DANG,"
            strSQL = strSQL + " CVU.CVU_Ten AS CHUCVUCTY,CD.CD_CHUCVUDOAN AS CHUCVUCD,HV.HV_Ten AS HOCVAN, ISNULL(CM.CM_Ten,0) AS CHUYENMON,ISNULL(CD.CD_CHINHTRI,0) AS CHINHTRI,"
            strSQL = strSQL + " (CONVERT(NVARCHAR(10),NV.NV_Ngayvao,103)) AS NGAYVAOCTY,NV.NV_NGAYKHD AS NGAYKYHD,(CONVERT(NVARCHAR(10), CD.CD_NGAYVAODOAN ,103)) AS NGAYVAOCD,GHICHU=NULL "
            strSQL = strSQL + " FROM CD_CONGDOAN CD "
            strSQL = strSQL + " INNER JOIN ST_NHANVIEN NV ON CD.CD_MANV = NV.NV_MA "
            strSQL = strSQL + " INNER JOIN ST_DONVI DV ON NV.DV_MA = DV.DV_MA "
            strSQL = strSQL + " LEFT JOIN ST_CHUCVU CVU ON CVU.CVU_Ma = NV.CVU_MA "
            strSQL = strSQL + " LEFT JOIN ST_DANTOC DT ON DT.DT_Ma = NV.DT_MA "
            strSQL = strSQL + " LEFT JOIN ST_HOCVAN HV ON HV.HV_Ma = NV.HV_MA "
            strSQL = strSQL + " LEFT JOIN ST_CHUYENMON CM ON CM.CM_Ma = NV.CM_MA "
            strSQL = strSQL + " WHERE (CD.CD_NGAYVAODOAN BETWEEN '" & Me.QuoteString(obj.NBD) & "' AND '" & Me.QuoteString(obj.NKT) & "') AND "
            strSQL = strSQL + " NV.DV_MA NOT IN ('T','T01','T01ST','T02','T02ST','T03','T03ST','T05','T06','T07','TST')"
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
