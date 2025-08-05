' This class handles the calculation and summary of piecework payments for employees.
Public Class PieworkersPayCalculator

    ' Class-level variables to track total pieces produced, total pay, and number of employees.
    Dim totalPieces As Integer = 0
    Dim totalPay As Decimal = 0
    Dim employeeCount As Integer = 0

    ' Closes the application after confirming with the user.
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Me.Close() ' Closes the form
        End If
    End Sub

    ' Calculates the employee's pay based on the number of pieces entered.
    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click

        ' Check if name or number of pieces input is empty
        If NameTextBox.Text = "" Or PiecesTextbox.Text = "" Then
            MessageBox.Show("Please enter both name and number of pieces.")
            Exit Sub
        End If

        ' Validate that the pieces input is a valid, positive integer
        Dim pieces As Integer
        If Not Integer.TryParse(PiecesTextbox.Text, pieces) Or pieces <= 0 Then
            MessageBox.Show("Please enter a valid number of pieces.")
            Exit Sub
        End If

        ' Calculate pay using the rate based on the number of pieces
        Dim rate As Double = GetRate(pieces)
        Dim pay As Double = rate * pieces

        ' Show the calculated pay in a message box
        MessageBox.Show("Amount Earned: ₵" & pay.ToString("F2"), "Pay Result")

        ' Update cumulative totals
        totalPieces += pieces
        totalPay += pay
        employeeCount += 1
    End Sub

    ' Returns the pay rate based on how many pieces were completed
    Function GetRate(pieces As Integer) As Double
        Select Case pieces
            Case 1 To 200
                Return 80      ' Rate for 1 to 200 pieces
            Case 201 To 400
                Return 85      ' Rate for 201 to 400 pieces
            Case 401 To 600
                Return 90      ' Rate for 401 to 600 pieces
            Case Is > 600
                Return 95      ' Rate for more than 600 pieces
            Case Else
                Return 0       ' Default rate if no condition is met (edge case)
        End Select
    End Function

    ' Clears input fields to allow new data entry
    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        NameTextBox.Clear()
        PiecesTextbox.Clear()
        NameTextBox.Focus() ' Set focus back to the Name textbox
    End Sub

    ' Displays a summary of all entered employee data
    Private Sub SummaryButton_Click(sender As Object, e As EventArgs) Handles SummaryButton.Click
        ' Prevent summary if no employees have been entered yet
        If employeeCount = 0 Then
            MessageBox.Show("No data available for summary.")
            Exit Sub
        End If

        ' Calculate average pay and display a summary
        Dim avgPay As Double = totalPay / employeeCount
        MessageBox.Show("Total Pieces: " & totalPieces &
                        vbCrLf & "Total Pay: ₵" & totalPay.ToString("F2") &
                        vbCrLf & "Average Pay per Person: ₵" & avgPay.ToString("F2"))
    End Sub

End Class
