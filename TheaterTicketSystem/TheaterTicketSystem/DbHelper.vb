Imports Npgsql

Public Class DbHelper

    Private Shared connString As String =
        "Host=localhost;Port=5432;Username=theater_user;Password=theater_pass;Database=theater_db"

    Public Shared Function GetConnection() As NpgsqlConnection
        Return New NpgsqlConnection(connString)
    End Function

End Class