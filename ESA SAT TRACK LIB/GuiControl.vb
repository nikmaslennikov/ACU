Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Text
Imports System.Threading
Imports Microsoft.SqlServer
Public Class GuiControl
    Public Event MessageReceived(sender As GuiControl, data As String)
    Public Shared acuServer As TcpListener
    Public Shared guiClient As TcpClient
    Public Shared acuServerThread As Thread

    Public STR As StreamReader
    Public STW As StreamWriter
    Public isListening As Boolean = True
    Public Shared Sub startServer() 'New()
        acuServer = New TcpListener(IPAddress.Any, guiPort)
        '   Dim server As New TcpListener(IPAddress.Loopback, 8081)

        acuServer.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, True)
        acuServer.Start()
        acuServerThread = New Thread(New ThreadStart(AddressOf runServer))
        acuServerThread.Start()
        serverTried = True
    End Sub
    Private Shared Sub runServer()
        Dim myStream As NetworkStream = Nothing
        guiClient = acuServer.AcceptTcpClient()
        myStream = guiClient.GetStream()
        Try
            ' 
            While myStream IsNot Nothing 'True

                If myStream.DataAvailable Then
                    serverCloseCntr = serverWait
                    guiConnected = True
                    bytesRead = myStream.Read(guiBuffer, 0, guiBuffer.Length) ' Stream.Read(Buffer, 0, Buffer.Length)
                Else
                    If serverCloseCntr > 0 Then
                        serverCloseCntr = serverCloseCntr - 1
                    Else
                        serverTried = False
                        guiConnected = False
                        guiClient?.Close()
                        acuServer.Stop()
                        myStream = Nothing
                        guiConnected = False
                        serverCloseCntr = serverWait
                    End If

                End If
                If guiClient.Connected = True Then 'guiConnected = True And 
                    If sendSts = True Then
                        Try
                            myStream.Write(acuStsMsg, 0, acuStsMsg(1))
                        Catch ex As Exception
                            Dim err As String = ex.ToString
                            MsgBox("GUI is not connected!")
                            serverTried = False
                            guiConnected = False
                            guiClient?.Close()
                            acuServer.Stop()
                        End Try
                        sendSts = False
                    End If
                    If sendInvent = True Then
                        sendInvent = False
                        myStream.Write(acuInvMsg, 0, acuInvMsg(2))
                    End If

                    If sendBbordner = True Then
                        myStream.Write(Cmd_Msg_Data, 0, Cmd_Msg_Data(1))
                        sendBbordner = False
                    End If
                    myStream.Flush()
                    Thread.Sleep(100)
                End If

            End While

        Catch ex As Exception
            Dim err As String = ex.ToString
            MsgBox(err)
            serverTried = False
            guiConnected = False
            guiClient?.Close()
            acuServer.Stop()
            myStream = Nothing
        End Try
    End Sub

End Class
