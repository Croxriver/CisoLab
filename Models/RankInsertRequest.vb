Imports System.ComponentModel.DataAnnotations

Public Class RankInsertRequest
    <Range(1, Integer.MaxValue)>
    Public Property ProjectKey As Integer

    <Required>
    <StringLength(40)>
    Public Property PlayerName As String

    Public Property Score As Integer
End Class
