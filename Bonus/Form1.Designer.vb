<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lstPrices = New System.Windows.Forms.ListBox()
        Me.btnFilterSort = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lstFiltered = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(233, 141)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "All Prices"
        '
        'lstPrices
        '
        Me.lstPrices.FormattingEnabled = True
        Me.lstPrices.Location = New System.Drawing.Point(236, 172)
        Me.lstPrices.Name = "lstPrices"
        Me.lstPrices.Size = New System.Drawing.Size(120, 95)
        Me.lstPrices.TabIndex = 1
        '
        'btnFilterSort
        '
        Me.btnFilterSort.Location = New System.Drawing.Point(326, 288)
        Me.btnFilterSort.Name = "btnFilterSort"
        Me.btnFilterSort.Size = New System.Drawing.Size(91, 23)
        Me.btnFilterSort.TabIndex = 2
        Me.btnFilterSort.Text = "Filter and Sort"
        Me.btnFilterSort.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(379, 141)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(128, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Filtered and Sorted Prices"
        '
        'lstFiltered
        '
        Me.lstFiltered.FormattingEnabled = True
        Me.lstFiltered.Location = New System.Drawing.Point(382, 172)
        Me.lstFiltered.Name = "lstFiltered"
        Me.lstFiltered.Size = New System.Drawing.Size(120, 95)
        Me.lstFiltered.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstFiltered)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnFilterSort)
        Me.Controls.Add(Me.lstPrices)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lstPrices As ListBox
    Friend WithEvents btnFilterSort As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents lstFiltered As ListBox
End Class
