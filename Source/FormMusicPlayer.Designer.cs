namespace SkatersMusicPlayer
{
    partial class formMusicPlayer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMusicPlayer));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("asdfasdf");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("asdfasdf");
            buttonPlay = new System.Windows.Forms.Button();
            buttonStop = new System.Windows.Forms.Button();
            volumeSlider1 = new NAudio.Gui.VolumeSlider();
            volumeMeter1 = new NAudio.Gui.VolumeMeter();
            volumeMeter2 = new NAudio.Gui.VolumeMeter();
            listViewParticipants = new System.Windows.Forms.ListView();
            columnHeader1 = new System.Windows.Forms.ColumnHeader();
            columnHeader2 = new System.Windows.Forms.ColumnHeader();
            columnHeader3 = new System.Windows.Forms.ColumnHeader();
            columnHeader4 = new System.Windows.Forms.ColumnHeader();
            columnHeader7 = new System.Windows.Forms.ColumnHeader();
            columnHeader8 = new System.Windows.Forms.ColumnHeader();
            groupBoxParticipantMusic = new System.Windows.Forms.GroupBox();
            groupBoxAutoPauseMusic = new System.Windows.Forms.GroupBox();
            label1 = new System.Windows.Forms.Label();
            labelDelay = new System.Windows.Forms.Label();
            volumeSliderPause = new NAudio.Gui.VolumeSlider();
            numericUpDownPause = new System.Windows.Forms.NumericUpDown();
            checkBoxAutoPauseMusic = new System.Windows.Forms.CheckBox();
            comboBoxCategory = new System.Windows.Forms.ComboBox();
            buttonPause = new System.Windows.Forms.Button();
            labelCurrentTime = new System.Windows.Forms.Label();
            labelTotalTime = new System.Windows.Forms.Label();
            trackBarPosition = new System.Windows.Forms.TrackBar();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            editEventtoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            editCategoriesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            editParticipantsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            importToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            sportTAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            fSManagerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            importFromStarFSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            UnzipMusicfiletoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            autoconnectMusicToParticipantsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            manualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            homepageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            uppdateringFinnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            groupBoxSoundLevels = new System.Windows.Forms.GroupBox();
            groupBoxVolume = new System.Windows.Forms.GroupBox();
            groupBoxWarmupMusic = new System.Windows.Forms.GroupBox();
            listViewWarmupMusic = new System.Windows.Forms.ListView();
            columnHeader5 = new System.Windows.Forms.ColumnHeader();
            buttonWarmupStop = new System.Windows.Forms.Button();
            buttonWarmupPause = new System.Windows.Forms.Button();
            buttonWarmupPlay = new System.Windows.Forms.Button();
            groupBoxBreakMusic = new System.Windows.Forms.GroupBox();
            listViewBreakMusic = new System.Windows.Forms.ListView();
            columnHeader6 = new System.Windows.Forms.ColumnHeader();
            buttonBreakStop = new System.Windows.Forms.Button();
            buttonBreakPause = new System.Windows.Forms.Button();
            buttonBreakPlay = new System.Windows.Forms.Button();
            openFileDialogMusicarchive = new System.Windows.Forms.OpenFileDialog();
            openFileDialogStarFS = new System.Windows.Forms.OpenFileDialog();
            openFileDialogSportTA = new System.Windows.Forms.OpenFileDialog();
            groupBoxParticipantMusic.SuspendLayout();
            groupBoxAutoPauseMusic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPause).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarPosition).BeginInit();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            groupBoxSoundLevels.SuspendLayout();
            groupBoxVolume.SuspendLayout();
            groupBoxWarmupMusic.SuspendLayout();
            groupBoxBreakMusic.SuspendLayout();
            SuspendLayout();
            // 
            // buttonPlay
            // 
            buttonPlay.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonPlay.BackColor = System.Drawing.Color.FromArgb(0, 192, 0);
            buttonPlay.Enabled = false;
            buttonPlay.ForeColor = System.Drawing.Color.White;
            buttonPlay.Location = new System.Drawing.Point(8, 376);
            buttonPlay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new System.Drawing.Size(100, 35);
            buttonPlay.TabIndex = 5;
            buttonPlay.Text = "&Play";
            buttonPlay.UseVisualStyleBackColor = false;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonStop
            // 
            buttonStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonStop.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            buttonStop.Enabled = false;
            buttonStop.ForeColor = System.Drawing.Color.White;
            buttonStop.Location = new System.Drawing.Point(274, 376);
            buttonStop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new System.Drawing.Size(100, 35);
            buttonStop.TabIndex = 7;
            buttonStop.Text = "&Stop";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // volumeSlider1
            // 
            volumeSlider1.Location = new System.Drawing.Point(7, 27);
            volumeSlider1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            volumeSlider1.Name = "volumeSlider1";
            volumeSlider1.Size = new System.Drawing.Size(100, 23);
            volumeSlider1.TabIndex = 0;
            volumeSlider1.TabStop = false;
            volumeSlider1.VolumeChanged += volumeSlider1_VolumeChanged;
            // 
            // volumeMeter1
            // 
            volumeMeter1.Amplitude = 0F;
            volumeMeter1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            volumeMeter1.ForeColor = System.Drawing.Color.Lime;
            volumeMeter1.Location = new System.Drawing.Point(7, 23);
            volumeMeter1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            volumeMeter1.MaxDb = 18F;
            volumeMeter1.MinDb = -60F;
            volumeMeter1.Name = "volumeMeter1";
            volumeMeter1.Size = new System.Drawing.Size(40, 394);
            volumeMeter1.TabIndex = 0;
            volumeMeter1.TabStop = false;
            volumeMeter1.Text = "volumeMeter1";
            // 
            // volumeMeter2
            // 
            volumeMeter2.Amplitude = 0F;
            volumeMeter2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            volumeMeter2.ForeColor = System.Drawing.Color.Lime;
            volumeMeter2.Location = new System.Drawing.Point(67, 23);
            volumeMeter2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            volumeMeter2.MaxDb = 18F;
            volumeMeter2.MinDb = -60F;
            volumeMeter2.Name = "volumeMeter2";
            volumeMeter2.Size = new System.Drawing.Size(40, 394);
            volumeMeter2.TabIndex = 1;
            volumeMeter2.TabStop = false;
            volumeMeter2.Text = "volumeMeter2";
            // 
            // listViewParticipants
            // 
            listViewParticipants.Activation = System.Windows.Forms.ItemActivation.OneClick;
            listViewParticipants.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listViewParticipants.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader7, columnHeader8 });
            listViewParticipants.FullRowSelect = true;
            listViewParticipants.Location = new System.Drawing.Point(8, 57);
            listViewParticipants.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            listViewParticipants.MultiSelect = false;
            listViewParticipants.Name = "listViewParticipants";
            listViewParticipants.ShowItemToolTips = true;
            listViewParticipants.Size = new System.Drawing.Size(500, 254);
            listViewParticipants.Sorting = System.Windows.Forms.SortOrder.Ascending;
            listViewParticipants.TabIndex = 1;
            listViewParticipants.UseCompatibleStateImageBehavior = false;
            listViewParticipants.View = System.Windows.Forms.View.Details;
            listViewParticipants.SelectedIndexChanged += listViewParticipants_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "No";
            columnHeader1.Width = 35;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Name";
            columnHeader2.Width = 71;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Club";
            columnHeader3.Width = 55;
            // 
            // columnHeader4
            // 
            columnHeader4.DisplayIndex = 4;
            columnHeader4.Text = "Length";
            columnHeader4.Width = 73;
            // 
            // columnHeader7
            // 
            columnHeader7.DisplayIndex = 5;
            columnHeader7.Text = "Music file";
            columnHeader7.Width = 84;
            // 
            // columnHeader8
            // 
            columnHeader8.DisplayIndex = 3;
            columnHeader8.Text = "Music title";
            columnHeader8.Width = 90;
            // 
            // groupBoxParticipantMusic
            // 
            groupBoxParticipantMusic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBoxParticipantMusic.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            groupBoxParticipantMusic.Controls.Add(groupBoxAutoPauseMusic);
            groupBoxParticipantMusic.Controls.Add(comboBoxCategory);
            groupBoxParticipantMusic.Controls.Add(buttonPause);
            groupBoxParticipantMusic.Controls.Add(labelCurrentTime);
            groupBoxParticipantMusic.Controls.Add(labelTotalTime);
            groupBoxParticipantMusic.Controls.Add(trackBarPosition);
            groupBoxParticipantMusic.Controls.Add(listViewParticipants);
            groupBoxParticipantMusic.Controls.Add(buttonStop);
            groupBoxParticipantMusic.Controls.Add(buttonPlay);
            groupBoxParticipantMusic.Location = new System.Drawing.Point(133, 33);
            groupBoxParticipantMusic.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxParticipantMusic.Name = "groupBoxParticipantMusic";
            groupBoxParticipantMusic.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxParticipantMusic.Size = new System.Drawing.Size(516, 490);
            groupBoxParticipantMusic.TabIndex = 3;
            groupBoxParticipantMusic.TabStop = false;
            groupBoxParticipantMusic.Text = "Participant music";
            // 
            // groupBoxAutoPauseMusic
            // 
            groupBoxAutoPauseMusic.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBoxAutoPauseMusic.Controls.Add(label1);
            groupBoxAutoPauseMusic.Controls.Add(labelDelay);
            groupBoxAutoPauseMusic.Controls.Add(volumeSliderPause);
            groupBoxAutoPauseMusic.Controls.Add(numericUpDownPause);
            groupBoxAutoPauseMusic.Controls.Add(checkBoxAutoPauseMusic);
            groupBoxAutoPauseMusic.Location = new System.Drawing.Point(8, 420);
            groupBoxAutoPauseMusic.Name = "groupBoxAutoPauseMusic";
            groupBoxAutoPauseMusic.Size = new System.Drawing.Size(500, 62);
            groupBoxAutoPauseMusic.TabIndex = 8;
            groupBoxAutoPauseMusic.TabStop = false;
            groupBoxAutoPauseMusic.Text = "Automatic pause music (replay participants music)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(382, 13);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(112, 20);
            label1.TabIndex = 3;
            label1.Text = "Pause Volume";
            // 
            // labelDelay
            // 
            labelDelay.AutoSize = true;
            labelDelay.Location = new System.Drawing.Point(130, 27);
            labelDelay.Name = "labelDelay";
            labelDelay.Size = new System.Drawing.Size(87, 20);
            labelDelay.TabIndex = 1;
            labelDelay.Text = "Fade delay";
            // 
            // volumeSliderPause
            // 
            volumeSliderPause.Location = new System.Drawing.Point(386, 33);
            volumeSliderPause.Name = "volumeSliderPause";
            volumeSliderPause.Size = new System.Drawing.Size(108, 23);
            volumeSliderPause.TabIndex = 4;
            volumeSliderPause.TabStop = false;
            volumeSliderPause.Volume = 0.1779F;
            // 
            // numericUpDownPause
            // 
            numericUpDownPause.Location = new System.Drawing.Point(223, 25);
            numericUpDownPause.Name = "numericUpDownPause";
            numericUpDownPause.Size = new System.Drawing.Size(100, 26);
            numericUpDownPause.TabIndex = 2;
            // 
            // checkBoxAutoPauseMusic
            // 
            checkBoxAutoPauseMusic.AutoSize = true;
            checkBoxAutoPauseMusic.Checked = true;
            checkBoxAutoPauseMusic.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxAutoPauseMusic.Location = new System.Drawing.Point(6, 25);
            checkBoxAutoPauseMusic.Name = "checkBoxAutoPauseMusic";
            checkBoxAutoPauseMusic.Size = new System.Drawing.Size(87, 24);
            checkBoxAutoPauseMusic.TabIndex = 0;
            checkBoxAutoPauseMusic.Text = "Enabled";
            checkBoxAutoPauseMusic.UseVisualStyleBackColor = true;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new System.Drawing.Point(8, 21);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new System.Drawing.Size(500, 28);
            comboBoxCategory.TabIndex = 0;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // buttonPause
            // 
            buttonPause.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonPause.BackColor = System.Drawing.Color.FromArgb(192, 192, 0);
            buttonPause.Enabled = false;
            buttonPause.ForeColor = System.Drawing.Color.White;
            buttonPause.Location = new System.Drawing.Point(142, 376);
            buttonPause.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new System.Drawing.Size(100, 35);
            buttonPause.TabIndex = 6;
            buttonPause.Text = "Pa&use";
            buttonPause.UseVisualStyleBackColor = false;
            buttonPause.Click += buttonPause_Click;
            // 
            // labelCurrentTime
            // 
            labelCurrentTime.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            labelCurrentTime.AutoSize = true;
            labelCurrentTime.Location = new System.Drawing.Point(7, 351);
            labelCurrentTime.Name = "labelCurrentTime";
            labelCurrentTime.Size = new System.Drawing.Size(129, 20);
            labelCurrentTime.TabIndex = 3;
            labelCurrentTime.Text = "labelCurrentTime";
            // 
            // labelTotalTime
            // 
            labelTotalTime.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            labelTotalTime.Location = new System.Drawing.Point(362, 351);
            labelTotalTime.Name = "labelTotalTime";
            labelTotalTime.Size = new System.Drawing.Size(146, 20);
            labelTotalTime.TabIndex = 4;
            labelTotalTime.Text = "labelTotalTime";
            labelTotalTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // trackBarPosition
            // 
            trackBarPosition.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            trackBarPosition.LargeChange = 10;
            trackBarPosition.Location = new System.Drawing.Point(8, 319);
            trackBarPosition.Maximum = 100;
            trackBarPosition.Name = "trackBarPosition";
            trackBarPosition.Size = new System.Drawing.Size(500, 45);
            trackBarPosition.TabIndex = 2;
            trackBarPosition.TabStop = false;
            trackBarPosition.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            trackBarPosition.Scroll += trackBarPosition_Scroll;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, importToolStripMenuItem, toolsToolStripMenuItem, helpToolStripMenuItem, uppdateringFinnsToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1264, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newToolStripMenuItem, toolStripSeparator, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("newToolStripMenuItem.Image");
            newToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            newToolStripMenuItem.Size = new System.Drawing.Size(162, 24);
            newToolStripMenuItem.Text = "&New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new System.Drawing.Size(159, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(162, 24);
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { editEventtoolStripMenuItem, editCategoriesMenuItem, editParticipantsToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new System.Drawing.Size(49, 24);
            editToolStripMenuItem.Text = "&Edit";
            // 
            // editEventtoolStripMenuItem
            // 
            editEventtoolStripMenuItem.Name = "editEventtoolStripMenuItem";
            editEventtoolStripMenuItem.Size = new System.Drawing.Size(161, 24);
            editEventtoolStripMenuItem.Text = "&Event";
            editEventtoolStripMenuItem.Click += editEventMenuItem_Click;
            // 
            // editCategoriesMenuItem
            // 
            editCategoriesMenuItem.Name = "editCategoriesMenuItem";
            editCategoriesMenuItem.Size = new System.Drawing.Size(161, 24);
            editCategoriesMenuItem.Text = "&Categories";
            editCategoriesMenuItem.Click += editCategoriesMenuItem_Click;
            // 
            // editParticipantsToolStripMenuItem
            // 
            editParticipantsToolStripMenuItem.Name = "editParticipantsToolStripMenuItem";
            editParticipantsToolStripMenuItem.Size = new System.Drawing.Size(161, 24);
            editParticipantsToolStripMenuItem.Text = "&Participants";
            editParticipantsToolStripMenuItem.Click += editParticipantsToolStripMenuItem_Click;
            // 
            // importToolStripMenuItem
            // 
            importToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { sportTAToolStripMenuItem, fSManagerToolStripMenuItem, importFromStarFSToolStripMenuItem, toolStripSeparator3, UnzipMusicfiletoolStripMenuItem, autoconnectMusicToParticipantsToolStripMenuItem });
            importToolStripMenuItem.Name = "importToolStripMenuItem";
            importToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            importToolStripMenuItem.Text = "&Import";
            // 
            // sportTAToolStripMenuItem
            // 
            sportTAToolStripMenuItem.Name = "sportTAToolStripMenuItem";
            sportTAToolStripMenuItem.Size = new System.Drawing.Size(318, 24);
            sportTAToolStripMenuItem.Text = "SportTA";
            sportTAToolStripMenuItem.Click += sportTAToolStripMenuItem_Click;
            // 
            // fSManagerToolStripMenuItem
            // 
            fSManagerToolStripMenuItem.Name = "fSManagerToolStripMenuItem";
            fSManagerToolStripMenuItem.Size = new System.Drawing.Size(318, 24);
            fSManagerToolStripMenuItem.Text = "&FS Manager";
            fSManagerToolStripMenuItem.Click += fSManagerToolStripMenuItem_Click;
            // 
            // importFromStarFSToolStripMenuItem
            // 
            importFromStarFSToolStripMenuItem.Name = "importFromStarFSToolStripMenuItem";
            importFromStarFSToolStripMenuItem.Size = new System.Drawing.Size(318, 24);
            importFromStarFSToolStripMenuItem.Text = "&StarFS";
            importFromStarFSToolStripMenuItem.Click += importFromStarFSToolStripMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(315, 6);
            // 
            // UnzipMusicfiletoolStripMenuItem
            // 
            UnzipMusicfiletoolStripMenuItem.Name = "UnzipMusicfiletoolStripMenuItem";
            UnzipMusicfiletoolStripMenuItem.Size = new System.Drawing.Size(318, 24);
            UnzipMusicfiletoolStripMenuItem.Text = "&Unzip musicfile from SportTA";
            UnzipMusicfiletoolStripMenuItem.Click += unzipMusicfiletoolStripMenuItem_Click;
            // 
            // autoconnectMusicToParticipantsToolStripMenuItem
            // 
            autoconnectMusicToParticipantsToolStripMenuItem.Name = "autoconnectMusicToParticipantsToolStripMenuItem";
            autoconnectMusicToParticipantsToolStripMenuItem.Size = new System.Drawing.Size(318, 24);
            autoconnectMusicToParticipantsToolStripMenuItem.Text = "&Autoconnect music to participants";
            autoconnectMusicToParticipantsToolStripMenuItem.Click += autoconnectMusicToParticipantsToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { optionsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            toolsToolStripMenuItem.Text = "&Tools";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new System.Drawing.Size(133, 24);
            optionsToolStripMenuItem.Text = "&Options";
            optionsToolStripMenuItem.Click += optionsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { manualToolStripMenuItem, toolStripSeparator1, homepageToolStripMenuItem, toolStripSeparator2, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new System.Drawing.Size(54, 24);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // manualToolStripMenuItem
            // 
            manualToolStripMenuItem.Name = "manualToolStripMenuItem";
            manualToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            manualToolStripMenuItem.Text = "&Manual";
            manualToolStripMenuItem.Click += manualToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // homepageToolStripMenuItem
            // 
            homepageToolStripMenuItem.Name = "homepageToolStripMenuItem";
            homepageToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            homepageToolStripMenuItem.Text = "&Homepage";
            homepageToolStripMenuItem.Click += homepageToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            aboutToolStripMenuItem.Text = "&About...";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // uppdateringFinnsToolStripMenuItem
            // 
            uppdateringFinnsToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            uppdateringFinnsToolStripMenuItem.BackColor = System.Drawing.Color.Red;
            uppdateringFinnsToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            uppdateringFinnsToolStripMenuItem.Name = "uppdateringFinnsToolStripMenuItem";
            uppdateringFinnsToolStripMenuItem.Size = new System.Drawing.Size(169, 24);
            uppdateringFinnsToolStripMenuItem.Text = "Uppdatering finns!";
            uppdateringFinnsToolStripMenuItem.Click += uppdateringFinnsToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new System.Drawing.Point(0, 539);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1264, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new System.Drawing.Size(112, 17);
            toolStripStatusLabel1.Text = "toolStripStatusLabel";
            // 
            // groupBoxSoundLevels
            // 
            groupBoxSoundLevels.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            groupBoxSoundLevels.Controls.Add(volumeMeter1);
            groupBoxSoundLevels.Controls.Add(volumeMeter2);
            groupBoxSoundLevels.Location = new System.Drawing.Point(12, 31);
            groupBoxSoundLevels.Name = "groupBoxSoundLevels";
            groupBoxSoundLevels.Size = new System.Drawing.Size(114, 425);
            groupBoxSoundLevels.TabIndex = 1;
            groupBoxSoundLevels.TabStop = false;
            groupBoxSoundLevels.Text = "Soundlevels";
            // 
            // groupBoxVolume
            // 
            groupBoxVolume.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            groupBoxVolume.Controls.Add(volumeSlider1);
            groupBoxVolume.Location = new System.Drawing.Point(12, 462);
            groupBoxVolume.Name = "groupBoxVolume";
            groupBoxVolume.Size = new System.Drawing.Size(114, 61);
            groupBoxVolume.TabIndex = 2;
            groupBoxVolume.TabStop = false;
            groupBoxVolume.Text = "Volume";
            // 
            // groupBoxWarmupMusic
            // 
            groupBoxWarmupMusic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBoxWarmupMusic.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
            groupBoxWarmupMusic.Controls.Add(listViewWarmupMusic);
            groupBoxWarmupMusic.Controls.Add(buttonWarmupStop);
            groupBoxWarmupMusic.Controls.Add(buttonWarmupPause);
            groupBoxWarmupMusic.Controls.Add(buttonWarmupPlay);
            groupBoxWarmupMusic.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            groupBoxWarmupMusic.Location = new System.Drawing.Point(656, 33);
            groupBoxWarmupMusic.Name = "groupBoxWarmupMusic";
            groupBoxWarmupMusic.Size = new System.Drawing.Size(294, 490);
            groupBoxWarmupMusic.TabIndex = 4;
            groupBoxWarmupMusic.TabStop = false;
            groupBoxWarmupMusic.Text = "Warmup music";
            // 
            // listViewWarmupMusic
            // 
            listViewWarmupMusic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listViewWarmupMusic.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader5 });
            listViewWarmupMusic.Items.AddRange(new System.Windows.Forms.ListViewItem[] { listViewItem1 });
            listViewWarmupMusic.Location = new System.Drawing.Point(7, 21);
            listViewWarmupMusic.MultiSelect = false;
            listViewWarmupMusic.Name = "listViewWarmupMusic";
            listViewWarmupMusic.ShowItemToolTips = true;
            listViewWarmupMusic.Size = new System.Drawing.Size(280, 418);
            listViewWarmupMusic.TabIndex = 2;
            listViewWarmupMusic.UseCompatibleStateImageBehavior = false;
            listViewWarmupMusic.View = System.Windows.Forms.View.Details;
            listViewWarmupMusic.SelectedIndexChanged += listViewWarmupMusic_SelectedIndexChanged;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Music";
            columnHeader5.Width = 231;
            // 
            // buttonWarmupStop
            // 
            buttonWarmupStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonWarmupStop.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            buttonWarmupStop.Enabled = false;
            buttonWarmupStop.ForeColor = System.Drawing.Color.White;
            buttonWarmupStop.Location = new System.Drawing.Point(211, 447);
            buttonWarmupStop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonWarmupStop.Name = "buttonWarmupStop";
            buttonWarmupStop.Size = new System.Drawing.Size(76, 35);
            buttonWarmupStop.TabIndex = 5;
            buttonWarmupStop.Text = "Stop";
            buttonWarmupStop.UseVisualStyleBackColor = false;
            buttonWarmupStop.Click += buttonWarmupStop_Click;
            // 
            // buttonWarmupPause
            // 
            buttonWarmupPause.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonWarmupPause.BackColor = System.Drawing.Color.FromArgb(192, 192, 0);
            buttonWarmupPause.Enabled = false;
            buttonWarmupPause.ForeColor = System.Drawing.Color.White;
            buttonWarmupPause.Location = new System.Drawing.Point(111, 447);
            buttonWarmupPause.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonWarmupPause.Name = "buttonWarmupPause";
            buttonWarmupPause.Size = new System.Drawing.Size(76, 35);
            buttonWarmupPause.TabIndex = 4;
            buttonWarmupPause.Text = "Pause";
            buttonWarmupPause.UseVisualStyleBackColor = false;
            buttonWarmupPause.Click += buttonWarmupPause_Click;
            // 
            // buttonWarmupPlay
            // 
            buttonWarmupPlay.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonWarmupPlay.BackColor = System.Drawing.Color.FromArgb(0, 192, 0);
            buttonWarmupPlay.Enabled = false;
            buttonWarmupPlay.ForeColor = System.Drawing.Color.White;
            buttonWarmupPlay.Location = new System.Drawing.Point(7, 447);
            buttonWarmupPlay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonWarmupPlay.Name = "buttonWarmupPlay";
            buttonWarmupPlay.Size = new System.Drawing.Size(76, 35);
            buttonWarmupPlay.TabIndex = 3;
            buttonWarmupPlay.Text = "Play";
            buttonWarmupPlay.UseVisualStyleBackColor = false;
            buttonWarmupPlay.Click += buttonWarmupPlay_Click;
            // 
            // groupBoxBreakMusic
            // 
            groupBoxBreakMusic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBoxBreakMusic.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
            groupBoxBreakMusic.Controls.Add(listViewBreakMusic);
            groupBoxBreakMusic.Controls.Add(buttonBreakStop);
            groupBoxBreakMusic.Controls.Add(buttonBreakPause);
            groupBoxBreakMusic.Controls.Add(buttonBreakPlay);
            groupBoxBreakMusic.Location = new System.Drawing.Point(956, 31);
            groupBoxBreakMusic.Name = "groupBoxBreakMusic";
            groupBoxBreakMusic.Size = new System.Drawing.Size(294, 492);
            groupBoxBreakMusic.TabIndex = 5;
            groupBoxBreakMusic.TabStop = false;
            groupBoxBreakMusic.Text = "Break music";
            // 
            // listViewBreakMusic
            // 
            listViewBreakMusic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listViewBreakMusic.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader6 });
            listViewBreakMusic.Items.AddRange(new System.Windows.Forms.ListViewItem[] { listViewItem2 });
            listViewBreakMusic.Location = new System.Drawing.Point(7, 23);
            listViewBreakMusic.MultiSelect = false;
            listViewBreakMusic.Name = "listViewBreakMusic";
            listViewBreakMusic.ShowItemToolTips = true;
            listViewBreakMusic.Size = new System.Drawing.Size(280, 418);
            listViewBreakMusic.TabIndex = 2;
            listViewBreakMusic.UseCompatibleStateImageBehavior = false;
            listViewBreakMusic.View = System.Windows.Forms.View.Details;
            listViewBreakMusic.SelectedIndexChanged += listViewBreakMusic_SelectedIndexChanged;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Music";
            columnHeader6.Width = 231;
            // 
            // buttonBreakStop
            // 
            buttonBreakStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonBreakStop.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            buttonBreakStop.Enabled = false;
            buttonBreakStop.ForeColor = System.Drawing.Color.White;
            buttonBreakStop.Location = new System.Drawing.Point(211, 449);
            buttonBreakStop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonBreakStop.Name = "buttonBreakStop";
            buttonBreakStop.Size = new System.Drawing.Size(76, 35);
            buttonBreakStop.TabIndex = 5;
            buttonBreakStop.Text = "Stop";
            buttonBreakStop.UseVisualStyleBackColor = false;
            buttonBreakStop.Click += buttonBreakStop_Click;
            // 
            // buttonBreakPause
            // 
            buttonBreakPause.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonBreakPause.BackColor = System.Drawing.Color.FromArgb(192, 192, 0);
            buttonBreakPause.Enabled = false;
            buttonBreakPause.ForeColor = System.Drawing.Color.White;
            buttonBreakPause.Location = new System.Drawing.Point(111, 449);
            buttonBreakPause.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonBreakPause.Name = "buttonBreakPause";
            buttonBreakPause.Size = new System.Drawing.Size(76, 35);
            buttonBreakPause.TabIndex = 4;
            buttonBreakPause.Text = "Pause";
            buttonBreakPause.UseVisualStyleBackColor = false;
            buttonBreakPause.Click += buttonBreakPause_Click;
            // 
            // buttonBreakPlay
            // 
            buttonBreakPlay.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonBreakPlay.BackColor = System.Drawing.Color.FromArgb(0, 192, 0);
            buttonBreakPlay.Enabled = false;
            buttonBreakPlay.ForeColor = System.Drawing.Color.White;
            buttonBreakPlay.Location = new System.Drawing.Point(7, 449);
            buttonBreakPlay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonBreakPlay.Name = "buttonBreakPlay";
            buttonBreakPlay.Size = new System.Drawing.Size(76, 35);
            buttonBreakPlay.TabIndex = 3;
            buttonBreakPlay.Text = "Play";
            buttonBreakPlay.UseVisualStyleBackColor = false;
            buttonBreakPlay.Click += buttonBreakPlay_Click;
            // 
            // openFileDialogMusicarchive
            // 
            openFileDialogMusicarchive.Filter = "zip-files|*.zip|All files|*.*";
            openFileDialogMusicarchive.ReadOnlyChecked = true;
            openFileDialogMusicarchive.RestoreDirectory = true;
            // 
            // openFileDialogStarFS
            // 
            openFileDialogStarFS.Filter = "StarFS competitiondatabase|*.db|All files|*.*";
            openFileDialogStarFS.RestoreDirectory = true;
            // 
            // openFileDialogSportTA
            // 
            openFileDialogSportTA.Filter = "Anmälningsfil|*.json|Alla filer|*.*";
            openFileDialogSportTA.RestoreDirectory = true;
            openFileDialogSportTA.Title = "Öppna anmälningsfil från SportTA";
            // 
            // formMusicPlayer
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(1264, 561);
            Controls.Add(groupBoxBreakMusic);
            Controls.Add(groupBoxWarmupMusic);
            Controls.Add(groupBoxVolume);
            Controls.Add(groupBoxSoundLevels);
            Controls.Add(statusStrip1);
            Controls.Add(groupBoxParticipantMusic);
            Controls.Add(menuStrip1);
            Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "formMusicPlayer";
            Text = "Skaters MusicPlayer";
            FormClosing += formMusicPlayer_FormClosing;
            groupBoxParticipantMusic.ResumeLayout(false);
            groupBoxParticipantMusic.PerformLayout();
            groupBoxAutoPauseMusic.ResumeLayout(false);
            groupBoxAutoPauseMusic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPause).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarPosition).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBoxSoundLevels.ResumeLayout(false);
            groupBoxVolume.ResumeLayout(false);
            groupBoxWarmupMusic.ResumeLayout(false);
            groupBoxBreakMusic.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonStop;
        private NAudio.Gui.VolumeSlider volumeSlider1;
        private NAudio.Gui.VolumeMeter volumeMeter1;
        private NAudio.Gui.VolumeMeter volumeMeter2;
        private System.Windows.Forms.ListView listViewParticipants;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.GroupBox groupBoxParticipantMusic;
        private System.Windows.Forms.TrackBar trackBarPosition;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelCurrentTime;
        private System.Windows.Forms.Label labelTotalTime;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.GroupBox groupBoxAutoPauseMusic;
        private NAudio.Gui.VolumeSlider volumeSliderPause;
        private System.Windows.Forms.NumericUpDown numericUpDownPause;
        private System.Windows.Forms.CheckBox checkBoxAutoPauseMusic;
        private System.Windows.Forms.Label labelDelay;
        private System.Windows.Forms.GroupBox groupBoxSoundLevels;
        private System.Windows.Forms.GroupBox groupBoxVolume;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxWarmupMusic;
        private System.Windows.Forms.Button buttonWarmupStop;
        private System.Windows.Forms.Button buttonWarmupPause;
        private System.Windows.Forms.Button buttonWarmupPlay;
        private System.Windows.Forms.GroupBox groupBoxBreakMusic;
        private System.Windows.Forms.Button buttonBreakStop;
        private System.Windows.Forms.Button buttonBreakPause;
        private System.Windows.Forms.Button buttonBreakPlay;
        private System.Windows.Forms.ListView listViewWarmupMusic;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ListView listViewBreakMusic;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ToolStripMenuItem editCategoriesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editParticipantsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editEventtoolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialogMusicarchive;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ToolStripMenuItem importToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem UnzipMusicfiletoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoconnectMusicToParticipantsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importFromStarFSToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialogStarFS;
        private System.Windows.Forms.ToolStripMenuItem fSManagerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uppdateringFinnsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sportTAToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialogSportTA;
        private System.Windows.Forms.ToolStripMenuItem manualToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem homepageToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}

