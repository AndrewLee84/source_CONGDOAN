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
Imports System.Linq
Imports System.Linq.Expressions
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.Globalization
Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices
Public Class frmKhenThuongDoanVien
    Public bLoad As Boolean = False
    Dim pathFile As String = ""
    Dim b As clsBKhenThuongDoanVien
    Public dtExcel As New DataTable()
    Public bChonCancel As Boolean = False
    Private Sub btnXem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXem.Activate
        LoadGrid()
        LoadGridViewKhenThuong()
    End Sub
    Private Sub LoadGrid()
        Dim obj As New objKhenThuongDoanVien
        Me.b = New clsBKhenThuongDoanVien
        obj.CHONBANG = 2
        obj.NAMBD = Me.dtpNambd.Text
        obj.NAMKT = Me.dtpNamkt.Text

        Me.dgrBC.DataSource = Me.b.Load(obj)
    End Sub
    Private Sub frmKhenThuongDoanVien_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.cboTenSheet.Clear()
        Me.dtExcel.Clear()
        Me.txtFileName.Clear()
        'Me.cboTenSheet.Enabled = False
        Me.txtFileName.Enabled = False
        Me.btnLuuExcel.Visible = False
        Me.btnXem.Visible = True
        bLoad = True

    End Sub
    Private Sub LoadGridViewKhenThuong()
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)

        With Me.dgrBC.DisplayLayout.Bands(0)
            band.Groups.Clear()
            'Sort
            Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.SortSingle
            'Filter
            Me.dgrBC.DisplayLayout.Bands(0).RowLayoutStyle = RowLayoutStyle.GroupLayout
            If dgrBC.DisplayLayout.Bands(0).Columns.Count > 0 Then
                .Columns("STT").Header.Caption = "STT"
                .Columns("NV_Ten").Header.Caption = "Họ và tên"

                .Columns("DV_MA").Header.Caption = "Đơn vị"
                .Columns("NV_Ma").Header.Caption = "Số thẻ"

                .Columns("CD_SOQD").Header.Caption = "Số QĐ"
                .Columns("DT_Ten").Header.Caption = "Dân tộc"

                .Columns("NAM").Header.Caption = "Nam"
                .Columns("NU").Header.Caption = "Nữ"
                .Columns("NV_Ngaysinh").Header.Caption = "Ngày sinh"

                .Columns("CVU_Ten").Header.Caption = "Chức vụ Cty"
                .Columns("CD_CHUCVUDOAN").Header.Caption = "Chức vụ CĐ"

                .Columns("NV_Ngayvao").Header.Caption = "Ngày vào Cty"
                .Columns("CD_NGAYVAODOAN").Header.Caption = "Ngày vào CĐ"

                Dim grSTT As UltraGridGroup = band.Groups.Add("编号")
                Dim grNV_Ten As UltraGridGroup = band.Groups.Add("姓名")
                Dim grDV_MA As UltraGridGroup = band.Groups.Add("单位")
                Dim grNV_Ma As UltraGridGroup = band.Groups.Add("工号")

                Dim grCD_SOQD As UltraGridGroup = band.Groups.Add("决定号")
                Dim grDT_Ten As UltraGridGroup = band.Groups.Add("民族")
                Dim grCVU_CTy As UltraGridGroup = band.Groups.Add("公司职务")

                Dim grNAM As UltraGridGroup = band.Groups.Add("男")
                Dim grNU As UltraGridGroup = band.Groups.Add("女")

                Dim grNV_Ngaysinh As UltraGridGroup = band.Groups.Add("生日")
                Dim grCD_NGAYVAODOAN As UltraGridGroup = band.Groups.Add("加入團員日")
                Dim grCD_NGAYVAOCTY As UltraGridGroup = band.Groups.Add("进厂日")
                Dim grCVU_CDoan As UltraGridGroup = band.Groups.Add("工团职务")

                band.Columns("STT").RowLayoutColumnInfo.ParentGroup = grSTT
                band.Columns("NV_Ten").RowLayoutColumnInfo.ParentGroup = grNV_Ten
                band.Columns("DV_MA").RowLayoutColumnInfo.ParentGroup = grDV_MA
                band.Columns("NV_Ma").RowLayoutColumnInfo.ParentGroup = grNV_Ma
                band.Columns("CD_SOQD").RowLayoutColumnInfo.ParentGroup = grCD_SOQD
                band.Columns("DT_Ten").RowLayoutColumnInfo.ParentGroup = grDT_Ten
                band.Columns("CVU_Ten").RowLayoutColumnInfo.ParentGroup = grCVU_CTy
                band.Columns("NAM").RowLayoutColumnInfo.ParentGroup = grNAM
                band.Columns("NU").RowLayoutColumnInfo.ParentGroup = grNU
                band.Columns("NV_Ngaysinh").RowLayoutColumnInfo.ParentGroup = grNV_Ngaysinh
                band.Columns("CD_NGAYVAODOAN").RowLayoutColumnInfo.ParentGroup = grCD_NGAYVAODOAN
                band.Columns("NV_Ngayvao").RowLayoutColumnInfo.ParentGroup = grCD_NGAYVAOCTY
                band.Columns("CD_CHUCVUDOAN").RowLayoutColumnInfo.ParentGroup = grCVU_CDoan

                For i As Integer = 0 To Me.dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
                    .Columns(i).CellActivation = Activation.NoEdit
                    .Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                    .Columns(i).Header.Appearance.FontData.Bold = DefaultableBoolean.False
                    ''header dòng đầu cho những cột động : năm bắt đầu đến năm kết thúc
                    If .Columns(i).Key.ToString().Substring(0, 1) = "_" Then
                        Dim sKey As String = .Columns(i).Key.ToString()
                        .Columns(i).Header.Caption = "Danh Hiệu" & Chr(10) & sKey.Substring(1, Len(sKey) - 1)
                        band.Groups.Add(band.Columns(i).Key.ToString().Substring(1, Len(band.Columns(i).Key.ToString()) - 1) & "年称号")
                        band.Columns(i).RowLayoutColumnInfo.ParentGroup = band.Groups(i)
                    End If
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


            End If
        End With
    End Sub
    Private Sub LoadGridView_NhapExcel()
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
        With Me.dgrBC.DisplayLayout.Bands(0)
            For i As Integer = 0 To Me.dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
                .Columns(i).CellActivation = Activation.NoEdit
                .Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                .Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                .Columns(i).Header.Appearance.FontData.Bold = DefaultableBoolean.False
            Next
            If dgrBC.DisplayLayout.Bands(0).Columns.Count > 0 Then
                .Columns("KT_NAM").Header.Caption = "Năm"
                .Columns("KT_MANV").Header.Caption = "Số thẻ"
                .Columns("Expr1001").Header.Caption = "Danh hiệu "
                .Columns("Expr1002").Header.Caption = "Ghi chú"
                .Columns("Expr1000").Hidden = True

                .Columns("KT_NAM").Header.VisiblePosition = 0
                .Columns("KT_MANV").Header.VisiblePosition = 1
                .Columns("Expr1001").Header.VisiblePosition = 2
                .Columns("Expr1002").Header.VisiblePosition = 3
            End If
          
            'Sort
            Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.SortSingle
            'Filter
            Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
            Me.dgrBC.DisplayLayout.Bands(0).RowLayoutStyle = RowLayoutStyle.GroupLayout
            band.Groups.Clear()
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
            Me.dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.None
            'Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
            Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
            Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed
            band.ColHeaderLines = 2
            ' Tổng 
            If dgrBC.DisplayLayout.Bands(0).Columns.Count > 0 Then
                Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns("KT_MANV")
                band.Layout.Bands(0).Summaries.Clear()
                Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
                summary.Appearance.TextHAlign = HAlign.Left
                band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
                band = Nothing
            End If
           
        End With
    End Sub
    Private Sub btnPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPath.Click
        'cboTenSheet.Clear()
        Me.txtFileName.Text = ""
        Me.OpenFileDialog1.Filter() = "Excell Files(*.xlsx)|*.xlsx|All Files(*.*)|*.*"
        If (DialogResult.Cancel = Me.OpenFileDialog1.ShowDialog) Then
            Me.bChonCancel = True
        Else
            Me.bChonCancel = False
            'Me.cboTenSheet.Enabled = True
            pathFile = Me.OpenFileDialog1.FileName
            Me.txtFileName.Text = pathFile
            Dim obj As New objKhenThuongDoanVien
            dtExcel.Clear()
            ''tự bỏ trùng theo khoá chính,chỉ load từ file excel năm = năm chọn từ datetimepicker
            Using conn As New System.Data.OleDb.OleDbConnection("provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + Me.pathFile + "';Extended Properties='Excel 12.0;HDR=YES'")
                Dim da As New OleDbDataAdapter("select MAX(KT_MANV), MAX(KT_DANHHIEU), MAX(KT_GHICHU),KT_NAM  ,KT_MANV  from [Sheet1$] WHERE KT_MANV <>'' and KT_NAM = " + Me.dtpNam.Text + " GROUP BY  KT_MANV,KT_NAM", conn)
                Try
                    da.Fill(dtExcel)
                    conn.Close()
                Catch ex As Exception
                    MessageBox.Show("File không chứa cột dữ liệu phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ProjectData.SetProjectError(ex)
                    ProjectData.ClearProjectError()
                    Exit Sub
                End Try
            End Using

            If dtExcel Is Nothing Then
                MessageBox.Show("File không chứa dữ liệu yêu cầu hoặc không đúng định dạng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else
                Me.dgrBC.DataSource = dtExcel
                LoadGridView_NhapExcel()
                ' dtExcel.Clear()
                'Me.cboTenSheet.Clear()
                'Me.txtFileName.Clear()
            End If
            ' GetExcelSheetNames(pathFile)
        End If
    End Sub
    Private Sub btnLuuExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLuuExcel.Activate
        Dim obj As New objKhenThuongDoanVien
        Me.b = New clsBKhenThuongDoanVien
        Dim clsD As New clsDKhenThuongDoanVien
        Dim tblTam As DataTable

        If Me.txtFileName.Text = "" Then
            MessageBox.Show("Chưa chọn đường dẫn file excel, hoặc file không chứa dữ liệu phù hợp!", "Thông báo")
        Else
            obj.CHONBANG = 1
            obj.NAM = Me.dtpNam.Text
            tblTam = Me.b.Load(obj)

            If tblTam.Rows(0).Item("DACO") = "1" Then
                If (MessageBox.Show(("Đã có dữ liệu khen thưởng năm " & Me.dtpNam.Text & ", xoá dữ liệu cũ và nhập lại?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                    ''xoá nếu có dữ liệu cũ

                    Me.b.DeleteInfo(obj)
                    ''duyệt insert không loop, tải dl mau: 3s khoảng 18k dòng
                    GoTo LuuDL
                Else
                    GoTo Thoat
                End If
            Else
                If (MessageBox.Show(("Bạn muốn lưu dữ liệu từ file excel này ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                    GoTo LuuDL
                Else
                    GoTo Thoat
                End If
            End If
LuuDL:
            Dim constring As String = clsD.getConnectionStringDB()
            Try
                Using dbConnection As New SqlConnection(constring)
                    dbConnection.Open()
                    Using s As SqlBulkCopy = New SqlBulkCopy(dbConnection)
                        s.DestinationTableName = "CD_KHENTHUONGDOANVIEN"
                        'For Each col As DataColumn In dtExcelLoc.Columns
                        '    s.ColumnMappings.Add(col.ToString(), col.ToString())
                        'Next
                        ''map cột cố định; trường hợp bảng với cột giống nhau hết thì dùng vòng lặp ở trên

                        s.ColumnMappings.Add("KT_MANV", "KT_MANV")
                        s.ColumnMappings.Add("KT_NAM", "KT_NAM")
                        s.ColumnMappings.Add("Expr1001", "KT_DANHHIEU") ''do lấy max để bỏ trùng
                        s.ColumnMappings.Add("Expr1002", "KT_GHICHU")   ''do lấy max để bỏ trùng
                        ''ko lưu những dòng ko có năm; ko có năm là sai định dạng (ví dụ như kiểu chuỗi)
                        s.WriteToServer(dtExcel.Select("KT_NAM > 0 "))
                    End Using
                    dbConnection.Close()
                End Using
                MessageBox.Show("Đã insert dữ liệu xong.")
            Catch ex As Exception
                ProjectData.SetProjectError(ex)
                Dim exception As Exception = ex
                MessageBox.Show(exception.Message, "Th" & ChrW(244) & "ng b" & ChrW(225) & "o")
                ProjectData.ClearProjectError()
            End Try
            LoadGridView_NhapExcel()
Thoat:
        End If

    End Sub
    'Private Sub GetExcelSheetNames(ByVal fileName As String)

    '    Dim strconn As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & fileName & ";Extended Properties=""Excel 12.0 Xml;HDR=YES"";"
    '    Dim conn As New OleDbConnection(strconn)

    '    conn.Open()

    '    Dim dtSheets As DataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
    '    Dim listSheet As New List(Of String)
    '    Dim drSheet As DataRow

    '    For Each drSheet In dtSheets.Rows
    '        listSheet.Add(drSheet("TABLE_NAME").ToString())
    '    Next

    '    '//show sheetname in textbox where multiline is true
    '    For Each sheet As String In listSheet
    '        Me.cboTenSheet.Items.Add(sheet)
    '    Next

    '    conn.Close()

    'End Sub

    

    Private Sub btnXuatExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXuatExcel.Activate
        If Me.dgrBC.DataSource Is Nothing Then
        Else
            Dim e_obj As New System.ComponentModel.CancelEventArgs
            If e_obj.Cancel Then
                bChonCancel = True
            Else
                Dim clExpExcel As New ExportExcel
                clExpExcel.ExportExcel_Infragistic(Me.dgrBC, "9- QUẢN LÝ KHEN THƯỞNG ĐOÀN VIÊN", "團員獎金管理", Me.SaveFileDialog1, Me.UltraGridExcelExporter1)
            End If
        End If
       
    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles UltraTabControl1.SelectedTabChanged
        Me.dgrBC.DataSource = Nothing
        Select Case Me.UltraTabControl1.SelectedTab.Index
            Case 0
                Me.btnLuuExcel.Visible = False
                Me.btnXem.Visible = True
            Case 1
                Me.btnLuuExcel.Visible = True
                Me.btnXem.Visible = False
        End Select
    End Sub

    Private Sub OpenFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        If e.Cancel Then
            bChonCancel = True
        End If
    End Sub

    
End Class