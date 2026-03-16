<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPerformanceMaster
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
        Me.dgvPerformances = New System.Windows.Forms.DataGridView()
        Me.txtPlayName = New System.Windows.Forms.TextBox()
        Me.dtpStartTime = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblPlayName = New System.Windows.Forms.Label()
        Me.lblStartTime = New System.Windows.Forms.Label()
        Me.lblDuration = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.txtSearchPlayName = New System.Windows.Forms.TextBox()
        Me.dtpSearchFrom = New System.Windows.Forms.DateTimePicker()
        Me.dtpSearchTo = New System.Windows.Forms.DateTimePicker()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.numDurationMinutes = New System.Windows.Forms.NumericUpDown()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.dgvPerformances, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numDurationMinutes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvPerformances
        '
        Me.dgvPerformances.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPerformances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPerformances.Location = New System.Drawing.Point(29, 252)
        Me.dgvPerformances.Name = "dgvPerformances"
        Me.dgvPerformances.Size = New System.Drawing.Size(1136, 299)
        Me.dgvPerformances.TabIndex = 0
        '
        'txtPlayName
        '
        Me.txtPlayName.Location = New System.Drawing.Point(99, 59)
        Me.txtPlayName.Name = "txtPlayName"
        Me.txtPlayName.Size = New System.Drawing.Size(221, 20)
        Me.txtPlayName.TabIndex = 1
        '
        'dtpStartTime
        '
        Me.dtpStartTime.Location = New System.Drawing.Point(708, 61)
        Me.dtpStartTime.Name = "dtpStartTime"
        Me.dtpStartTime.Size = New System.Drawing.Size(200, 20)
        Me.dtpStartTime.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 181)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "PlayName:"
        '
        'lblPlayName
        '
        Me.lblPlayName.AutoSize = True
        Me.lblPlayName.Location = New System.Drawing.Point(26, 66)
        Me.lblPlayName.Name = "lblPlayName"
        Me.lblPlayName.Size = New System.Drawing.Size(58, 13)
        Me.lblPlayName.TabIndex = 5
        Me.lblPlayName.Text = "PlayName:"
        '
        'lblStartTime
        '
        Me.lblStartTime.AutoSize = True
        Me.lblStartTime.Location = New System.Drawing.Point(647, 67)
        Me.lblStartTime.Name = "lblStartTime"
        Me.lblStartTime.Size = New System.Drawing.Size(55, 13)
        Me.lblStartTime.TabIndex = 6
        Me.lblStartTime.Text = "StartTime:"
        '
        'lblDuration
        '
        Me.lblDuration.AutoSize = True
        Me.lblDuration.Location = New System.Drawing.Point(354, 66)
        Me.lblDuration.Name = "lblDuration"
        Me.lblDuration.Size = New System.Drawing.Size(50, 13)
        Me.lblDuration.TabIndex = 7
        Me.lblDuration.Text = "Duration:"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(99, 106)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(219, 106)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(75, 23)
        Me.btnUpdate.TabIndex = 9
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(357, 106)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 23)
        Me.btnDelete.TabIndex = 10
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseMnemonic = False
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(498, 106)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 11
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'txtSearchPlayName
        '
        Me.txtSearchPlayName.Location = New System.Drawing.Point(99, 175)
        Me.txtSearchPlayName.Name = "txtSearchPlayName"
        Me.txtSearchPlayName.Size = New System.Drawing.Size(221, 20)
        Me.txtSearchPlayName.TabIndex = 12
        '
        'dtpSearchFrom
        '
        Me.dtpSearchFrom.Location = New System.Drawing.Point(444, 175)
        Me.dtpSearchFrom.Name = "dtpSearchFrom"
        Me.dtpSearchFrom.Size = New System.Drawing.Size(200, 20)
        Me.dtpSearchFrom.TabIndex = 13
        '
        'dtpSearchTo
        '
        Me.dtpSearchTo.Location = New System.Drawing.Point(742, 174)
        Me.dtpSearchTo.Name = "dtpSearchTo"
        Me.dtpSearchTo.Size = New System.Drawing.Size(200, 20)
        Me.dtpSearchTo.TabIndex = 14
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(99, 209)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 16
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'numDurationMinutes
        '
        Me.numDurationMinutes.Location = New System.Drawing.Point(432, 60)
        Me.numDurationMinutes.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.numDurationMinutes.Name = "numDurationMinutes"
        Me.numDurationMinutes.Size = New System.Drawing.Size(120, 20)
        Me.numDurationMinutes.TabIndex = 17
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 147)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 13)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "SearchCondition:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(354, 181)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 13)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Sart Time From:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(662, 181)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 13)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "Start Time To:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(55, 13)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "FormArea:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(440, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(247, 22)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "PERFORMANCE MASTER"
        '
        'FrmPerformanceMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1204, 572)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.numDurationMinutes)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.dtpSearchTo)
        Me.Controls.Add(Me.dtpSearchFrom)
        Me.Controls.Add(Me.txtSearchPlayName)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.lblDuration)
        Me.Controls.Add(Me.lblStartTime)
        Me.Controls.Add(Me.lblPlayName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpStartTime)
        Me.Controls.Add(Me.txtPlayName)
        Me.Controls.Add(Me.dgvPerformances)
        Me.Name = "FrmPerformanceMaster"
        Me.Text = "FrmPerformanceMaster"
        CType(Me.dgvPerformances, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numDurationMinutes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvPerformances As DataGridView
    Friend WithEvents txtPlayName As TextBox
    Friend WithEvents dtpStartTime As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents lblPlayName As Label
    Friend WithEvents lblStartTime As Label
    Friend WithEvents lblDuration As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents txtSearchPlayName As TextBox
    Friend WithEvents dtpSearchFrom As DateTimePicker
    Friend WithEvents dtpSearchTo As DateTimePicker
    Friend WithEvents btnSearch As Button
    Friend WithEvents numDurationMinutes As NumericUpDown
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
