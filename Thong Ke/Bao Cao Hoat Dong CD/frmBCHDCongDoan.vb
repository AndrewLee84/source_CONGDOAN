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
Imports System.String
Imports System.Diagnostics
Imports System.Drawing
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports TD.SandBar
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data.SqlClient
Imports CrystalDecisions.Windows.Forms
Imports Microsoft.Win32
Imports System.IO
Imports System.Data.OleDb
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.Globalization
Imports System.Runtime.InteropServices
Imports Infragistics.Documents
Imports Infragistics.Documents.Excel

Public Class frmBCHDCongDoan
    Public tblTemp As DataTable
    Dim b As clsBBCHDCongDoan
    Public dtExcel As New DataTable()
    Public bChonCancel As Boolean = False
    Public Shared bChonBCHDCD As Boolean = False
    Dim pathFile As String = ""
    Private Sub frmBCHDCongDoan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.radBCCongDoan.Checked = True
        Me.radBCQuyCD.Checked = False
        Me.radTuThang.Checked = True
        Me.radTuNam.Checked = False
        Me.txtFileName.Enabled = False

        Me.btnXem.Visible = True
        Me.dtpThangNam.Enabled = True
        Me.dtpNam.Enabled = False
        Me.radTuThang.Checked = True
        Me.dtpTNambd.Enabled = True
        Me.dtpTNamkt.Enabled = True
        Me.radTuNam.Checked = False
        Me.dtpNambd.Enabled = False
        Me.dtpNamkt.Enabled = False
    End Sub
    Private Sub btnPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPath.Click
        If Me.radBCQuyCD.Checked Then
            Me.OpenFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
           
        Else
            Me.OpenFileDialog1.Filter() = "All Files(*.*)|*.*"
        End If

        If (DialogResult.Cancel = Me.OpenFileDialog1.ShowDialog) Then
            Me.bChonCancel = True
        Else
            Me.bChonCancel = False
            pathFile = Me.OpenFileDialog1.FileName
            Me.txtFileName.Text = pathFile
        End If
    End Sub
    Private Sub btnXem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXem.Activate
      
        Select Case Me.UltraTabControl1.SelectedTab.Index
            Case 0
             
                LoadGrid_NhapFileExcel()
                LoadGridView_NhapFileExcel()
            Case 1
                If CInt(Me.dtpNambd.Text) > CInt(Me.dtpNamkt.Text) And Me.radTuNam.Checked = True Then
                    MessageBox.Show("Vui lòng chọn năm kết thúc >= năm bắt đầu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Select
                End If
                If CInt(Me.dtpTNambd.Value.Year) > CInt(Me.dtpTNamkt.Value.Year) And radTuThang.Checked Then
                    MessageBox.Show("Vui lòng chọn năm kết thúc >= năm bắt đầu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Select
                End If
                LoadGrid()
        End Select

    End Sub
    Private Sub LoadGrid()
        Dim obj As New objBCHDCongDoan
        Me.b = New clsBBCHDCongDoan
        If Me.radTuThang.Checked Then
            obj.CHONBANG = 3
            obj.THANGNAMBATDAU = Me.dtpTNambd.Text
            obj.THANGNAMKETTHUC = Me.dtpTNamkt.Text
        End If

        If Me.radTuNam.Checked Then
            obj.CHONBANG = 6
            obj.NAMBATDAU = Me.dtpNambd.Text
            obj.NAMKETTHUC = Me.dtpNamkt.Text

        End If

        Me.dgrBC.DataSource = Me.b.Load(obj)
        LoadGridView_NhapFileExcel()
    End Sub
    Protected Shared Function ChuyenFileSangMangByte(ByVal fileName As String) As Byte()
        Dim buffer As Byte()
        If (fileName.ToString <> "") Then
            Dim stream As New FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Read)
            Dim array As Byte() = New Byte((CInt((stream.Length - 1)) + 1) - 1) {}
            stream.Read(array, 0, array.Length)
            buffer = New MemoryStream(array).ToArray
        End If
        Return buffer

    End Function
    Private Sub LuuDuLieu_BCCongDoan()
        Me.b = New clsBBCHDCongDoan
        Dim obj As New objBCHDCongDoan
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow

        obj.THANGNAM = Me.dtpThangNam.Text
        obj.CHONBANG = 1
        tblTemp = Me.b.Load(obj)
        obj.TENFILE = Path.GetFileName(Me.txtFileName.Text.ToString)
        obj.GHICHU = Me.txtGhichu.Text.Trim()
        obj.NOIDUNG = ChuyenFileSangMangByte(Path.GetFullPath(Me.txtFileName.Text.ToString))

        If tblTemp.Rows(0).Item("DACO") = "1" Then
            If (MessageBox.Show(("Đã có dữ liệu báo cáo hoạt động công đoàn " & Me.dtpThangNam.Text & ", bạn muốn cập nhật file excel không?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                GoTo Sua
            Else
                GoTo Thoat
            End If
        Else
            If Me.b.InsertInfo_BC(obj) Then
                MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo Load
            Else
                MessageBox.Show("Thêm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GoTo Thoat
            End If
        End If
Sua:
     
        If Me.b.UpdateInfo_BC(obj) Then
            MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            GoTo Load
        Else
            MessageBox.Show("Cập nhật thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo Thoat
        End If
Load:
        LoadGrid_NhapFileExcel()
        LoadGridView_NhapFileExcel()
Thoat:
    End Sub
    Private Sub LuuDuLieu_QuyCongDoan()
        Me.b = New clsBBCHDCongDoan
        Dim obj As New objBCHDCongDoan
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow

        obj.NAM = Me.dtpNam.Text
        obj.CHONBANG = 4
        tblTemp = Me.b.Load(obj)
        obj.TENFILE = Path.GetFileName(Me.txtFileName.Text.ToString)
        obj.GHICHU = Me.txtGhichu.Text.Trim()
        obj.NOIDUNG = ChuyenFileSangMangByte(Path.GetFullPath(Me.txtFileName.Text.ToString)) ''nội dung mới

        If tblTemp.Rows(0).Item("DACO") = "1" Then
            If (MessageBox.Show(("Đã có dữ liệu tổng hợp quỹ hoạt động công đoàn " & Me.dtpNam.Text & ", bạn muốn cập nhật file excel không?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                GoTo Sua
            Else
                GoTo Thoat
            End If
        Else
            If Me.b.InsertInfo_Quy(obj) Then
                MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo Load
            Else
                MessageBox.Show("Thêm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GoTo Thoat
            End If
        End If
Sua:
  
        If Me.b.UpdateInfo_Quy(obj) Then
            MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            GoTo Load
        Else
            MessageBox.Show("Cập nhật thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo Thoat
        End If
Load:
        LoadGrid_NhapFileExcel()
        LoadGridView_NhapFileExcel()
Thoat:
    End Sub
    Private Sub btnLuuExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLuuExcel.Activate
        Me.b = New clsBBCHDCongDoan
        Dim obj As New objBCHDCongDoan
        Dim tblTemp As DataTable
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Me.txtFileName.Text.Trim() = "" Then
            MessageBox.Show("Vui lòng chọn file excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            If Me.radBCCongDoan.Checked Then
                LuuDuLieu_BCCongDoan()
            End If

            If Me.radBCQuyCD.Checked Then
                LuuDuLieu_QuyCongDoan()
            End If
        End If

    End Sub
    Private Sub LoadGrid_NhapFileExcel()
        Dim obj As New objBCHDCongDoan
        Me.b = New clsBBCHDCongDoan
        If Me.radBCCongDoan.Checked Then
            obj.CHONBANG = 2
            obj.THANGNAM = Me.dtpThangNam.Text
        End If

        If Me.radBCQuyCD.Checked Then
            obj.CHONBANG = 5
            obj.NAM = Me.dtpNam.Text
        End If

       

        Me.dgrBC.DataSource = Me.b.Load(obj)
    End Sub
    Private Sub LoadGridView_NhapFileExcel()
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)

        With Me.dgrBC.DisplayLayout.Bands(0)
            band.Groups.Clear()
            'Sort
            Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.SortSingle
            'Filter


            Select Case Me.UltraTabControl1.SelectedTab.Index
                Case 0
                    If Me.radBCCongDoan.Checked Then
                        .Columns("HDCD_THANGNAM").Header.Caption = "Tháng năm"
                        .Columns("HDCD_TENFILE").Header.Caption = "Tên File"
                        .Columns("HDCD_GHICHU").Header.Caption = "Ghi Chú"
                        .Columns("HDCD_NGAYLAP").Header.Caption = "Ngày Lập"
                        .Columns("HDCD_NOIDUNG").Hidden = True
                        .Columns("HDCD_NOIDUNG").ExcludeFromColumnChooser = ExcludeFromColumnChooser.True
                    End If

                    If Me.radBCQuyCD.Checked Then
                        .Columns("NQCD_NAMBATDAU").Header.Caption = "Năm bắt đầu"
                        .Columns("NQCD_NAMKETTHUC").Header.Caption = "Năm kết thúc"
                        .Columns("NQCD_TENFILE").Header.Caption = "Tên File"
                        .Columns("NQCD_GHICHU").Header.Caption = "Ghi Chú"
                        .Columns("NQCD_NGAYLAP").Header.Caption = "Ngày Lập"
                        .Columns("NQCD_NOIDUNG").Hidden = True
                        .Columns("NQCD_NOIDUNG").ExcludeFromColumnChooser = ExcludeFromColumnChooser.True

                    End If
                Case 1
                    If Me.radTuThang.Checked Then
                        .Columns("HDCD_THANGNAM").Header.Caption = "Tháng năm"
                        .Columns("HDCD_TENFILE").Header.Caption = "Tên File"
                        .Columns("HDCD_GHICHU").Header.Caption = "Ghi Chú"
                        .Columns("HDCD_NGAYLAP").Header.Caption = "Ngày Lập"
                        .Columns("HDCD_NOIDUNG").Hidden = True
                        .Columns("HDCD_NOIDUNG").ExcludeFromColumnChooser = ExcludeFromColumnChooser.True
                    End If

                    If Me.radTuNam.Checked Then
                        .Columns("NQCD_NAMBATDAU").Header.Caption = "Năm bắt đầu"
                        .Columns("NQCD_NAMKETTHUC").Header.Caption = "Năm kết thúc"
                        .Columns("NQCD_TENFILE").Header.Caption = "Tên File"
                        .Columns("NQCD_GHICHU").Header.Caption = "Ghi Chú"
                        .Columns("NQCD_NGAYLAP").Header.Caption = "Ngày Lập"
                        .Columns("NQCD_NOIDUNG").Hidden = True
                        .Columns("NQCD_NOIDUNG").ExcludeFromColumnChooser = ExcludeFromColumnChooser.True
                    End If

            End Select



            For i As Integer = 0 To Me.dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
                .Columns(i).CellActivation = Activation.NoEdit
                .Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                .Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                .Columns(i).Header.Appearance.FontData.Bold = DefaultableBoolean.False
            Next
            Me.dgrBC.DisplayLayout.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll
            Me.dgrBC.DisplayLayout.Override.FilterUIType = FilterUIType.FilterRow
            Me.dgrBC.DisplayLayout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
            Me.dgrBC.DisplayLayout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
            Me.dgrBC.DisplayLayout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
            Me.dgrBC.DisplayLayout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
            Me.dgrBC.DisplayLayout.Override.FilterRowAppearance.BackColor = Color.LightYellow
            'e.Layout.Override.FilterRowPrompt = "Nhấn chuột vào đây để lọc dữ liệu..."
            Me.dgrBC.DisplayLayout.Override.FilterRowPromptAppearance.BackColorAlpha = Alpha.Opaque
            Me.dgrBC.DisplayLayout.Override.SpecialRowSeparator = SpecialRowSeparator.FilterRow
            Me.dgrBC.DisplayLayout.Override.SpecialRowSeparatorAppearance.BackColor = Color.FromArgb(233, 242, 199)
            Me.dgrBC.DisplayLayout.Override.RowSelectors = DefaultableBoolean.True
            Me.dgrBC.DisplayLayout.Override.RowSelectorHeaderStyle = RowSelectorHeaderStyle.ColumnChooserButton
            Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
            Me.dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            'Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
            Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
            Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed
            band.ColHeaderLines = 2
            ' Tổng 
            Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(1)
            band.Layout.Bands(0).Summaries.Clear()
            Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
            summary.Appearance.TextHAlign = HAlign.Left
            band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
            band = Nothing

        End With
    End Sub
    Private Sub btnXuatExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXuatExcel.Activate
        Dim myWorkbook As New Excel.Workbook
        Dim myWorksheet As Excel.Worksheet
        SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Try

                myWorksheet = myWorkbook.Worksheets.Add("Sheet1")
                Dim sheet As Excel.Worksheet = myWorkbook.Worksheets("Sheet1")

                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Color = Color.Black
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(0).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
                myWorksheet.Rows(0).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(0).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Height = 200
                myWorksheet.Rows(0).Height = 300
                UltraGridExcelExporter1.Export(Me.dgrBC, myWorksheet, 3, 0)
                myWorkbook.Save(SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Xuất excel lỗi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub OpenFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        If e.Cancel Then
            bChonCancel = True
            Me.txtFileName.Clear()
        End If
    End Sub
    Private Sub dgrBC_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgrBC.Click
        Me.b = New clsBBCHDCongDoan
        Dim obj As New objBCHDCongDoan
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow

        Select Case Me.UltraTabControl1.SelectedTab.Index
            Case 0
                If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
                    If Me.radBCCongDoan.Checked Then
                        Me.txtFileName.Text = activeRow.Cells.Item("HDCD_TENFILE").Value.ToString
                        'Me.txtNgaylap.Text = activeRow.Cells.Item("HDCD_NGAYLAP").Value.ToString
                        Me.txtGhichu.Text = activeRow.Cells.Item("HDCD_GHICHU").Value.ToString
                    End If

                    If Me.radBCQuyCD.Checked Then
                        Me.txtFileName.Text = activeRow.Cells.Item("NQCD_TENFILE").Value.ToString
                        'Me.txtNgaylap.Text = activeRow.Cells.Item("NQCD_NGAYLAP").Value.ToString
                        Me.txtGhichu.Text = activeRow.Cells.Item("NQCD_GHICHU").Value.ToString
                    End If
                End If
            Case 1
        End Select

    End Sub
    Private Sub dgrBC_DoubleClickCell(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles dgrBC.DoubleClickCell
        Select Case Me.UltraTabControl1.SelectedTab.Index
            Case 0
            Case 1
                Dim key, schuoitb As String
                Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
                Me.b = New clsBBCHDCongDoan
                Dim obj As New objBCHDCongDoan
                If Me.radTuThang.Checked Then
                    key = "HDCD_TENFILE"
                    obj.THANGNAM = activeRow.Cells.Item("HDCD_THANGNAM").Value.ToString
                    bChonBCHDCD = True
                    schuoitb = "hoạt động công đoàn"
                End If
                If Me.radTuNam.Checked Then
                    key = "NQCD_TENFILE"
                    obj.NAM = activeRow.Cells.Item("NQCD_NAMKETTHUC").Value.ToString
                    schuoitb = "quỹ công đoàn"
                    bChonBCHDCD = False
                End If
                If (Me.dgrBC.ActiveCell.Column.Key.ToString = key) Then
                    If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
                        If (activeRow.Cells.Item(key).Value.ToString <> "") Then
                            If (MessageBox.Show(("Bạn có muốn mở file: " & activeRow.Cells.Item(key).Value.ToString & " không?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                                obj.TENFILE = activeRow.Cells.Item(key).Value.ToString
                                Me.b.DocFile(obj)
                            End If
                        Else
                            MessageBox.Show("Chưa có file " & schuoitb & " !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        End If
                    End If
                End If
        End Select
    End Sub
    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles UltraTabControl1.SelectedTabChanged
        Me.dgrBC.DataSource = Nothing
        Select Case Me.UltraTabControl1.SelectedTab.Index
            Case 0
                Me.btnLuuExcel.Visible = True
            Case 1
                Me.btnLuuExcel.Visible = False
        End Select
    End Sub

    Private Sub radBCCongDoan_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radBCCongDoan.CheckedChanged
        If Me.radBCCongDoan.Checked Then
            Me.radBCQuyCD.Checked = False
        End If
        Me.dtpThangNam.Enabled = Me.radBCCongDoan.Checked
    End Sub
    Private Sub radBCQuyCD_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radBCQuyCD.CheckedChanged
        If Me.radBCQuyCD.Checked Then
            Me.radBCCongDoan.Checked = False
        End If
        Me.dtpNam.Enabled = Me.radBCQuyCD.Checked
    End Sub

    Private Sub radTuThang_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radTuThang.CheckedChanged
        If Me.radTuThang.Checked Then
            radTuNam.Checked = False
        End If
        Me.dtpTNambd.Enabled = Me.radTuThang.Checked
        Me.dtpTNamkt.Enabled = Me.dtpTNambd.Enabled

    End Sub
    Private Sub radTuNam_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radTuNam.CheckedChanged
        If Me.radTuNam.Checked Then
            Me.radTuThang.Checked = False
        End If
        Me.dtpNambd.Enabled = Me.radTuNam.Checked
        Me.dtpNamkt.Enabled = Me.dtpNambd.Enabled
    End Sub

    Private Sub dtpThangNam_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpThangNam.ValueChanged
        Me.txtFileName.Clear()
        Me.txtGhichu.Clear()
        'Me.txtNgaylap.Clear()
    End Sub

    Private Sub dtpNam_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpNam.ValueChanged
        Me.txtFileName.Clear()
        Me.txtGhichu.Clear()
        'Me.txtNgaylap.Clear()
    End Sub
End Class