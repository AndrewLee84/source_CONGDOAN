Public Class clsBMoiQuanHeHonNhanConCai
    Dim clsD As New clsDMoiQuanHeHonNhanConCai
    Public Function LoadDataParameter(ByVal obj As clsObjMoiQuanHeHonNhanConCai) As DataTable
        Return clsD.LoadDataParameter(obj)
    End Function
End Class
