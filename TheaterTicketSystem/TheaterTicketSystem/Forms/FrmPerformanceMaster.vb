Imports Npgsql

Public Class FrmPerformanceMaster

    Private selectedPerformanceId As Integer = -1

    Private Sub FrmPerformanceMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPerformances()

        dtpSearchFrom.Value = DateTime.Now.AddDays(-30)
        dtpSearchTo.Value = DateTime.Now.AddDays(30)
    End Sub

    Private Sub LoadPerformances()

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
                "SELECT performance_id, play_name, start_time, duration_minutes
                 FROM performances
                 ORDER BY start_time"

            Dim da As New NpgsqlDataAdapter(sql, conn)

            Dim dt As New DataTable()

            da.Fill(dt)

            dgvPerformances.DataSource = dt

        End Using

    End Sub

    Private Sub ClearForm()

        txtPlayName.Clear()

        numDurationMinutes.Value = 60

        dtpStartTime.Value = DateTime.Now

        selectedPerformanceId = -1

        txtSearchPlayName.Clear()

        dtpSearchFrom.Value = DateTime.Now

        dtpSearchTo.Value = DateTime.Now

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtPlayName.Text.Trim = "" Then
            MessageBox.Show("Please enter play name")
            Return
        End If

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
                "INSERT INTO performances(play_name,start_time,duration_minutes)
                 VALUES(@name,@start,@duration)"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@name", txtPlayName.Text)

                cmd.Parameters.AddWithValue("@start", dtpStartTime.Value)

                cmd.Parameters.AddWithValue("@duration", numDurationMinutes.Value)

                cmd.ExecuteNonQuery()

            End Using

        End Using

        LoadPerformances()

        ClearForm()

        MessageBox.Show("Performance added")
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedPerformanceId = -1 Then
            MessageBox.Show("Please select a performance")
            Return
        End If

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
                "UPDATE performances
                 SET play_name=@name,
                     start_time=@start,
                     duration_minutes=@duration
                 WHERE performance_id=@id"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@name", txtPlayName.Text)

                cmd.Parameters.AddWithValue("@start", dtpStartTime.Value)

                cmd.Parameters.AddWithValue("@duration", numDurationMinutes.Value)

                cmd.Parameters.AddWithValue("@id", selectedPerformanceId)

                cmd.ExecuteNonQuery()

            End Using

        End Using

        LoadPerformances()

        ClearForm()

        MessageBox.Show("Performance updated")
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedPerformanceId = -1 Then
            MessageBox.Show("Please select a performance")
            Return
        End If

        If MessageBox.Show("Delete this performance?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
                "DELETE FROM performances
                 WHERE performance_id=@id"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@id", selectedPerformanceId)

                cmd.ExecuteNonQuery()

            End Using

        End Using

        LoadPerformances()

        ClearForm()

        MessageBox.Show("Performance deleted")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
                "SELECT performance_id, play_name, start_time, duration_minutes
                 FROM performances
                 WHERE play_name ILIKE @name
                 AND start_time BETWEEN @from AND @to
                 ORDER BY start_time"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@name", "%" & txtSearchPlayName.Text & "%")

                cmd.Parameters.AddWithValue("@from", dtpSearchFrom.Value)

                cmd.Parameters.AddWithValue("@to", dtpSearchTo.Value)

                Dim da As New NpgsqlDataAdapter(cmd)

                Dim dt As New DataTable()

                da.Fill(dt)

                dgvPerformances.DataSource = dt

            End Using

        End Using

    End Sub

    Private Sub dgvPerformances_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPerformances.CellClick
        If e.RowIndex < 0 Then Return

        Dim row = dgvPerformances.Rows(e.RowIndex)

        selectedPerformanceId = row.Cells("performance_id").Value

        txtPlayName.Text = row.Cells("play_name").Value.ToString()

        dtpStartTime.Value = row.Cells("start_time").Value

        numDurationMinutes.Value = row.Cells("duration_minutes").Value
    End Sub
End Class