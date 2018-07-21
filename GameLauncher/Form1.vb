Public Class Form1
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Label1.Visible = False
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False
        Button1.Visible = False
        Label2.Visible = True
        Label2.Text = "Launching The Sims 4 game..."
        Timer1.Enabled = True
        Try
            System.Diagnostics.Process.Start("E:\Games\The Sims 4\Game\Bin\TS4.exe")
        Catch ex As Exception
            Label1.Visible = False
            Button2.Visible = False
            Button3.Visible = False
            Button4.Visible = False
            Button1.Visible = False
            Label2.Visible = True
            Label2.Text = "Couldn't find game"
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label1.Visible = True
        Button2.Visible = True
        Button3.Visible = True
        Button4.Visible = True
        Button1.Visible = True
        Me.BackgroundImage = My.Resources.BackroundGame
        Label2.Visible = False
        Timer1.Enabled = False
        My.Computer.Audio.Play(My.Resources.A2, AudioPlayMode.BackgroundLoop)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        My.Computer.Audio.Play(My.Resources.activation, AudioPlayMode.Background)
        Label1.Visible = False
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False
        Button1.Visible = False
        Label2.Visible = True
        Label2.Text = "Launching SimCity game..."
        Timer1.Enabled = True
        Try
            System.Diagnostics.Process.Start("E:\Games\Mr DJ\Simcity\SimCity\SimCity.exe")
        Catch ex As Exception
            Label1.Visible = False
            Button2.Visible = False
            Button3.Visible = False
            Button4.Visible = False
            Button1.Visible = False
            Label2.Visible = True
            Label2.Text = "Couldn't find game"
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        My.Computer.Audio.Play(My.Resources.A1, AudioPlayMode.Background)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Label1.Visible = False
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False
        Button1.Visible = False
        Label2.Visible = True
        Label2.Text = "Launching Euro Truck Simulator 2 game..."
        Timer1.Enabled = True
        Try
            System.Diagnostics.Process.Start("E:\Games\Euro Truck Simulator 2\bin\win_x86\eurotrucks2")
        Catch ex As Exception
            Label1.Visible = False
            Button2.Visible = False
            Button3.Visible = False
            Button4.Visible = False
            Button1.Visible = False
            Label2.Visible = True
            Label2.Text = "Couldn't find game"
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim msgresult As DialogResult = MessageBox.Show("Want to close the game launcher?", _
"Closing Launcher", _
MessageBoxButtons.YesNo, _
MessageBoxIcon.Question, _
MessageBoxDefaultButton.Button2)
        If msgresult = MsgBoxResult.Yes Then
            Label1.Visible = False
            Button2.Visible = False
            Button3.Visible = False
            Button4.Visible = False
            Button1.Visible = False
            Label2.Visible = True
            Label2.Text = "Closing console..."
            Timer2.Enabled = True

        ElseIf msgresult = MsgBoxResult.No Then

        End If
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        End
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class
