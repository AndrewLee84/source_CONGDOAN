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
Imports System.DBNull
Imports System.Drawing.Bitmap
Imports System.Configuration
Imports HRM_CONGDOAN.MAIN
Imports System.Data.SqlClient
Imports Infragistics.Excel
Imports Infragistics.Documents.Excel


Public Class frmHoTroTrungThu
    ''Người tạo: Gấm
    ''Ngày tạo: 18/12/2018
    Public obj As New objHoTroTrungThu
    Public TableHotroTrungThu As DataTable
    Dim sNgay As String
    Dim bgiulaitrangthai As Boolean = False
    Dim oldRow As Integer = 0
    ' biến giá trị từng dòng, nhóm, toàn bộ
    Dim nhom As Boolean = False
    Dim toanbo As Boolean = False
    Dim tsdong As Integer
    Dim tscheck As Integer = 0
    Dim soCheck, indexcheck, sttcheck As New ArrayList()
    ' Dim sttcheck As String
    Dim loadfirt As Boolean = False
    Dim bposition As Integer = 0
    Dim bloadluoi As Boolean = True
    Private Sub frmHoTroTrungThu_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        loadfirt = True
        Me.dtpNgay.Value = Now.Date
    End Sub
    Private Sub dgrBC_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles dgrBC.AfterSelectChange
        Me.ChonDong()
        HieuChinh()
    End Sub
    Private Sub dgrBC_AfterHeaderCheckStateChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterHeaderCheckStateChangedEventArgs) Handles dgrBC.AfterHeaderCheckStateChanged
        Dim currentCheckState As CheckState = e.Column.GetHeaderCheckedState(e.Rows)

    End Sub
    Private Sub dtpNgay_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpNgay.ValueChanged
        If loadfirt = True Then
            LoadDataGrid()
        End If

    End Sub
    Private Sub dgrBC_CellChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dgrBC.CellChange
        'capnhattrangthaicheck()
        Me.dgrBC.UpdateData()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If activeRow.Index >= 0 Then
            If dgrBC.Rows(activeRow.Index).Cells("CHON").Value = True Then
                tscheck = tscheck + 1
                If tscheck = tsdong Then
                    Me.chkToanBo.Checked = True
                    toanbo = True
                    nhom = False
                Else
                    toanbo = False
                    nhom = True
                End If
                Dim i As Integer
                'xử lý đưa lên mảng
                soCheck.Add(dgrBC.Rows(activeRow.Index).Cells("NV_Ma").Value.ToString)
                sttcheck.Add(dgrBC.Rows(activeRow.Index).Cells("QH_STT").Value.ToString)
                indexcheck.Add(activeRow.Index)
            Else
                tscheck = tscheck - 1
                toanbo = False
                nhom = True
                bgiulaitrangthai = True
                Me.chkToanBo.Checked = False
                'Xoá ra khỏi mảng
                Dim i As Integer
                Dim vitri As Integer
                vitri = indexcheck.IndexOf(activeRow.Index)
                indexcheck.RemoveAt(vitri)
                soCheck.RemoveAt(vitri)
                sttcheck.RemoveAt(vitri)
            End If
        End If
    End Sub
    Private Sub chkToanBo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkToanBo.CheckedChanged
        checkluoi()
    End Sub

    Private Sub btThem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btThem.Activate
        them()
    End Sub
    Private Sub btCapNhat_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btCapNhat.Activate
        sua()
    End Sub

    Private Sub btXoa_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btXoa.Activate
        xoa()
    End Sub

    Private Sub btRefresh_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btRefresh.Activate
        LoadDataGrid()
    End Sub
   Private Sub LoadDataGrid()
        Me.chkToanBo.Checked = False
        Me.dgrBC.DataSource = Nothing
        Me.b = New clsBQuanHeCongDoan
        Dim SqlParam As SqlParameter() = {New SqlParameter("@NGAY", SqlDbType.NVarChar, 50)}
        'obj.MANV = Me.txtMANV.Text
        sNgay = dtpNgay.Value.Year.ToString() + "/" + dtpNgay.Value.Month.ToString() + "/" + dtpNgay.Value.Day.ToString()
        SqlParam(0).Value = sNgay
        TableHotroTrungThu = Me.b.getTable_CoThamSo("SP_THONGKEHOTROTRUNGTHU", SqlParam)
        Me.NbTien.Value = 0
        If Me.TableHotroTrungThu.Rows.Count > 0 Then
            bloadluoi = True
            Me.dgrBC.DataSource = TableHotroTrungThu
            RefressActive()
            tsdong = TableHotroTrungThu.Rows.Count
            LoadGridview()
            trangthainut()
        Else
            TableHotroTrungThu.Clear()
            Me.dgrBC.DataSource = TableHotroTrungThu
            LoadGridview()
            trangthainut()
        End If
        bloadluoi = False
    End Sub
    Private Sub trangthainut()
        If Me.TableHotroTrungThu.Rows.Count > 0 Then
            Me.btThem.Enabled = True
            Me.btCapNhat.Enabled = True
            Me.btXoa.Enabled = True
            Me.btnExcel.Enabled = True
        Else
            Me.btThem.Enabled = False
            Me.btCapNhat.Enabled = False
            Me.btXoa.Enabled = False
            Me.btnExcel.Enabled = False
        End If
    End Sub
    Private Sub ChonDong()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Not activeRow Is Nothing Then
            If activeRow.Index <> -1 Then
                Me.dgrBC.Rows(activeRow.Index).Activated = True
                Me.dgrBC.Rows(activeRow.Index).Selected = True
                bposition = activeRow.Index
            End If
        End If
    End Sub
    Private Sub RefressActive()
        If bloadluoi = True Then
            If Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
        Else
            If Me.dtpNgay.Text = obj.NAM Then
                Me.dgrBC.Rows(bposition).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            ElseIf Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
        End If
    End Sub
   
    Public Sub HieuChinh()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            obj.MANV = activeRow.Cells.Item("NV_Ma").Value.ToString
            obj.MAQH = "CON"
            obj.STT = activeRow.Cells.Item("QH_STT").Value.ToString
            obj.NAM = Me.dtpNgay.Value.Year.ToString
            If activeRow.Cells.Item("TT_SOTIEN").Value.ToString <> "" Then
                Me.NbTien.Value = Double.Parse(activeRow.Cells.Item("TT_SOTIEN").Value.ToString)
            Else
                Me.NbTien.Value = 0
            End If

        End If
    End Sub
    Private Sub LoadGridview()
        Try
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            'dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
            ' Me.dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
            Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed

            With (dgrBC.DisplayLayout.Bands(0))
                If dgrBC.DisplayLayout.Bands(0).Columns.Exists("CHON") = False Then
                    Dim checkColumn As UltraGridColumn = .Columns.Add("CHON", "Chọn")
                    checkColumn.DataType = GetType(Boolean)
                    checkColumn.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.CheckBox
                    checkColumn.CellActivation = CellClickAction.Edit
                    checkColumn.Header.VisiblePosition = 0

                End If
                .Columns("CHON").CellClickAction = CellClickAction.Edit
                .Columns("CHON").CellActivation = Activation.AllowEdit
                .Columns("STT").Header.Caption = "STT"
                .Columns("NV_Ten").Header.Caption = "Họ và tên"
                .Columns("NV_Ma").Header.Caption = "Số thẻ"
                .Columns("DV_MA").Header.Caption = "Đơn vị"
                .Columns("CD_NGAYVAODOAN").Header.Caption = "Ngày vào CĐoàn"
                .Columns("QH_TENQH").Header.Caption = "Họ tên chồng/vợ"
                .Columns("QH_SOTHE").Header.Caption = "Số thẻ"
                .Columns("QH_TENQHCON").Header.Caption = "Tên con"
                .Columns("NAMSINH").Header.Caption = "Năm sinh"
                .Columns("THANGSINH").Header.Caption = "Tháng sinh"
                .Columns("TT_SOTIEN").Header.Caption = "Số tiền"
                .Columns("QH_STT").Header.Caption = " STTQH"
                .Columns("QH_STT").Hidden = True

                '.Columns(1).MinWidth = 200
                '.Columns(2).MinWidth = 70
                '.Columns(3).MinWidth = 150
                '.Columns(4).MinWidth = 200
                '.Columns(5).MinWidth = 150
                '.Columns(6).MinWidth = 200
                '.Columns(7).MinWidth = 200
                '.Columns(9).MinWidth = 100
                .Columns(10).MinWidth = 205
            End With
            Me.dgrBC.UpdateData()
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try
    End Sub
    Private Sub checkluoi()
        Me.dgrBC.UpdateData()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If (Me.chkToanBo.Checked = True) Then
            toanbo = True
            nhom = False
            'Me.btnThem.Enabled = False
            'Me.btnXoa.Enabled = False
            If tscheck = tsdong Then ' xử lý khi chktoanbo dc check khi check hết các dòng dưới lưới -> k cần thêm vào mảng do có mảng lúc sự kiện nhóm có 
            Else ' xử lý khi chktoanbo dc check khi click nút toàn bộ 
                'clear các biến mảng tránh trường hợp trùng nhóm
                tscheck = 0
                soCheck.Clear()
                sttcheck.Clear()
                indexcheck.Clear()
                Dim i As Integer = 0
                While i <= Me.dgrBC.Rows.Count - 1
                    dgrBC.Rows(i).Cells("CHON").Value = True
                    tscheck = tscheck + 1
                    soCheck.Add(dgrBC.Rows(i).Cells("NV_Ma").Value.ToString)
                    sttcheck.Add(dgrBC.Rows(i).Cells("QH_STT").Value.ToString)
                    indexcheck.Add(i)
                    i = i + 1
                End While
            End If

        Else
            'Me.btnThem.Enabled = True
            If bgiulaitrangthai = True Then ' giữ trang thái check lưới khi bỏ 1 vài dòng check luwosi
            Else ' click bỏ chọn nút toàn bộ
                'xoá các biến mảng
                tscheck = 0
                soCheck.Clear()
                sttcheck.Clear()
                indexcheck.Clear()
                Dim j As Integer = 0
                While j <= Me.dgrBC.Rows.Count - 1
                    dgrBC.Rows(j).Cells("CHON").Value = False
                    j = j + 1
                End While
                'tscheck = 0
            End If

        End If
        bgiulaitrangthai = False
    End Sub
    Private Sub capnhattrangthaicheck()
        '
        Me.dgrBC.UpdateData()
        Dim tsdongluoi As Integer = TableHotroTrungThu.Rows.Count
        Dim sodongcheck As Integer = 0
        Dim k As Integer = 0
        While k <= Me.dgrBC.Rows.Count - 1
            If dgrBC.Rows(k).Cells("CHON").Value = True Then
                sodongcheck = sodongcheck + 1

            End If
            k = k + 1
        End While
        Me.dgrBC.UpdateData()
        If tsdongluoi = sodongcheck Then
            Me.chkToanBo.Checked = True
            toanbo = True
            nhom = False
        Else
            toanbo = False
            nhom = True
            bgiulaitrangthai = True
            Me.chkToanBo.Checked = False
        End If
    End Sub
    Friend WithEvents b As clsBQuanHeCongDoan
    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub them()
        obj.MAQH = "CON"
        obj.NAM = Me.dtpNgay.Value.Year.ToString
        obj.SOTIEN = Double.Parse(Me.NbTien.Value.ToString)
        If nhom = False And toanbo = False Then ' từng dòng
            ' thêm 
            Dim listpari As New ArrayList(5)
            listpari.Add(New SqlParameter("@MANV", obj.MANV))
            listpari.Add(New SqlParameter("@MAQH", obj.MAQH))
            listpari.Add(New SqlParameter("@STT", obj.STT))
            listpari.Add(New SqlParameter("@NAM", obj.NAM))
            listpari.Add(New SqlParameter("@SOTIEN", obj.SOTIEN))
            If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_I", listpari) Then
                MessageBox.Show("Thao tác thêm thành công !")

                TableHotroTrungThu.Rows(bposition).Item("TT_SOTIEN") = obj.SOTIEN
                Me.dgrBC.DataSource = TableHotroTrungThu
                ' RefressActive()
                ' LoadDataGrid()
            End If
            listpari.Clear()

        ElseIf nhom = True Or toanbo = True Then 'nhóm hoặc toàn bộ 
            ' thêm 

            Dim i As Integer
            For i = 0 To indexcheck.Count - 1 'duyệt 1 lần 3 aray do độ dài aray giống nhau
                Dim listpari As New ArrayList(5)
                listpari.Add(New SqlParameter("@MANV", soCheck.Item(i)))
                listpari.Add(New SqlParameter("@MAQH", obj.MAQH))
                listpari.Add(New SqlParameter("@STT", sttcheck.Item(i)))
                listpari.Add(New SqlParameter("@NAM", obj.NAM))
                listpari.Add(New SqlParameter("@SOTIEN", obj.SOTIEN))
                If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_I", listpari) Then
                    TableHotroTrungThu.Rows(indexcheck.Item(i).ToString).Item("TT_SOTIEN") = obj.SOTIEN
                End If
                dgrBC.Rows(indexcheck.Item(i).ToString).Cells("CHON").Value = False
                listpari.Clear()
            Next
            Me.chkToanBo.Checked = False
            MessageBox.Show("Thao tác thêm thành công !")
            Me.dgrBC.DataSource = TableHotroTrungThu
            'LoadDataGrid()
            'xoá giá trị mảng 
            tscheck = 0
            indexcheck.Clear()
            soCheck.Clear()
            sttcheck.Clear()
        End If
        nhom = False
        toanbo = False
    End Sub
    Private Sub sua()
        obj.MAQH = "CON"
        obj.NAM = Me.dtpNgay.Value.Year.ToString
        obj.SOTIEN = Double.Parse(Me.NbTien.Value.ToString)
        If nhom = False And toanbo = False Then ' từng dòng
            ' sửa
            Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
            If activeRow.Cells.Item("TT_SOTIEN").Value.ToString <> "" Then
                Dim listparu As New ArrayList(5)
                listparu.Add(New SqlParameter("@MANV", obj.MANV))
                listparu.Add(New SqlParameter("@MAQH", obj.MAQH))
                listparu.Add(New SqlParameter("@STT", obj.STT))
                listparu.Add(New SqlParameter("@NAM", obj.NAM))
                listparu.Add(New SqlParameter("@SOTIEN", obj.SOTIEN))
                If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_U", listparu) Then
                    MessageBox.Show("Thao tác sửa thành công !")
                    TableHotroTrungThu.Rows(bposition).Item("TT_SOTIEN") = obj.SOTIEN
                    Me.dgrBC.DataSource = TableHotroTrungThu
                    RefressActive()
                    HieuChinh()
                    ' LoadDataGrid()
                    listparu.Clear()
                End If
            Else
                MessageBox.Show("Chưa có dữ liệu !")
            End If

           

        ElseIf nhom = True Or toanbo = True Then 'nhóm hoặc toàn bộ 
            Dim i As Integer
            For i = 0 To indexcheck.Count - 1 'duyệt 1 lần 3 aray do độ dài aray giống nhau
                Dim listparu As New ArrayList(5)
                listparu.Add(New SqlParameter("@MANV", soCheck.Item(i)))
                listparu.Add(New SqlParameter("@MAQH", obj.MAQH))
                listparu.Add(New SqlParameter("@STT", sttcheck.Item(i)))
                listparu.Add(New SqlParameter("@NAM", obj.NAM))
                listparu.Add(New SqlParameter("@SOTIEN", obj.SOTIEN))
                If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_U", listparu) Then
                    If TableHotroTrungThu.Rows(indexcheck.Item(i).ToString).Item("TT_SOTIEN").ToString <> "" Then
                        TableHotroTrungThu.Rows(indexcheck.Item(i).ToString).Item("TT_SOTIEN") = obj.SOTIEN
                    End If
                    dgrBC.Rows(indexcheck.Item(i).ToString).Cells("CHON").Value = False
                  
                End If
                listparu.Clear()
            Next
            Me.chkToanBo.Checked = False
            MessageBox.Show("Thao tác sửa thành công !")
            Me.dgrBC.DataSource = TableHotroTrungThu
            bposition = 0
            RefressActive()
            HieuChinh()
            'LoadDataGrid()
            'xoá giá trị mảng s
            tscheck = 0
            indexcheck.Clear()
            soCheck.Clear()
            sttcheck.Clear()
        End If
        nhom = False
        toanbo = False

    End Sub
    Private Sub xoa()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        obj.MAQH = "CON"
        obj.NAM = Me.dtpNgay.Value.Year.ToString
        If nhom = False And toanbo = False Then ' từng dòng
            If activeRow.Cells.Item("TT_SOTIEN").Value.ToString <> "" Then
                Dim listpard As New ArrayList(4)
                listpard.Add(New SqlParameter("@MANV", obj.MANV))
                listpard.Add(New SqlParameter("@MAQH", obj.MAQH))
                listpard.Add(New SqlParameter("@STT", obj.STT))
                listpard.Add(New SqlParameter("@NAM", obj.NAM))
                If (MessageBox.Show(("Bạn có muốn xóa trợ cấp trung thu " & activeRow.Cells.Item("QH_TENQHCON").Value.ToString & " con của nhân viên có số thẻ " & obj.MANV & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                    If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_D", listpard) Then
                        MessageBox.Show("Thao tác xoá thành công !")
                        TableHotroTrungThu.Rows(bposition).Item("TT_SOTIEN") = DBNull.Value
                        Me.dgrBC.DataSource = TableHotroTrungThu
                        Me.NbTien.Value = 0
                        'RefressActive()
                        'HieuChinh()
                    End If
                End If
                listpard.Clear()
            Else
                MessageBox.Show("Chưa có dữ liệu để xoá !")
            End If

        ElseIf nhom = True Or toanbo = True Then 'nhóm

            Dim i As Integer
            For i = 0 To indexcheck.Count - 1 'duyệt 1 lần 3 aray do độ dài aray giống nhau
                ' If activeRow.Cells.Item("TT_SOTIEN").Value.ToString <> "" Then
                Dim listpard As New ArrayList(4)
                listpard.Add(New SqlParameter("@MANV", soCheck.Item(i)))
                listpard.Add(New SqlParameter("@MAQH", obj.MAQH))
                listpard.Add(New SqlParameter("@STT", sttcheck.Item(i)))
                listpard.Add(New SqlParameter("@NAM", obj.NAM))
                If Me.b.GoiThuTuc("SP_CD_HOTROTRUNGTHU_D", listpard) Then
                    ' End If
                    TableHotroTrungThu.Rows(indexcheck.Item(i).ToString).Item("TT_SOTIEN") = DBNull.Value
                    dgrBC.Rows(indexcheck.Item(i).ToString).Cells("CHON").Value = False
                End If
            Next
            Me.chkToanBo.Checked = False
            MessageBox.Show("Thao tác xoá thành công !")
            Me.dgrBC.DataSource = TableHotroTrungThu
            bposition = 0
            RefressActive()
            HieuChinh()
            '  LoadDataGrid()
            tscheck = 0
            indexcheck.Clear()
            soCheck.Clear()
            sttcheck.Clear()
        End If
        nhom = False
        toanbo = False
    End Sub
    Private Sub xuatexcel()
        Dim sChuoiTieuDe As String = ""
        sChuoiTieuDe = "DANH SÁCH HỖ TRỢ TIỀN TRUNG THU CHO CON ĐOÀN VIÊN " & Me.dtpNgay.Text.ToString
        Me.SaveFileDialog1.Filter() = "Excel Files(*.xls)|*.xls"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            dgrBC.DisplayLayout.Bands(0).Columns("CHON").Hidden = True
            Dim myWorkbook As New Workbook
            Dim myWorksheet As Worksheet
            Try
                myWorksheet = myWorkbook.Worksheets.Add("DSHOTROTRUNGTHU")
                Dim sheet As Worksheet = myWorkbook.Worksheets("DSHOTROTRUNGTHU")
                myWorksheet.Rows(0).Cells(0).Value = "CÔNG ĐOÀN KCN"
                myWorksheet.Rows(1).Cells(0).Value = "CĐCS CTY TỶ XUÂN"
                myWorksheet.Rows(0).Cells(5).Value = "CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM"
                myWorksheet.Rows(1).Cells(5).Value = "Độc lập - Tự do - Hạnh phúc"
                myWorksheet.Rows(2).Cells(0).Value = sChuoiTieuDe
                'định dạng chuỗi tiêu đề

                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Color = Color.Black
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(2).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.Center
                myWorksheet.Rows(2).Cells(0).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
                myWorksheet.Rows(2).Cells(0).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(2).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True

                myWorksheet.Rows(2).Cells(0).CellFormat.Font.Height = 250
                myWorksheet.Rows(2).Height = 500

                'định dạng tiêu đề trên cùng bên phải
                myWorksheet.Rows(0).Cells(5).CellFormat.Font.Color = Color.Black
                myWorksheet.Rows(0).Cells(5).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(0).Cells(5).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(0).Cells(5).CellFormat.WrapText = ExcelDefaultableBoolean.True
                myWorksheet.Rows(0).Cells(5).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
                myWorksheet.Rows(0).Cells(5).CellFormat.Alignment = HorizontalCellAlignment.Center

                myWorksheet.Rows(1).Cells(5).CellFormat.Font.Color = Color.Black
                myWorksheet.Rows(1).Cells(5).CellFormat.Font.Name = "Arial"
                myWorksheet.Rows(1).Cells(5).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(1).Cells(5).CellFormat.WrapText = ExcelDefaultableBoolean.True
                myWorksheet.Rows(1).Cells(5).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
                myWorksheet.Rows(1).Cells(5).CellFormat.Alignment = HorizontalCellAlignment.Center


                'in đậm 2 dòng tiêu đề trên cùng bên trái
                myWorksheet.Rows(0).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
                myWorksheet.Rows(1).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True

                Me.UltraGridExcelExporter1.Export(Me.dgrBC, myWorksheet, 5, 0)

                sheet.MergedCellsRegions.Add(0, 0, 0, 3)
                sheet.MergedCellsRegions.Add(1, 0, 1, 3)

                sheet.MergedCellsRegions.Add(0, 5, 0, 8)
                sheet.MergedCellsRegions.Add(1, 5, 1, 8)

                'mer tiêu đề
                sheet.MergedCellsRegions.Add(2, 0, 4, 8)
                BIFF8Writer.WriteWorkbookToFile(myWorkbook, Me.SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                dgrBC.DisplayLayout.Bands(0).Columns("CHON").Hidden = False
            Catch ex As Exception
                MessageBox.Show(ex.ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        xuatexcel()
    End Sub
End Class