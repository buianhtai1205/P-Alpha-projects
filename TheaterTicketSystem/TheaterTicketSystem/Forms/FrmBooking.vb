Imports Npgsql

Public Class FrmBooking


    Private Sub FrmBooking_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPerformances()

        cboSeatType.Items.Add("Normal")
        cboSeatType.Items.Add("VIP")
        cboSeatType.Items.Add("Couple")

        cboSeatType.SelectedIndex = 0
        numTicketQuantity.Value = 1

        CalculateTotal()
    End Sub

    Private Sub LoadPerformances()

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
            "SELECT performance_id, play_name
             FROM performances
             ORDER BY start_time"

            Dim da As New NpgsqlDataAdapter(sql, conn)

            Dim dt As New DataTable()

            da.Fill(dt)

            cboPerformance.DataSource = dt
            cboPerformance.DisplayMember = "play_name"
            cboPerformance.ValueMember = "performance_id"

        End Using

    End Sub

    Private Function GetSeatPrice(seatType As String) As Decimal

        Select Case seatType

            Case "Normal"
                Return 50D

            Case "VIP"
                Return 100D

            Case "Couple"
                Return 120D

        End Select

        Return 0D

    End Function

    Private Sub CalculateTotal()

        If cboSeatType.SelectedItem Is Nothing Then Return

        Dim price As Decimal = GetSeatPrice(cboSeatType.SelectedItem.ToString())

        Dim qty As Integer = CInt(numTicketQuantity.Value)

        Dim total As Decimal = price * qty

        txtTotalPrice.Text = total.ToString("0.00")

    End Sub

    Private Sub cboSeatType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSeatType.SelectedIndexChanged
        CalculateTotal()
    End Sub

    Private Sub numTicketQuantity_ValueChanged(sender As Object, e As EventArgs) Handles numTicketQuantity.ValueChanged
        CalculateTotal()
    End Sub

    Private Sub btnBook_Click(sender As Object, e As EventArgs) Handles btnBook.Click

        If txtCustomerName.Text.Trim() = "" Then
            MessageBox.Show("Enter customer name")
            Return
        End If

        Dim bookingId As Integer

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
            "INSERT INTO bookings
            (performance_id, customer_name, seat_type, ticket_quantity, total_price)
            VALUES
            (@performance_id, @customer_name, @seat_type, @ticket_quantity, @total_price)
            RETURNING booking_id"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@performance_id", cboPerformance.SelectedValue)
                cmd.Parameters.AddWithValue("@customer_name", txtCustomerName.Text)
                cmd.Parameters.AddWithValue("@seat_type", cboSeatType.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@ticket_quantity", numTicketQuantity.Value)
                cmd.Parameters.AddWithValue("@total_price", Decimal.Parse(txtTotalPrice.Text))

                bookingId = Convert.ToInt32(cmd.ExecuteScalar())

            End Using

        End Using

        MessageBox.Show("Booking created! Please assign seats.")

        Dim seatForm As New FrmSeatAssignment(bookingId)
        seatForm.ShowDialog()

        ClearForm()

    End Sub

    Private Sub ClearForm()

        txtCustomerName.Clear()

        numTicketQuantity.Value = 1

        cboSeatType.SelectedIndex = 0

        CalculateTotal()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub


End Class
