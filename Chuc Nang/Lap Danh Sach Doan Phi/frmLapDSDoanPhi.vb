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
Imports Infragistics.Excel
Imports System.IO
Imports Infragistics.Documents
Imports Infragistics.Documents.Excel

Public Class frmLapDSDoanPhi
    Public tblTemp As DataTable
    Public Shared modForm As Integer ''lưu trữ trạng thái thêm,thêm nhóm:0, sửa:1;sửa nhóm: 2
    Public Shared modTienDP, modTienTKhac As Double
    Public bLoad As Boolean = False
     Public tblLoad As New DataTable()
     Private Sub frmLapDSDoanPhi_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.btnCapNhat.Enabled = False
        bLoad = True
        tblLoad.Clear()
         tblLoad.Columns.Add("STT", GetType(Integer))
        tblLoad.Columns.Add("NV_MA", GetType(String))
 
    End Sub
    Friend WithEvents b As clsBLapDSDoanPhi
    Public tblTableGoc As DataTable

    Private Sub LoadGrid()
        Me.b = New clsBLapDSDoanPhi
        Dim obj As New objLapDSDoanPhi
        tblLoad.Clear()
        obj.CHONBANG = 1
        obj.THANGNAM = Me.dtpThangNam.Text
        tblTableGoc = Me.b.Load(obj)
        Me.dgrBC.DataSource = tblTableGoc
        Me.btnCapNhat.Enabled = (Me.dgrBC.Rows.Count > 0)
        Me.btnExcel.Enabled = (Me.dgrBC.Rows.Count > 0)
    End Sub
    Private Sub LoadGridView()
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
        With Me.dgrBC.DisplayLayout.Bands(0)
            For i As Integer = 0 To Me.dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
                .Columns(i).CellActivation = Activation.NoEdit
                .Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                .Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                .Columns(i).Header.Appearance.FontData.Bold = DefaultableBoolean.False
            Next

            If dgrBC.DisplayLayout.Bands(0).Columns.Count > 0 Then
                .Columns("STT").Header.Caption = "STT"
                .Columns("CHK").Header.Caption = ""
                .Columns("EDIT").Header.Caption = ""
                .Columns("EDIT").CellAppearance.Image = 16
                .Columns("CHK").CellActivation = Activation.AllowEdit

                .Columns("NV_Ten").Header.Caption = "Họ và tên"

                .Columns("DV_MA").Header.Caption = "Đơn vị"
                .Columns("NV_Ma").Header.Caption = "Số thẻ"
                .Columns("CD_SOQD").Header.Caption = "Số QĐ"
                .Columns("DT_Ten").Header.Caption = "Dân tộc "
                .Columns("NAM").Header.Caption = "Nam"
                .Columns("NU").Header.Caption = "Nữ"
                .Columns("NV_Ngaysinh").Header.Caption = "Ngày sinh"
                .Columns("CD_NGAYVAODOAN").Header.Caption = "Ngày vào CĐ"
                .Columns("DP_TIEN").Header.Caption = "Tiền đoàn phí"
                .Columns("DP_THUKHAC").Header.Caption = "Thu khác"
                .Columns("KYNOP").Header.Caption = "Ký nộp"
                .Columns("DP_GHICHU").Header.Caption = "Ghi chú"
            End If



            .Columns("NV_Ten").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Left
            .Columns("DV_MA").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Left
            .Columns("DT_Ten").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Left
            .Columns("DP_GHICHU").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Left
            'Sort
            Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.SortSingle
            'Filter
            Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)


            Me.dgrBC.DisplayLayout.Bands(0).RowLayoutStyle = RowLayoutStyle.GroupLayout
            band.Groups.Clear()

            Me.dgrBC.DisplayLayout.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll

            Dim grSTT As UltraGridGroup = band.Groups.Add("编号")
            Dim grCHK As UltraGridGroup = band.Groups.Add("GR1", "")
            Dim grEDIT As UltraGridGroup = band.Groups.Add("GR2", "")

            Dim grNV_Ten As UltraGridGroup = band.Groups.Add("姓名")
            Dim grDV_MA As UltraGridGroup = band.Groups.Add("单位")

            Dim grNV_Ma As UltraGridGroup = band.Groups.Add("工号")
            Dim grCD_SOQD As UltraGridGroup = band.Groups.Add("决定号")
            Dim grDT_Ten As UltraGridGroup = band.Groups.Add("民族")

            Dim grNAM As UltraGridGroup = band.Groups.Add("男")
            Dim grNU As UltraGridGroup = band.Groups.Add("女")

            Dim grNV_Ngaysinh As UltraGridGroup = band.Groups.Add("生日")
            Dim grCD_NGAYVAODOAN As UltraGridGroup = band.Groups.Add("加入團員日")

            Dim grDP_TIEN As UltraGridGroup = band.Groups.Add("团费")
            Dim grDP_THUKHAC As UltraGridGroup = band.Groups.Add("其它费")

            Dim grKYNOP As UltraGridGroup = band.Groups.Add("签名")
            Dim grDP_GHICHU As UltraGridGroup = band.Groups.Add("备注")



            band.Columns("STT").RowLayoutColumnInfo.ParentGroup = grSTT
            band.Columns("CHK").RowLayoutColumnInfo.ParentGroup = grCHK
            band.Columns("EDIT").RowLayoutColumnInfo.ParentGroup = grEDIT

            band.Columns("NV_Ten").RowLayoutColumnInfo.ParentGroup = grNV_Ten
            band.Columns("DV_MA").RowLayoutColumnInfo.ParentGroup = grDV_MA

            band.Columns("NV_Ma").RowLayoutColumnInfo.ParentGroup = grNV_Ma
            band.Columns("CD_SOQD").RowLayoutColumnInfo.ParentGroup = grCD_SOQD
            band.Columns("DT_Ten").RowLayoutColumnInfo.ParentGroup = grDT_Ten
            band.Columns("NAM").RowLayoutColumnInfo.ParentGroup = grNAM
            band.Columns("NU").RowLayoutColumnInfo.ParentGroup = grNU

            band.Columns("NV_Ngaysinh").RowLayoutColumnInfo.ParentGroup = grNV_Ngaysinh
            band.Columns("CD_NGAYVAODOAN").RowLayoutColumnInfo.ParentGroup = grCD_NGAYVAODOAN
            band.Columns("DP_TIEN").RowLayoutColumnInfo.ParentGroup = grDP_TIEN
            band.Columns("DP_THUKHAC").RowLayoutColumnInfo.ParentGroup = grDP_THUKHAC
            band.Columns("KYNOP").RowLayoutColumnInfo.ParentGroup = grKYNOP
            band.Columns("DP_GHICHU").RowLayoutColumnInfo.ParentGroup = grDP_GHICHU


            .Columns("STT").Header.VisiblePosition = 1
            .Columns("CHK").Header.VisiblePosition = 2
            .Columns("EDIT").Header.VisiblePosition = 3
            .Columns("NV_Ten").Header.VisiblePosition = 4
            .Columns("DV_MA").Header.VisiblePosition = 5
            .Columns("CD_SOQD").Header.VisiblePosition = 6
            .Columns("DT_Ten").Header.VisiblePosition = 7
            .Columns("NAM").Header.VisiblePosition = 8
            .Columns("NU").Header.VisiblePosition = 9

         
            .Columns("NV_Ngaysinh").Header.VisiblePosition = 10
            .Columns("CD_NGAYVAODOAN").Header.VisiblePosition = 11
            .Columns("DP_TIEN").Header.VisiblePosition = 12
            .Columns("DP_THUKHAC").Header.VisiblePosition = 13
            .Columns("KYNOP").Header.VisiblePosition = 14
            .Columns("DP_GHICHU").Header.VisiblePosition = 15
       


            .Columns("NV_Ma").Width = 100
            .Columns("NV_Ten").Width = 200
            .Columns("DV_MA").Width = 200
            .Columns("CD_SOQD").Width = 100
            .Columns("DT_Ten").Width = 100
            .Columns("NAM").Width = 100
            .Columns("NU").Width = 100
            .Columns("NV_Ngaysinh").Width = 100
            .Columns("CD_NGAYVAODOAN").Width = 100
            .Columns("DP_TIEN").Width = 150
            .Columns("DP_THUKHAC").Width = 150
            .Columns("KYNOP").Width = 150
            .Columns("DP_GHICHU").Width = 210
            .Columns("EDIT").Width = 45
            .Columns("CHK").Width = 45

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
            Me.dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.None
            'Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
            Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
            Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed
            band.ColHeaderLines = 2

            ' Tổng 

            Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns("NV_Ma")
            band.Layout.Bands(0).Summaries.Clear()
            Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
            summary.Appearance.TextHAlign = HAlign.Left

            band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed

            band = Nothing

        End With

    End Sub
    Private Sub btnLapDSDP_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLapDSDP.Activate
        ''NẾU CÓ LẬP RỒI THÌ TB
        Me.b = New clsBLapDSDoanPhi
        Dim obj As New objLapDSDoanPhi
        obj.CHONBANG = 2
        obj.THANGNAM = Me.dtpThangNam.Text
        'obj.NGUOITAO = MAIN.userclient ''không có cấp quyền
        tblTemp = Me.b.Load(obj)

        If tblTemp.Rows(0).Item("DACO") = "1" Then
            If (MessageBox.Show(("Đã lập danh sách đoàn phí tháng " & Me.dtpThangNam.Text & " , bạn có muốn tạo lại danh sách đoàn phí không?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                Me.b.DeleteInfo(obj)
                GoTo Lap
            Else
                GoTo Thoat
            End If
        Else
            If (MessageBox.Show(("Bạn muốn lập danh sách đoàn phí tháng " & Me.dtpThangNam.Text & " (ngày " & Now().Date.ToString("dd/MM/yyyy") & " ) không?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                GoTo Lap
            Else
                GoTo Thoat
            End If
        End If
Lap:
        Dim frmTienDP As New frmTienDoanPhi_ThuKhac
        frmTienDP.ShowDialog()
        modForm = 0
        obj.TIENDOANPHI = frmTienDP.tienDP
        obj.TIENKHAC = frmTienDP.tienThuKhac
        If Me.b.InsertInfo(obj) Then
            Me.b.UpdateInfo_TS(obj)
            MessageBox.Show("Đã lập danh sách đoàn phí thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadGrid()
            LoadGridView()
        Else
            MessageBox.Show("Lập danh sách đoàn phí thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

Thoat:
        Me.btnCapNhat.Enabled = True
    End Sub

    Private Sub btnXemDSDP_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXemDSDP.Activate
        LoadGrid()
        LoadGridView()
    End Sub

    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        Dim myWorkbook As New Excel.Workbook
        Dim myWorksheet As Excel.Worksheet
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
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

     
                Me.dgrBC.DisplayLayout.Bands(0).Groups("GR1").Hidden = True
                Me.dgrBC.DisplayLayout.Bands(0).Groups("GR2").Hidden = True

                myWorksheet.Rows(0).Cells(0).Value = "5-LẬP DANH SÁCH ĐOÀN PHÍ"
                myWorksheet.Rows(1).Cells(0).Value = "團員團費名單管理"

                Me.UltraGridExcelExporter1.Export(Me.dgrBC, myWorksheet, 3, 0)
                myWorkbook.Save(Me.SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Xuất excel lỗi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Me.dgrBC.DisplayLayout.Bands(0).Groups("GR1").Hidden = False
            Me.dgrBC.DisplayLayout.Bands(0).Groups("GR2").Hidden = False
        End If
    End Sub

    Private Sub btnCapNhat_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCapNhat.Activate
        Dim vt As Integer
        Dim obj As New objLapDSDoanPhi

        Dim frmTienDP As New frmTienDoanPhi_ThuKhac
        frmTienDP.nuTienDP.Enabled = True  'Mở texbox cho nhập đoàn phí ngoại lệ'
        frmTienDP.ShowDialog()
        modForm = 0

        If frmTienDP.flag Then
            obj.TIENDOANPHI = frmTienDP.tienDP
            obj.TIENKHAC = frmTienDP.tienThuKhac
            ''------------------
            dgrBC.ExitEditModeOnLeave = True
            dgrBC.PerformAction(UltraGridAction.ExitEditMode, True, True)
            dgrBC.UpdateData()

            For i As Integer = 0 To tblLoad.Rows.Count - 1
                vt = CInt(tblLoad.Rows(i).Item("STT").ToString()) - 1
                obj.SOTHE = tblLoad.Rows(i).Item("NV_MA").ToString()
                obj.THANGNAM = Me.dtpThangNam.Text

                Me.b.UpdateInfo(obj)
                tblTableGoc.Rows(vt).Item("DP_TIEN") = Me.b.UpdateInfo(obj).Rows(0).Item("DP_TIEN")
                tblTableGoc.Rows(vt).Item("DP_THUKHAC") = Me.b.UpdateInfo(obj).Rows(0).Item("DP_THUKHAC")
                tblTableGoc.AcceptChanges()
                Me.dgrBC.Rows(vt).Refresh(RefreshRow.ReloadData, True)
                ''trả giá trị check về cũ
                Me.dgrBC.Rows(vt).Cells("CHK").SetValue(False, False)
                dgrBC.PerformAction(UltraGridAction.CommitRow, True, True)
                dgrBC.Rows(0).Selected = True
            Next
        End If
        Me.tblLoad.Clear()
        dgrBC.DataSource = tblTableGoc
    End Sub
    Private Sub dgrBC_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dgrBC.AfterCellUpdate
        If bLoad Then
            Dim activeCell As UltraGridCell = Me.dgrBC.ActiveCell
            If Not activeCell Is Nothing And activeCell.IsDataCell Then
                dgrBC.PerformAction(UltraGridAction.CommitRow, True, True)
                Dim r As DataRow
                If activeCell.Row.Cells("CHK").Text.ToString() = "True" Then
                Else
                    If Not tblLoad Is Nothing OrElse tblLoad.Rows.Count > 0 Then
                        Dim dr As DataRow
                        Dim stt_ As String
                        stt_ = activeCell.Row.Cells("STT").Text.ToString()
                        For Each dr In tblLoad.Select()
                            If dr("STT").ToString.Equals(stt_) Then
                                tblLoad.Rows.Remove(dr)
                            End If
                        Next
                        tblLoad.AcceptChanges()
                    End If
                End If
            End If
        End If
    End Sub
    
    Private Sub dgrBC_CellChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dgrBC.CellChange
        If bLoad Then
            Dim activeCell As UltraGridCell = Me.dgrBC.ActiveCell
            If Not activeCell Is Nothing Then
                dgrBC.PerformAction(UltraGridAction.CommitRow, True, True)
                 Dim r As DataRow
                If activeCell.Row.Cells("CHK").Text.ToString() = "True" Then
                    r = tblLoad.NewRow
                    r("STT") = activeCell.Row.Cells("STT").Text.ToString()
                    r("NV_MA") = activeCell.Row.Cells("NV_Ma").Value.ToString()
                    tblLoad.Rows.Add(r)
                    tblLoad.AcceptChanges()
                Else
                End If
            End If
        End If
    End Sub
    Private Function getExcelFileName() As String
        Dim folder As New DirectoryInfo(Application.ExecutablePath)
        Dim filename As String

        For i As Integer = 0 To Integer.MaxValue
            filename = folder.Parent.FullName + "\Export" + i.ToString() + ".xls"
            If Not File.Exists(filename) Then
                Exit For
            End If
        Next i
        Return filename
    End Function

    Private Sub dtpThangNam_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpThangNam.ValueChanged
        If bLoad Then
            LoadGrid()
            LoadGridView()
        End If
    End Sub
End Class