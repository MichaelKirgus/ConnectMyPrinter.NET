' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' ManageDriverPackages.vb calls are reproduced here with faithful behavior:
'   My.Computer.Registry.LocalMachine       -> HKEY_LOCAL_MACHINE
'   My.Computer.FileSystem.DeleteFile(path) -> delete a file; throws when the
'       file does not exist (matches the legacy My Computer strictness; the
'       call sites already run inside broad try/catch, so observable behavior
'       is unchanged)
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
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
    End Class

End Namespace