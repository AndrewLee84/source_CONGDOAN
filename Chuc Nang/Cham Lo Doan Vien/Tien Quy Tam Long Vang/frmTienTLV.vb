Imports System.Windows.Forms.Form
Public Class frmTienTLV
    Public TienTVL As String
    Public flag As Boolean = False

    Private Sub btnChon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChon.Click
        TienTVL = Me.txtTienTLV.Value
        Me.Close()
        flag = True
    End Sub

    Private Sub btnDong_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDong.Click
        TienTVL = 0
        Me.Close()
        flag = False
    End Sub
End Class