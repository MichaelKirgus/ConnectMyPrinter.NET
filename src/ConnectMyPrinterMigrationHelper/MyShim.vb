' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' MigrationHelper.vb calls are reproduced here with faithful behavior:
'   My.Computer.FileSystem.DeleteFile(path, uiOption, recycleOption)
'       -> delete a file; throws when the file does not exist (matches the
'          legacy My Computer strictness). The legacy RecycleOption is
'          DeletePermanently at the only call site, so a plain delete is
'          behavior-identical; UIOption.OnlyErrorDialogs only affects dialog
'          suppression, and exceptions propagate here either way.
'   My.Computer.FileSystem.DeleteDirectory(path, deleteDirOption, recycleOption)
'       -> recursive delete when deleteDirOption = DeleteAllContents (the only
'          value the call site uses); any other option value maps to a
'          non-recursive delete, which throws IOException on non-empty dirs.
'          (DeleteDirectoryOption has no ThrowIfDirectoryNotEmpty member in the
'          .NET 10 Microsoft.VisualBasic.FileIO surface — verified by compiler.)
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property FileSystem() As ComputerFileSystem
            Get
                Return New ComputerFileSystem()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerFileSystem
        Friend Sub DeleteFile(fileName As String,
                              uiOption As Microsoft.VisualBasic.FileIO.UIOption,
                              recycleOption As Microsoft.VisualBasic.FileIO.RecycleOption)
            If fileName Is Nothing Then
                Throw New ArgumentNullException(NameOf(fileName))
            End If
            If Not System.IO.File.Exists(fileName) Then
                Throw New System.IO.FileNotFoundException(fileName)
            End If
            System.IO.File.Delete(fileName)
        End Sub

        Friend Sub DeleteDirectory(directoryPath As String,
                                   deleteDirectoryOption As Microsoft.VisualBasic.FileIO.DeleteDirectoryOption,
                                   recycleOption As Microsoft.VisualBasic.FileIO.RecycleOption)
            If directoryPath Is Nothing Then
                Throw New ArgumentNullException(NameOf(directoryPath))
            End If
            If Not System.IO.Directory.Exists(directoryPath) Then
                Throw New System.IO.DirectoryNotFoundException(directoryPath)
            End If
            Dim recursive As Boolean =
                deleteDirectoryOption = Microsoft.VisualBasic.FileIO.DeleteDirectoryOption.DeleteAllContents
            System.IO.Directory.Delete(directoryPath, recursive)
        End Sub
    End Class

End Namespace