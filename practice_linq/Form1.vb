Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim names As List(Of String) = New List(Of String) From {"Crystal", "Jamaica", "Carmelo", "Angelo", "Tin", "Jo"}

        Dim upperNames = names.OrderBy(Function(n) n)

        Dim outputMessage As String = ""

        For Each namee In upperNames
            outputMessage += namee & " || "
        Next

        labelOutput.Text = outputMessage
    End Sub
End Class
'FILTERING DATA QITH WHERE
'Dim numbers As List(Of Integer) = New List(Of Integer) From {1, 2, 3, 4, 5, 6}
'Dim evenNumbers = numbers.Where(Function(n) n Mod 2 = 0)

'Dim outputMessage As String = ""
'For Each num In evenNumbers
'outputMessage += num & " "
'Next

'Label1.Text = "Even Numbers: " & outputMessage.Trim()

'NAMES
'Dim names As List(Of String) = New List(Of String) From {"Crystal", "Jamaica", "Carmelo", "Angelo", "Tin", "Jo"}

'Dim lessThanFive = names.Where(Function(n) n.Length > 5)

'Dim outputMessage As String = ""

'For Each namee In lessThanFive
'outputMessage += namee & " "
'Next

'Label1.Text = outputMessage

'SELECTING DATA WITH SELECT
'Dim names As List(Of String) = New List(Of String) From {"Crystal", "Jamaica", "Carmelo", "Angelo", "Tin", "Jo"}

'Dim upperNames = names.Select(Function(n) n.ToUpper())

'Dim outputMessage As String = ""

'For Each namee In upperNames
'outputMessage += namee & " || "
'Next

'labelOutput.Text = outputMessage

