Imports Npgsql

Public Class FrmSeatAssignment


    Private bookingId As Integer
    Private currentPerformanceId As Integer
    Private maxSeats As Integer = 0

    Dim selectedSeats As New List(Of String)

    Public Sub New(bid As Integer)

        InitializeComponent()

        bookingId = bid

    End Sub

    Private Sub FrmSeatAssignment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadBookingInfo()

        GenerateSeatMap()

        LoadTakenSeats(currentPerformanceId)

        lblSelectedSeats.Text = "Selected: " & selectedSeats.Count & " / " & maxSeats

    End Sub


    Private Sub LoadBookingInfo()

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
        "SELECT 
            b.performance_id,
            b.ticket_quantity,
            b.customer_name,
            p.play_name
         FROM bookings b
         JOIN performances p
            ON b.performance_id = p.performance_id
         WHERE b.booking_id = @bid"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@bid", bookingId)

                Using reader = cmd.ExecuteReader()

                    If reader.Read() Then

                        currentPerformanceId = reader("performance_id")
                        maxSeats = reader("ticket_quantity")

                        lblPlayName.Text = "Play: " & reader("play_name").ToString()
                        lblCustomer.Text = "Customer: " & reader("customer_name").ToString()
                        lblTickets.Text = "Tickets: " & reader("ticket_quantity").ToString()

                    End If

                End Using

            End Using

        End Using

    End Sub


    Private Sub GenerateSeatMap()

        tblSeats.Controls.Clear()

        tblSeats.ColumnCount = 10
        tblSeats.RowCount = 10

        tblSeats.ColumnStyles.Clear()
        tblSeats.RowStyles.Clear()

        For i As Integer = 1 To 10
            tblSeats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10))
            tblSeats.RowStyles.Add(New RowStyle(SizeType.Percent, 10))
        Next

        For r As Integer = 0 To 9

            Dim rowLetter As Char = Chr(65 + r)

            For c As Integer = 1 To 10

                Dim btn As New Button()

                btn.Text = rowLetter & c
                btn.Dock = DockStyle.Fill
                btn.Margin = New Padding(3)
                btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                btn.FlatStyle = FlatStyle.Flat
                btn.BackColor = Color.White

                tblSeats.Controls.Add(btn, c - 1, r)

                AddHandler btn.Click, AddressOf Seat_Click

            Next

        Next

    End Sub


    Private Sub Seat_Click(sender As Object, e As EventArgs)

        Dim btn As Button = CType(sender, Button)

        Dim seat As String = btn.Text

        If btn.BackColor = Color.Red Then
            MessageBox.Show("Seat already booked")
            Return
        End If

        If btn.BackColor = Color.Blue Then

            btn.BackColor = Color.White
            selectedSeats.Remove(seat)

        Else

            If selectedSeats.Count >= maxSeats Then
                MessageBox.Show("You cannot select more seats than tickets")
                Return
            End If

            btn.BackColor = Color.Blue
            selectedSeats.Add(seat)

        End If

        lblSelectedSeats.Text = "Selected: " & selectedSeats.Count & " / " & maxSeats

    End Sub


    Private Sub LoadTakenSeats(performanceId As Integer)

        Using conn = DbHelper.GetConnection()

            conn.Open()

            Dim sql As String =
            "SELECT seat_row, seat_number
             FROM seat_assignments
             WHERE performance_id = @pid"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@pid", performanceId)

                Dim reader = cmd.ExecuteReader()

                While reader.Read()

                    Dim seatName = reader("seat_row").ToString() &
                                   reader("seat_number").ToString()

                    For Each ctrl As Control In tblSeats.Controls

                        Dim btn As Button = CType(ctrl, Button)

                        If btn.Text = seatName Then
                            btn.BackColor = Color.Red
                            btn.Enabled = False
                        End If

                    Next

                End While

            End Using

        End Using

    End Sub


    Private Sub btnSaveSeats_Click(sender As Object, e As EventArgs) Handles btnSaveSeats.Click

        If selectedSeats.Count <> maxSeats Then
            MessageBox.Show("Seat count must match ticket quantity")
            Return
        End If

        Using conn = DbHelper.GetConnection()

            conn.Open()

            For Each seat In selectedSeats

                Dim rowLetter As String = seat.Substring(0, 1)
                Dim seatNumber As Integer = Integer.Parse(seat.Substring(1))

                Dim sql As String =
                "INSERT INTO seat_assignments
                (booking_id, performance_id, seat_row, seat_number)
                VALUES
                (@bid, @pid, @row, @num)"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@bid", bookingId)
                    cmd.Parameters.AddWithValue("@pid", currentPerformanceId)
                    cmd.Parameters.AddWithValue("@row", rowLetter)
                    cmd.Parameters.AddWithValue("@num", seatNumber)

                    cmd.ExecuteNonQuery()

                End Using

            Next

        End Using

        MessageBox.Show("Seats saved!")

        Me.Close()

    End Sub


End Class
