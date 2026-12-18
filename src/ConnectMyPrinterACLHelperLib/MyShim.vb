' ---------------------------------------------------------------------------
' SDK-style port shim — ADDITIVE file; legacy sources stay read-only.
' The old-style .NET Framework project system synthesized the My namespace at
' build time. SDK-style VB projects have no such mechanism, so the My.* member
' HelperFunctions.vb calls is reproduced here with faithful behavior:
'   My.Computer.Name -> machine name (Environment.MachineName; the value the
'                       legacy My namespace returned for ACL name building)
' ---------------------------------------------------------------------------
Namespace My

    Friend NotInheritable Class Computer
        Friend Shared ReadOnly Property Name() As String
            Get
                Return Environment.MachineName
            End Get
        End Property
    End Class

End Namespace