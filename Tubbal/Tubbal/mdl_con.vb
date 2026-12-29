Imports System.Data.SQLite
Imports System.Globalization
Imports System.IO
Imports System.Reflection

''' <summary>All database access. The rest of the program only calls Query, Scalar, Execute and InTransaction.</summary>
Module mdl_con

    Public Const SchemaVersion As Integer = 1
    Private Const DbDateFormat As String = "yyyy-MM-dd"

    ''' <summary>Per-user data folder. TUBBAL_DATA_DIR overrides it (used for testing or a custom location).</summary>
    Public ReadOnly Property DataFolder As String
        Get
            Dim custom As String = Environment.GetEnvironmentVariable("TUBBAL_DATA_DIR")
            If Not String.IsNullOrEmpty(custom) Then Return custom
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tubbal")
        End Get
    End Property

    Public ReadOnly Property DatabaseFile As String
        Get
            Return Path.Combine(DataFolder, "tubbal.db")
        End Get
    End Property

    Private Function OpenConnection() As SQLiteConnection
        Dim csb As New SQLiteConnectionStringBuilder()
        csb.DataSource = DatabaseFile
        csb.ForeignKeys = True
        csb.FailIfMissing = False
        Dim cn As New SQLiteConnection(csb.ConnectionString)
        cn.Open()
        Return cn
    End Function

    ''' <summary>Creates the database with its test catalogue if it does not exist yet.</summary>
    Public Sub EnsureDatabase()
        Directory.CreateDirectory(DataFolder)
        Dim version As Integer = Convert.ToInt32(Scalar("PRAGMA user_version"))
        If version > SchemaVersion Then
            Throw New InvalidOperationException("This database was created by a newer version of Tubbal.")
        End If
        If version = 0 Then
            InTransaction(Sub(tx)
                              tx.Execute(ReadResource("schema.sql"))
                              tx.Execute(ReadResource("seed.sql"))
                              tx.Execute("PRAGMA user_version = " & SchemaVersion)
                          End Sub)
        End If
    End Sub

    Private Function ReadResource(name As String) As String
        Dim asm As Assembly = Assembly.GetExecutingAssembly()
        Dim full As String = asm.GetManifestResourceNames().First(Function(n) n.EndsWith(name, StringComparison.OrdinalIgnoreCase))
        Using sr As New StreamReader(asm.GetManifestResourceStream(full))
            Return sr.ReadToEnd()
        End Using
    End Function

    ' Parameters are positional: the first value is @p0, the second @p1 and so on.
    Private Function BuildCommand(cn As SQLiteConnection, sql As String, values As Object()) As SQLiteCommand
        Dim cmd As New SQLiteCommand(sql, cn)
        For i As Integer = 0 To values.Length - 1
            cmd.Parameters.AddWithValue("@p" & i, If(values(i), DBNull.Value))
        Next
        Return cmd
    End Function

    Public Function Query(sql As String, ParamArray values As Object()) As DataTable
        Using cn As SQLiteConnection = OpenConnection(), cmd As SQLiteCommand = BuildCommand(cn, sql, values), da As New SQLiteDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            Return dt
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray values As Object()) As Object
        Using cn As SQLiteConnection = OpenConnection(), cmd As SQLiteCommand = BuildCommand(cn, sql, values)
            Return cmd.ExecuteScalar()
        End Using
    End Function

    Public Function Execute(sql As String, ParamArray values As Object()) As Integer
        Using cn As SQLiteConnection = OpenConnection(), cmd As SQLiteCommand = BuildCommand(cn, sql, values)
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    ''' <summary>Runs several statements as one unit: either all of them are saved or none.</summary>
    Public Sub InTransaction(work As Action(Of DbTransactionScope))
        Using cn As SQLiteConnection = OpenConnection(), tx As SQLiteTransaction = cn.BeginTransaction()
            work(New DbTransactionScope(cn))
            tx.Commit()
        End Using
    End Sub

    Public Class DbTransactionScope
        Private ReadOnly _cn As SQLiteConnection

        Friend Sub New(cn As SQLiteConnection)
            _cn = cn
        End Sub

        Public Function Execute(sql As String, ParamArray values As Object()) As Integer
            Using cmd As SQLiteCommand = BuildCommand(_cn, sql, values)
                Return cmd.ExecuteNonQuery()
            End Using
        End Function

        Public Function Scalar(sql As String, ParamArray values As Object()) As Object
            Using cmd As SQLiteCommand = BuildCommand(_cn, sql, values)
                Return cmd.ExecuteScalar()
            End Using
        End Function
    End Class

    Public Function ToDbDate(value As Date) As String
        Return value.ToString(DbDateFormat, CultureInfo.InvariantCulture)
    End Function

    Public Function FromDbDate(value As Object) As Date
        Return Date.ParseExact(value.ToString(), DbDateFormat, CultureInfo.InvariantCulture)
    End Function

    Public Function DisplayDate(value As Object) As String
        Return FromDbDate(value).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
    End Function

End Module
