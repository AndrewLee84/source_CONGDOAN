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
Imports Infragistics.Excel
Imports Infragistics.Documents.Excel
Imports Infragistics.Win.UltraWinGrid


Public Class frmDSDV
    Public demsonam, demsonu As Integer
    Private Sub frmDSDV_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        demsonam = 0
        demsonu = 0
    End Sub

    Private Sub load2()
        demsonam = 0
        demsonu = 0
        Dim l As Integer
        For l = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellActivation = Activation.NoEdit
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).Header.Appearance.ForeColor = Color.Black
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).Header.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.False
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
        Next
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.ColumnFilters("NAM").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        demsonam = dgrBC.Rows.FilteredInRowCount
        band.ColumnFilters.ClearAllFilters()
        band.ColumnFilters("NU").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        demsonu = dgrBC.Rows.FilteredInRowCount
        band.ColumnFilters.ClearAllFilters()
        'band.ColumnFilters("Nữ").FilterConditions.Add(FilterComparisionOperator.Match, "X")
        'demsonu = dgrBC.Rows.FilteredInRowCount
        'band.ColumnFilters("Nữ").FilterConditions.Add(FilterComparisionOperator.Contains, "")
        lblTongCong.Text = ""
        lblTongNam.Text = "Tổng nam: " + demsonam.ToString()
        lblTongNu.Text = "Tổng nữ: " + demsonu.ToString()
        lblTongCong.Text = "Tổng số: " & (demsonam + demsonu).ToString()

        Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
        Me.dgrBC.DisplayLayout.Override.RowSizing = RowSizing.Free
        Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed
        Me.dgrBC.DisplayLayout.Bands(0).ColHeaderLines = 2
        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "秩序" & ChrW(10) & "STT"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("HOTEN").Header.Caption = "姓名" & ChrW(10) & "Họ và tên"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DONVI").Header.Caption = "单位" & ChrW(10) & "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOTHE").Header.Caption = "工号" & ChrW(10) & "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOQD").Header.Caption = "決定號" & ChrW(10) & "Số QĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DANTOC").Header.Caption = "民族" & ChrW(10) & "Dân tộc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NAM").Header.Caption = "男" & ChrW(10) & "Nam"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NU").Header.Caption = "女" & ChrW(10) & "Nữ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYSINH").Header.Caption = "生日" & ChrW(10) & "Ngày sinh"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DANG").Header.Caption = "党员" & ChrW(10) & "Đảng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHUCVUCTY").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ công ty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHUCVUCD").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ công đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("HOCVAN").Header.Caption = "学问" & ChrW(10) & "Học vấn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHUYENMON").Header.Caption = "专门" & ChrW(10) & "Chuyên môn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHINHTRI").Header.Caption = "政治" & ChrW(10) & "Chính trị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYVAOCTY").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào công ty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYKYHD").Header.Caption = "签合同日" & ChrW(10) & "Ngày ký hợp đồng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYVAOCD").Header.Caption = "加入团员日" & ChrW(10) & "Ngày vào công đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("GHICHU").Header.Caption = "备注" & ChrW(10) & "Ghi chú"
    End Sub

    Private Sub XuatExcel()
        Dim ngay1 As Date
        Dim ngay2 As Date
        Dim thang1 As String
        Dim thang2 As String
        Dim nam1 As String
        Dim nam2 As String
        ngay1 = Me.dtpNgaybatdau.Text
        ngay2 = Me.dtpNgayketthuc.Text
        thang1 = ngay1.Month.ToString()
        thang2 = ngay2.Month.ToString()
        nam1 = ngay1.Year.ToString()
        nam2 = ngay2.Year.ToString()
        Dim sChuoiTieuDe As String = ""
        Dim sChuoiTieuDeTaiwan As String = ""
        sChuoiTieuDe = "DANH SÁCH ĐOÀN VIÊN TỪ THÁNG " & thang1 & " NĂM " & nam1 & " ĐẾN THÁNG " & thang2 & " NĂM " & nam2
        sChuoiTieuDeTaiwan = "可查每月（从 " & thang1 & " 年 " & nam1 & " 月到 " & thang2 & " 月 " & nam2
        Me.SaveFileDialog1.Filter() = "Excel Files(*.xls)|*.xls"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim myWorkbook As New Workbook
            Dim myWorksheet As Worksheet
            Try
                myWorksheet = myWorkbook.Worksheets.Add("DANHSACHKETNAPDOANVIEN")
                Dim sheet As Worksheet = myWorkbook.Worksheets("DANHSACHKETNAPDOANVIEN")

                Me.dgrBC.DisplayLayout.Bands(0).Summaries.Clear()

                ''======= GÁN VỊ TRÍ CỘT CỐ ĐỊNH TRÊN GRID ============''
                Dim a As String() = {"STT", "HOTEN", "DONVI", "SOTHE", "SOQD", "DANTOC", "NAM", "NU", "NGAYSINH", "DANG", "CHUCVUCTY", "CHUCVUCD", "HOCVAN", "CHUYENMON", "CHINHTRI", "NGAYVAOCTY", "NGAYKYHD", "NGAYVAOCD", "GHICHU"}
                Dim dem As Integer
                Dim dem2 As Integer = 0
                For dem = 1 To 19
                    If (dem2 < 19) Then
                        Me.dgrBC.DisplayLayout.Bands(0).Columns(a(dem2)).Header.VisiblePosition = dem
                        dem2 = dem2 + 1
                    End If
                Next

                myWorksheet.Rows(0).Cells(0).Value = "7- LẬP DANH SÁCH ĐOÀN VIÊN"
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(1).Cells(0).Value = "團員名單管理"
                myWorksheet.Rows(1).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).Value = sChuoiTieuDe
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Color = Color.Red
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(2).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                myWorksheet.Rows(2).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Height = 300
                myWorksheet.Rows(2).Height = 370
                myWorksheet.Rows(2).Cells(0).Value = sChuoiTieuDe

                myWorksheet.Rows(3).Cells(0).Value = sChuoiTieuDeTaiwan
                myWorksheet.Rows(3).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(3).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                myWorksheet.Rows(3).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(3).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True


                Dim b As String() = {"編號", "姓名", "单位", "工号", "決定號", "民族", "男", "女", "生日", "党员", "公司职务", "工团职务", "学问", "专门", "政治", "进厂日", "签合同日", "加入團員日", "备注"}
                Dim dem12 As Integer
                For dem12 = 0 To 18
                    myWorksheet.Rows(5).Cells(dem12).Value = b(dem12)
                Next

                Dim i As Integer
                Dim j As Integer
                Dim k As Integer
                Dim n As Integer = dgrBC.Rows.Count

                For i = 0 To 18
                    myWorksheet.Rows(5).Cells(i).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
                    myWorksheet.Rows(5).Cells(i).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
                    myWorksheet.Rows(5).Cells(i).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
                    myWorksheet.Rows(5).Cells(i).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin
                    myWorksheet.Rows(5).Cells(i).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                Next

                Me.UltraGridExcelExporter1.Export(Me.dgrBC, myWorksheet, 6, 0)

                For j = 7 To (7 + n)
                    For k = 2 To 18
                        myWorksheet.Rows(j).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                        myWorksheet.Rows(j).Cells(k).CellFormat.Alignment = HorizontalCellAlignment.Center
                    Next
                Next

                'mer tiêu đề
                sheet.MergedCellsRegions.Add(0, 0, 0, 2)
                sheet.MergedCellsRegions.Add(1, 0, 1, 2)
                sheet.MergedCellsRegions.Add(2, 0, 2, 18)
                sheet.MergedCellsRegions.Add(3, 0, 3, 18)

                BIFF8Writer.WriteWorkbookToFile(myWorkbook, Me.SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Process.Start(Me.SaveFileDialog1.FileName)
            Catch ex As Exception
                MessageBox.Show(ex.ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If
    End Sub

    Private Sub ButtonItem2_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem2.Activate
        XuatExcel()
    End Sub

    Public Sub methodLoad()
        Dim grid As New clsTformatGrid
        Me.b = New clsB_DSDV
        Me.Path = "/layout/DSDV.xml"
        Dim NGAY As Date = Me.dtpNgaybatdau.Text
        Dim NGAYBD As String = NGAY.Year().ToString + "/" + NGAY.Month().ToString + "/" + NGAY.Day().ToString
        obj.NBD = NGAYBD

        Dim NGAY2 As Date = Me.dtpNgayketthuc.Text
        Dim NGAYKT As String = NGAY2.Year().ToString + "/" + NGAY2.Month().ToString + "/" + NGAY2.Day().ToString
        obj.NKT = NGAYKT
        obj.ChonBang = 1
        Me.dgrBC.DataSource = Me.b.LoadDS(obj)
        Dim dgrBC As Object = Me.dgrBC
        grid.initControlXML((dgrBC), (Application.StartupPath & Me.Path), typeControl.Grid, "coldgrcongviec")
        load2()
    End Sub

    Private Sub ButtonItem1_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem1.Activate
        Me.methodLoad()
    End Sub

    Private Sub dgrBC_InitializeRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dgrBC.InitializeRow
        e.Row.Cells("STT").Value = e.Row.Index + 1
        e.Row.Update()
    End Sub

    Dim obj As New obj_DSDV
    Dim Path As String
    Friend WithEvents d As clsD_DSDV  ' Nested Types
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)

    Private Sub dgrBC_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dgrBC.InitializeLayout
        Dim l As Integer
        For l = 0 To 18
            e.Layout.Bands(0).Columns(l).CellActivation = Activation.NoEdit
        Next
    End Sub
End Class