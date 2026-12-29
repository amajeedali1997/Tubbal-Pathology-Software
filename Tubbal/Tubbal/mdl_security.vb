Imports System.Security.Cryptography

''' <summary>User accounts. Passwords are stored only as salted PBKDF2 hashes.</summary>
Module mdl_security

    Public Const RoleAdmin As String = "ADMINISTRATOR"
    Public Const MinPasswordLength As Integer = 6
    Private Const Iterations As Integer = 200000

    Public Function HashPassword(password As String) As String
        Dim salt(15) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(salt)
        End Using
        Return Iterations & ":" & Convert.ToBase64String(salt) & ":" & Convert.ToBase64String(Derive(password, salt, Iterations))
    End Function

    Public Function VerifyPassword(password As String, stored As String) As Boolean
        Dim parts As String() = stored.Split(":"c)
        If parts.Length <> 3 Then Return False
        Dim expected As Byte() = Convert.FromBase64String(parts(2))
        Dim actual As Byte() = Derive(password, Convert.FromBase64String(parts(1)), Integer.Parse(parts(0)))
        Dim diff As Integer = expected.Length Xor actual.Length
        For i As Integer = 0 To Math.Min(expected.Length, actual.Length) - 1
            diff = diff Or (expected(i) Xor actual(i))
        Next
        Return diff = 0
    End Function

    Private Function Derive(password As String, salt As Byte(), rounds As Integer) As Byte()
        Using kdf As New Rfc2898DeriveBytes(password, salt, rounds, HashAlgorithmName.SHA256)
            Return kdf.GetBytes(32)
        End Using
    End Function

    Public Function AdminExists() As Boolean
        Return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM tbl_user WHERE usertype=@p0", RoleAdmin)) > 0
    End Function

    Public Function UserExists(username As String) As Boolean
        Return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM tbl_user WHERE username=@p0", username.Trim())) > 0
    End Function

    Public Sub CreateUser(username As String, password As String, dob As Date, role As String)
        Execute("INSERT INTO tbl_user(username, passwordhash, dob, usertype) VALUES(@p0,@p1,@p2,@p3)",
                username.Trim(), HashPassword(password), ToDbDate(dob), role)
    End Sub

    Public Sub SetPassword(username As String, password As String)
        Execute("UPDATE tbl_user SET passwordhash=@p0 WHERE username=@p1", HashPassword(password), username.Trim())
    End Sub

    Public Function CheckLogin(username As String, password As String, role As String) As Boolean
        Dim dt As DataTable = Query("SELECT passwordhash FROM tbl_user WHERE username=@p0 AND usertype=@p1", username.Trim(), role)
        Return dt.Rows.Count = 1 AndAlso VerifyPassword(password, dt.Rows(0)(0).ToString())
    End Function

    ''' <summary>Returns a message describing what is wrong with the new password, or Nothing if it is fine.</summary>
    Public Function PasswordProblem(password As String, confirm As String) As String
        If password.Length < MinPasswordLength Then Return "The password must have at least " & MinPasswordLength & " characters."
        If password <> confirm Then Return "The two passwords do not match."
        Return Nothing
    End Function

End Module
