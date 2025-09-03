Imports System.Windows.Forms.Form
Public Class frmTienDoanPhi_ThuKhac

    Public tienDP As Double
    Public tienThuKhac As Double
    Public flag As Boolean = False
   
    Private Sub frmTienDoanPhi_ThuKhac_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
      
    End Sub

    Private Sub btnChon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChon.Click
        Select Case frmLapDSDoanPhi.modForm
            Case 2
                Me.nuTienDP.Value = frmLapDSDoanPhi.modTienDP
                Me.nuTienThuKhac.Value = frmLapDSDoanPhi.modTienTKhac
        
            Case 1
                Me.nuTienDP.Value = 0
                Me.nuTienThuKhac.Value = 0

        End Select

        tienDP = Me.nuTienDP.Value
        tienThuKhac = Me.nuTienThuKhac.Value
        Me.Close()
        Me.flag = True
    End Sub

    Private Sub btnDong_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDong.Click
        tienDP = 0
        tienThuKhac = 0
        Me.Close()
        Me.flag = False
    End Sub

    Private Sub nuTienDP_ValueChanged(sender As Object, e As EventArgs) Handles nuTienDP.ValueChanged

    End Sub
End Class