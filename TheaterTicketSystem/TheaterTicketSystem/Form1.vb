Imports Npgsql

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnPM_Click(sender As Object, e As EventArgs) Handles btnPM.Click
        Dim f As New FrmPerformanceMaster()
        f.ShowDialog()
    End Sub

    Private Sub btnBooking_Click(sender As Object, e As EventArgs) Handles btnBooking.Click
        Dim f As New FrmBooking()
        f.ShowDialog()
    End Sub
End Class
