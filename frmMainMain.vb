Imports System.Data
Imports System.Data.OleDb
Imports System.Data.DataRow
Imports Infragistics
Imports Infragistics.Win
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTabControl
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraWinListView.UltraListViewItem
Imports Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn
Imports Infragistics.Win.AutoCompleteMode
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports NJFLib.Controls
Imports SteepValley.Windows.Forms
Imports System
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports TD.SandBar
Imports System.Data.SqlClient.SqlParameter
Imports System.Data.SqlClient
Imports System.Globalization
Imports HRM_CONGDOAN.MAIN

Public Class frmMainMain

    'Public Shared objchucnangah As New objNguoiDung

    Private Sub frmMainMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.WindowState = FormWindowState.Maximized
        Me.Timer1.Start()
        Me.TrangThaiButton_ToiLui()
        Me.stbLoginTime.Text = ("Đăng nhập lúc: " & StringType.FromDate(DateAndTime.Now))

        If Not loadServerCurr() Then
            Dim tdb As New FrmConnectDB
            tdb.ShowDialog()
            tdb = Nothing
            Interaction.MsgBox("Vui lòng khởi động lại chương trình", MsgBoxStyle.Information, "Thông báo")
            Application.Exit()
        Else

            '  Dim frm As New frmMainMain
            'Me.SetTrangThaiMo(frm)
            'frm.stbUser.Text = "Người dùng: " & Me.txtTendangnhap.Text
            'Me.tennguoidung = frm.stbUser.Text
            ' frm.Show()
            Me.WindowState = FormWindowState.Maximized
            Me.Timer1.Start()
            Me.TrangThaiButton_ToiLui()
            Me.stbLoginTime.Text = ("Đăng nhập lúc: " & StringType.FromDate(DateAndTime.Now))

        End If
    End Sub

    Function HienForm_Mdichilren_DaCo(ByVal Key As String) As Integer
        Dim i As Integer = 0
        While i < Me.cbForm.Items.Count
            If (StringType.StrCmp(Me.cbForm.Items(i).DataValue.ToString(), Key, False) = 0) Then
                Dim form As Form
                For Each form In Me.MdiChildren
                    If (StringType.StrCmp(form.Name.ToString, Key, False) = 0) Then
                        form.BringToFront()
                        Me.stbChildForm.Text = "Màn hình: " & Me.cbForm.Items(i).DisplayText.ToString()
                        Me.cbForm.Text = Me.cbForm.Items(i).DisplayText.ToString()
                    End If
                Next
                Return 1
            End If
            i = i + 1
        End While
        Return 0
    End Function

    Public Sub RemoveItemCb_Form(ByVal From_Name As String)
        Me.ActiveMdiChild.Close()
        Dim i As Integer = 0
        While i < Me.cbForm.Items.Count
            If (StringType.StrCmp(Me.cbForm.Items(i).DataValue.ToString(), From_Name, False) = 0) Then
                Me.cbForm.Items.RemoveAt(i)
                If i > 0 Then
                    Me.cbForm.SelectedIndex = i - 1
                Else
                    Me.cbForm.SelectedIndex = 0
                End If
                Exit Sub
            End If
            i = i + 1
        End While
    End Sub
    Private Sub HienForm_Mdichilren(ByRef frm As Form, ByVal FormName As String, ByVal FormText As String)
        Me.cbForm.Items.Add(FormName, FormText)
        frm.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        frm.MdiParent = Me
        frm.Show()
        frm.Dock = DockStyle.Fill
        Me.stbChildForm.Text = "Màn hình: " & FormText
        Me.cbForm.Text = FormText
    End Sub

    Private Sub HienForm_New(ByRef frm As Form, ByVal FormName As String, ByVal FormText As String)
        frm.Show()
        frm.WindowState = FormWindowState.Maximized
    End Sub
    Private Sub CallForm(ByVal Key As String)
        'Noi form len tren cung nhung form da duoc mo======================================================
        If Me.HienForm_Mdichilren_DaCo(Key) = 1 Then
            Exit Sub
        End If

        'Mo form chua duoc chon=============================================================================
        ''------------DANH MỤC-----------
        If (StringType.StrCmp(Key, "frmQuanHeCongDoan", False) = 0) Then
            Dim frm As New frmQuanHeCongDoan
            Me.HienForm_Mdichilren(frm, Key, "Mối Quan Hệ Hôn Nhân Con Cái")
            '    '===============================================================================

            ''------------CHỨC NĂNG -----------

        ElseIf (StringType.StrCmp(Key, "frmKetNapDoanVienMoi", False) = 0) Then
            Dim frm As New frmKetNapDoanVienMoi
            Me.HienForm_Mdichilren(frm, Key, "Lập Danh Sách Đoàn Viên")
            '    '===============================================================================


        ElseIf (StringType.StrCmp(Key, "frmCapNhatHoSoDoanVien", False) = 0) Then
            Dim frm As New frmCapNhatHoSoDoanVien
            Me.HienForm_Mdichilren(frm, Key, "Cập Nhật Hồ Sơ Đoàn Viên")
            '    '===============================================================================

        ElseIf (StringType.StrCmp(Key, "frmKhenThuongDoanVien", False) = 0) Then
            Dim frm As New frmKhenThuongDoanVien
            Me.HienForm_Mdichilren(frm, Key, "Quản Lý Khen Thưởng Đoàn Viên")

            '    '===============================================================================
        ElseIf (StringType.StrCmp(Key, "frmKyLuatDoanVien", False) = 0) Then
            Dim frm As New frmKyLuatDoanVien
            Me.HienForm_Mdichilren(frm, Key, "Quản Lý Kỷ Luật Đoàn Viên")

            '    '===============================================================================
        ElseIf (StringType.StrCmp(Key, "frmLapDSDoanPhi", False) = 0) Then
            Dim frm As New frmLapDSDoanPhi
            Me.HienForm_Mdichilren(frm, Key, "Lập Danh Sách Đoàn Phí")
            '    '===============================================================================
        ElseIf (StringType.StrCmp(Key, "frmChamLoDoanVien", False) = 0) Then
            Dim frm As New frmChamLoDoanVien
            Me.HienForm_Mdichilren(frm, Key, "Chăm Lo Đoàn Viên")
            '    '===============================================================================

        ElseIf (StringType.StrCmp(Key, "frmConDoanVienHocGioi", False) = 0) Then
            Dim frm As New frmConDoanVienHocGioi
            Me.HienForm_Mdichilren(frm, Key, "Lập Danh Sách Con Đoàn Viên Học Giỏi")

            '    '===============================================================================
        ElseIf (StringType.StrCmp(Key, "frmHoTroTrungThu", False) = 0) Then
            Dim frm As New frmHoTroTrungThu
            Me.HienForm_Mdichilren(frm, Key, "Hỗ Trợ Trung Thu")


            ''------------THỐNG KÊ -----------

        ElseIf (StringType.StrCmp(Key, "frmDSDV", False) = 0) Then
            Dim frm As New frmDSDV
            Me.HienForm_Mdichilren(frm, Key, "Danh Sách Đoàn Viên")

            '    '===============================================================================

        ElseIf (StringType.StrCmp(Key, "frmDSNQSN", False) = 0) Then
            Dim frm As New frmDSNQSN
            Me.HienForm_Mdichilren(frm, Key, "Danh Sách Quà Sinh Nhật Đoàn Viên ")
            '    '===============================================================================

        ElseIf (StringType.StrCmp(Key, "frmMoiQuanHeHonNhanConCai", False) = 0) Then
            Dim frm As New frmMoiQuanHeHonNhanConCai
            Me.HienForm_Mdichilren(frm, Key, "Mối Quan Hệ Hôn Nhân Con Cái")
            '    '===============================================================================


        ElseIf (StringType.StrCmp(Key, "frmLocDanhSachBanChapHanh", False) = 0) Then
            Dim frm As New frmLocDanhSachBanChapHanh
            Me.HienForm_Mdichilren(frm, Key, "Danh Sách Ban Chấp Hành Theo Nhiệm Kỳ")
            '    '==============================================================================

            '
        ElseIf (StringType.StrCmp(Key, "frmBCHDCongDoan", False) = 0) Then
            Dim frm As New frmBCHDCongDoan
            Me.HienForm_Mdichilren(frm, Key, "Báo Cáo Hoạt Động Công Đoàn")
            '    '==============================================================================

        End If

              




        If (StringType.StrCmp(Key, "btLuilai", False) = 0) Then
            Me.Lui()

        ElseIf (StringType.StrCmp(Key, "btDitoi", False) = 0) Then
            Me.Ditoi()
        ElseIf (StringType.StrCmp(Key, "btTrangchu", False) = 0) Then
            'Me.Trangchu()
            '===============================================================================
        ElseIf (StringType.StrCmp(Key, "mnThoat_activeMdifom", False) = 0) Then
            If Me.MdiChildren.Length > 0 Then
                Me.RemoveItemCb_Form(Me.ActiveMdiChild.Name.ToString())
            Else
                Me.Thoat()
            End If
        ElseIf (StringType.StrCmp(Key, "mnThoat", False) = 0) Then
            Me.Thoat()
        End If

    End Sub
   
    Private Sub Lui()
        Dim index As Integer
        index = Me.cbForm.SelectedIndex
        If index > 0 Then
            Me.cbForm.SelectedIndex = index - 1
        End If
    End Sub

    Private Sub Ditoi()
        Dim index As Integer
        index = Me.cbForm.SelectedIndex
        If index < Me.cbForm.Items.Count - 1 Then
            Me.cbForm.SelectedIndex = index + 1            
        End If
    End Sub

    Private Sub Thoat()
        If MessageBox.Show("Bạn có muốn thoát khỏi chương trình không?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub frmMainMain_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Me.CallForm(e.Tool.Key.Substring(1).ToString)
    End Sub

    Private Sub UltraExplorerBar1_ItemClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinExplorerBar.ItemEventArgs)
        Me.CallForm(e.Item.Key.Substring(1).ToString)
    End Sub

    Private Sub cbForm_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbForm.ValueChanged
        If Me.MdiChildren.Length > 0 Then
            Dim form As Form
            For Each form In Me.MdiChildren
                If (StringType.StrCmp(form.Tag.ToString, Me.cbForm.Value.ToString(), False) = 0) Then
                    form.BringToFront()
                    Me.stbChildForm.Text = "Màn hình: " & Me.cbForm.Text
                    GoTo tt
                End If
            Next
        End If
tt:
        Me.TrangThaiButton_ToiLui()
    End Sub

    Private Sub TrangThaiButton_ToiLui()

        If Me.cbForm.Items.Count <= 1 Then
            Me.UltraToolbarsManager1.Tools("1btLuilai").SharedProps.Enabled = False
            Me.UltraToolbarsManager1.Tools("1btDitoi").SharedProps.Enabled = False
        ElseIf Me.cbForm.SelectedIndex > 0 And Me.cbForm.SelectedIndex < Me.cbForm.Items.Count - 1 Then
            Me.UltraToolbarsManager1.Tools("1btLuilai").SharedProps.Enabled = True
            Me.UltraToolbarsManager1.Tools("1btDitoi").SharedProps.Enabled = True
        ElseIf Me.cbForm.SelectedIndex = 0 Then
            Me.UltraToolbarsManager1.Tools("1btLuilai").SharedProps.Enabled = False
            Me.UltraToolbarsManager1.Tools("1btDitoi").SharedProps.Enabled = True
        ElseIf Me.cbForm.SelectedIndex = Me.cbForm.Items.Count - 1 Then
            Me.UltraToolbarsManager1.Tools("1btLuilai").SharedProps.Enabled = True
            Me.UltraToolbarsManager1.Tools("1btDitoi").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Me.stbTimer.Text = StringType.FromDate(DateAndTime.Now)
        Me.s = StringType.FromInteger(Me.stbLoginTime.Text.IndexOf(":"))
        Me.s = Me.stbLoginTime.Text.Substring(CInt(Math.Round(CDbl((DoubleType.FromString(Me.s) + 1)))))
        Me.stbTime.Text = DateType.FromString(Me.stbTimer.Text).Subtract(DateType.FromString(Me.s)).ToString
    End Sub
    Public s As String
End Class
