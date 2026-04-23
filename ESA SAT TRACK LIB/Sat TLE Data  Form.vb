Imports System.IO
Imports System.Net
Imports System.Text.RegularExpressions
Public Class Satellite_Robotracker_TLE_Data_Selection_Form
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ' Create a new instance of OpenFileDialog
        Dim openFileDialog As New OpenFileDialog()

        ' Set the filter and the initial directory options for the OpenFileDialog
        openFileDialog.Filter = "All Files (*.*)|*.*"
        openFileDialog.InitialDirectory = Application.StartupPath

        ' Show the OpenFileDialog and get the result
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            ' If the user selected a file, put its full path in the txtTLEDataSource textbox
            txtTLEDataSource.Text = openFileDialog.FileName
        End If
    End Sub

    Private Sub Satellite_Robotracker_TLE_Data_Selection_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Check if the current project has a TLE data path
        If Not String.IsNullOrEmpty(MainForm.CurrentProject.TleDataPath) Then
            ' Populate the textbox with the TLE data path
            txtTLEDataSource.Text = MainForm.CurrentProject.TleDataPath
        End If
    End Sub

    Private Sub txtTLEDataSource_TextChanged(sender As Object, e As EventArgs) Handles txtTLEDataSource.TextChanged
        ' Validate the input (you can customize this validation logic)
        Dim userInput As String = txtTLEDataSource.Text.Trim()

        ' Example validation: Check if the input is a valid URL or file path
        Dim isValidInput As Boolean = IsValidUrl(userInput) OrElse File.Exists(userInput)

        If isValidInput Then
            ' Store the valid input as the project's TLE data source
            MainForm.CurrentProject.TleDataPath = userInput
        Else
            MessageBox.Show("Invalid TLE data source. Please enter a valid URL or file path.")
        End If
    End Sub

    ' Example function to validate if the input is a valid URL
    Private Function IsValidUrl(input As String) As Boolean
        If input.StartsWith("http://") OrElse input.StartsWith("https://") OrElse input.StartsWith("ftp://") Then
            Return True
        End If

        ' Check if it's an IP address followed by a port
        Dim parts As String() = input.Split(":"c)
        If parts.Length = 2 Then
            Dim ip As IPAddress
            If IPAddress.TryParse(parts(0), ip) Then
                Dim port As Integer
                If Integer.TryParse(parts(1), port) Then
                    Return True
                End If
            End If
        End If

        Return False
    End Function

End Class