<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Animation2 As BunifuAnimatorNS.Animation = New BunifuAnimatorNS.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.tmrGetChannels = New System.Windows.Forms.Timer(Me.components)
        Me.bunifuTransition = New BunifuAnimatorNS.BunifuTransition(Me.components)
        Me.panelInfo = New System.Windows.Forms.Panel()
        Me.picbxInfo = New System.Windows.Forms.PictureBox()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.panelControlBar = New System.Windows.Forms.Panel()
        Me.tablepanelChannels = New System.Windows.Forms.TableLayoutPanel()
        Me.flowpanelControlPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnPlay = New System.Windows.Forms.Button()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.btn30 = New System.Windows.Forms.Button()
        Me.btn10 = New System.Windows.Forms.Button()
        Me.btnVolumeMute = New System.Windows.Forms.Button()
        Me.btnVolumeDown = New System.Windows.Forms.Button()
        Me.btnVolumeUp = New System.Windows.Forms.Button()
        Me.btnHQ = New System.Windows.Forms.Button()
        Me.btnMiniPlayer = New System.Windows.Forms.Button()
        Me.btnChannels = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.lblChannelName = New System.Windows.Forms.Label()
        Me.lblDesc = New System.Windows.Forms.Label()
        Me.flowpanelChannelExtraInfo = New System.Windows.Forms.FlowLayoutPanel()
        Me.picbxType = New System.Windows.Forms.PictureBox()
        Me.picbxTimeshift = New System.Windows.Forms.PictureBox()
        Me.picbxQuality = New System.Windows.Forms.PictureBox()
        Me.picbxDVR = New System.Windows.Forms.PictureBox()
        Me.picbxSurroundSound = New System.Windows.Forms.PictureBox()
        Me.picbxExplicit = New System.Windows.Forms.PictureBox()
        Me.panelChannels = New System.Windows.Forms.Panel()
        Me.panelSubmit = New System.Windows.Forms.Panel()
        Me.lblSubmissions = New System.Windows.Forms.Label()
        Me.btnChannelsHide = New System.Windows.Forms.Button()
        Me.lstviewChannels = New System.Windows.Forms.ListView()
        Me.imagelstChannelLogos = New System.Windows.Forms.ImageList(Me.components)
        Me.picbxChannels = New System.Windows.Forms.PictureBox()
        Me.lblChannels = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.panelHeader = New System.Windows.Forms.Panel()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnShowControls = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnReloadUI = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnReloadPlayback = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnMinimise = New System.Windows.Forms.Button()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblNetcable = New System.Windows.Forms.Label()
        Me.axVideoPlayer = New AxAXVLC.AxVLCPlugin2()
        Me.picbxLogo = New System.Windows.Forms.PictureBox()
        Me.prgrssMain = New System.Windows.Forms.PictureBox()
        Me.picbxBase = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.tmrStart = New System.Windows.Forms.Timer(Me.components)
        Me.tmrInfopanelhide = New System.Windows.Forms.Timer(Me.components)
        Me.panelInfo.SuspendLayout()
        CType(Me.picbxInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelControlBar.SuspendLayout()
        Me.tablepanelChannels.SuspendLayout()
        Me.flowpanelControlPanel.SuspendLayout()
        Me.flowpanelChannelExtraInfo.SuspendLayout()
        CType(Me.picbxType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxTimeshift, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxQuality, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxDVR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxSurroundSound, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxExplicit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelChannels.SuspendLayout()
        Me.panelSubmit.SuspendLayout()
        CType(Me.picbxChannels, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelHeader.SuspendLayout()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.axVideoPlayer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.prgrssMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxBase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tmrGetChannels
        '
        Me.tmrGetChannels.Interval = 2500
        '
        'bunifuTransition
        '
        Me.bunifuTransition.AnimationType = BunifuAnimatorNS.AnimationType.VertSlide
        Me.bunifuTransition.Cursor = Nothing
        Animation2.AnimateOnlyDifferences = True
        Animation2.BlindCoeff = CType(resources.GetObject("Animation2.BlindCoeff"), System.Drawing.PointF)
        Animation2.LeafCoeff = 0!
        Animation2.MaxTime = 1.0!
        Animation2.MinTime = 0!
        Animation2.MosaicCoeff = CType(resources.GetObject("Animation2.MosaicCoeff"), System.Drawing.PointF)
        Animation2.MosaicShift = CType(resources.GetObject("Animation2.MosaicShift"), System.Drawing.PointF)
        Animation2.MosaicSize = 0
        Animation2.Padding = New System.Windows.Forms.Padding(0)
        Animation2.RotateCoeff = 0!
        Animation2.RotateLimit = 0!
        Animation2.ScaleCoeff = CType(resources.GetObject("Animation2.ScaleCoeff"), System.Drawing.PointF)
        Animation2.SlideCoeff = CType(resources.GetObject("Animation2.SlideCoeff"), System.Drawing.PointF)
        Animation2.TimeCoeff = 0!
        Animation2.TransparencyCoeff = 2.0!
        Me.bunifuTransition.DefaultAnimation = Animation2
        '
        'panelInfo
        '
        Me.panelInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.panelInfo.Controls.Add(Me.picbxInfo)
        Me.panelInfo.Controls.Add(Me.lblInfo)
        Me.bunifuTransition.SetDecoration(Me.panelInfo, BunifuAnimatorNS.DecorationType.None)
        Me.panelInfo.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelInfo.Location = New System.Drawing.Point(0, 30)
        Me.panelInfo.Name = "panelInfo"
        Me.panelInfo.Size = New System.Drawing.Size(1350, 48)
        Me.panelInfo.TabIndex = 1
        Me.panelInfo.Visible = False
        '
        'picbxInfo
        '
        Me.bunifuTransition.SetDecoration(Me.picbxInfo, BunifuAnimatorNS.DecorationType.None)
        Me.picbxInfo.Dock = System.Windows.Forms.DockStyle.Left
        Me.picbxInfo.Image = Global.Netcable.My.Resources.Resources.small_info
        Me.picbxInfo.Location = New System.Drawing.Point(0, 0)
        Me.picbxInfo.Name = "picbxInfo"
        Me.picbxInfo.Size = New System.Drawing.Size(96, 48)
        Me.picbxInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxInfo.TabIndex = 0
        Me.picbxInfo.TabStop = False
        '
        'lblInfo
        '
        Me.lblInfo.AutoEllipsis = True
        Me.bunifuTransition.SetDecoration(Me.lblInfo, BunifuAnimatorNS.DecorationType.None)
        Me.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInfo.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfo.Location = New System.Drawing.Point(0, 0)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Padding = New System.Windows.Forms.Padding(100, 0, 0, 0)
        Me.lblInfo.Size = New System.Drawing.Size(1350, 48)
        Me.lblInfo.TabIndex = 1
        Me.lblInfo.Text = "Nothing streaming right now. Select a channel from the list and start playing..."
        Me.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'panelControlBar
        '
        Me.panelControlBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.panelControlBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.panelControlBar.Controls.Add(Me.tablepanelChannels)
        Me.bunifuTransition.SetDecoration(Me.panelControlBar, BunifuAnimatorNS.DecorationType.None)
        Me.panelControlBar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelControlBar.Location = New System.Drawing.Point(0, 208)
        Me.panelControlBar.Name = "panelControlBar"
        Me.panelControlBar.Size = New System.Drawing.Size(1350, 320)
        Me.panelControlBar.TabIndex = 0
        '
        'tablepanelChannels
        '
        Me.tablepanelChannels.ColumnCount = 1
        Me.tablepanelChannels.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tablepanelChannels.Controls.Add(Me.flowpanelControlPanel, 0, 3)
        Me.tablepanelChannels.Controls.Add(Me.lblChannelName, 0, 0)
        Me.tablepanelChannels.Controls.Add(Me.lblDesc, 0, 2)
        Me.tablepanelChannels.Controls.Add(Me.flowpanelChannelExtraInfo, 0, 1)
        Me.bunifuTransition.SetDecoration(Me.tablepanelChannels, BunifuAnimatorNS.DecorationType.None)
        Me.tablepanelChannels.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tablepanelChannels.Location = New System.Drawing.Point(0, 0)
        Me.tablepanelChannels.Name = "tablepanelChannels"
        Me.tablepanelChannels.RowCount = 5
        Me.tablepanelChannels.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tablepanelChannels.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tablepanelChannels.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tablepanelChannels.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tablepanelChannels.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.tablepanelChannels.Size = New System.Drawing.Size(1350, 320)
        Me.tablepanelChannels.TabIndex = 0
        '
        'flowpanelControlPanel
        '
        Me.flowpanelControlPanel.AutoSize = True
        Me.flowpanelControlPanel.Controls.Add(Me.btnPlay)
        Me.flowpanelControlPanel.Controls.Add(Me.btnStop)
        Me.flowpanelControlPanel.Controls.Add(Me.btn30)
        Me.flowpanelControlPanel.Controls.Add(Me.btn10)
        Me.flowpanelControlPanel.Controls.Add(Me.btnVolumeMute)
        Me.flowpanelControlPanel.Controls.Add(Me.btnVolumeDown)
        Me.flowpanelControlPanel.Controls.Add(Me.btnVolumeUp)
        Me.flowpanelControlPanel.Controls.Add(Me.btnHQ)
        Me.flowpanelControlPanel.Controls.Add(Me.btnMiniPlayer)
        Me.flowpanelControlPanel.Controls.Add(Me.btnChannels)
        Me.flowpanelControlPanel.Controls.Add(Me.btnSettings)
        Me.bunifuTransition.SetDecoration(Me.flowpanelControlPanel, BunifuAnimatorNS.DecorationType.None)
        Me.flowpanelControlPanel.Location = New System.Drawing.Point(3, 210)
        Me.flowpanelControlPanel.Name = "flowpanelControlPanel"
        Me.flowpanelControlPanel.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.flowpanelControlPanel.Size = New System.Drawing.Size(1339, 59)
        Me.flowpanelControlPanel.TabIndex = 3
        '
        'btnPlay
        '
        Me.bunifuTransition.SetDecoration(Me.btnPlay, BunifuAnimatorNS.DecorationType.None)
        Me.btnPlay.FlatAppearance.BorderSize = 0
        Me.btnPlay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPlay.Image = Global.Netcable.My.Resources.Resources.large_play
        Me.btnPlay.Location = New System.Drawing.Point(23, 3)
        Me.btnPlay.Name = "btnPlay"
        Me.btnPlay.Size = New System.Drawing.Size(113, 53)
        Me.btnPlay.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.btnPlay, "Play/pause")
        Me.btnPlay.UseVisualStyleBackColor = True
        Me.btnPlay.Visible = False
        '
        'btnStop
        '
        Me.bunifuTransition.SetDecoration(Me.btnStop, BunifuAnimatorNS.DecorationType.None)
        Me.btnStop.FlatAppearance.BorderSize = 0
        Me.btnStop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStop.Image = Global.Netcable.My.Resources.Resources.large_stop
        Me.btnStop.Location = New System.Drawing.Point(142, 3)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(114, 53)
        Me.btnStop.TabIndex = 2
        Me.ToolTip1.SetToolTip(Me.btnStop, "Stop")
        Me.btnStop.UseVisualStyleBackColor = True
        '
        'btn30
        '
        Me.bunifuTransition.SetDecoration(Me.btn30, BunifuAnimatorNS.DecorationType.None)
        Me.btn30.FlatAppearance.BorderSize = 0
        Me.btn30.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btn30.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn30.Image = Global.Netcable.My.Resources.Resources.large_rewind30
        Me.btn30.Location = New System.Drawing.Point(262, 3)
        Me.btn30.Name = "btn30"
        Me.btn30.Size = New System.Drawing.Size(114, 53)
        Me.btn30.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.btn30, "Rewind 30 seconds")
        Me.btn30.UseVisualStyleBackColor = True
        Me.btn30.Visible = False
        '
        'btn10
        '
        Me.bunifuTransition.SetDecoration(Me.btn10, BunifuAnimatorNS.DecorationType.None)
        Me.btn10.FlatAppearance.BorderSize = 0
        Me.btn10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn10.Image = Global.Netcable.My.Resources.Resources.large_forward10
        Me.btn10.Location = New System.Drawing.Point(382, 3)
        Me.btn10.Name = "btn10"
        Me.btn10.Size = New System.Drawing.Size(114, 53)
        Me.btn10.TabIndex = 4
        Me.ToolTip1.SetToolTip(Me.btn10, "Forward 10 seconds")
        Me.btn10.UseVisualStyleBackColor = True
        Me.btn10.Visible = False
        '
        'btnVolumeMute
        '
        Me.bunifuTransition.SetDecoration(Me.btnVolumeMute, BunifuAnimatorNS.DecorationType.None)
        Me.btnVolumeMute.FlatAppearance.BorderSize = 0
        Me.btnVolumeMute.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnVolumeMute.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVolumeMute.Image = Global.Netcable.My.Resources.Resources.large_volume_mute
        Me.btnVolumeMute.Location = New System.Drawing.Point(502, 3)
        Me.btnVolumeMute.Name = "btnVolumeMute"
        Me.btnVolumeMute.Size = New System.Drawing.Size(114, 53)
        Me.btnVolumeMute.TabIndex = 5
        Me.ToolTip1.SetToolTip(Me.btnVolumeMute, "Mute/unmute")
        Me.btnVolumeMute.UseVisualStyleBackColor = True
        '
        'btnVolumeDown
        '
        Me.bunifuTransition.SetDecoration(Me.btnVolumeDown, BunifuAnimatorNS.DecorationType.None)
        Me.btnVolumeDown.FlatAppearance.BorderSize = 0
        Me.btnVolumeDown.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnVolumeDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVolumeDown.Image = Global.Netcable.My.Resources.Resources.large_volume_down
        Me.btnVolumeDown.Location = New System.Drawing.Point(622, 3)
        Me.btnVolumeDown.Name = "btnVolumeDown"
        Me.btnVolumeDown.Size = New System.Drawing.Size(114, 53)
        Me.btnVolumeDown.TabIndex = 6
        Me.ToolTip1.SetToolTip(Me.btnVolumeDown, "Volume down")
        Me.btnVolumeDown.UseVisualStyleBackColor = True
        '
        'btnVolumeUp
        '
        Me.bunifuTransition.SetDecoration(Me.btnVolumeUp, BunifuAnimatorNS.DecorationType.None)
        Me.btnVolumeUp.FlatAppearance.BorderSize = 0
        Me.btnVolumeUp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnVolumeUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVolumeUp.Image = Global.Netcable.My.Resources.Resources.large_volume_up
        Me.btnVolumeUp.Location = New System.Drawing.Point(742, 3)
        Me.btnVolumeUp.Name = "btnVolumeUp"
        Me.btnVolumeUp.Size = New System.Drawing.Size(114, 53)
        Me.btnVolumeUp.TabIndex = 7
        Me.ToolTip1.SetToolTip(Me.btnVolumeUp, "Volume up")
        Me.btnVolumeUp.UseVisualStyleBackColor = True
        '
        'btnHQ
        '
        Me.bunifuTransition.SetDecoration(Me.btnHQ, BunifuAnimatorNS.DecorationType.None)
        Me.btnHQ.FlatAppearance.BorderSize = 0
        Me.btnHQ.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnHQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHQ.Image = Global.Netcable.My.Resources.Resources.large_hq
        Me.btnHQ.Location = New System.Drawing.Point(862, 3)
        Me.btnHQ.Name = "btnHQ"
        Me.btnHQ.Size = New System.Drawing.Size(114, 53)
        Me.btnHQ.TabIndex = 8
        Me.ToolTip1.SetToolTip(Me.btnHQ, "Toggle High Quality")
        Me.btnHQ.UseVisualStyleBackColor = True
        Me.btnHQ.Visible = False
        '
        'btnMiniPlayer
        '
        Me.bunifuTransition.SetDecoration(Me.btnMiniPlayer, BunifuAnimatorNS.DecorationType.None)
        Me.btnMiniPlayer.FlatAppearance.BorderSize = 0
        Me.btnMiniPlayer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnMiniPlayer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMiniPlayer.Image = Global.Netcable.My.Resources.Resources.large_miniplayer
        Me.btnMiniPlayer.Location = New System.Drawing.Point(982, 3)
        Me.btnMiniPlayer.Name = "btnMiniPlayer"
        Me.btnMiniPlayer.Size = New System.Drawing.Size(114, 53)
        Me.btnMiniPlayer.TabIndex = 9
        Me.ToolTip1.SetToolTip(Me.btnMiniPlayer, "Mini-player mode")
        Me.btnMiniPlayer.UseVisualStyleBackColor = True
        Me.btnMiniPlayer.Visible = False
        '
        'btnChannels
        '
        Me.bunifuTransition.SetDecoration(Me.btnChannels, BunifuAnimatorNS.DecorationType.None)
        Me.btnChannels.FlatAppearance.BorderSize = 0
        Me.btnChannels.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnChannels.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChannels.Image = Global.Netcable.My.Resources.Resources.large_menu_open
        Me.btnChannels.Location = New System.Drawing.Point(1102, 3)
        Me.btnChannels.Name = "btnChannels"
        Me.btnChannels.Size = New System.Drawing.Size(114, 53)
        Me.btnChannels.TabIndex = 10
        Me.ToolTip1.SetToolTip(Me.btnChannels, "Channels list")
        Me.btnChannels.UseVisualStyleBackColor = True
        '
        'btnSettings
        '
        Me.bunifuTransition.SetDecoration(Me.btnSettings, BunifuAnimatorNS.DecorationType.None)
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Image = Global.Netcable.My.Resources.Resources.large_settings
        Me.btnSettings.Location = New System.Drawing.Point(1222, 3)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(114, 53)
        Me.btnSettings.TabIndex = 11
        Me.ToolTip1.SetToolTip(Me.btnSettings, "Netcable settings")
        Me.btnSettings.UseVisualStyleBackColor = True
        '
        'lblChannelName
        '
        Me.lblChannelName.AutoEllipsis = True
        Me.bunifuTransition.SetDecoration(Me.lblChannelName, BunifuAnimatorNS.DecorationType.None)
        Me.lblChannelName.Font = New System.Drawing.Font("Calibri", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChannelName.Location = New System.Drawing.Point(3, 3)
        Me.lblChannelName.Margin = New System.Windows.Forms.Padding(3)
        Me.lblChannelName.Name = "lblChannelName"
        Me.lblChannelName.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblChannelName.Size = New System.Drawing.Size(1269, 80)
        Me.lblChannelName.TabIndex = 2
        Me.lblChannelName.Text = "Label Name"
        Me.lblChannelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblChannelName.UseMnemonic = False
        '
        'lblDesc
        '
        Me.lblDesc.AutoSize = True
        Me.bunifuTransition.SetDecoration(Me.lblDesc, BunifuAnimatorNS.DecorationType.None)
        Me.lblDesc.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDesc.Location = New System.Drawing.Point(3, 138)
        Me.lblDesc.Margin = New System.Windows.Forms.Padding(3)
        Me.lblDesc.Name = "lblDesc"
        Me.lblDesc.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblDesc.Size = New System.Drawing.Size(140, 19)
        Me.lblDesc.TabIndex = 1
        Me.lblDesc.Text = "Label description"
        Me.lblDesc.UseMnemonic = False
        '
        'flowpanelChannelExtraInfo
        '
        Me.flowpanelChannelExtraInfo.AutoSize = True
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxType)
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxTimeshift)
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxQuality)
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxDVR)
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxSurroundSound)
        Me.flowpanelChannelExtraInfo.Controls.Add(Me.picbxExplicit)
        Me.bunifuTransition.SetDecoration(Me.flowpanelChannelExtraInfo, BunifuAnimatorNS.DecorationType.None)
        Me.flowpanelChannelExtraInfo.Location = New System.Drawing.Point(3, 89)
        Me.flowpanelChannelExtraInfo.Name = "flowpanelChannelExtraInfo"
        Me.flowpanelChannelExtraInfo.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.flowpanelChannelExtraInfo.Size = New System.Drawing.Size(374, 43)
        Me.flowpanelChannelExtraInfo.TabIndex = 0
        '
        'picbxType
        '
        Me.bunifuTransition.SetDecoration(Me.picbxType, BunifuAnimatorNS.DecorationType.None)
        Me.picbxType.Image = Global.Netcable.My.Resources.Resources.small_tv
        Me.picbxType.Location = New System.Drawing.Point(23, 3)
        Me.picbxType.Name = "picbxType"
        Me.picbxType.Size = New System.Drawing.Size(53, 37)
        Me.picbxType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxType.TabIndex = 2
        Me.picbxType.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxType, "Type of the channel")
        '
        'picbxTimeshift
        '
        Me.bunifuTransition.SetDecoration(Me.picbxTimeshift, BunifuAnimatorNS.DecorationType.None)
        Me.picbxTimeshift.Image = Global.Netcable.My.Resources.Resources.small_timeshift
        Me.picbxTimeshift.Location = New System.Drawing.Point(82, 3)
        Me.picbxTimeshift.Name = "picbxTimeshift"
        Me.picbxTimeshift.Size = New System.Drawing.Size(53, 37)
        Me.picbxTimeshift.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxTimeshift.TabIndex = 8
        Me.picbxTimeshift.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxTimeshift, "Rewind available")
        Me.picbxTimeshift.Visible = False
        '
        'picbxQuality
        '
        Me.bunifuTransition.SetDecoration(Me.picbxQuality, BunifuAnimatorNS.DecorationType.None)
        Me.picbxQuality.Image = Global.Netcable.My.Resources.Resources.small_hd
        Me.picbxQuality.Location = New System.Drawing.Point(141, 3)
        Me.picbxQuality.Name = "picbxQuality"
        Me.picbxQuality.Size = New System.Drawing.Size(53, 37)
        Me.picbxQuality.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxQuality.TabIndex = 7
        Me.picbxQuality.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxQuality, "Only HD/Available in HD")
        Me.picbxQuality.Visible = False
        '
        'picbxDVR
        '
        Me.bunifuTransition.SetDecoration(Me.picbxDVR, BunifuAnimatorNS.DecorationType.None)
        Me.picbxDVR.Image = Global.Netcable.My.Resources.Resources.small_dvr
        Me.picbxDVR.Location = New System.Drawing.Point(200, 3)
        Me.picbxDVR.Name = "picbxDVR"
        Me.picbxDVR.Size = New System.Drawing.Size(53, 37)
        Me.picbxDVR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxDVR.TabIndex = 3
        Me.picbxDVR.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxDVR, "This channel can be recorded by Netcable")
        Me.picbxDVR.Visible = False
        '
        'picbxSurroundSound
        '
        Me.bunifuTransition.SetDecoration(Me.picbxSurroundSound, BunifuAnimatorNS.DecorationType.None)
        Me.picbxSurroundSound.Image = Global.Netcable.My.Resources.Resources.small_surround_sound
        Me.picbxSurroundSound.Location = New System.Drawing.Point(259, 3)
        Me.picbxSurroundSound.Name = "picbxSurroundSound"
        Me.picbxSurroundSound.Size = New System.Drawing.Size(53, 37)
        Me.picbxSurroundSound.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxSurroundSound.TabIndex = 6
        Me.picbxSurroundSound.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxSurroundSound, "Surround Sound")
        Me.picbxSurroundSound.Visible = False
        '
        'picbxExplicit
        '
        Me.bunifuTransition.SetDecoration(Me.picbxExplicit, BunifuAnimatorNS.DecorationType.None)
        Me.picbxExplicit.Image = Global.Netcable.My.Resources.Resources.small_explicit
        Me.picbxExplicit.Location = New System.Drawing.Point(318, 3)
        Me.picbxExplicit.Name = "picbxExplicit"
        Me.picbxExplicit.Size = New System.Drawing.Size(53, 37)
        Me.picbxExplicit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxExplicit.TabIndex = 4
        Me.picbxExplicit.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picbxExplicit, "Explicit")
        Me.picbxExplicit.Visible = False
        '
        'panelChannels
        '
        Me.panelChannels.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.panelChannels.Controls.Add(Me.panelSubmit)
        Me.panelChannels.Controls.Add(Me.btnChannelsHide)
        Me.panelChannels.Controls.Add(Me.lstviewChannels)
        Me.panelChannels.Controls.Add(Me.picbxChannels)
        Me.panelChannels.Controls.Add(Me.lblChannels)
        Me.panelChannels.Controls.Add(Me.Button1)
        Me.bunifuTransition.SetDecoration(Me.panelChannels, BunifuAnimatorNS.DecorationType.None)
        Me.panelChannels.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelChannels.Location = New System.Drawing.Point(0, 528)
        Me.panelChannels.Name = "panelChannels"
        Me.panelChannels.Size = New System.Drawing.Size(1350, 201)
        Me.panelChannels.TabIndex = 19
        '
        'panelSubmit
        '
        Me.panelSubmit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.panelSubmit.BackColor = System.Drawing.Color.Transparent
        Me.panelSubmit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.panelSubmit.Controls.Add(Me.lblSubmissions)
        Me.bunifuTransition.SetDecoration(Me.panelSubmit, BunifuAnimatorNS.DecorationType.None)
        Me.panelSubmit.ForeColor = System.Drawing.Color.White
        Me.panelSubmit.Location = New System.Drawing.Point(32, 152)
        Me.panelSubmit.Name = "panelSubmit"
        Me.panelSubmit.Size = New System.Drawing.Size(1280, 40)
        Me.panelSubmit.TabIndex = 8
        '
        'lblSubmissions
        '
        Me.bunifuTransition.SetDecoration(Me.lblSubmissions, BunifuAnimatorNS.DecorationType.None)
        Me.lblSubmissions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSubmissions.Location = New System.Drawing.Point(0, 0)
        Me.lblSubmissions.Name = "lblSubmissions"
        Me.lblSubmissions.Padding = New System.Windows.Forms.Padding(10, 10, 10, 0)
        Me.lblSubmissions.Size = New System.Drawing.Size(1278, 38)
        Me.lblSubmissions.TabIndex = 0
        Me.lblSubmissions.Text = resources.GetString("lblSubmissions.Text")
        '
        'btnChannelsHide
        '
        Me.btnChannelsHide.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChannelsHide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.bunifuTransition.SetDecoration(Me.btnChannelsHide, BunifuAnimatorNS.DecorationType.None)
        Me.btnChannelsHide.FlatAppearance.BorderSize = 0
        Me.btnChannelsHide.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnChannelsHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChannelsHide.Image = Global.Netcable.My.Resources.Resources.large_arrow_down
        Me.btnChannelsHide.Location = New System.Drawing.Point(1208, 16)
        Me.btnChannelsHide.Name = "btnChannelsHide"
        Me.btnChannelsHide.Size = New System.Drawing.Size(47, 47)
        Me.btnChannelsHide.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.btnChannelsHide, "Hide the channel list")
        Me.btnChannelsHide.UseVisualStyleBackColor = True
        Me.btnChannelsHide.Visible = False
        '
        'lstviewChannels
        '
        Me.lstviewChannels.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstviewChannels.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.lstviewChannels.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.bunifuTransition.SetDecoration(Me.lstviewChannels, BunifuAnimatorNS.DecorationType.None)
        Me.lstviewChannels.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstviewChannels.ForeColor = System.Drawing.Color.White
        Me.lstviewChannels.HideSelection = False
        Me.lstviewChannels.LargeImageList = Me.imagelstChannelLogos
        Me.lstviewChannels.Location = New System.Drawing.Point(32, 72)
        Me.lstviewChannels.MultiSelect = False
        Me.lstviewChannels.Name = "lstviewChannels"
        Me.lstviewChannels.Size = New System.Drawing.Size(1280, 72)
        Me.lstviewChannels.SmallImageList = Me.imagelstChannelLogos
        Me.lstviewChannels.TabIndex = 2
        Me.lstviewChannels.UseCompatibleStateImageBehavior = False
        '
        'imagelstChannelLogos
        '
        Me.imagelstChannelLogos.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit
        Me.imagelstChannelLogos.ImageSize = New System.Drawing.Size(200, 140)
        Me.imagelstChannelLogos.TransparentColor = System.Drawing.Color.Transparent
        '
        'picbxChannels
        '
        Me.bunifuTransition.SetDecoration(Me.picbxChannels, BunifuAnimatorNS.DecorationType.None)
        Me.picbxChannels.Image = Global.Netcable.My.Resources.Resources.large_menu_open
        Me.picbxChannels.Location = New System.Drawing.Point(32, 16)
        Me.picbxChannels.Name = "picbxChannels"
        Me.picbxChannels.Size = New System.Drawing.Size(48, 48)
        Me.picbxChannels.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picbxChannels.TabIndex = 4
        Me.picbxChannels.TabStop = False
        Me.picbxChannels.Visible = False
        '
        'lblChannels
        '
        Me.lblChannels.AutoEllipsis = True
        Me.bunifuTransition.SetDecoration(Me.lblChannels, BunifuAnimatorNS.DecorationType.None)
        Me.lblChannels.Font = New System.Drawing.Font("Calibri", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChannels.Location = New System.Drawing.Point(80, 24)
        Me.lblChannels.Margin = New System.Windows.Forms.Padding(3)
        Me.lblChannels.Name = "lblChannels"
        Me.lblChannels.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblChannels.Size = New System.Drawing.Size(168, 34)
        Me.lblChannels.TabIndex = 3
        Me.lblChannels.Text = "Channels"
        Me.lblChannels.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblChannels.UseMnemonic = False
        Me.lblChannels.Visible = False
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.bunifuTransition.SetDecoration(Me.Button1, BunifuAnimatorNS.DecorationType.None)
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Image = Global.Netcable.My.Resources.Resources.large_settings
        Me.Button1.Location = New System.Drawing.Point(1264, 16)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(47, 47)
        Me.Button1.TabIndex = 12
        Me.ToolTip1.SetToolTip(Me.Button1, "Netcable settings")
        Me.Button1.UseVisualStyleBackColor = True
        '
        'panelHeader
        '
        Me.panelHeader.BackColor = System.Drawing.Color.Black
        Me.panelHeader.ContextMenuStrip = Me.ContextMenuStrip1
        Me.panelHeader.Controls.Add(Me.btnMinimise)
        Me.panelHeader.Controls.Add(Me.lblVersion)
        Me.panelHeader.Controls.Add(Me.btnClose)
        Me.panelHeader.Controls.Add(Me.lblNetcable)
        Me.bunifuTransition.SetDecoration(Me.panelHeader, BunifuAnimatorNS.DecorationType.None)
        Me.panelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelHeader.Location = New System.Drawing.Point(0, 0)
        Me.panelHeader.Name = "panelHeader"
        Me.panelHeader.Size = New System.Drawing.Size(1350, 30)
        Me.panelHeader.TabIndex = 2
        Me.panelHeader.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.bunifuTransition.SetDecoration(Me.ContextMenuStrip1, BunifuAnimatorNS.DecorationType.None)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnShowControls, Me.btnReloadUI, Me.btnReloadPlayback})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(177, 70)
        '
        'btnShowControls
        '
        Me.btnShowControls.Enabled = False
        Me.btnShowControls.Name = "btnShowControls"
        Me.btnShowControls.Size = New System.Drawing.Size(176, 22)
        Me.btnShowControls.Text = "Show control panel"
        '
        'btnReloadUI
        '
        Me.btnReloadUI.Enabled = False
        Me.btnReloadUI.Name = "btnReloadUI"
        Me.btnReloadUI.Size = New System.Drawing.Size(176, 22)
        Me.btnReloadUI.Text = "Reload UI"
        '
        'btnReloadPlayback
        '
        Me.btnReloadPlayback.Enabled = False
        Me.btnReloadPlayback.Name = "btnReloadPlayback"
        Me.btnReloadPlayback.Size = New System.Drawing.Size(176, 22)
        Me.btnReloadPlayback.Text = "Reload playback"
        '
        'btnMinimise
        '
        Me.btnMinimise.ContextMenuStrip = Me.ContextMenuStrip1
        Me.bunifuTransition.SetDecoration(Me.btnMinimise, BunifuAnimatorNS.DecorationType.None)
        Me.btnMinimise.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnMinimise.FlatAppearance.BorderSize = 0
        Me.btnMinimise.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.btnMinimise.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnMinimise.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMinimise.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinimise.Image = Global.Netcable.My.Resources.Resources.small_minimize
        Me.btnMinimise.Location = New System.Drawing.Point(1236, 0)
        Me.btnMinimise.Name = "btnMinimise"
        Me.btnMinimise.Size = New System.Drawing.Size(57, 30)
        Me.btnMinimise.TabIndex = 8
        Me.btnMinimise.TabStop = False
        Me.btnMinimise.UseVisualStyleBackColor = True
        '
        'lblVersion
        '
        Me.lblVersion.ContextMenuStrip = Me.ContextMenuStrip1
        Me.bunifuTransition.SetDecoration(Me.lblVersion, BunifuAnimatorNS.DecorationType.None)
        Me.lblVersion.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblVersion.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVersion.ForeColor = System.Drawing.Color.DimGray
        Me.lblVersion.Location = New System.Drawing.Point(139, 0)
        Me.lblVersion.Margin = New System.Windows.Forms.Padding(3)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(725, 30)
        Me.lblVersion.TabIndex = 7
        Me.lblVersion.Text = "Version"
        Me.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblVersion.UseMnemonic = False
        '
        'btnClose
        '
        Me.btnClose.ContextMenuStrip = Me.ContextMenuStrip1
        Me.bunifuTransition.SetDecoration(Me.btnClose, BunifuAnimatorNS.DecorationType.None)
        Me.btnClose.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.Netcable.My.Resources.Resources.small_close
        Me.btnClose.Location = New System.Drawing.Point(1293, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(57, 30)
        Me.btnClose.TabIndex = 6
        Me.btnClose.TabStop = False
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'lblNetcable
        '
        Me.lblNetcable.ContextMenuStrip = Me.ContextMenuStrip1
        Me.bunifuTransition.SetDecoration(Me.lblNetcable, BunifuAnimatorNS.DecorationType.None)
        Me.lblNetcable.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblNetcable.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetcable.ForeColor = System.Drawing.Color.White
        Me.lblNetcable.Location = New System.Drawing.Point(0, 0)
        Me.lblNetcable.Margin = New System.Windows.Forms.Padding(3)
        Me.lblNetcable.Name = "lblNetcable"
        Me.lblNetcable.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblNetcable.Size = New System.Drawing.Size(139, 30)
        Me.lblNetcable.TabIndex = 5
        Me.lblNetcable.Text = "NETCABLE DESKTOP"
        Me.lblNetcable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNetcable.UseMnemonic = False
        '
        'axVideoPlayer
        '
        Me.bunifuTransition.SetDecoration(Me.axVideoPlayer, BunifuAnimatorNS.DecorationType.None)
        Me.axVideoPlayer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.axVideoPlayer.Enabled = True
        Me.axVideoPlayer.Location = New System.Drawing.Point(0, 0)
        Me.axVideoPlayer.Name = "axVideoPlayer"
        Me.axVideoPlayer.OcxState = CType(resources.GetObject("axVideoPlayer.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axVideoPlayer.Size = New System.Drawing.Size(1350, 729)
        Me.axVideoPlayer.TabIndex = 15
        Me.axVideoPlayer.Visible = False
        '
        'picbxLogo
        '
        Me.picbxLogo.BackColor = System.Drawing.Color.Black
        Me.picbxLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.bunifuTransition.SetDecoration(Me.picbxLogo, BunifuAnimatorNS.DecorationType.None)
        Me.picbxLogo.Image = Global.Netcable.My.Resources.Resources.netcablelogowhitenormal
        Me.picbxLogo.Location = New System.Drawing.Point(48, 136)
        Me.picbxLogo.Name = "picbxLogo"
        Me.picbxLogo.Size = New System.Drawing.Size(448, 48)
        Me.picbxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picbxLogo.TabIndex = 20
        Me.picbxLogo.TabStop = False
        Me.picbxLogo.Visible = False
        '
        'prgrssMain
        '
        Me.prgrssMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.prgrssMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.bunifuTransition.SetDecoration(Me.prgrssMain, BunifuAnimatorNS.DecorationType.None)
        Me.prgrssMain.Image = Global.Netcable.My.Resources.Resources.buffer
        Me.prgrssMain.Location = New System.Drawing.Point(48, 88)
        Me.prgrssMain.Name = "prgrssMain"
        Me.prgrssMain.Size = New System.Drawing.Size(40, 40)
        Me.prgrssMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.prgrssMain.TabIndex = 18
        Me.prgrssMain.TabStop = False
        Me.prgrssMain.Visible = False
        '
        'picbxBase
        '
        Me.picbxBase.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.picbxBase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.bunifuTransition.SetDecoration(Me.picbxBase, BunifuAnimatorNS.DecorationType.None)
        Me.picbxBase.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picbxBase.Image = Global.Netcable.My.Resources.Resources.Wallpaper1
        Me.picbxBase.Location = New System.Drawing.Point(0, 0)
        Me.picbxBase.Name = "picbxBase"
        Me.picbxBase.Size = New System.Drawing.Size(1350, 729)
        Me.picbxBase.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picbxBase.TabIndex = 17
        Me.picbxBase.TabStop = False
        '
        'tmrStart
        '
        Me.tmrStart.Enabled = True
        Me.tmrStart.Interval = 1000
        '
        'tmrInfopanelhide
        '
        Me.tmrInfopanelhide.Interval = 3500
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1350, 729)
        Me.Controls.Add(Me.panelInfo)
        Me.Controls.Add(Me.panelHeader)
        Me.Controls.Add(Me.picbxLogo)
        Me.Controls.Add(Me.panelControlBar)
        Me.Controls.Add(Me.panelChannels)
        Me.Controls.Add(Me.prgrssMain)
        Me.Controls.Add(Me.picbxBase)
        Me.Controls.Add(Me.axVideoPlayer)
        Me.bunifuTransition.SetDecoration(Me, BunifuAnimatorNS.DecorationType.None)
        Me.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "Netcable Desktop"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.panelInfo.ResumeLayout(False)
        CType(Me.picbxInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelControlBar.ResumeLayout(False)
        Me.tablepanelChannels.ResumeLayout(False)
        Me.tablepanelChannels.PerformLayout()
        Me.flowpanelControlPanel.ResumeLayout(False)
        Me.flowpanelChannelExtraInfo.ResumeLayout(False)
        CType(Me.picbxType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxTimeshift, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxQuality, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxDVR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxSurroundSound, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxExplicit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelChannels.ResumeLayout(False)
        Me.panelSubmit.ResumeLayout(False)
        CType(Me.picbxChannels, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelHeader.ResumeLayout(False)
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.axVideoPlayer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.prgrssMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxBase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tmrGetChannels As Timer
    Friend WithEvents axVideoPlayer As AxAXVLC.AxVLCPlugin2
    Friend WithEvents bunifuTransition As BunifuAnimatorNS.BunifuTransition
    Friend WithEvents panelControlBar As Panel
    Friend WithEvents picbxBase As PictureBox
    Friend WithEvents picbxInfo As PictureBox
    Friend WithEvents panelInfo As Panel
    Friend WithEvents tablepanelChannels As TableLayoutPanel
    Friend WithEvents flowpanelChannelExtraInfo As FlowLayoutPanel
    Friend WithEvents picbxType As PictureBox
    Friend WithEvents lblChannelName As Label
    Friend WithEvents picbxDVR As PictureBox
    Friend WithEvents picbxExplicit As PictureBox
    Friend WithEvents picbxSurroundSound As PictureBox
    Friend WithEvents picbxQuality As PictureBox
    Friend WithEvents picbxTimeshift As PictureBox
    Friend WithEvents lblDesc As Label
    Friend WithEvents flowpanelControlPanel As FlowLayoutPanel
    Friend WithEvents btnPlay As Button
    Friend WithEvents btnHQ As Button
    Friend WithEvents btnMiniPlayer As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents btn30 As Button
    Friend WithEvents btn10 As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents prgrssMain As PictureBox
    Friend WithEvents lblInfo As Label
    Friend WithEvents panelChannels As Panel
    Friend WithEvents lblChannels As Label
    Friend WithEvents btnChannels As Button
    Friend WithEvents picbxChannels As PictureBox
    Friend WithEvents btnChannelsHide As Button
    Friend WithEvents btnVolumeDown As Button
    Friend WithEvents btnVolumeUp As Button
    Friend WithEvents btnVolumeMute As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents panelHeader As Panel
    Friend WithEvents btnClose As Button
    Friend WithEvents lblNetcable As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents btnMinimise As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents btnShowControls As ToolStripMenuItem
    Friend WithEvents btnReloadUI As ToolStripMenuItem
    Friend WithEvents btnReloadPlayback As ToolStripMenuItem
    Friend WithEvents picbxLogo As PictureBox
    Friend WithEvents tmrStart As Timer
    Friend WithEvents lstviewChannels As ListView
    Friend WithEvents imagelstChannelLogos As ImageList
    Friend WithEvents panelSubmit As Panel
    Friend WithEvents lblSubmissions As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents tmrInfopanelhide As Timer
End Class
