Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win

Public Class frmKyLuatDoanVien
    Dim clsB As New clsBKyLuatDoanVien
    Dim obj As New clsObjKyLuatDoanVien
    Dim columnsName As String = "Chọn,"
    Dim k As Integer
    Dim tonTai As Boolean = False
    Dim arrSoTheCheck() As String
    Dim soThemCheck, SotheHienThi As String
    Dim tableLoadLuoi As DataTable
    Private Sub LayDuLieu()
        obj.ChonBang = 1
        obj.TuNgay = dtpTuNgay.Text

        obj.TenThuTuc = "SP_LOADKYDOANVIENBIKYLUAT"
        tableLoadLuoi = clsB.ThuThiThuTuc(obj)
        dgrBC.DataSource = tableLoadLuoi
        If tableLoadLuoi.Rows.Count > 0 Then
            LoadGridView()
        Else
            MessageBox.Show("Không tìm thấy dữ liệu yêu cầu", "Thông báo thống kê", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

        End If
        '  k = tableLoadLuoi.Columns.Count
        'Dùng cách cập nhật dữ liệu trên lưới nhưng thao tác dở biến datatable chứ k load lại lưới làm chậm chương trình
        '===========================================
        'tableLoadLuoi.Rows(1)("Ghi chú") = "LOL_l"  dòng thứ nhất cột ghi chú thay bằng  LOL_l
        'tableLoadLuoi.Rows(1).Delete() delete dòng thứ nhất
        '===========================================
        'Tùy biến duyện vòng lập để đồng bộ bảng dữ liệu dưới sql và datatable ráng buộc chỉ cho load dữ liệu datatable 1 lần
        'Dim l As Integer
        'For l = 0 To tableLoadLuoi.Columns.Count - 1
        '    columnsName += tableLoadLuoi.Columns(l).ColumnName & ","
        'Next
        'dgrBC.DataSource = tableLoadLuoi
    End Sub
    Private Sub btnLayDuLieu_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLayDuLieu.Activate
        LayDuLieu()
        'LoadGridView()
    End Sub

    'Private Sub dgrBC_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dgrBC.InitializeLayout
    '    e.Layout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False
    '    e.Layout.Override.MinRowHeight = 20
    '    e.Layout.Override.DefaultRowHeight = 20

    '    Dim vi As Integer = Me.dgrBC.DisplayLayout.Bands(0).Columns().Count
    '    If vi < 14 Then
    '        e.Layout.Bands(0).Columns.Add("Chọn")
    '        e.Layout.Bands(0).Columns("Chọn").DataType = GetType(Boolean)
    '        e.Layout.Bands(0).Columns("Chọn").Header.VisiblePosition = 0
    '        e.Layout.Bands(0).Columns("Chọn").EditorControl = Me.UltraCheckEditor1
    '        e.Layout.Bands(0).Columns("Chọn").Width = 60
    '        e.Layout.Bands(0).Columns("Chọn").MinWidth = 60
    '        e.Layout.Bands(0).Columns("Chọn").MaxWidth = 60
    '    End If
    '    Dim j As Integer
    '    For j = 0 To k - 1
    '        Dim column = tableLoadLuoi.Columns(j).ColumnName
    '        If column <> "Ngày bị kỷ luật" And column <> "Mức độ kỷ luật" And column <> "Ghi chú" Then
    '            Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(j)
    '            c.CellActivation = Activation.NoEdit
    '        End If
    '    Next

    'End Sub
    'Private Sub HienThi()
    '    Dim NgayKyLuat As String
    '    Dim l, demKyTu, j As Integer
    '    Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
    '    Dim sothe As String = activeRow.Cells("Số thẻ").Text
    '    Dim ngayChange As String = activeRow.Cells("Ngày bị kỷ luật").Text
    '    Dim arr() As String
    '    arr = Split(ngayChange, "/")
    '    For j = 0 To arr.Length - 1
    '        'Kiểm tra ngày nhập vào hợp lệ không bằng cách kiểm tra có phải là số nguyên không'
    '        If IsNumeric(arr(j)) = True Then
    '            'Nếu ngày là số nguyên thì cộng biến đếm lên 1'
    '            demKyTu = demKyTu + 1
    '        End If
    '    Next
    '    'Nếu biến đếm bằng 3 có nghĩa là đủ ngày tháng năm, kiểu date hợp lệ thì tiến hành thao tác lưu
    '    If demKyTu = 3 Then
    '        Dim Ngay As Date = activeRow.Cells("Ngày bị kỷ luật").Text.ToString
    '        NgayKyLuat = Year(Ngay) & "-" & Month(Ngay) & "-" & Ngay.Day
    '        Dim MucDoKyLuat As String = activeRow.Cells("Mức độ kỷ luật").Text.ToString
    '        Dim GhiChu As String = activeRow.Cells("Ghi chú").Text.ToString
    '        obj.MaNV = sothe.ToString
    '        obj.NgayKyLuat = NgayKyLuat
    '        obj.MucDoKyLuat = MucDoKyLuat
    '        'Kiểm tra tồn tại 
    '        Dim kiemtra As DataSet
    '        If obj.MaNV <> "" Then
    '            obj.ChonBang = 2
    '            kiemtra = clsB.ThucThiCauLenh(obj)
    '            Dim S As Integer = kiemtra.Tables(0).Rows.Count
    '            'Nếu s > 0  nhân viên tồn tại chỉ cần update
    '            If S > 0 Then
    '                obj.ChonBang = 3
    '                obj.MaNV = sothe
    '                obj.NgayKyLuat = NgayKyLuat
    '                obj.MucDoKyLuat = MucDoKyLuat
    '                obj.GhiChu = GhiChu
    '                clsB.ThuThiCauLenh_U_I_D(obj)
    '            Else
    '                '<0 thì thêm 
    '                obj.ChonBang = 4
    '                obj.MaNV = sothe
    '                obj.NgayKyLuat = NgayKyLuat
    '                obj.MucDoKyLuat = MucDoKyLuat
    '                obj.GhiChu = GhiChu
    '                clsB.ThuThiCauLenh_U_I_D(obj)
    '            End If
    '        End If
    '    End If
    'End Sub
    'Private Sub xoaKyLuat()
    '    Dim i As Integer
    '    Dim arr_kl() As String
    '    Dim kiemtratontai As DataSet
    '    Dim check As Boolean = True
    '    Dim manvChuaKyLuat, manvDaKyLuat As String
    '    ' Dim chuoiManv As String = lblAn.Text
    '    Dim arr() As String = Split(chuoiManv, ",")
    '    For i = 0 To arr.Length - 1
    '        If arr(i) <> "" Then
    '            obj.MaNV = arr(i)
    '            obj.ChonBang = 2
    '            kiemtratontai = clsB.ThucThiCauLenh(obj)
    '            Dim S As Integer = kiemtratontai.Tables(0).Rows.Count
    '            If S < 1 Then
    '                manvChuaKyLuat += arr(i) & ","
    '                check = False
    '            Else
    '                manvDaKyLuat += arr(i) & ","
    '            End If
    '        End If
    '    Next
    '    If (MessageBox.Show("Xác nhận xóa nhân viên", "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
    '        If check = False Then
    '            arr_kl = Split(manvDaKyLuat, ",")
    '            If (MessageBox.Show("Nhân viên :" + manvChuaKyLuat + "chưa nhập kỷ luật . " + "Bạn có muốn xóa nhân viên đã chọn " + manvDaKyLuat, "Thông báo ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
    '                Dim j As Integer
    '                For j = 0 To arr_kl.Length - 1
    '                    If arr_kl(j) <> "" Then
    '                        obj.ChonBang = 5
    '                        obj.MaNV = arr_kl(j)
    '                        clsB.ThuThiCauLenh_U_I_D(obj)
    '                        '   lblAn.Text = ""
    '                        soThemCheck = ""
    '                        Erase arrSoTheCheck
    '                    End If
    '                Next
    '                MessageBox.Show("Đã xóa thành công " + manvDaKyLuat, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            End If
    '        Else
    '            Dim j As Integer
    '            arr_kl = Split(manvDaKyLuat, ",")
    '            For j = 0 To arr_kl.Length - 1
    '                If arr_kl(j) <> "" Then
    '                    obj.ChonBang = 5
    '                    obj.MaNV = arr_kl(j)
    '                    clsB.ThuThiCauLenh_U_I_D(obj)
    '                    '  lblAn.Text = ""
    '                    soThemCheck = ""
    '                    Erase arrSoTheCheck
    '                End If
    '            Next
    '            MessageBox.Show("Đã xóa thành công " + manvDaKyLuat, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '        End If
    '    End If
    'End Sub
    Private Sub dgrBC_CellChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dgrBC.CellChange
        'Dim vi As Integer = Me.dgrBC.DisplayLayout.Bands(0).Columns(33).Index
        'MessageBox.Show(vi)
        'Dim activeCell As UltraGridCell = Me.dgrBC.ActiveCell
        'Dim columnsName As String = activeCell.Column.ToString
        'If columnsName = "Chọn" Then
        '    Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        '    If activeRow.Index >= 0 Then
        '        Dim row1 As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
        '        Dim column1 As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(13)
        '        If row1.Cells(column1).Text = True Then
        '            ' btnSuaKetNap.Enabled = False
        '            Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
        '            Dim column As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(3)
        '            Dim cellVal1 As Object = row.Cells(column).Value
        '            Dim cellVal2 As Object = row.GetCellValue(column)
        '            Dim cellText1 As String = row.Cells(column).Text
        '            ' Gắn những số thẻ check vào chuổi
        '            Dim i As Integer
        '            soThemCheck += cellText1 & ","
        '            ' Đưa chuổi vào mảng để xử lý
        '            arrSoTheCheck = Split(soThemCheck, ",")
        '            For i = 0 To arrSoTheCheck.Length - 1
        '                If arrSoTheCheck(i) <> "" Then
        '                    SotheHienThi += arrSoTheCheck(i) & ","
        '                End If
        '            Next
        '            '  Label5.Visible = True
        '            '  lblAn.Text = SotheHienThi
        '            SotheHienThi = ""

        '        Else
        '            Dim soTheUnCheck, sotheHienThiUnCheck As String
        '            Dim row As UltraGridRow = Me.dgrBC.Rows(activeRow.Index)
        '            Dim column As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(3)

        '            Dim cellVal1 As Object = row.Cells(column).Value
        '            Dim cellVal2 As Object = row.GetCellValue(column)
        '            Dim cellText1 As String = row.Cells(column).Text
        '            Dim j, s As Integer

        '            For j = 0 To arrSoTheCheck.Length - 1
        '                If arrSoTheCheck(j) <> cellText1 Then
        '                    If arrSoTheCheck(j) <> "" Then
        '                        soTheUnCheck += arrSoTheCheck(j) & ","
        '                    End If
        '                End If
        '            Next
        '            Dim mangUncheck() As String
        '            mangUncheck = Split(soTheUnCheck, ",")
        '            For s = 0 To mangUncheck.Length - 1
        '                If mangUncheck(s) <> "" Then
        '                    sotheHienThiUnCheck += mangUncheck(s) & ","
        '                End If
        '            Next
        '            Erase arrSoTheCheck
        '            arrSoTheCheck = Split(sotheHienThiUnCheck, ",")
        '            ' lblAn.Text = sotheHienThiUnCheck

        '            soThemCheck = sotheHienThiUnCheck
        '            sotheHienThiUnCheck = ""
        '        End If

        '    End If
        'End If
        'HienThi()
    End Sub
    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Export excel success", "Export excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnXoa_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' xoaKyLuat()
        LayDuLieu()
        LoadGridView()

    End Sub

    Private Sub dgrBC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.Click
    End Sub

    Private Sub lblAn_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If lblAn.Text = "" Then
        '    Label5.Visible = False
        '    btnXoa.Enabled = False
        'Else
        '    Label5.Visible = True
        '    btnXoa.Enabled = True
        'End If
    End Sub

    Private Sub frmKyLuatDoanVien_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Label5.Visible = False
        '  btnXoa.Enabled = False
    End Sub
    Private Sub LoadGridView()
        Dim i, j As Integer
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Default
        Me.dgrBC.DisplayLayout.CaptionAppearance.BackColor = Color.Transparent
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(0)
        band.Layout.Bands(0).Summaries.Clear()
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Left
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band = Nothing
        'Dim bien As String = "CHECK,編號,姓名,单位,工号,名族,男,女,生日,签合同日,签合同类,进厂日,紀律日,紀律程度,备注"
        'Dim tieuDeHoa() As String = Split(bien, ",")
        'Dim tieudeviet() As String = Split(columnsName, ",")
        ''Thêm tiêu đề một cột hặc nhiều cột 
        'Dim group As UltraGridGroup
        'For j = 0 To k
        '    If tonTai = False Then
        '        group = Me.dgrBC.DisplayLayout.Bands(0).Groups.Add(tieuDeHoa(j))
        '        Me.dgrBC.DisplayLayout.Bands(0).Columns(tieudeviet(j)).Group = group
        '        If j = 13 Then
        '            tonTai = True
        '        End If
        '    End If
        'Next
    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As TD.SandBar.ToolBarItemEventArgs) Handles ToolBar1.ButtonClick

    End Sub
End Class