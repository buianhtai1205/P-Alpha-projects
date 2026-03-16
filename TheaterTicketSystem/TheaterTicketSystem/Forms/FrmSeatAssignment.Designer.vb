<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeatAssignment
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.tblSeats = New System.Windows.Forms.TableLayoutPanel()
        Me.btnSaveSeats = New System.Windows.Forms.Button()
        Me.pnlSeatContainer = New System.Windows.Forms.Panel()
        Me.lblPlayName = New System.Windows.Forms.Label()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.lblTickets = New System.Windows.Forms.Label()
        Me.lblSelectedSeats = New System.Windows.Forms.Label()
        Me.pnlSeatContainer.SuspendLayout()
        Me.SuspendLayout()
        '
        'tblSeats
        '
        Me.tblSeats.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.tblSeats.ColumnCount = 10
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 26.0!))
        Me.tblSeats.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblSeats.Location = New System.Drawing.Point(0, 0)
        Me.tblSeats.Name = "tblSeats"
        Me.tblSeats.RowCount = 10
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblSeats.Size = New System.Drawing.Size(500, 500)
        Me.tblSeats.TabIndex = 1
        '
        'btnSaveSeats
        '
        Me.btnSaveSeats.Location = New System.Drawing.Point(42, 69)
        Me.btnSaveSeats.Name = "btnSaveSeats"
        Me.btnSaveSeats.Size = New System.Drawing.Size(75, 23)
        Me.btnSaveSeats.TabIndex = 2
        Me.btnSaveSeats.Text = "Save"
        Me.btnSaveSeats.UseVisualStyleBackColor = True
        '
        'pnlSeatContainer
        '
        Me.pnlSeatContainer.Controls.Add(Me.tblSeats)
        Me.pnlSeatContainer.Location = New System.Drawing.Point(42, 117)
        Me.pnlSeatContainer.Name = "pnlSeatContainer"
        Me.pnlSeatContainer.Size = New System.Drawing.Size(500, 500)
        Me.pnlSeatContainer.TabIndex = 3
        '
        'lblPlayName
        '
        Me.lblPlayName.AutoSize = True
        Me.lblPlayName.Location = New System.Drawing.Point(39, 35)
        Me.lblPlayName.Name = "lblPlayName"
        Me.lblPlayName.Size = New System.Drawing.Size(39, 13)
        Me.lblPlayName.TabIndex = 4
        Me.lblPlayName.Text = "Label1"
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Location = New System.Drawing.Point(188, 35)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(39, 13)
        Me.lblCustomer.TabIndex = 5
        Me.lblCustomer.Text = "Label2"
        '
        'lblTickets
        '
        Me.lblTickets.AutoSize = True
        Me.lblTickets.Location = New System.Drawing.Point(342, 35)
        Me.lblTickets.Name = "lblTickets"
        Me.lblTickets.Size = New System.Drawing.Size(39, 13)
        Me.lblTickets.TabIndex = 6
        Me.lblTickets.Text = "Label3"
        '
        'lblSelectedSeats
        '
        Me.lblSelectedSeats.AutoSize = True
        Me.lblSelectedSeats.Location = New System.Drawing.Point(477, 35)
        Me.lblSelectedSeats.Name = "lblSelectedSeats"
        Me.lblSelectedSeats.Size = New System.Drawing.Size(39, 13)
        Me.lblSelectedSeats.TabIndex = 7
        Me.lblSelectedSeats.Text = "Label1"
        '
        'FrmSeatAssignment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(619, 654)
        Me.Controls.Add(Me.lblSelectedSeats)
        Me.Controls.Add(Me.lblTickets)
        Me.Controls.Add(Me.lblCustomer)
        Me.Controls.Add(Me.lblPlayName)
        Me.Controls.Add(Me.pnlSeatContainer)
        Me.Controls.Add(Me.btnSaveSeats)
        Me.Name = "FrmSeatAssignment"
        Me.Text = "FrmSeatAssignment"
        Me.pnlSeatContainer.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents tblSeats As TableLayoutPanel
    Friend WithEvents btnSaveSeats As Button
    Friend WithEvents pnlSeatContainer As Panel
    Friend WithEvents lblPlayName As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblTickets As Label
    Friend WithEvents lblSelectedSeats As Label
End Class
