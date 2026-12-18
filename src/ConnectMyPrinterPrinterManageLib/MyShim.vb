' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' the legacy sources call are reproduced here with faithful behavior:
'   My.Computer.Name                            -> machine name
'   My.Computer.Registry.CurrentUser/.LocalMachine -> registry roots
'   My.Computer.FileSystem.DeleteFile(path)     -> delete; throws when missing
'       (matches the legacy My Computer strictness)
'   My.Computer.FileSystem.WriteAllText(path, contents, append, encoding)
'                                               -> File.WriteAllText/AppendAllText
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property Name() As String
            Get
                Return Environment.MachineName
            End Get
        End Property
        Friend Shared ReadOnly Property Registry() As ComputerRegistry
            Get
                Return New ComputerRegistry()
            End Get
        End Property
        Friend Shared ReadOnly Property FileSystem() As ComputerFileSystem
            Get
                Return New ComputerFileSystem()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerRegistry
        Friend ReadOnly Property CurrentUser() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.CurrentUser
            End Get
        End Property
        Friend ReadOnly Property LocalMachine() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.LocalMachine
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerFileSystem
        Friend Sub DeleteFile(fileName As String)
            If fileName Is Nothing Then
                Throw New ArgumentNullException(NameOf(fileName))
            End If
            If Not System.IO.File.Exists(fileName) Then
                Throw New System.IO.FileNotFoundException(fileName)
            End If
            System.IO.File.Delete(fileName)
        End Sub

        Friend Sub WriteAllText(fileName As String, contents As String, append As Boolean, encoding As System.Text.Encoding)
            If fileName Is Nothing Then
                Throw New ArgumentNullException(NameOf(fileName))
            End If
            If append Then
                System.IO.File.AppendAllText(fileName, contents, encoding)
            Else
                System.IO.File.WriteAllText(fileName, contents, encoding)
            End If
        End Sub
    End Class

End Namespace