' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* members
' DistributionHelper.vb calls are reproduced here with faithful behavior:
'   My.Computer.Network.Ping(host, timeoutMillis) -> synchronous ICMP echo;
'       True when the reply status is Success, False otherwise (timeouts and
'       unreachable hosts return False, matching the legacy My Computer
'       behavior; DNS-level failures propagate, as in the legacy implementation).
' All four call sites pass an explicit 1000 ms timeout.
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property Network() As ComputerNetwork
            Get
                Return New ComputerNetwork()
            End Get
        End Property
    End Class

    Friend NotInheritable Class ComputerNetwork
        Friend Function Ping(hostName As String, timeoutMillis As Integer) As Boolean
            If hostName Is Nothing Then
                Throw New ArgumentNullException(NameOf(hostName))
            End If
            Using p As New System.Net.NetworkInformation.Ping()
                Dim reply = p.Send(hostName, timeoutMillis)
                Return reply.Status = System.Net.NetworkInformation.IPStatus.Success
            End Using
        End Function
    End Class

End Namespace