Imports System.Data.SqlClient

Public Class Form1

    ' Was unable to do visual studio DB connection had to program manually.

    ' Connection string for LocalDB
    Private connectionString As String =
        "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Cookies;Integrated Security=True"

    ' Holds the Sales table data
    Private salesTable As New DataTable()

    ' Loads data when the form starts
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Loads the Sales table into the DataGridView
    Private Sub LoadData()
        Try
            Using con As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter("SELECT * FROM dbo.Sales", con)
                    salesTable.Clear()
                    adapter.Fill(salesTable)
                    DataGridView1.DataSource = salesTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' Saves changes back to the database
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using con As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter("SELECT * FROM dbo.Sales", con)
                    Dim builder As New SqlCommandBuilder(adapter)
                    adapter.Update(salesTable)
                End Using
            End Using

            MessageBox.Show("Changes saved successfully.")
        Catch ex As Exception
            MessageBox.Show("Error saving data: " & ex.Message)
        End Try
    End Sub

End Class