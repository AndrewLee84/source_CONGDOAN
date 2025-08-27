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
Imports Infragistics.Win.UltraWinGrid.ExcelExport
Public Class ExportExcel
    Public Sub ExportExcel_Infragistic(ByVal gGrid As UltraGrid, ByVal sDongTieuDeViet As String, ByVal sDongTieuDeHoa As String, ByVal SaveFileDialog1 As System.Windows.Forms.SaveFileDialog, ByVal UltraGridExcelExporter1 As UltraGridExcelExporter)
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

                myWorksheet.Rows(0).Cells(0).Value = sDongTieuDeViet
                myWorksheet.Rows(1).Cells(0).Value = sDongTieuDeHoa

                UltraGridExcelExporter1.Export(gGrid, myWorksheet, 3, 0)
                myWorkbook.Save(SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Xuất excel lỗi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
        

    End Sub
End Class
