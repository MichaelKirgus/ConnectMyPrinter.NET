'Copyright (C) 2016-2019 Michael Kirgus
'This program is free software; you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation; either version 2 of the License, or (at your option) any later version.
'This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.
'You should have received a copy of the GNU General Public License along with this program; if not, see <https://www.gnu.org/licenses>.
<Serializable> Public Class RemoteFileClass
    ''' <summary>
    ''' Defines a custom settings file for the application settings. By default the AppSettings.xml in the application directory is loaded.
    ''' </summary>
    Public Property CustomAppSettingsFile As String = ""
    ''' <summary>
    ''' Actions that are executed before connecting and disconnecting printers.
    ''' </summary>
    Public Property Preactions As New List(Of RemoteFileActions)
    ''' <summary>
    ''' Printers that are removed on the client.
    ''' </summary>
    Public Property DisconnectPrinters As New List(Of RemoteFilePrinterDisconnectItem)
    ''' <summary>
    ''' Actions that are executed after connecting, but before disconnecting printers.
    ''' </summary>
    Public Property IntermediateActions As New List(Of RemoteFileActions)
    ''' <summary>
    ''' Printers that should be connected on the client or are already connected on the client.
    ''' </summary>
    Public Property ConnectPrinters As New List(Of RemoteFilePrinterConnectItem)
    ''' <summary>
    ''' Actions that are executed after connecting and disconnecting printers.
    ''' </summary>
    Public Property Postactions As New List(Of RemoteFileActions)
End Class
