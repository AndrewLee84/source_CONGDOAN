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

Public Class frmDSNQSN
    Dim demsonam As Integer
    Dim demsonu As Integer
    Dim k As Integer
    Dim datable As DataTable

    Private Sub frmDSNQSN_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Public Sub methodLoad()
        Dim grid As New clsTformatGrid
        Me.b = New clsB_DSNQSN
        Me.Path = "/layout/DSNQSN.xml"

        Dim NGAY As Date = Me.dtpNgaybatdau.Text
        Dim NGAYBD As String = NGAY.Year().ToString + "/" + NGAY.Month().ToString + "/" + NGAY.Day().ToString
        obj.NBD = NGAYBD
        obj.mNBD = Integer.Parse(NGAY.Month.ToString())

        Dim NGAY2 As Date = Me.dtpNgayketthuc.Text
        Dim NGAYKT As String = NGAY2.Year().ToString + "/" + NGAY2.Month().ToString + "/" + NGAY2.Day().ToString
        obj.NKT = NGAYKT
        obj.mNKT = Integer.Parse(NGAY2.Month.ToString())
        If NGAY > NGAY2 Then
            MessageBox.Show("Ngày bắt đầu lọc phải lớn hơn ngày kết thúc. Vui lòng kiểm tra lại !", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        obj.ChonBang = 1
        '' Me.dgrBC.DataSource = Me.b.LoadDS(obj)
        datable = b.LoadDS(obj)
        k = datable.Rows.Count
        Me.dgrBC.DataSource = datable
        Dim dgrBC As Object = Me.dgrBC
        grid.initControlXML((dgrBC), (Application.StartupPath & Me.Path), typeControl.Grid, "coldgrcongviec")
        load2()
    End Sub

    Private Sub dgrBC_InitializeRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dgrBC.InitializeRow
        e.Row.Cells("STT").Value = e.Row.Index + 1
        e.Row.Update()
    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As TD.SandBar.ToolBarItemEventArgs)

    End Sub

    Private Sub UltraGridExcelExporter1_CellExporting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.ExcelExport.CellExportingEventArgs) Handles UltraGridExcelExporter1.CellExporting

    End Sub

    Private Sub btXem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim ReportID As String
    Dim flag As Boolean
    Dim obj As New obj_DSNQSN
    Dim Table As String
    Dim Path As String
    Friend WithEvents d As clsD_DSNQSN  ' Nested Types
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)

    Private Sub btEx_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraGridExcelExporter1_ExportStarted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ExcelExport.ExportStartedEventArgs) Handles UltraGridExcelExporter1.ExportStarted

    End Sub

    Private Sub UltraTabPageControl2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabPageControl2.Paint

    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraButton1_MouseHover(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraButton1_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)

    End Sub

    Private Sub load2()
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
        lblTongNam.Text = demsonam
        lblTongNu.Text = demsonu
        lblTongCong.Text = demsonam + demsonu
        Dim j As Integer
        For j = 0 To datable.Columns.Count - 1

            Dim column = datable.Columns(j).ColumnName
            If column <> "AO_VP" And column <> "AO_CB" And column <> "AO_CN" And column <> "AO_SQ" And column <> "AO_KCS" And column <> "TM_CD" And column <> "AO_VC" And column <> "AO_TC" And column <> "AO_YTE" And column <> "AO_NAUAN" And column <> "AO_TRANGTINH" And column <> "GHICHU" Then
                Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(j)
                c.CellActivation = Activation.NoEdit
            Else
                Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(j)
                c.CellActivation = Activation.AllowEdit
            End If
        Next
        Dim l As Integer
        For l = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            'Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellActivation = Activation.NoEdit
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).Header.Appearance.ForeColor = Color.Black
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).Header.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.False
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(l).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
        Next
        'Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
        'Me.dgrBC.DisplayLayout.Override.RowSizing = RowSizing.Free
        'Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        'Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed

        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "秩序" & ChrW(10) & "STT"
        Me.dgrBC.DisplayLayout.Bands(0).ColHeaderLines = 2
        Me.dgrBC.DisplayLayout.Bands(0).Columns("HOTEN").Header.Caption = "姓名" & ChrW(10) & "Họ và tên"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DONVI").Header.Caption = "单位" & ChrW(10) & "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOTHE").Header.Caption = "工号" & ChrW(10) & "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NAM").Header.Caption = "男" & ChrW(10) & "Nam"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NU").Header.Caption = "女" & ChrW(10) & "Nữ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYSINH").Header.Caption = "生日" & ChrW(10) & "Ngày sinh"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHUCVUCTY").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ công ty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CHUCVUCD").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ công đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYVAOCTY").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào công ty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGAYVAOCD").Header.Caption = "加入团员日" & ChrW(10) & "Ngày vào công đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_VP").Header.Caption = "" & ChrW(10) & "ÁO VP"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_CB").Header.Caption = "" & ChrW(10) & "ÁO CB"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_CN").Header.Caption = "" & ChrW(10) & "ÁO CN"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_SQ").Header.Caption = "" & ChrW(10) & "ÁO SQ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_KCS").Header.Caption = "" & ChrW(10) & "ÁO KCS"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TM_CD").Header.Caption = "" & ChrW(10) & "ÁO TM/CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_VC").Header.Caption = "" & ChrW(10) & "ÁO VC"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_TC").Header.Caption = "" & ChrW(10) & "ÁO TC"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_YTE").Header.Caption = "" & ChrW(10) & "ÁO Y TẾ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_NAUAN").Header.Caption = "" & ChrW(10) & "ÁO NẤU ĂN"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("AO_TRANGTINH").Header.Caption = "" & ChrW(10) & "ÁO TRẮNG TINH"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("GHICHU").Header.Caption = "备注" & ChrW(10) & "Ghi chú"

        'Dim j As Integer
        'For j = 0 To k - 1
        '    Dim column = datable.Columns(j).ColumnName
        '    If column <> "Ngày bị kỷ luật" And column <> "Mức độ kỷ luật" And column <> "Ghi chú" Then
        '        Dim c As UltraGridColumn = Me.dgrBC.DisplayLayout.Bands(0).Columns(j)
        '        c.CellActivation = Activation.NoEdit
        '    End If
        'Next


    End Sub


    Private Sub HienThi()
        Dim obj_DS As New obj_DSNQSN
        Dim NgayKyLuat As String
        Dim l, demKyTu, j As Integer
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        Dim sothe As String = activeRow.Cells("SOTHE").Text
        Dim nam As String = Year(dtpNgayketthuc.Value)
        Dim AO_VP As String = activeRow.Cells("AO_VP").Text
        Dim AO_CB As String = activeRow.Cells("AO_CB").Text
        Dim AO_CN As String = activeRow.Cells("AO_CN").Text
        Dim AO_SQ As String = activeRow.Cells("AO_SQ").Text
        Dim AO_KCS As String = activeRow.Cells("AO_KCS").Text
        Dim TM_CD As String = activeRow.Cells("TM_CD").Text
        Dim AO_VC As String = activeRow.Cells("AO_VC").Text
        Dim AO_TC As String = activeRow.Cells("AO_TC").Text
        Dim AO_YTE As String = activeRow.Cells("AO_YTE").Text
        Dim AO_NAUAN As String = activeRow.Cells("AO_NAUAN").Text
        Dim AO_TRANGTINH As String = activeRow.Cells("AO_TRANGTINH").Text
        Dim ghichu As String = activeRow.Cells("GHICHU").Text
        obj_DS.MANV = sothe.ToString()
        obj_DS.Nam = nam.ToString()
        obj_DS.AO_VP = AO_VP.ToString()
        obj_DS.AO_CB = AO_CB.ToString()
        obj_DS.AO_CN = AO_CN.ToString()
        obj_DS.AO_SQ = AO_SQ.ToString()
        obj_DS.AO_KCS = AO_KCS.ToString()
        obj_DS.TM_CD = TM_CD.ToString()
        obj_DS.AO_VC = AO_VC.ToString()
        obj_DS.AO_TC = AO_TC.ToString()
        obj_DS.AO_YTE = AO_YTE.ToString()
        obj_DS.AO_NAUAN = AO_NAUAN.ToString()
        obj_DS.AO_TRANGTINH = AO_TRANGTINH.ToString()
        obj_DS.GhiChu = ghichu.ToString()
        Me.b.Insert(obj_DS)
    End Sub

    Private Sub XuatExcel()
        Dim ngay1 As Date
        Dim ngay2 As Date
        Dim ngay11 As String
        Dim ngay21 As String
        Dim thang1 As String
        Dim thang2 As String
        Dim nam1 As String
        Dim nam2 As String
        Dim ngayve2 As Date
        ngay1 = Me.dtpNgaybatdau.Text
        ngay2 = Me.dtpNgayketthuc.Text
        ngay11 = ngay1.Day.ToString()
        ngay21 = ngay2.Day.ToString()
        thang1 = ngay1.Month.ToString()
        thang2 = ngay2.Month.ToString()
        nam1 = ngay1.Year.ToString()
        nam2 = ngay2.Year.ToString()
        If thang2 + 1 > 12 Then
            ngay21 = "31"
        Else
            Dim strday As String = nam2 & "-" & (thang2 + 1) & "-01"
            Dim ngayve As Date

            ngayve = Convert.ToDateTime(strday)
            ngay21 = ngayve.AddDays(-1).ToString
            ngayve2 = Convert.ToDateTime(ngay21)
            ngay21 = ngayve2.Day.ToString
        End If
        Dim sChuoiTieuDe As String = ""
        Dim sChuoiTieuDeTaiwan As String = ""
        sChuoiTieuDe = "Lọc dữ liệu theo tháng : từ 01 tháng " & thang1 & " năm " & nam1 & " đến tháng " & thang2 & " năm " & nam2
        sChuoiTieuDeTaiwan = "可查每月（从 01 年 " & thang1 & " 月 " & nam1 & " 日到 " & ngay21 & " 年 " & thang2 & " 月 " & nam2 & " 日 "
        Me.SaveFileDialog1.Filter() = "Excel Files(*.xls)|*.xls"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim myWorkbook As New Workbook
            Dim myWorksheet As Worksheet
            Try
                myWorksheet = myWorkbook.Worksheets.Add("DANHSACHTANGQUASINHNHAT")
                Dim sheet As Worksheet = myWorkbook.Worksheets("DANHSACHTANGQUASINHNHAT")

                Me.dgrBC.DisplayLayout.Bands(0).Summaries.Clear()

                ''======= GÁN VỊ TRÍ CỘT CỐ ĐỊNH TRÊN GRID ============''
                Dim a As String() = {"STT", "HOTEN", "DONVI", "SOTHE", "NAM", "NU", "NGAYSINH", "CHUCVUCTY", "CHUCVUCD", "NGAYVAOCTY", "NGAYVAOCD", "AO_VP", "AO_CB", "AO_CN", "AO_SQ", "AO_KCS", "TM_CD", "AO_VC", "AO_TC", "AO_YTE", "AO_NAUAN", "AO_TRANGTINH", "GHICHU"}
                Dim dem As Integer
                Dim dem2 As Integer = 0
                For dem = 1 To 23
                    If (dem2 < 23) Then
                        Me.dgrBC.DisplayLayout.Bands(0).Columns(a(dem2)).Header.VisiblePosition = dem
                        dem2 = dem2 + 1
                    End If
                Next

                myWorksheet.Rows(0).Cells(0).Value = "6- LẬP DS TẶNG QUÀ SINH NHẬT"
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(1).Cells(0).Value = "團員生日送禮名单"
                myWorksheet.Rows(1).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).Value = sChuoiTieuDe
                myWorksheet.Rows(3).Cells(0).Value = sChuoiTieuDeTaiwan
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Color = Color.Red
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(2).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                myWorksheet.Rows(2).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True

                myWorksheet.Rows(3).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(3).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                myWorksheet.Rows(3).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(3).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True

                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Height = 300
                myWorksheet.Rows(2).Height = 370
                myWorksheet.Rows(2).Cells(0).Value = sChuoiTieuDe

                Dim b As String() = {"編號", "姓名", "单位", "工号", "男", "女", "生日", "公司职务", "工团职务", "进厂日", "加入團員日", "", "", "", "", "", "", "", "", "", "", "", "备注"}
                Dim dem12 As Integer = 0
                For dem12 = 0 To 22
                    myWorksheet.Rows(5).Cells(dem12).Value = b(dem12)
                Next

                Dim i As Integer
                Dim j As Integer
                Dim k As Integer
                Dim n As Integer = dgrBC.Rows.Count

                For i = 0 To 22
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
                sheet.MergedCellsRegions.Add(2, 0, 2, 11)
                sheet.MergedCellsRegions.Add(3, 0, 3, 11)

                BIFF8Writer.WriteWorkbookToFile(myWorkbook, Me.SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Process.Start(Me.SaveFileDialog1.FileName)
            Catch ex As Exception
                MessageBox.Show(ex.ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try


        End If
    End Sub


    Private Sub UltraButton1_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraButton1_MouseUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)

    End Sub

    Private Sub ButtonItem1_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem1.Activate
        Me.methodLoad()
    End Sub

    Private Sub ButtonItem2_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonItem2.Activate
        XuatExcel()
    End Sub

    Private Sub splDetail_SplitterMoved(ByVal sender As System.Object, ByVal e As System.Windows.Forms.SplitterEventArgs)

    End Sub

    Private Sub ToolBar2_ButtonClick(ByVal sender As System.Object, ByVal e As TD.SandBar.ToolBarItemEventArgs) Handles ToolBar2.ButtonClick

    End Sub

    Private Sub dgrBC_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dgrBC.InitializeLayout
        Dim l As Integer
        For l = 0 To 11
            e.Layout.Bands(0).Columns(l).CellActivation = Activation.NoEdit
        Next
    End Sub

    Private Sub dgrBC_CellChange(sender As Object, e As CellEventArgs) Handles dgrBC.CellChange

        Dim s As UltraGrid = sender


        If (s.ActiveCell.AccessibilityObject.Parent.Name <> "Filter Row") Then
            HienThi()
        End If



    End Sub
End Class