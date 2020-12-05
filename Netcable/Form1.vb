Imports AxAXVLC
Imports MySql.Data.MySqlClient
Imports System.Runtime.InteropServices
Public Class Form1
    'Project created at 5th December 2020 at 12:12PM as v1.0
    Dim softwareversion As String = "1.8.15"
    Dim isbeta As Boolean = False
    Public connector As New MySqlConnection
    Private server As String = "freedb.tech"
    Private dbusername As String = "freedbtech_Netcable_Admin"
    Private password As String = "Shannonfonseka2003"
    Private database As String = "freedbtech_Netcable"
    Private concat_connect As String = "server=" & server & "; user id=" & dbusername & "; password=" & password & "; database= " & database
    Dim noofarrayitems = 1999
    'arrays start here
    Public channel_id(noofarrayitems) As String 'Position - 0
    Public channel_name(noofarrayitems) As String 'Position - 1
    Public channel_logo(noofarrayitems) As String 'Position - 2
    Public channel_extras(noofarrayitems) As String 'Position - 3 eg:[TV][TS][HD][DVR][SURR][E]
    Public channel_description(noofarrayitems) As String 'Position - 4
    Public channel_primary_link(noofarrayitems) As String 'Position - 5
    Public channel_secondary_link(noofarrayitems) As String 'Position - 6
    'arrays finish here
    Dim playstate = "paused"
    Dim already_loaded = False 'means the show and hide panel so that the animation loads smoother
    Dim hq = False
    Dim pip_enabled = False
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.WindowState = FormWindowState.Maximized
        'Me.FormBorderStyle = FormBorderStyle.None
        lblVersion.Text = "V" + softwareversion.ToString
        If isbeta = True Then
            lblNetcable.Text += " BETA"
            lblNetcable.Size = New Point(176, 30)
            lblVersion.Text += " - [UNRELEASED]"
            Me.Text = (lblNetcable.Text + " " + lblVersion.Text).ToLower
        End If

        loadnetcableUI()
    End Sub
    Private Sub EstablishConn()
        connector.ConnectionString = concat_connect.ToString
        Try
            connector.Open()
        Catch ex As Exception
            btnReloadUI.Enabled = True
            'MsgBox(ex.Message & vbNewLine & "Check your connection.", MsgBoxStyle.Critical, "Can not connect to the Database")
            'Application.Exit()            
            If ex.Message.Contains("Unable to connect") Then
                showerror("Woops! No internet! Try connecting to another network and open Netcable again.")
            ElseIf ex.Message.Contains("timeout") Then
                showerror("Session expired/server not responding. Connect to another network which has a faster network connection and open Netcable again. If that didn't work then our server is not responding, try again by waiting for an hour or so.")
            Else
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Can not connect to the Database")
                showerror("bug")
            End If
        End Try
    End Sub 'generates a bridge(connection) with the sql server
    Private Sub loadnetcableUI()
        panelHeader.Size = New Point(1905, 30)
        axVideoPlayer.Hide()
        panelHeader.Hide()
        picbxBase.Hide()
        picbxLogo.Show()
        prgrssMain.Show()
        panelInfo.Hide()
        prgrssMain.BackColor = Color.Black
        picbxLogo.Location = New Point((Width - picbxLogo.Width) / 2, (Height - picbxLogo.Height) / 2)
        prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 1.1)
        panelChannels.Hide()
        panelControlBar.Hide()
    End Sub 'load the netcable program from the start
    Private Sub showerror(errortext As String)
        If errortext = "bug" Then
            errortext = "Netcable found a bug! This was added to the log file."
        End If
        picbxLogo.Hide()
        axVideoPlayer.playlist.stop()
        bunifuTransition.ShowSync(picbxBase, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.HideSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
        panelControlBar.Hide()
        panelChannels.Hide()
        prgrssMain.Hide()
        lblInfo.Text = errortext.ToString
        bunifuTransition.ShowSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
    End Sub 'shows the info panel and hides all ui elements
    Private Sub showloadscr(text As String)
        prgrssMain.Hide()
        picbxLogo.Hide()
        prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 2)
        prgrssMain.BackColor = Color.FromArgb(64, 64, 64)
        btnReloadPlayback.Enabled = False
        btnShowControls.Enabled = False
        btnReloadUI.Enabled = False
        panelControlBar.Size = New Point(997, 300)
        panelChannels.Size = New Point(997, 600)
        panelControlBar.Hide()
        panelChannels.Hide()
        playstate = "paused"
        btnPlay.Image = My.Resources.large_pause
        already_loaded = False
        hq = False
        btnHQ.Image = My.Resources.large_hq
        lblInfo.Text = text.ToString
        panelHeader.Size = New Point(1905, 1)
        panelHeader.Show()
        'bunifuTransition.ShowSync(panelHeader, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.ShowSync(picbxBase, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.ShowSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.ShowSync(prgrssMain, False, BunifuAnimatorNS.Animation.Transparent)
        tmrGetChannels.Enabled = True

    End Sub 'hides all ui elements except the circularprogressbar
    Private Sub showchannelsafterload()
        bunifuTransition.HideSync(prgrssMain, False, BunifuAnimatorNS.Animation.Transparent)
        showinfopanel("Nothing streaming right now. Select a channel from the list and start playing...")
        panelChannels.Show()
        panelChannels.Hide()
        bunifuTransition.ShowSync(panelChannels, False)
        lblChannels.Show()
        lstviewChannels.Show()
        picbxChannels.Show()
        btnReloadUI.Enabled = True
        'btnChannelsHide.Show()
    End Sub 'shows the entire ui elements
    Private Sub showinfopanel(text As String)
        bunifuTransition.HideSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
        lblInfo.Text = text.ToString
        bunifuTransition.ShowSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
    End Sub 'shows the infopanel
    Private Sub hideinfopanel()
        bunifuTransition.HideSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
    End Sub 'hides the infopanel
    Private Sub getchannels()
        lstviewChannels.Items.Clear()
        imagelstChannelLogos.Images.Clear()
        EstablishConn()
        Try
            Dim command As New MySqlCommand("SELECT * FROM netcableChannels", connector)
            Dim channelreader As MySqlDataReader
            channelreader = command.ExecuteReader
            Dim index As Integer = 0
            While channelreader.Read()
                channel_id(index) = channelreader(0).ToString
                channel_name(index) = channelreader(1).ToString
                channel_logo(index) = channelreader(2).ToString
                channel_extras(index) = channelreader(3).ToString
                channel_description(index) = channelreader(4).ToString
                channel_primary_link(index) = channelreader(5).ToString
                channel_secondary_link(index) = channelreader(6).ToString
                If channel_logo(index) = "noimage" Or channel_logo(index) = "" Then
                    imagelstChannelLogos.Images.Add(My.Resources.netcableNoImage)
                Else
                    Dim mems As System.IO.MemoryStream = New System.IO.MemoryStream(Convert.FromBase64String(channelreader(2).ToString))
                    imagelstChannelLogos.Images.Add(Drawing.Image.FromStream(mems))
                End If
                lstviewChannels.Items.Add(channelreader(1).ToString, index)
                index += 1
            End While
            channelreader.Close()
            connector.Close()
            showchannelsafterload()
            'lstbxChannels.SelectedIndex = 0
            lstviewChannels.Focus()
        Catch ex As Exception

        End Try
    End Sub 'gets the channel from server an adds them to the list and the relavant arrays
    Private Sub load_channel_to_player()
        prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 2)
        btnPlay.Image = My.Resources.large_pause
        playstate = "paused"
        btnReloadPlayback.Enabled = False
        btnShowControls.Enabled = False
        picbxDVR.Hide()
        picbxExplicit.Hide()
        picbxQuality.Hide()
        picbxSurroundSound.Hide()
        picbxTimeshift.Hide()
        btnPlay.Hide()
        btnMiniPlayer.Hide()
        btn10.Hide()
        btn30.Hide()
        btnHQ.Hide()
        prgrssMain.Hide()
        Dim index = lstviewChannels.FocusedItem.Index
        'ready all data
        Try
            If channel_name(index) <> lblChannelName.Text Then
                btnHQ.Image = My.Resources.large_hq
                axVideoPlayer.playlist.stop()
                hq = False
            End If
            lblChannelName.Text = channel_name(index).ToString
            lblDesc.Text = channel_description(index).ToString
            If channel_extras(index).Contains("[TV]") Then
                picbxType.Image = My.Resources.small_tv
                prgrssMain.BackColor = Color.Black
                btnShowControls.Enabled = True
                btnStop.Focus()
                ToolTip1.SetToolTip(picbxType, "TV channel")
                btnMiniPlayer.Show()
                axVideoPlayer.Show()
            End If
            If channel_extras(index).Contains("[FM]") Then
                picbxType.Image = My.Resources.small_radio
                prgrssMain.BackColor = Color.FromArgb(64, 64, 64)
                btnPlay.Focus()
                ToolTip1.SetToolTip(picbxType, "Radio channel")
                axVideoPlayer.Hide()
            End If
            If channel_extras(index).Contains("[TS]") Then
                picbxTimeshift.Show()
                btnPlay.Show()
                btn10.Show()
                btn30.Show()
                btnPlay.Focus()
            End If
            If channel_extras(index).Contains("[HD]") Then
                picbxQuality.Show()
                btnHQ.Show()
                ToolTip1.SetToolTip(picbxQuality, "Available in HD")
            End If
            If channel_extras(index).Contains("[SURR]") Then
                picbxSurroundSound.Show()
            End If
            If channel_extras(index).Contains("[DVR]") Then
                picbxDVR.Show()
            End If
            If channel_extras(index).Contains("[E]") Then
                picbxExplicit.Show()
            End If
            If channel_secondary_link(index).Contains("nolink") Then
                btnHQ.Hide()
                ToolTip1.SetToolTip(picbxQuality, "Only HD")
            End If

            'check some stream data
            If channel_primary_link(index) = "nolink" Or channel_primary_link(index) = "" Then
                showerror("Sorry, this channel cannot be played because the playback link is missing, removed or revoked, try playing the channel later, in the meantime select another channel...")
                panelChannels.Show()
            Else
                'show the panelBar panel
                bunifuTransition.HideSync(panelChannels, False)
                bunifuTransition.HideSync(panelInfo, False, BunifuAnimatorNS.Animation.Transparent)
                'bunifuTransition.DefaultAnimation.TransparencyCoeff = 1
                If channel_extras(index).Contains("[FM]") Then
                    bunifuTransition.ShowSync(picbxBase, False, BunifuAnimatorNS.Animation.Transparent)
                Else
                    bunifuTransition.HideSync(picbxBase, False, BunifuAnimatorNS.Animation.Transparent)
                End If
                If already_loaded = False Then
                    panelControlBar.Show()
                    panelControlBar.Hide()
                    already_loaded = True
                End If
                If channel_extras(index).Contains("[TV]") Then
                    panelChannels.Hide()
                    panelControlBar.Hide()
                    show_hide_panelControlBar()
                Else
                    bunifuTransition.ShowSync(panelControlBar, False)
                End If
                'ready and play the stream (default stream the primary link) 
                btnReloadPlayback.Enabled = True
                axVideoPlayer.playlist.items.clear()
                axVideoPlayer.playlist.add(channel_primary_link(index))
                axVideoPlayer.playlist.play()
                btnStop.Focus()
                btnPlay.Focus()
            End If
        Catch ex As Exception
            If ex.Message.ToString.Contains("Index") Then
                showinfopanel("Select a channel...")
            Else
                showerror("bug")
            End If
        End Try
    End Sub 'loads the selected channel to the player

    Private Sub btnSubmit_click(sender As Object, e As EventArgs)
        Process.Start("https://forms.gle/bBHVoTQMDRtP8dTx5")
    End Sub

    Private Sub tmrStartup_Tick(sender As Object, e As EventArgs) Handles tmrGetChannels.Tick
        tmrGetChannels.Enabled = False
        getchannels()
    End Sub

    Private Sub lstbxChannels_DoubleClick(sender As Object, e As EventArgs)
        'load_channel_to_player()
    End Sub

    Private Sub axVideoPlayer_ClickEvent(sender As Object, e As EventArgs) Handles axVideoPlayer.ClickEvent
        show_hide_panelControlBar()
    End Sub
    Private Sub show_hide_panelControlBar()
        If pip_enabled = False Then
            bunifuTransition.HideSync(panelChannels, False)
            If panelControlBar.Visible = True Then
                bunifuTransition.HideSync(panelControlBar, False)
            Else
                bunifuTransition.ShowSync(panelControlBar, False)
            End If
        Else
            If panelInfo.Visible = True Then
                tmrInfopanelhide.Enabled = False
                hideinfopanel()
            Else
                tmrInfopanelhide.Enabled = True
                showinfopanel("You are in miniplayer mode. Click here or press Alt + F4 to exit miniplayer mode...")
            End If
        End If
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        'prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 2)
        'Me.WindowState = FormWindowState.Maximized
    End Sub

    <DllImport("user32.dll", SetLastError:=True, CharSet:=CharSet.Auto)> Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal Msg As UInteger, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr
    End Function

    Const WM_APPCOMMAND As UInteger = &H319
    Const APPCOMMAND_VOLUME_UP As UInteger = &HA
    Const APPCOMMAND_VOLUME_DOWN As UInteger = &H9
    Const APPCOMMAND_VOLUME_MUTE As UInteger = &H8

    Private Sub btnVolumeDown_Click(sender As Object, e As EventArgs) Handles btnVolumeDown.Click
        SendMessage(Me.Handle, WM_APPCOMMAND, &H30292, APPCOMMAND_VOLUME_DOWN * &H10000)
    End Sub

    Private Sub btnVolumeUp_Click(sender As Object, e As EventArgs) Handles btnVolumeUp.Click
        SendMessage(Me.Handle, WM_APPCOMMAND, &H30292, APPCOMMAND_VOLUME_UP * &H10000)
    End Sub

    Private Sub btnVolumeMute_Click(sender As Object, e As EventArgs) Handles btnVolumeMute.Click
        SendMessage(Me.Handle, WM_APPCOMMAND, &H200EB0, APPCOMMAND_VOLUME_MUTE * &H10000)
    End Sub

    Private Sub btnChannels_Click(sender As Object, e As EventArgs) Handles btnChannels.Click
        btnChannelsHide.Show()
        lstviewChannels.Show()
        bunifuTransition.HideSync(panelControlBar, False)
        bunifuTransition.ShowSync(panelChannels, False)
        lstviewChannels.Focus()
    End Sub

    Private Sub btnChannelsHide_Click(sender As Object, e As EventArgs) Handles btnChannelsHide.Click
        bunifuTransition.HideSync(panelChannels, False)
        bunifuTransition.ShowSync(panelControlBar, False)
        btnStop.Focus()
        btnPlay.Focus()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        If pip_enabled = False Then
            End
        Else
            btnMiniPlayer_Click(sender, e)
        End If
    End Sub


    Private Sub axVideoPlayer_MediaPlayerBuffering(sender As Object, e As DVLCEvents_MediaPlayerBufferingEvent) Handles axVideoPlayer.MediaPlayerBuffering
        If e.cache < 100 Then
            bunifuTransition.ShowSync(prgrssMain, False, BunifuAnimatorNS.Animation.Transparent)
        Else
            bunifuTransition.HideSync(prgrssMain, False, BunifuAnimatorNS.Animation.Transparent)
            hideinfopanel()
            If channel_extras(lstviewChannels.FocusedItem.Index).Contains("[TV]") Then
                bunifuTransition.HideSync(panelControlBar, False)
            End If
        End If
    End Sub

    Private Sub btnHQ_Click(sender As Object, e As EventArgs) Handles btnHQ.Click
        If hq = False Then
            hq = True
            btnHQ.Image = My.Resources.large_hq_select
            axVideoPlayer.playlist.stop()
            axVideoPlayer.playlist.items.clear()
            axVideoPlayer.playlist.add(channel_secondary_link(lstviewChannels.FocusedItem.Index))
            axVideoPlayer.playlist.play()
            showinfopanel("Streaming in high quality...")
            'lblDesc.Text = channel_secondary_link(lstbxChannels.SelectedIndex)
        Else
            hq = False
            btnHQ.Image = My.Resources.large_hq
            axVideoPlayer.playlist.stop()
            axVideoPlayer.playlist.items.clear()
            axVideoPlayer.playlist.add(channel_primary_link(lstviewChannels.FocusedItem.Index))
            axVideoPlayer.playlist.play()
            showinfopanel("Streaming in normal quality...")
            'lblDesc.Text = channel_primary_link(lstbxChannels.SelectedIndex)
        End If
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        player_stop()
        showinfopanel("Stream stopped by you. Select a channel from the list and start playing...")
    End Sub
    Private Sub player_stop()
        btnChannelsHide.Hide()
        axVideoPlayer.playlist.stop()
        axVideoPlayer.playlist.items.clear()
        bunifuTransition.HideSync(panelControlBar, False)
        bunifuTransition.HideSync(prgrssMain, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.ShowSync(picbxBase, False, BunifuAnimatorNS.Animation.Transparent)
        bunifuTransition.ShowSync(panelChannels, False)
        btnReloadPlayback.Enabled = False
        btnShowControls.Enabled = False
        btnHQ.Image = My.Resources.large_hq
        hq = False
        btnPlay.Image = My.Resources.large_pause
        playstate = "paused"
        lstviewChannels.Show()
    End Sub

    Private Sub axVideoPlayer_MediaPlayerEncounteredError(sender As Object, e As EventArgs) Handles axVideoPlayer.MediaPlayerEncounteredError
        player_stop()
        showinfopanel("Stream stopped by Netcable. No internet. Connect to another faster network and try again, if that's not the case then the channel is offline.")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnMinimise_Click(sender As Object, e As EventArgs) Handles btnMinimise.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub ShowControlPanelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnShowControls.Click
        bunifuTransition.HideSync(panelChannels, False)
        bunifuTransition.ShowSync(panelControlBar, False)
    End Sub

    Private Sub ReloadUIToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnReloadUI.Click
        'code from the stop button
        btnChannelsHide.Hide()
        axVideoPlayer.playlist.stop()
        axVideoPlayer.playlist.items.clear()
        'end of stop code        
        For i = 0 To 1999
            channel_id(i) = ""
            channel_name(i) = ""
            channel_logo(i) = ""
            channel_extras(i) = ""
            channel_description(i) = ""
            channel_primary_link(i) = ""
            channel_secondary_link(i) = ""
        Next
        loadnetcableUI()
        'showloadscr("Hang tight! We are getting the streams real quick!")
        tmrStart.Enabled = True
    End Sub

    Private Sub tmrStart_Tick(sender As Object, e As EventArgs) Handles tmrStart.Tick
        tmrStart.Enabled = False
        If Width >= 1360 And Height >= 768 Then
            showloadscr("Hang tight! We are getting the streams real quick!")
        Else
            panelHeader.Show()
            panelHeader_Hide()
            showerror("The minimum resolution Netcable need is 1360x768. To avoid UI elements to bleed off the screen or seeing oversized texts, switch to another monitor with the required resolution or change current resolution to the required resolution.")
        End If
    End Sub

    Private Sub panelHeader_MouseEnter(sender As Object, e As EventArgs) Handles panelHeader.MouseEnter
        panelHeader.Size = New Point(Width, 30)
        btnClose.Show()
        btnMinimise.Show()
        lblNetcable.Show()
        lblVersion.Show()
    End Sub
    Private Sub panelHeader_Hide()
        panelHeader.Size = New Point(Width, 1)
        btnClose.Hide()
        btnMinimise.Hide()
        lblNetcable.Hide()
        lblVersion.Hide()
    End Sub

    Private Sub btnClose_MouseEnter(sender As Object, e As EventArgs) Handles btnClose.MouseEnter
        panelHeader_MouseEnter(sender, e)
    End Sub

    Private Sub btnMinimise_MouseEnter(sender As Object, e As EventArgs) Handles btnMinimise.MouseEnter
        panelHeader_MouseEnter(sender, e)
    End Sub

    Private Sub lblNetcable_MouseEnter(sender As Object, e As EventArgs) Handles lblNetcable.MouseEnter
        panelHeader_MouseEnter(sender, e)
    End Sub

    Private Sub lblVersion_MouseEnter(sender As Object, e As EventArgs) Handles lblVersion.MouseEnter
        panelHeader_MouseEnter(sender, e)
    End Sub

    Private Sub btnPlay_Click(sender As Object, e As EventArgs) Handles btnPlay.Click
        player_playbutton()
    End Sub
    Private Sub player_playbutton()
        If playstate = "paused" Then
            'play
            btnPlay.Image = My.Resources.large_play
            axVideoPlayer.playlist.pause()
            playstate = "playing"
            showinfopanel("Paused by you...")
        Else
            'pause
            btnPlay.Image = My.Resources.large_pause
            axVideoPlayer.playlist.play()
            playstate = "paused"
            hideinfopanel()
        End If
    End Sub

    Private Sub picbxBase_MouseEnter(sender As Object, e As EventArgs) Handles picbxBase.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub panelInfo_MouseEnter(sender As Object, e As EventArgs) Handles panelInfo.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub axVideoPlayer_MouseMoveEvent(sender As Object, e As DVLCEvents_MouseMoveEvent) Handles axVideoPlayer.MouseMoveEvent
        panelHeader_Hide()
    End Sub

    Private Sub lstviewChannels_MouseClick(sender As Object, e As MouseEventArgs) Handles lstviewChannels.MouseClick
        If e.Button = Windows.Forms.MouseButtons.Left Then
            If Not lstviewChannels.FocusedItem.Index = -1 Then
                player_stop()
                load_channel_to_player()
            End If
        End If
    End Sub

    Private Sub btnReloadPlayback_Click(sender As Object, e As EventArgs) Handles btnReloadPlayback.Click
        '        lstviewChannels.Hide()
        '     btnStop_Click(sender, e)
        '       lstviewChannels.Hide()
        bunifuTransition.HideSync(panelControlBar, False)
        load_channel_to_player()
    End Sub

    Private Sub panelChannels_MouseEnter(sender As Object, e As EventArgs) Handles panelChannels.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub panelControlBar_MouseEnter(sender As Object, e As EventArgs) Handles panelControlBar.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub picbxInfo_MouseEnter(sender As Object, e As EventArgs) Handles picbxInfo.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub lblInfo_MouseEnter(sender As Object, e As EventArgs) Handles lblInfo.MouseEnter
        panelHeader_Hide()
    End Sub

    Private Sub btnMiniPlayer_Click(sender As Object, e As EventArgs) Handles btnMiniPlayer.Click
        If pip_enabled = False Then
            pip_enabled = True
            FormBorderStyle = FormBorderStyle.None
            WindowState = FormWindowState.Normal
            Size = New Size(451, 253)
            Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Width), (Screen.PrimaryScreen.WorkingArea.Height - Height))
            prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 2)
            Me.TopMost = True
            panelControlBar.Hide()
            panelHeader.Hide()
            showinfopanel("You are in miniplayer mode. Click here or press Alt + F4 to exit miniplayer mode...")
            'Me.Opacity = 0.1 + My.Settings.settingsOpacity / 100
            tmrInfopanelhide.Enabled = True
        Else
            pip_enabled = False
            Me.TopMost = False
            WindowState = FormWindowState.Maximized
            Me.Opacity = 100
            panelControlBar.Show()
            panelHeader.Show()
            panelInfo.Hide()
            tmrInfopanelhide.Enabled = False
            prgrssMain.Location = New Point((Width - prgrssMain.Width) / 2, (Height - prgrssMain.Height) / 2)
        End If
    End Sub

    Private Sub lblInfo_Click(sender As Object, e As EventArgs) Handles lblInfo.Click
        If pip_enabled = True Then
            Me.Close()
        End If
    End Sub

    Private Sub tmrInfopanelhide_Tick(sender As Object, e As EventArgs) Handles tmrInfopanelhide.Tick
        tmrInfopanelhide.Enabled = False
        hideinfopanel()
    End Sub
End Class