Imports System
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net
Imports System.Web.Http

<RoutePrefix("api/rank")>
Public Class RankController
    Inherits ApiController

    Private Shared ReadOnly ConnectionStringName As String = "DefaultConnection"

    <HttpPost>
    <Route("")>
    Public Function Insert(<FromBody> request As RankInsertRequest) As IHttpActionResult
        If request Is Nothing Then
            Return BadRequest("Request body is required.")
        End If

        If Not ModelState.IsValid Then
            Return BadRequest(ModelState)
        End If

        Dim rankKey As Integer

        Using connection As New SqlConnection(GetConnectionString())
            Using command As New SqlCommand("dbo.SP_RANK_INSERT", connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.Add("@ProjectKey", SqlDbType.Int).Value = request.ProjectKey
                command.Parameters.Add("@PlayerName", SqlDbType.NVarChar, 40).Value = request.PlayerName
                command.Parameters.Add("@Score", SqlDbType.Int).Value = request.Score

                connection.Open()
                Dim result As Object = command.ExecuteScalar()

                If result Is Nothing OrElse result Is DBNull.Value Then
                    Return InternalServerError(New InvalidOperationException("SP_RANK_INSERT did not return RankKey."))
                End If

                rankKey = Convert.ToInt32(result)
            End Using
        End Using

        Dim response As New RankInsertResponse With {.RankKey = rankKey}
        Return Content(HttpStatusCode.Created, response)
    End Function

    <HttpGet>
    <Route("{rankKey:int}")>
    Public Function [Select](rankKey As Integer) As IHttpActionResult
        If rankKey <= 0 Then
            Return BadRequest("rankKey must be greater than 0.")
        End If

        Dim ranks As New List(Of RankDto)()

        Using connection As New SqlConnection(GetConnectionString())
            Using command As New SqlCommand("dbo.SP_RANK_SELECT", connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.Add("@RankKey", SqlDbType.Int).Value = rankKey

                connection.Open()

                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        ranks.Add(New RankDto With {
                            .RankKey = Convert.ToInt32(reader("RankKey")),
                            .ProjectKey = Convert.ToInt32(reader("ProjectKey")),
                            .PlayerName = Convert.ToString(reader("PlayerName")),
                            .Score = Convert.ToInt32(reader("Score")),
                            .Rank = Convert.ToInt32(reader("Rank")),
                            .RegDate = Convert.ToDateTime(reader("RegDate"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return Ok(ranks)
    End Function

    Private Shared Function GetConnectionString() As String
        Dim settings As ConnectionStringSettings = ConfigurationManager.ConnectionStrings(ConnectionStringName)

        If settings Is Nothing OrElse String.IsNullOrWhiteSpace(settings.ConnectionString) Then
            Throw New ConfigurationErrorsException("Connection string '" & ConnectionStringName & "' is missing.")
        End If

        Return settings.ConnectionString
    End Function
End Class
