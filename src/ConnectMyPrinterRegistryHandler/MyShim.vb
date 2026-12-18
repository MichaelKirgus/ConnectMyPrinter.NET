' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' RegistryHandler.vb calls are reproduced here with faithful behavior:
'   My.Computer.Registry.Users       -> HKEY_USERS
'   My.Computer.Registry.LocalMachine -> HKEY_LOCAL_MACHINE
'   My.Computer.Registry.CurrentUser -> HKEY_CURRENT_USER (provided for
'       consistency with the other Registry shims; not currently called)
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property Registry() As ComputerRegistry
            Get
                Return New ComputerRegistry()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerRegistry
        Friend ReadOnly Property Users() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.Users
            End Get
        End Property
        Friend ReadOnly Property LocalMachine() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.LocalMachine
            End Get
        End Property
        Friend ReadOnly Property CurrentUser() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.CurrentUser
            End Get
        End Property
    End Class

End Namespace