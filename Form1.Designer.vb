<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PieworkersPayCalculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Namelabel = New Label()
        NumberOfPiecesCompletedlabel = New Label()
        NameTextBox = New TextBox()
        PiecesTextbox = New TextBox()
        CalculateButton = New Button()
        SummaryButton = New Button()
        ClearButton = New Button()
        CloseButton = New Button()
        SuspendLayout()
        ' 
        ' Namelabel
        ' 
        Namelabel.AutoSize = True
        Namelabel.Location = New Point(219, 24)
        Namelabel.Name = "Namelabel"
        Namelabel.Size = New Size(80, 30)
        Namelabel.TabIndex = 0
        Namelabel.Text = "Name :"
        ' 
        ' NumberOfPiecesCompletedlabel
        ' 
        NumberOfPiecesCompletedlabel.AutoSize = True
        NumberOfPiecesCompletedlabel.Location = New Point(15, 60)
        NumberOfPiecesCompletedlabel.Name = "NumberOfPiecesCompletedlabel"
        NumberOfPiecesCompletedlabel.Size = New Size(300, 30)
        NumberOfPiecesCompletedlabel.TabIndex = 1
        NumberOfPiecesCompletedlabel.Text = "Number Of Pieces Completed :"
        ' 
        ' NameTextBox
        ' 
        NameTextBox.Location = New Point(318, 19)
        NameTextBox.Name = "NameTextBox"
        NameTextBox.Size = New Size(428, 35)
        NameTextBox.TabIndex = 2
        ' 
        ' PiecesTextbox
        ' 
        PiecesTextbox.Location = New Point(318, 58)
        PiecesTextbox.Name = "PiecesTextbox"
        PiecesTextbox.Size = New Size(428, 35)
        PiecesTextbox.TabIndex = 3
        ' 
        ' CalculateButton
        ' 
        CalculateButton.Location = New Point(33, 127)
        CalculateButton.Name = "CalculateButton"
        CalculateButton.Size = New Size(131, 40)
        CalculateButton.TabIndex = 4
        CalculateButton.Text = "Calculate"
        CalculateButton.UseVisualStyleBackColor = True
        ' 
        ' SummaryButton
        ' 
        SummaryButton.Location = New Point(184, 127)
        SummaryButton.Name = "SummaryButton"
        SummaryButton.Size = New Size(131, 40)
        SummaryButton.TabIndex = 5
        SummaryButton.Text = "Summary"
        SummaryButton.UseVisualStyleBackColor = True
        ' 
        ' ClearButton
        ' 
        ClearButton.Location = New Point(335, 127)
        ClearButton.Name = "ClearButton"
        ClearButton.Size = New Size(131, 40)
        ClearButton.TabIndex = 6
        ClearButton.Text = "Clear"
        ClearButton.UseVisualStyleBackColor = True
        ' 
        ' CloseButton
        ' 
        CloseButton.Location = New Point(494, 127)
        CloseButton.Name = "CloseButton"
        CloseButton.Size = New Size(131, 40)
        CloseButton.TabIndex = 7
        CloseButton.Text = "Close"
        CloseButton.UseVisualStyleBackColor = True
        ' 
        ' PieworkersPayCalculator
        ' 
        AutoScaleDimensions = New SizeF(12.0F, 30.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(755, 237)
        Controls.Add(CloseButton)
        Controls.Add(ClearButton)
        Controls.Add(SummaryButton)
        Controls.Add(CalculateButton)
        Controls.Add(PiecesTextbox)
        Controls.Add(NameTextBox)
        Controls.Add(NumberOfPiecesCompletedlabel)
        Controls.Add(Namelabel)
        Name = "PieworkersPayCalculator"
        Text = "Pieceworkers Pay"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Namelabel As Label
    Friend WithEvents NumberOfPiecesCompletedlabel As Label
    Friend WithEvents NameTextBox As TextBox
    Friend WithEvents PiecesTextbox As TextBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents SummaryButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents CloseButton As Button

End Class
