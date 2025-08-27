Imports System
Imports System.Data
Imports System.Runtime.CompilerServices
Public Class clsB_DSNQSN
    ' Events
    Public Event _errorRaise As _errorRaiseEventHandler

    ' Methods
    Public Sub New()
        Me.d = New clsD_DSNQSN
    End Sub

    Public Sub d__error(ByVal message As String)
        If (Not Me._errorRaiseEvent Is Nothing) Then
            Me._errorRaiseEvent.Invoke(message)
        End If
    End Sub

    Public Function LoadDS(ByVal obj As obj_DSNQSN) As DataTable
        Return Me.d.LoadDS(obj)
    End Function

    Public Function Insert(ByVal obj As obj_DSNQSN) As Boolean
        Return Me.d.Insert(obj)
    End Function
    ' Fields
    Friend WithEvents d As clsD_DSNQSN
    ' Nested Types
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
End Class
