' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' MUISettingsHandler.vb calls are reproduced here with faithful behavior:
'   My.Computer.FileSystem.SpecialDirectories.AllUsersApplicationData
'       -> Environment.SpecialFolder.CommonApplicationData (%PROGRAMDATA%)
'   My.Computer.FileSystem.SpecialDirectories.CurrentUserApplicationData
'       -> Environment.SpecialFolder.ApplicationData (%APPDATA%)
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
        Friend ReadOnly Property SpecialDirectories() As SpecialDirectoriesHolder
            Get
                Return New SpecialDirectoriesHolder()
            End Get
        End Property
    End Class

    Friend NotInheritable Class SpecialDirectoriesHolder
        Friend ReadOnly Property AllUsersApplicationData() As String
            Get
                Return System.Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData)
            End Get
        End Property
        Friend ReadOnly Property CurrentUserApplicationData() As String
            Get
                Return System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData)
            End Get
        End Property
    End Class

End Namespace