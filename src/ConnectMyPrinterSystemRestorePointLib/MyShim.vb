' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* member
' CreateRestorePointClass.vb calls is reproduced here with faithful behavior:
'   My.Computer.Registry.LocalMachine -> HKEY_LOCAL_MACHINE
' (My.Resources.trenn resolves through the linked My Project designer + the
' embedded Resources.resx — no shim needed for it.)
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
        Friend ReadOnly Property LocalMachine() As Microsoft.Win32.RegistryKey
            Get
                Return Microsoft.Win32.Registry.LocalMachine
            End Get
        End Property
    End Class

End Namespace