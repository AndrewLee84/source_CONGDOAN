Public Class frmWaitingKetNapDoanVien
    Dim obj As New clsObjKetNapDoanVienMoi

    Private mParentForm As Form
    Private Shared mCurrentProgressForm As frmWaitingKetNapDoanVien
    Private Delegate Sub CloseProgressDelegate()
    Public Shared Function ShowProgress(ByVal parentForm As Form) As frmWaitingKetNapDoanVien
        Application.DoEvents()
        If Not mCurrentProgressForm Is Nothing Then
            Throw New InvalidOperationException("A ProgressWaitForm is already displayed")
        End If
        System.Threading.ThreadPool.QueueUserWorkItem(AddressOf DoLoadProgress, parentForm)
        While mCurrentProgressForm Is Nothing OrElse mCurrentProgressForm.Visible = False
            System.Threading.Thread.Sleep(1)
        End While
        Return mCurrentProgressForm
    End Function

    Private Shared Sub DoLoadProgress(ByVal parentForm As Object)
        Dim f As New frmWaitingKetNapDoanVien(parentForm)
        Application.DoEvents()
        mCurrentProgressForm = f
        f.ShowDialog()
    End Sub

    Private Sub New(ByVal parentForm As Form)
        InitializeComponent()
        mParentForm = parentForm
        TopMost = True
    End Sub
    Public Shadows Sub Close()
        CloseProgress()
    End Sub

    Private Sub DoCloseProgress()
        mCurrentProgressForm = Nothing
        MyBase.Close()
    End Sub
    Public Sub CloseProgress()
        If InvokeRequired Then
            Invoke(New CloseProgressDelegate(AddressOf DoCloseProgress))
        Else
            DoCloseProgress()
        End If
    End Sub

    Private Sub frmWaiting_Procedure_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'lblKhu.Text = obj.WaitingKhu
        'lblNam.Text = obj.Nam
    End Sub
End Class