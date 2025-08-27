Imports Infragistics.Win
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTabControl
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinToolTip
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports NJFLib.Controls
Imports SteepValley.Windows.Forms
Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports TD.SandBar
Imports System.Data.SqlClient
Imports Infragistics.Win.UltraWinGrid.UltraGridAction
Imports TongHop.clsTools
Public Class frmChamCongTayVaoRa

    Private Sub frmChamCongTayVaoRa_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Load Cama tu bang st_gioquetthe
        If TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca HC" Then
            Me.rdCaHC.Checked = True
        ElseIf TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 1" Then
            Me.rdCa1.Checked = True
        ElseIf TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 2" Then
            Me.rdCa2.Checked = True
        ElseIf TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 3" Then
            Me.rdCa3.Checked = True
        ElseIf TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 4" Then
            Me.rdCa4.Checked = True
        ElseIf TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 5" Then
            Me.rdCa5.Checked = True
        Else
            Me.rdCaHC.Checked = True
        End If
    End Sub

    Private Sub btDong_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btDong.Click
        TongHop.frmChamCongTay.objChamCong.FlagChamCong = False
        Me.Close()
    End Sub

    Private Sub btChon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btChon.Click
        TongHop.frmChamCongTay.objChamCong.FlagChamVaoRa = True
        'Set CA_Ma
        If Me.rdCaHC.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca HC"
        End If
        If Me.rdCa1.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 1"
        End If
        If Me.rdCa2.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 2"
        End If
        If Me.rdCa3.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 3"
        End If
        If Me.rdCa4.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 4"
        End If
        If Me.rdCa5.Checked = True Then
            TongHop.frmChamCongTay.objChamCong.CA_Ma = "Ca 5"
        End If

        'Set GioVaoTay va GioRaTay
        If Me.txtGiovaotay.Text = "" Then
            TongHop.frmChamCongTay.objChamCong.GioVaoTay = "NULL"
        Else
            TongHop.frmChamCongTay.objChamCong.GioVaoTay = "'" + Me.txtGiovaotay.Text + "'"
        End If

        If Me.txtGioratay.Text = "" Then
            TongHop.frmChamCongTay.objChamCong.GioRaTay = "NULL"
        Else
            TongHop.frmChamCongTay.objChamCong.GioRaTay = "'" + Me.txtGioratay.Text + "'"
        End If

        Me.Close()
    End Sub
End Class