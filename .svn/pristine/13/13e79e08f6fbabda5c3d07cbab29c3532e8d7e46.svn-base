Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win

Public Class frmLocDanhSachBanChapHanh
    Dim k As Integer
    Dim tonTai As Boolean = False
    Dim columnsName As String = ""
    Dim clsB As New clsBLocDanhSachBanChapHanh
    Dim obj As New clsObjLocDanhSachBanChapHanh
    Private Sub LoadData()
        Dim table As DataTable
        obj.TuNgay = dtpTuNgay.Text.ToString
        obj.DenNgay = dtpDenngay.Text.ToString
        obj.ChonBang = 1
        obj.TenProc = "CD_LOCDANHSACHBANCHAPHANHTHEOTUNGNHIEMKY"
        table = clsB.LoaData(obj)
        k = table.Columns.Count
        Dim l As Integer
        For l = 0 To table.Columns.Count - 1
            columnsName += table.Columns(l).ColumnName & ","
        Next
        dgrBC.DataSource = table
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
        'dgrBC.DisplayLayout.AutoFitStyle = Infragistics.Win.UltraWinGrid.AutoFitStyle.ResizeAllColumns
        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(0)
        band.Layout.Bands(0).Summaries.Clear()
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Left
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band = Nothing
        Dim bien As String = "編號,	姓名,单,位,工号,民族,男,女,生日,府上,党员,公司职务,	工团职务,工團任用日,学问,专门,政治,	进厂日,加入團員日,电话号,备注"

        Dim tieuDeHoa() As String = Split(bien, ",")
        Dim tieudeviet() As String = Split(columnsName, ",")
        'Thêm tiêu đề một cột hặc nhiều cột 
        Dim group As UltraGridGroup
        For j = 0 To k - 1
            If tonTai = False Then
                group = Me.dgrBC.DisplayLayout.Bands(0).Groups.Add(tieuDeHoa(j))
                Me.dgrBC.DisplayLayout.Bands(0).Columns(tieudeviet(j)).Group = group
                If j = k - 1 Then
                    tonTai = True
                End If
            End If
        Next
    End Sub

    Private Sub btnLayDuLieu_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLayDuLieu.Activate
        LoadData()
        LoadGridView()
    End Sub
    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Export excel success", "Export excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class