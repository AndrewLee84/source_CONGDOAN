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
Public Class frmConDoanVienHocGioi
    Public TableThongConDV As DataTable
    Public TableCONDVHOCGIOI As DataTable
    Public obj As New objConDoanVienHocGioi
    Dim k As Integer
    Dim columnsName As String = ""
    Dim tonTai As Boolean = False
    Dim bloadlandau As Boolean = True
    Dim bposition As Integer = 0
    Dim Path As String

    Private Sub frmConDoanVienHocGioi_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        loadcboLop()
        Me.dtpNgay.Value = Now.Date
        obj.NAM = Me.dtpNgay.Value.Year
        LoadData()
        LoadGridView()
        RefressActive()
        bloadlandau = False
    End Sub
    Private Sub dgrBC_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles dgrBC.AfterSelectChange
        Me.ChonDong()
        HieuChinh()
    End Sub
   
    Private Sub txtMANV_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMANV.ValueChanged
        If Len(Me.txtMANV.Text) >= 6 Then
            Me.b = New clsBQuanHeCongDoan
            Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50)}
            SqlParam(0).Value = Me.txtMANV.Text
            TableThongConDV = Me.b.getTable_CoThamSo("SP_THONGTIN_CONDOANVIEN", SqlParam)
            If TableThongConDV.Rows(0).Item(0).ToString = "KCOTRONGNV" Then
                MessageBox.Show("Không có mã nhân viên này !")
                Exit Sub
            ElseIf TableThongConDV.Rows(0).Item(0).ToString = "CHUAKETNAP" Then
                MessageBox.Show("Nhân viên này chưa kết nạp công đoàn !")
                Exit Sub
            ElseIf TableThongConDV.Rows(0).Item(0).ToString = "KCON" Then
                MessageBox.Show("Nhân viên chưa nhập con !")
                Exit Sub
            Else
                obj.MANV = Me.txtMANV.Text
                'load ds con lên combo
                cbMoiQH.DataSource = Nothing
                cbMoiQH.DataSource = TableThongConDV
                cbMoiQH.ValueMember = "QH_STT"
                cbMoiQH.DisplayMember = "QH_TENQH"
                cbMoiQH.SelectedIndex = 0
                cbMoiQH.Text = TableThongConDV.Rows(0).Item("QH_TENQH")
            End If

        End If
    End Sub
    Private Sub cbMoiQH_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbMoiQH.ValueChanged
        obj.STT = Me.cbMoiQH.Value
    End Sub

    Private Sub cbLop_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLop.ValueChanged
        obj.LOP = Me.cbLop.Value
    End Sub
    Private Sub dtpNgay_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpNgay.ValueChanged
        If bloadlandau = False Then
            LoadData()
            dinhanglailuoi()
            RefressData()
        End If
        RefressActive()
    End Sub

    Private Sub btRefresh_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btRefresh.Activate
        LoadData()
        dinhanglailuoi()
    End Sub

    Private Sub btnThem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnThem.Activate
        Them()
    End Sub
    Private Sub btnSua_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSua.Activate
        sua()
    End Sub

    Private Sub btnXoa_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXoa.Activate
        xoa()
    End Sub
    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Export excel success", "Export excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    Private Sub loadcboLop()
        Dim i As Integer
        For i = 1 To 14
            Me.cbLop.Items.Add(i)
        Next
    End Sub
    Private Sub ChonDong()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Not activeRow Is Nothing Then
            If activeRow.Index <> -1 Then
                'Me.dgrBC.Rows(activeRow.Index).Activated = True
                'Me.dgrBC.Rows(activeRow.Index).Selected = True
                Me.dgrBC.Rows(activeRow.Index).Activate()
                Me.dgrBC.ActiveRow.Selected = True
                bposition = activeRow.Index
            End If
        End If
    End Sub
    Public Sub HieuChinh()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.txtMANV.Text = activeRow.Cells.Item(2).Value.ToString
            'Me.cbMoiQH.Value = activeRow.Cells.Item(11).Value.ToString
            Me.cbMoiQH.Text = activeRow.Cells.Item(8).Value.ToString
            Me.cbLop.Text = activeRow.Cells.Item(10).Value.ToString
            Me.txtNoiHoc.Text = activeRow.Cells.Item(11).Value.ToString
            Me.txtGhiChu.Text = activeRow.Cells.Item(12).Value.ToString
        End If
    End Sub
    Private Sub Them()
        If (StringType.StrCmp(Me.cbMoiQH.Text, "", False) = 0) Then
            MessageBox.Show("Vui lòng chọn tên con ", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If (StringType.StrCmp(Me.cbLop.Text, "", False) = 0) Then
            MessageBox.Show("Vui lòng chọn lớp ", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        obj.NAM = dtpNgay.Value.Year
        obj.NOIHOC = Trim(Me.txtNoiHoc.Text)
        obj.GHICHU = Trim(Me.txtGhiChu.Text)
        ' thêm 
        Dim listpari As New ArrayList(7)
        listpari.Add(New SqlParameter("@MANV", obj.MANV))
        listpari.Add(New SqlParameter("@MAQH", "CON"))
        listpari.Add(New SqlParameter("@STT", obj.STT))
        listpari.Add(New SqlParameter("@NAM", obj.NAM))
        listpari.Add(New SqlParameter("@HOCLOP", obj.LOP))
        listpari.Add(New SqlParameter("@NOIHOC", obj.NOIHOC))
        listpari.Add(New SqlParameter("@GHICHU", obj.GHICHU))
        If Me.b.GoiThuTuc("SP_CD_CONDOANVIENHOCGIOI_I", listpari) Then
            MessageBox.Show("Thao tác thêm thành công !")
            Dim DataAfterInsert As New DataTable

            Dim listparsauthem As New ArrayList(3)
            listparsauthem.Add(New SqlParameter("@NAM", obj.NAM))
            listparsauthem.Add(New SqlParameter("@MANV", obj.MANV))
            listparsauthem.Add(New SqlParameter("@STT", obj.STT))
            listparsauthem.Add(New SqlParameter("@SOTHUTU", TableCONDVHOCGIOI.Rows.Count + 1))
            DataAfterInsert = Me.b.GoiThuTucLoadDS("SP_DSCONDOANVIENHOCGIOI_SAUTHEM", listparsauthem)
            TableCONDVHOCGIOI.Rows.Add(DataAfterInsert.Rows(0).Item(0).ToString, DataAfterInsert.Rows(0).Item(1).ToString, DataAfterInsert.Rows(0).Item(2).ToString, DataAfterInsert.Rows(0).Item(3).ToString, DataAfterInsert.Rows(0).Item(4).ToString, DataAfterInsert.Rows(0).Item(5).ToString, DataAfterInsert.Rows(0).Item(6).ToString, DataAfterInsert.Rows(0).Item(7).ToString, DataAfterInsert.Rows(0).Item(8).ToString, DataAfterInsert.Rows(0).Item(9).ToString, DataAfterInsert.Rows(0).Item(10).ToString, DataAfterInsert.Rows(0).Item(11).ToString)
            Me.dgrBC.DataSource = TableCONDVHOCGIOI
            bposition = TableCONDVHOCGIOI.Rows.Count - 1 'gán cho active dòng cuối cùng sau khi thêm
            RefressActive()
            trangthainut()
            dinhanglailuoi()
            listparsauthem.Clear()
        End If
        listpari.Clear()

    End Sub
    Private Sub sua()
        Dim sql As String
        sql = " SET "
        Dim dodai As Integer
        dodai = Len(sql)
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Me.cbLop.Text <> activeRow.Cells.Item(8).Value.ToString Then
            sql = sql & " HG_HOCLOP = '" & Me.cbLop.Text & "' ,"
        End If
        If Trim(Me.txtNoiHoc.Text) <> activeRow.Cells.Item(9).Value.ToString Then
            sql = sql & " HG_NOIHOC = N'" & Me.txtNoiHoc.Text & "' ,"
        End If
        If Trim(Me.txtGhiChu.Text) <> activeRow.Cells.Item(10).Value.ToString Then
            sql = sql & " HG_GHICHU = N'" & Me.txtGhiChu.Text & "' ,"
        End If
        If Len(sql) > dodai Then ' nếu có cột thay đổi
            obj.MANV = activeRow.Cells.Item(2).Value.ToString
            obj.MAQH = "CON"
            obj.STT = Integer.Parse(activeRow.Cells.Item("QH_STT").Value)
            obj.NAM = Me.dtpNgay.Value.Year
            sql = sql.Substring(0, sql.Length - 1)
            Dim listparu As New ArrayList(4)
            listparu.Add(New SqlParameter("@MANV", obj.MANV))
            listparu.Add(New SqlParameter("@MAQH", obj.MAQH))
            listparu.Add(New SqlParameter("@STT", obj.STT))
            listparu.Add(New SqlParameter("@NAM", obj.NAM))
            listparu.Add(New SqlParameter("@SQL", sql))
            If (MessageBox.Show(("Bạn có muốn cập nhật thông tin học giỏi  : " & Me.cbMoiQH.Text & " của nhân viên có số thẻ " & obj.MANV & " trong năm " & obj.NAM & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                If Me.b.GoiThuTuc("SP_CD_CONDOANVIENHOCGIOI_U", listparu) Then
                    MessageBox.Show("Thao tác cập nhật thành công !")
                    listparu.Clear()
                    Dim DataAfterEdit As New DataTable
                    Dim listparsausua As New ArrayList(3)
                    listparsausua.Add(New SqlParameter("@NAM", obj.NAM))
                    listparsausua.Add(New SqlParameter("@MANV", obj.MANV))
                    listparsausua.Add(New SqlParameter("@STT", obj.STT))
                    listparsausua.Add(New SqlParameter("@SOTHUTU", TableCONDVHOCGIOI.Rows.Count + 1))
                    DataAfterEdit = Me.b.GoiThuTucLoadDS("SP_DSCONDOANVIENHOCGIOI_SAUTHEM", listparsausua)
                    TableCONDVHOCGIOI.Rows.RemoveAt(bposition)
                    'TableCONDVHOCGIOI.Rows.Add(DataAfterInsert.Rows(0).Item(0).ToString, DataAfterInsert.Rows(0).Item(1).ToString, DataAfterInsert.Rows(0).Item(2).ToString, DataAfterInsert.Rows(0).Item(3).ToString, DataAfterInsert.Rows(0).Item(4).ToString, DataAfterInsert.Rows(0).Item(5).ToString, DataAfterInsert.Rows(0).Item(6).ToString, DataAfterInsert.Rows(0).Item(7).ToString, DataAfterInsert.Rows(0).Item(8).ToString, DataAfterInsert.Rows(0).Item(9).ToString, DataAfterInsert.Rows(0).Item(10).ToString, DataAfterInsert.Rows(0).Item(11).ToString)
                    Dim R As DataRow = TableCONDVHOCGIOI.NewRow
                    R.Item(0) = DataAfterEdit.Rows(0).Item(0).ToString
                    R.Item(1) = DataAfterEdit.Rows(0).Item(1).ToString
                    R.Item(2) = DataAfterEdit.Rows(0).Item(2).ToString
                    R.Item(3) = DataAfterEdit.Rows(0).Item(3).ToString
                    R.Item(4) = DataAfterEdit.Rows(0).Item(4).ToString
                    R.Item(5) = DataAfterEdit.Rows(0).Item(5).ToString
                    R.Item(6) = DataAfterEdit.Rows(0).Item(6).ToString
                    R.Item(7) = DataAfterEdit.Rows(0).Item(7).ToString
                    R.Item(8) = DataAfterEdit.Rows(0).Item(8).ToString
                    R.Item(9) = DataAfterEdit.Rows(0).Item(9).ToString
                    R.Item(10) = DataAfterEdit.Rows(0).Item(10).ToString
                    R.Item(11) = DataAfterEdit.Rows(0).Item(11).ToString
                    TableCONDVHOCGIOI.Rows.InsertAt(R, bposition)
                    Me.dgrBC.DataSource = TableCONDVHOCGIOI
                    ' LoadData()
                    RefressActive()
                    dinhanglailuoi()
                End If
            End If
        Else
            MessageBox.Show("Chưa có thông tin thay đổi !")
        End If
    End Sub
    Private Sub xoa()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        obj.MANV = activeRow.Cells.Item(2).Value.ToString
        obj.MAQH = "CON"
        obj.STT = Integer.Parse(activeRow.Cells.Item("QH_STT").Value)
        obj.NAM = Me.dtpNgay.Value.Year
        Dim listpard As New ArrayList(4)
        listpard.Add(New SqlParameter("@MANV", obj.MANV))
        listpard.Add(New SqlParameter("@MAQH", obj.MAQH))
        listpard.Add(New SqlParameter("@STT", obj.STT))
        listpard.Add(New SqlParameter("@NAM", obj.NAM))
        If (MessageBox.Show(("Bạn có muốn xoá thông tin học giỏi " & Me.cbMoiQH.Text & " của nhân viên có số thẻ " & obj.MANV & " trong năm " & obj.NAM & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
            If Me.b.GoiThuTuc("SP_CD_CONDOANVIENHOCGIOI_D", listpard) Then
                MessageBox.Show("Thao tác xoá thành công !")
                listpard.Clear()
                TableCONDVHOCGIOI.Rows.RemoveAt(bposition)
                If TableCONDVHOCGIOI.Rows.Count > 0 Then
                    Me.dgrBC.DataSource = TableCONDVHOCGIOI
                    bposition = 0 'gán cho active dòng đầu tiên sau khi xoá
                    RefressActive()
                    dinhanglailuoi()
                Else
                    trangthainut()
                End If
            End If
        End If
    End Sub
    Friend WithEvents b As clsBQuanHeCongDoan
    Private Sub LoadData()
        k = 0
        Dim grid As New clsTformatGrid
        Me.Path = "/layout/CDVHG.xml"
        Me.b = New clsBQuanHeCongDoan
        'obj.NAM = Me.dtpNgay.Value.Year
        Dim SqlParam As SqlParameter() = {New SqlParameter("@NAM", SqlDbType.Int)}
        'obj.MANV = Me.txtMANV.Text
        SqlParam(0).Value = Me.dtpNgay.Value.Year.ToString
        TableCONDVHOCGIOI = Me.b.getTable_CoThamSo("SP_DSCONDOANVIENHOCGIOI", SqlParam)
        k = TableCONDVHOCGIOI.Columns.Count
        Dim l As Integer
        For l = 0 To TableCONDVHOCGIOI.Columns.Count - 1
            columnsName += TableCONDVHOCGIOI.Columns(l).ColumnName & ","
        Next
        dgrBC.DataSource = TableCONDVHOCGIOI
        grid.initControlXML((dgrBC), (Application.StartupPath & Me.Path), typeControl.Grid, "coldgrcongviec")
        trangthainut()
    End Sub
    Private Sub dinhanglailuoi()
        Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
    End Sub
    Private Sub LoadGridView()
        Dim i, j As Integer
      
        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
        dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
        Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed
        dgrBC.DisplayLayout.Bands(0).Columns("QH_STT").Hidden = True
        Dim bien As String = "編號,姓名,单位,工号,老公老婆姓名,工号_,穷近,穷,儿子姓名,生日,学习程度,学习地点,备注"
        Dim tieuDeHoa() As String = Split(bien, ",")
        Dim tieudeviet() As String = Split(columnsName, ",")
        'Thêm tiêu đề một cột hặc nhiều cột 
        Dim group As UltraGridGroup
        For j = 0 To k - 2
            If tonTai = False Then
                group = Me.dgrBC.DisplayLayout.Bands(0).Groups.Add(tieuDeHoa(j))
                Me.dgrBC.DisplayLayout.Bands(0).Columns(tieudeviet(j)).Group = group
                'định dạng in đâm header và group lưới
                group.Header.Appearance.FontData.Bold = DefaultableBoolean.True
                Me.dgrBC.DisplayLayout.Bands(0).Columns(2).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(3).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(6).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(7).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(9).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(10).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                Me.dgrBC.DisplayLayout.Bands(0).Columns(j).Header.Appearance.FontData.Bold = DefaultableBoolean.True
                If j = k - 2 Then
                    tonTai = True
                End If
            End If
        Next
        With Me.dgrBC.DisplayLayout.Bands(0)
            .Columns(1).MinWidth = 200
            .Columns(2).MinWidth = 90
            .Columns(3).MinWidth = 90
            .Columns(4).MinWidth = 150
            .Columns(5).MinWidth = 70
            .Columns(6).MinWidth = 80
            .Columns(7).MinWidth = 80
            .Columns(8).MinWidth = 70
            .Columns(9).MinWidth = 230
            .Columns(10).MinWidth = 200
            .Columns(11).MinWidth = 200
            .Columns(12).MinWidth = 200
        End With

    End Sub
    Private Sub RefressActive()
        If bloadlandau = True Then
            If Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
        Else
            If dtpNgay.Value.Year.ToString = obj.NAM And Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(bposition).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            ElseIf Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
         End If
    End Sub
    Private Sub RefressData()
        Me.txtMANV.Clear()
        Me.cbMoiQH.Clear()
        Me.cbLop.Clear()
        Me.txtNoiHoc.Clear()
        Me.txtGhiChu.Clear()
    End Sub
    Private Sub trangthainut()
        If Me.TableCONDVHOCGIOI.Rows.Count > 0 Then
            Me.btnSua.Enabled = True
            Me.btnXoa.Enabled = True
            Me.btnExcel.Enabled = True
        Else
            Me.btnSua.Enabled = False
            Me.btnXoa.Enabled = False
            Me.btnExcel.Enabled = False
        End If
    End Sub
  
End Class