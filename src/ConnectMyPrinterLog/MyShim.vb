' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' Logging.vb calls are reproduced here with faithful behavior:
'   My.Application.Info.Version  -> version of this assembly
'   My.Computer.Info.OSFullName  -> operating system description
'   My.User.Name                 -> current Windows identity (DOMAIN\user)
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Application
        Friend Shared ReadOnly Property Info() As ApplicationInfo
            Get
                Return New ApplicationInfo()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ApplicationInfo
        Friend ReadOnly Property Version() As Version
            Get
                Return System.Reflection.Assembly.GetExecutingAssembly().GetName().Version
            End Get
        End Property
    End Class

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property Info() As ComputerInfo
            Get
                Return New ComputerInfo()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerInfo
        Friend ReadOnly Property OSFullName() As String
            Get
                Return System.Runtime.InteropServices.RuntimeInformation.OSDescription
            End Get
        End Property
    End Class

    Friend NotInheritable Class User
        Friend Shared ReadOnly Property Name() As String
            Get
                Return System.Security.Principal.WindowsIdentity.GetCurrent().Name
            End Get
        End Property
    End Class

End Namespace