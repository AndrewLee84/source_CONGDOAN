Imports Infragistics.Win
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTabControl
Imports Infragistics.Win.UltraWinToolbars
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
Imports TYXUAN_NS.clsLanguage
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data.SqlClient
Imports CrystalDecisions.Windows.Forms
Imports Microsoft.Win32
Imports Infragistics.Excel
Imports System.IO
Imports Infragistics.Documents
Imports Infragistics.Documents.Excel
Imports System.Reflection

Public Class frmKetNapDoanVienMoi
    Dim clsB As New clsBKetNapDoanVienMoi
    Dim Obj As New clsObjKetNapDoanVienMoi
    Dim k As Integer
    Dim demsonam As Integer
    Dim demsonu As Integer
    Dim tonTai As Boolean = False
    Dim columnsName As String = "Chọn,"
    Dim arrSoTheCheck() As String
    Dim list As New List(Of String)
    Dim table As DataTable
    Dim listValue As String
    Dim kiemtracheck As Boolean
    Dim soThemCheck, SotheHienThi As String
    Dim flag As Integer
    Private Sub LoadDoanVienChuaKetNap(ByVal obj As clsObjKetNapDoanVienMoi)


        Dim waiting As frmWaitingKetNapDoanVien
        waiting = frmWaitingKetNapDoanVien.ShowProgress(Me)
        obj.TrangThaiKetNap = True
        obj.ChonBang = 1
        table = clsB.ThucThiProc(obj)
        k = table.Columns.Count

        Dim l As Integer
        For l = 0 To table.Columns.Count - 1
            columnsName += table.Columns(l).ColumnName & ","
        Next
        dgrBC.DataSource = table

        '' datablte_filter = dgrBC .DataSource .clone()

        waiting.CloseProgress()
        frmMainMain.BringToFront()
    End Sub

    Private Sub LoadNhanVienTheoDanhSach()
        Dim obj_ketnapdoanvienmoi As clsBKetNapDoanVienMoi
        Dim check_str As String = txtDS.Text
        Dim check_hople As Boolean
        Dim arr_checkstr() As String = Split(check_str, vbCrLf)
        For m As Integer = 0 To arr_checkstr.Length - 2
            If (IsNumeric(arr_checkstr(m)) = False) Then
                MessageBox.Show("Danh sách số thẻ bạn vừa dán không đúng cú pháp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtDS.Text = ""
                check_hople = True
                Exit Sub
            Else
            End If
        Next
        If (txtDS.Text = "") Then
        End If
        If (txtDS.Text <> "" And check_hople = False) Then

            LoadDoanVienChuaKetNap(Obj)
            Dim str_SoThe As String = txtDS.Text.ToString()
            Dim str_Chuoi As String
            Dim arr() As String = Split(str_SoThe, vbCrLf)
            For n As Integer = 0 To arr.Length - 1
                If (arr(n).Length = 5 Or arr(n).Length = 6) Then
                    str_Chuoi = str_Chuoi + "'" & arr(n) & "',"
                End If
            Next
            lblDS.Text = arr.Length.ToString()

            str_Chuoi = str_Chuoi.Substring(0, str_Chuoi.Length - 1)
            Dim datablte_filter As DataTable = dgrBC.DataSource
            Dim strFileter = ""
            Dim table_final As New DataTable
            strFileter = "ST in (" & str_Chuoi & ")"
            Dim rows() As DataRow = datablte_filter.Select(strFileter)
            datablte_filter = dgrBC.DataSource
            table_final = dgrBC.DataSource.Clone
            For i As Integer = 0 To rows.Length - 1

                Dim row As DataRow = table_final.NewRow
                row(0) = rows(i).ItemArray(0).ToString()
                row(1) = rows(i).ItemArray(1).ToString()
                row(2) = rows(i).ItemArray(2).ToString()
                row(3) = rows(i).ItemArray(3).ToString()
                row(4) = rows(i).ItemArray(4).ToString()

                row(5) = rows(i).ItemArray(5).ToString()
                row(6) = rows(i).ItemArray(6).ToString()
                row(7) = rows(i).ItemArray(7).ToString()
                row(8) = rows(i).ItemArray(8).ToString()
                row(9) = rows(i).ItemArray(9).ToString()

                row(10) = rows(i).ItemArray(10).ToString()
                row(11) = rows(i).ItemArray(11).ToString()
                row(12) = rows(i).ItemArray(12).ToString()
                row(13) = rows(i).ItemArray(13).ToString()
                row(14) = rows(i).ItemArray(14).ToString()

                row(15) = rows(i).ItemArray(15).ToString()
                row(16) = rows(i).ItemArray(16).ToString()
                row(17) = rows(i).ItemArray(17).ToString()
                row(18) = rows(i).ItemArray(18).ToString()
                row(19) = rows(i).ItemArray(19).ToString()
                row(20) = rows(i).ItemArray(20).ToString()
                row(21) = rows(i).ItemArray(21)
                row(22) = rows(i).ItemArray(22).ToString()
                row(23) = rows(i).ItemArray(23).ToString()
                row(24) = rows(i).ItemArray(24).ToString()
                row(25) = rows(i).ItemArray(25).ToString()
                row(26) = rows(i).ItemArray(26).ToString()
                row(27) = rows(i).ItemArray(27)
                row(28) = rows(i).ItemArray(28)
                row(29) = rows(i).ItemArray(29).ToString()
                row(30) = rows(i).ItemArray(30).ToString()
                row(31) = rows(i).ItemArray(31).ToString()
                row(32) = rows(i).ItemArray(32).ToString()

                table_final.Rows.Add(row)
            Next
            dgrBC.DataSource = table_final
            LoadGridView()
            lblTimThay.Text = demsonu + demsonam
            txtDS.Text = ""
        End If


    End Sub

    Private Sub CheckDuLieu()
        If Obj.TrangThaiKetNap = True Then
            If txtMaNv.Text.Length < 6 Then
                lblTenNhanVien.Text = ""
            End If
            If (txtMaNv.Text.Length = 6 Or txtMaNv.Text.Length = 6) Then
                Dim table As DataTable
                Obj.ChonBang = 1
                Obj.MaNV = txtMaNv.Text.ToString
                Obj.NameProc = "SP_KIEMTRATHONGTINNHANVIENTHEOSOTHE"
                table = clsB.GetProcCoThamSo(Obj)
                If table.Rows.Count > 0 Then
                    If table.Rows(0).Item("TRANGTHAI") = "KetNap" Then
                        lblTenNhanVien.Text = table.Rows(0).Item("Họ tên")
                        If lblTenNhanVien.Text <> "" Then
                            txtMaNv.Enabled = False
                        Else
                            txtMaNv.Enabled = True
                        End If
                        'dgrBC.DataSource = table
                    End If
                    If table.Rows(0).Item("TRANGTHAI") = "DaKetNap" Then
                        lblTenNhanVien.Text = table.Rows(0).Item("Họ tên")
                        MessageBox.Show("Nhân Viên này đã kết nạp đoàn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtMaNv.Text = ""
                        lblTenNhanVien.Text = ""
                    End If
                    If table.Rows(0).Item("TRANGTHAI") = "KhongTonTai" Then
                        MessageBox.Show("Nhân viên này không tồn tại ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtMaNv.Text = ""
                        lblTenNhanVien.Text = ""
                    End If
                    If table.Rows(0).Item("TRANGTHAI") = "ChuaKyHD" Then
                        MessageBox.Show("Nhân Viên này chưa ký hợp đồng ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtMaNv.Text = ""
                        lblTenNhanVien.Text = ""
                    End If
                    If table.Rows(0).Item("TRANGTHAI") = "DaThoiViec" Then
                        MessageBox.Show("Nhân Viên này đã nghỉ việc ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtMaNv.Text = ""
                        lblTenNhanVien.Text = ""
                    End If
                End If

            End If
        Else
        End If
    End Sub
    Private Sub HienThi()
        Try
            Dim l As Integer
            Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow

            If (Me.dgrBC.Selected.Cells.Count > 0) Then
                If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
                    If lblAn.Text = "" Then
                        Me.txtMaNv.Text = activeRow.Cells("ST").Value
                        If Obj.TrangThaiKetNap = False Then
                            Me.dtdNgayVaoDoan.Value = activeRow.Cells("Ngày vào đoàn").Value
                            Me.txtSoQD.Text = activeRow.Cells("Số QĐ").Value
                            Me.txtGhiChu.Text = activeRow.Cells("Ghi chú").Value
                        End If
                    End If
                    If lblTenNhanVien.Text <> "" Then
                        lblAn.Enabled = False
                    Else
                        lblAn.Enabled = True
                    End If
                    'Me.lblAn.Text = activeRow.Cells("編號 /STT").Value
                    'Me.txtMaNv.Enabled = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Bạn phải check chọn dòng cần chỉnh sửa trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub frmKetNapDoanVienMoi_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnSuaKetNap.Enabled = False
        btnXoaKetNap.Enabled = False
        'Label5.Visible = False
        btketNap.Enabled = False
        txtMaNv.Enabled = False
    End Sub
    Private Sub UltraTextEditor1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMaNv.ValueChanged
        CheckDuLieu()
    End Sub
    Private Sub btnLayDuLieu_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLayDuLieu.Activate

        lblTimThay.Text = ""
        lblDS.Text = ""
        txtDS.Text = ""
        txtMaNv.Text = ""

        txtSoQD.Text = ""
        txtGhiChu.Text = ""
        soThemCheck = ""
        lblAn.Text = ""
        flag += 1
        LoadDoanVienChuaKetNap(Obj)
        LoadGridView()
        btketNap.Enabled = True
        btnXoaKetNap.Enabled = False
        btnSuaKetNap.Enabled = False
        'Dim activeCell As UltraGridCell = Me.dgrBC.ActiveCell
        'Dim a As String = activeCell.Column.Header.Caption
    End Sub

    Private Sub dgrBC_InitializeLayout_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dgrBC.InitializeLayout
        e.Layout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False
        e.Layout.Override.MinRowHeight = 20
        e.Layout.Override.DefaultRowHeight = 20

        Dim vi As Integer = Me.dgrBC.DisplayLayout.Bands(0).Columns().Count
        If vi < 35 Then
            e.Layout.Bands(0).Columns.Add("Chọn")

            e.Layout.Bands(0).Columns("Chọn").DataType = GetType(Boolean)
            e.Layout.Bands(0).Columns("Chọn").Header.VisiblePosition = 0
            e.Layout.Bands(0).Columns("Chọn").Header.Appearance.TextHAlign = HAlign.Center
            e.Layout.Bands(0).Columns("Chọn").CellAppearance.TextHAlign = HAlign.Default
            UltraCheckEditor1.CheckState = CheckState.Checked
            e.Layout.Bands(0).Columns("Chọn").EditorControl = Me.UltraCheckEditor1
            e.Layout.Bands(0).Columns("Chọn").DefaultCellValue = 1
            e.Layout.Bands(0).Columns("Chọn").Width = 60
            e.Layout.Bands(0).Columns("Chọn").MinWidth = 60
            e.Layout.Bands(0).Columns("Chọn").MaxWidth = 60



        End If

        Dim cc As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(34)

        Dim j As Integer
        For j = 0 To k - 1
            Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(j)
            c.CellActivation = Activation.NoEdit

        Next
        HienThi()
    End Sub

    Private Sub Lydochuaketnap()
        If txtMaNv.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        If txtMaNv.Text <> "" Then
            If txtGhiChu.Text = "" Then
                MessageBox.Show("Lý do không thể bỏ trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtGhiChu.Focus()
            Else
                Obj.ChonBang = 31
                Obj.MaNV = txtMaNv.Text
                Obj.GhiChu = txtGhiChu.Text
                Try
                    clsB.ThucThiCauLenh(Obj)
                Catch ex As Exception
                    MessageBox.Show("Số thẻ : " + Obj.MaNV + " đã nhập lý do chưa kết nạp trước đó!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End Try
            End If
            MessageBox.Show("Cập nhật lý do không kết nạp đoàn viên : " + Obj.MaNV + " thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDoanVienChuaKetNap(Obj)
        End If
    End Sub
    Private Sub Insert()
        If txtMaNv.Text = "" And lblAn.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên cần kết nạp ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        If txtMaNv.Text <> "" And lblAn.Text <> "" Then
            MessageBox.Show("Thông báo", "Thao tác sai, cập nhật đơn và nhóm không thể tồn tại song song")
        End If

        If lblAn.Text <> "" And txtMaNv.Text = "" Then
            If txtSoQD.Text = "" Then
                MessageBox.Show("Số quyết định không thể bỏ trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtSoQD.Focus()
            Else
                If (MessageBox.Show("Bạn có chắc chắn muốn kết nạp nhân viên :" + soThemCheck + "Vào công đoàn", "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                    Dim soTheNhom As String = lblAn.Text
                    Dim arr() As String
                    arr = Split(soTheNhom, ",")
                    For i As Integer = 0 To arr.Length - 1
                        If arr(i) <> "" Then
                            Obj.ChonBang = 3
                            Obj.SoQD = txtSoQD.Text
                            Obj.NgayVaoDoan = dtdNgayVaoDoan.Text
                            Obj.GhiChu = txtGhiChu.Text
                            Obj.SoTheInsert = arr(i)
                            clsB.ThucThiCauLenh(Obj)
                            lblAn.Text = ""
                            Erase arrSoTheCheck
                        End If
                    Next
                    MessageBox.Show("Kết nạp thành công nhân viên: " + soThemCheck, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    soThemCheck = ""
                    flag = 2
                    LoadDoanVienChuaKetNap(Obj)
                End If
            End If
        End If

        If txtMaNv.Text <> "" And lblAn.Text = "" Then
            If txtSoQD.Text = "" Then
                MessageBox.Show("Số quyết định không thể bỏ trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtSoQD.Focus()
            Else
                Obj.ChonBang = 3
                Obj.SoQD = txtSoQD.Text
                Obj.NgayVaoDoan = dtdNgayVaoDoan.Text
                Obj.GhiChu = txtGhiChu.Text
                Obj.SoTheInsert = txtMaNv.Text
                clsB.ThucThiCauLenh(Obj)
                txtGhiChu.Text = ""
                txtSoQD.Text = ""
                txtMaNv.Focus()
                ' LoadDoanVienChuaKetNap()
                MessageBox.Show("Đã kết nạp nhân viên" + txtMaNv.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtMaNv.Text = ""
                txtMaNv.Enabled = True
                LoadDoanVienChuaKetNap(Obj)
            End If
        End If
    End Sub

    Private Sub dgrBC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.Click
        HienThi()
        If txtMaNv.Text <> "" And txtSoQD.Text <> "" Then
            If Obj.TrangThaiKetNap = False Then
                btnSuaKetNap.Enabled = True
                btnXoaKetNap.Enabled = True
            End If
            If lblAn.Text <> "" Then
                btnXoaKetNap.Enabled = True
                btnSuaKetNap.Enabled = True
            End If
        End If
    End Sub
    Private Sub dgrBC_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles dgrBC.ClickCell
        HienThi()
    End Sub
    Private Sub btCapNhat_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btketNap.Activate
        lblTimThay.Text = ""
        lblDS.Text = ""
        If txtMaNv.Text.Length < 6 And lblAn.Text = "" Then
            MessageBox.Show("Số thẻ nhân viên này không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtMaNv.Text = ""
            txtSoQD.Text = ""
            txtMaNv.Focus()
        ElseIf txtMaNv.Text.Length >= 6 And lblAn.Text = "" Then
            Insert()
            LoadGridView()
        ElseIf txtMaNv.Text.Length >= 6 And lblAn.Text <> "" Then
            txtMaNv.Text = ""
            Insert()
            LoadGridView()
        ElseIf txtMaNv.Text.Length < 6 And lblAn.Text <> "" Then
            Insert()
            LoadGridView()
        End If
    End Sub

    Private Sub dgrBC_AfterHeaderCheckStateChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterHeaderCheckStateChangedEventArgs) Handles dgrBC.AfterHeaderCheckStateChanged
        Dim currentCheckState As CheckState = e.Column.GetHeaderCheckedState(e.Rows)
        If currentCheckState = 1 Then
            ' nếu check header thì mới làm '
            btnXoaKetNap.Enabled = True
            btnSuaKetNap.Enabled = True
            kiemtracheck = True
            Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
            Dim s As String = ""
            list.Clear()
            listValue = ""
            Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
            Dim countRow As Integer = dgrBC.Rows.FilteredInRowCount
            For i As Integer = 0 To countRow - 1
                s += dgrBC.DisplayLayout.Rows(i).Cells("ST").Value.ToString() & ","
            Next
            Dim arr() As String = s.Split(",")
            For i As Integer = 0 To arr.Length - 1
                list.Add(arr(i) & ",")
            Next
            For j As Integer = 0 To list.Count - 1
                listValue += list(j)
            Next
            Dim chuoicatgot As String = Mid(listValue, 1, Len(listValue) - 1)
            lblAn.Text = chuoicatgot
        ElseIf currentCheckState = 0 And kiemtracheck = True Then
            listValue = ""
            list.Clear()
            lblAn.Text = ""
            btnSuaKetNap.Enabled = False
            btnXoaKetNap.Enabled = False
        End If




    End Sub
    ' Trạng thái check true thì hiển thị lên text false thì cắt bỏ khỏi text
    Private Sub dgrBC_CellChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dgrBC.CellChange

        'Dim column_name = table.Columns(32).ColumnName
        'If (column_name = "Lý Do Chưa Kết Nạp") Then
        '    HienThi_LyDo()
        'Else
        Dim sd As UltraGrid = sender
        If e.Cell.Column.ToString() = "Lý Do Chưa Kết Nạp" Then
            If sd.ActiveCell.AccessibilityObject.Parent.Name <> "Filter Row" Then
                HienThi_LyDo()
            End If

        Else

                If kiemtracheck = False Then
                Dim vi As Integer = Me.dgrBC.DisplayLayout.Bands(0).Columns(34).Index
                ' MessageBox.Show(vi)
                Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
                If activeRow.Index >= 0 Then
                    Dim row1 As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
                    Dim column1 As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(34)
                    If row1.Cells(column1).Text = True Then
                        txtMaNv.Text = ""
                        txtSoQD.Text = ""
                        ' btnSuaKetNap.Enabled = False
                        txtMaNv.Enabled = False
                        Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
                        Dim column As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(3)
                        Dim cellVal1 As Object = row.Cells(column).Value
                        Dim cellVal2 As Object = row.GetCellValue(column)
                        Dim cellText1 As String = row.Cells(column).Text
                        ' Gắn những số thẻ check vào chuổi
                        Dim i As Integer
                        soThemCheck += cellText1 & ","
                        ' Đưa chuổi vào mảng để xử lý
                        arrSoTheCheck = Split(soThemCheck, ",")
                        For i = 0 To arrSoTheCheck.Length - 1
                            If arrSoTheCheck(i) <> "" Then
                                SotheHienThi += arrSoTheCheck(i) & ","
                            End If
                        Next
                        'Label5.Visible = True
                        lblAn.Text = SotheHienThi
                        SotheHienThi = ""
                        If txtMaNv.Text = "" And lblAn.Text <> "" And Obj.TrangThaiKetNap = False Then
                            btnXoaKetNap.Enabled = True
                            btnSuaKetNap.Enabled = True
                        End If
                    Else
                        Dim soTheUnCheck, sotheHienThiUnCheck As String
                        Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
                        Dim column As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(3)

                        Dim cellVal1 As Object = row.Cells(column).Value
                        Dim cellVal2 As Object = row.GetCellValue(column)
                        Dim cellText1 As String = row.Cells(column).Text
                        Dim j, s As Integer

                        For j = 0 To arrSoTheCheck.Length - 1
                            If arrSoTheCheck(j) <> cellText1 Then
                                If arrSoTheCheck(j) <> "" Then
                                    soTheUnCheck += arrSoTheCheck(j) & ","
                                End If
                            End If
                        Next
                        Dim mangUncheck() As String
                        mangUncheck = Split(soTheUnCheck, ",")
                        For s = 0 To mangUncheck.Length - 1
                            If mangUncheck(s) <> "" Then
                                sotheHienThiUnCheck += mangUncheck(s) & ","
                            End If
                        Next
                        Erase arrSoTheCheck
                        arrSoTheCheck = Split(sotheHienThiUnCheck, ",")
                        lblAn.Text = sotheHienThiUnCheck
                        If lblAn.Text = "" Then
                            If Obj.TrangThaiKetNap = True Then
                                txtMaNv.Enabled = True
                            Else
                                txtMaNv.Enabled = False
                                btnSuaKetNap.Enabled = False
                                btnXoaKetNap.Enabled = False
                            End If
                        End If
                        soThemCheck = sotheHienThiUnCheck
                        sotheHienThiUnCheck = ""
                    End If

                End If
            Else '' nếu trạng thái check all thì 
                'lấy số thẻ ô đã check '
                Dim column As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(3)
                Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
                Dim kiemtratontai As Integer
                Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
                Dim cellText1 As String = row.Cells(column).Text & ","
                For k As Integer = 0 To list.Count - 1
                    If list(k) = cellText1 Then
                        kiemtratontai = 1
                        Exit For
                    End If
                Next
                If kiemtratontai = 1 Then
                    list.Remove(cellText1.ToString())
                Else
                    list.Add(cellText1.ToString())
                    kiemtratontai = 0
                End If

                listValue = ""
                For i As Integer = 0 To list.Count - 1
                    listValue += list(i)
                Next
                If (listValue.Length > 0) Then
                    Dim chuoicatgot As String = Mid(listValue, 1, Len(listValue) - 1)
                    lblAn.Text = chuoicatgot
                End If
            End If





        End If

    End Sub

    Private Sub LayDuLieuDaKetNap(ByVal obj As clsObjKetNapDoanVienMoi)
        Dim waiting As frmWaitingKetNapDoanVien
        waiting = frmWaitingKetNapDoanVien.ShowProgress(Me)
        obj.TrangThaiKetNap = False

        Dim l As Integer
        obj.ChonBang = 4
        table = clsB.ThucThiProc(obj)
        k = table.Columns.Count
        For l = 0 To table.Columns.Count - 1
            columnsName += table.Columns(l).ColumnName & ","
        Next
        dgrBC.DataSource = table
        waiting.CloseProgress()
        frmMainMain.BringToFront()
    End Sub
    Private Sub btNhap_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btNhap.Activate
        lblTimThay.Text = ""
        lblDS.Text = ""
        soThemCheck = ""
        txtMaNv.Enabled = True
        txtMaNv.Text = ""
        lblAn.Text = ""
        txtSoQD.Text = ""
        txtGhiChu.Text = ""
        LoadDoanVienChuaKetNap(Obj)
        btketNap.Enabled = True
        btnXoaKetNap.Enabled = False
        btnSuaKetNap.Enabled = False
        txtMaNv.Enabled = True
    End Sub
    Private Sub SuaDuLieuKetNap()
        If txtMaNv.Text <> "" And txtSoQD.Text <> "" Then
            Obj.MaNV = txtMaNv.Text
            Obj.SoQD = txtSoQD.Text
            Obj.GhiChu = txtGhiChu.Text
            Obj.NgayVaoDoan = dtdNgayVaoDoan.Text
            Obj.ChonBang = 4
            clsB.ThucThiCauLenh(Obj)
            MessageBox.Show("Sửa thông kết kể nạp nhân viên : " + Obj.MaNV + " Thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        If lblAn.Text <> "" Then
            If (MessageBox.Show("Bạn có chắc chắn muốn sửa kết nạp nhân viên :" + soThemCheck + "khỏi công đoàn", "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                Dim soTheNhom As String = lblAn.Text
                Dim arr() As String
                arr = Split(soTheNhom, ",")
                For i As Integer = 0 To arr.Length - 1
                    If arr(i) <> "" Then
                        Obj.ChonBang = 4
                        Obj.MaNV = arr(i)
                        Obj.SoQD = txtSoQD.Text
                        Obj.GhiChu = txtGhiChu.Text
                        Obj.NgayVaoDoan = dtdNgayVaoDoan.Text
                        clsB.ThucThiCauLenh(Obj)
                        lblAn.Text = ""
                        Erase arrSoTheCheck
                    End If
                Next
                MessageBox.Show("Sửa thành công nhân viên " + soThemCheck, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                soThemCheck = ""

                LayDuLieuDaKetNap(Obj)
                LoadGridView()
            End If
        End If


    End Sub
    Private Sub XoaKetNap()
        If txtMaNv.Text <> "" And txtSoQD.Text <> "" Then
            If (MessageBox.Show("Bạn có chắc chắn muốn xóa kết nạp nhân viên :" + Obj.MaNV + "khỏi  công đoàn", "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                Obj.MaNV = txtMaNv.Text
                Obj.ChonBang = 5
                clsB.ThucThiCauLenh(Obj)
                MessageBox.Show("Xóa thành công nhân viên " + Obj.MaNV, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
        If lblAn.Text <> "" Then
            If (MessageBox.Show("Bạn có chắc chắn muốn xóa kết nạp nhân viên :" + soThemCheck + "khỏi công đoàn", "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                Dim soTheNhom As String = lblAn.Text
                Dim arr() As String
                arr = Split(soTheNhom, ",")
                For i As Integer = 0 To arr.Length - 1
                    If arr(i) <> "" Then
                        Obj.ChonBang = 5
                        Obj.MaNV = arr(i)
                        clsB.ThucThiCauLenh(Obj)
                        lblAn.Text = ""
                        Erase arrSoTheCheck
                    End If
                Next
                MessageBox.Show("Xóa kết nạp thành công nhân viên: " + soThemCheck, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                soThemCheck = ""
                LayDuLieuDaKetNap(Obj)
                LoadGridView()
            End If
        End If
    End Sub


    Private Sub ButtonItem2_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem2.Activate
        lblTimThay.Text = ""
        lblDS.Text = ""
        soThemCheck = ""
        txtMaNv.Text = ""
        txtSoQD.Text = ""
        txtGhiChu.Text = ""
        lblAn.Text = ""
        LayDuLieuDaKetNap(Obj)
        LoadGridView()
        txtMaNv.Enabled = False
        btketNap.Enabled = False
    End Sub

    Private Sub ButtonItem3_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSuaKetNap.Activate
        lblTimThay.Text = ""
        lblDS.Text = ""
        If txtSoQD.Text = "" Then
            MessageBox.Show("Nhập số quyết định cần sửa nhóm ", "Thông báo ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            SuaDuLieuKetNap()
            txtMaNv.Text = ""
            txtSoQD.Text = ""
            txtGhiChu.Text = ""
            LayDuLieuDaKetNap(Obj)
            LoadGridView()
            btnSuaKetNap.Enabled = False
        End If


    End Sub

    Private Sub btnXoaKetNap_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXoaKetNap.Activate
        lblTimThay.Text = ""
        lblDS.Text = ""
        XoaKetNap()
        txtMaNv.Text = ""
        txtSoQD.Text = ""
        txtGhiChu.Text = ""
        LayDuLieuDaKetNap(Obj)
        LoadGridView()
        btnXoaKetNap.Enabled = False
    End Sub

    Private Sub lblAn_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblAn.TextChanged
        If lblAn.Text = "" Then
            ' Label5.Visible = False
        End If
    End Sub
    Private Sub HienThi_LyDo()
        Dim obj_DS As New clsObjKetNapDoanVienMoi
        Dim NgayKyLuat As String
        Dim l, demKyTu, j As Integer
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        Dim sothe As String = activeRow.Cells("Số thẻ").Text
        Dim lydo_khongketnap As String = activeRow.Cells("Lý Do Chưa Kết Nạp").Text

        obj_DS.MaNV = sothe
        obj_DS.LyDoChuaKetNap = lydo_khongketnap

        clsB.Insert(obj_DS)


    End Sub
    Private Sub ButtonItem3_Activate_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem3.Activate
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Đã xuất file excel xong!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If
    End Sub
    Private Sub LoadGridView()
        Dim k As Integer
        For k = 0 To table.Columns.Count - 1

            Dim column = table.Columns(k).ColumnName
            If column <> "Lý Do Chưa Kết Nạp" Then
                Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(k)
                c.CellActivation = Activation.NoEdit
            Else
                Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(k)
                c.CellActivation = Activation.AllowEdit
            End If
        Next

        Dim i, j As Integer
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Default
        Me.dgrBC.DisplayLayout.CaptionAppearance.BackColor = Color.Transparent
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(6)

        ' Dim Row As UltraGridRow = band.Layout.Rows(1)
        Dim demso As Integer = dgrBC.AccessibleRole
        ''band.ColumnFilters("Status").FilterConditions.Clear()
        band.ColumnFilters("Nam").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        demsonam = dgrBC.Rows.FilteredInRowCount
        band.ColumnFilters.ClearAllFilters()
        band.ColumnFilters("Nữ").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        demsonu = dgrBC.Rows.FilteredInRowCount
        band.ColumnFilters.ClearAllFilters()

        'band.ColumnFilters("Nữ").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        'demsonu = dgrBC.Rows.FilteredInRowCount
        'band.ColumnFilters("Nữ").FilterConditions.Add(FilterComparisionOperator.Contains, "")
        lblTongSoNam.Text = demsonam
        lblTongSoNu.Text = demsonu
        lblTongCong.Text = demsonam + demsonu


        band.Layout.Bands(0).Summaries.Clear()
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("", SummaryType.Count, columnToSummarize)


        ''dgrBC.Rows.SummaryValues(summary).Value

        ''dgrBC.Rows.SummaryValues(SummarySettings).Value()
        Dim s As String = summary.SummaryType.Count
        summary.Appearance.TextHAlign = HAlign.Right
        band.SummaryFooterCaption = "Tổng số"

        'Dim maxSummary As SummarySettings = band.Summaries.Add("Max", SummaryType.Maximum, band.Columns("Column1"))
        'Dim avgSummary As SummarySettings = band.Summaries.Add("Avg", SummaryType.Average, band.Columns("Column1"))
        'MessageBox.Show(maxSummary.ToString())
        summary.SummaryPosition = SummaryPosition.UseSummaryPositionColumn
        '' summary.DisplayFormat = "Tao lao" & " <> {0}"



        Dim typecontroller As Type
        typecontroller = summary.GetType
        Dim finfo As FieldInfo = typecontroller.GetType().GetField("Value", BindingFlags.Instance Or BindingFlags.NonPublic Or BindingFlags.GetField)

        ''  AddSummaryColunm("Count", dgrBC, "Column1", "Số dòng")
        Dim ob As Object
        ''  ob = summary.GetType().GetField("Non-Public members", Reflection.BindingFlags.Instance AndAlso Reflection.BindingFlags.NonPublic).GetValue(summary)
        Dim mang As Object
        Dim t As Type
        t = summary.GetType
        mang = t.GetMember(Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        ''MessageBox.Show(summary)
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band = Nothing
        Dim bien As String = "Check,編號,姓名,单位,工号,決定號,民族,男,女,生日,府上,户照号,号,賬戶号,电话号,生活环境,党员,公司职务,工团职务,工團任用日,学问,专门,政治,进厂日,签合同日,签合同类,加入團員日,团员转来,团员专去,已离职,离职日,离职原因,团票,党票,加入党员日,备注,"
        Dim tieuDeHoa() As String = Split(bien, ",")
        Dim tieudeviet() As String = Split(columnsName, ",")
        'Thêm tiêu đề một cột hặc nhiều cột 
        Dim group As UltraGridGroup
        For j = 0 To k
            If tonTai = False Then
                group = Me.dgrBC.DisplayLayout.Bands(0).Groups.Add(tieuDeHoa(j))
                Me.dgrBC.DisplayLayout.Bands(0).Columns(tieudeviet(j)).Group = group
                If j = 34 Then
                    tonTai = True
                End If
            End If
        Next

        'Add check vào header và check toàn bộ '
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Chọn").Header.CheckBoxVisibility = HeaderCheckBoxVisibility.WhenUsingCheckEditor

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        Dim s As String
        Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
        Dim countRow As Integer = dgrBC.Rows.FilteredInRowCount
        For i As Integer = 0 To countRow - 1
            s += dgrBC.DisplayLayout.Rows(i).Cells("Số thẻ").Value.ToString() & ","
        Next




        'For Each row As UltraGridRow In dgrBC.Rows
        '    row.Cells(33).Value = True
        'Next
    End Sub

    Private Sub txtDS_TextChanged(sender As Object, e As EventArgs) Handles txtDS.TextChanged
        LoadNhanVienTheoDanhSach()

    End Sub

    Private Sub txtDS_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDS.KeyDown

    End Sub

    Public Sub AddSummaryColunm(ByVal sToantu As String, ByRef grid As UltraGrid, ByVal strColumnName As String, ByVal strDisplay As String)
        Dim band As UltraGridBand = grid.DisplayLayout.Bands(0)
        Dim summary As SummarySettings
        If band.Summaries.Exists(strColumnName & sToantu) Then
            Exit Sub
        End If
        Select Case sToantu
            Case "Count"
                summary = band.Summaries.Add(strColumnName & sToantu, SummaryType.Count, band.Columns(strColumnName))
            Case "Sum"
                summary = band.Summaries.Add(strColumnName & sToantu, SummaryType.Sum, band.Columns(strColumnName))
        End Select
        summary.SummaryPosition = SummaryPosition.UseSummaryPositionColumn
        summary.DisplayFormat = strDisplay & " = {0}"

        MessageBox.Show(summary.DisplayFormat = strDisplay & " = {0}")
        summary.Appearance.TextHAlign = HAlign.Left
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.Layout.Override.SummaryDisplayArea = band.Layout.Override.SummaryDisplayArea Or SummaryDisplayAreas.GroupByRowsFooter
        band.Layout.Override.SummaryDisplayArea = band.Layout.Override.SummaryDisplayArea Or SummaryDisplayAreas.InGroupByRows
        summary.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed Or SummaryDisplayAreas.GroupByRowsFooter
        band.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
        band.Layout.Override.SummaryFooterAppearance.BackColor = SystemColors.Info
        band.Layout.Override.SummaryValueAppearance.BackColor = SystemColors.Window
        band.Layout.Override.GroupBySummaryValueAppearance.BackColor = SystemColors.Window
        band.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
        band.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
        band.Layout.Override.SummaryFooterSpacingAfter = 5
        band.Layout.Override.SummaryFooterSpacingBefore = 5

    End Sub

    Private Sub btlydo_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btlydo.Activate
        If txtMaNv.Text.Length < 6 Then
            MessageBox.Show("Số thẻ nhân viên này không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtMaNv.Text = ""
            txtMaNv.Focus()
        ElseIf txtMaNv.Text.Length >= 6 Then
            Lydochuaketnap()
            'LoadGridView()
        ElseIf txtMaNv.Text.Length >= 6 Then
            txtMaNv.Text = ""
            Lydochuaketnap()
            'LoadGridView()
        ElseIf txtMaNv.Text.Length < 6 Then
            Lydochuaketnap()
            'LoadGridView()
        End If
    End Sub
End Class