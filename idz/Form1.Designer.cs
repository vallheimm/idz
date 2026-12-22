using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace idz
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            source = new TextBox();
            openFileDialog = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            file_menu = new ToolStripMenuItem();
            file_new = new ToolStripMenuItem();
            file_open = new ToolStripMenuItem();
            file_save = new ToolStripMenuItem();
            file_save_as = new ToolStripMenuItem();
            edit_menu = new ToolStripMenuItem();
            edit_undo = new ToolStripMenuItem();
            edit_copy = new ToolStripMenuItem();
            edit_paste = new ToolStripMenuItem();
            edit_cut = new ToolStripMenuItem();
            edit_select_all = new ToolStripMenuItem();
            edit_clear = new ToolStripMenuItem();
            statsToolStripMenuItem = new ToolStripMenuItem();
            stats_mainstats = new ToolStripMenuItem();
            about_menu = new ToolStripMenuItem();
            saveFileDialog = new SaveFileDialog();
            contextMenuStrip1 = new ContextMenuStrip(components);
            label1 = new Label();
            label2 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // source
            // 
            source.BackColor = SystemColors.Window;
            source.Location = new Point(114, 84);
            source.Multiline = true;
            source.Name = "source";
            source.ScrollBars = ScrollBars.Vertical;
            source.Size = new Size(635, 368);
            source.TabIndex = 2;
            source.TextChanged += source_TextChanged;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            openFileDialog.FileOk += openFileDialog_FileOk;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { file_menu, edit_menu, statsToolStripMenuItem, about_menu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(828, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // file_menu
            // 
            file_menu.BackColor = SystemColors.Window;
            file_menu.DropDownItems.AddRange(new ToolStripItem[] { file_new, file_open, file_save, file_save_as });
            file_menu.Name = "file_menu";
            file_menu.Size = new Size(37, 20);
            file_menu.Text = "File";
            // 
            // file_new
            // 
            file_new.BackColor = SystemColors.Window;
            file_new.Name = "file_new";
            file_new.Size = new Size(114, 22);
            file_new.Text = "New";
            file_new.Click += file_new_Click;
            // 
            // file_open
            // 
            file_open.BackColor = SystemColors.Window;
            file_open.Name = "file_open";
            file_open.Size = new Size(114, 22);
            file_open.Text = "Open";
            file_open.Click += openfileinteract_Click;
            // 
            // file_save
            // 
            file_save.BackColor = SystemColors.Window;
            file_save.Name = "file_save";
            file_save.Size = new Size(114, 22);
            file_save.Text = "Save";
            file_save.Click += file_save_Click;
            // 
            // file_save_as
            // 
            file_save_as.BackColor = SystemColors.Window;
            file_save_as.Name = "file_save_as";
            file_save_as.Size = new Size(114, 22);
            file_save_as.Text = "Save As";
            file_save_as.Click += file_save_as_Click;
            // 
            // edit_menu
            // 
            edit_menu.BackColor = SystemColors.Window;
            edit_menu.DropDownItems.AddRange(new ToolStripItem[] { edit_undo, edit_copy, edit_paste, edit_cut, edit_select_all, edit_clear });
            edit_menu.Name = "edit_menu";
            edit_menu.Size = new Size(39, 20);
            edit_menu.Text = "Edit";
            // 
            // edit_undo
            // 
            edit_undo.Name = "edit_undo";
            edit_undo.Size = new Size(122, 22);
            edit_undo.Text = "Undo";
            edit_undo.Click += edit_undo_Click;
            // 
            // edit_copy
            // 
            edit_copy.Name = "edit_copy";
            edit_copy.Size = new Size(122, 22);
            edit_copy.Text = "Copy";
            edit_copy.Click += edit_copy_Click;
            // 
            // edit_paste
            // 
            edit_paste.Name = "edit_paste";
            edit_paste.Size = new Size(122, 22);
            edit_paste.Text = "Paste";
            edit_paste.Click += edit_paste_Click;
            // 
            // edit_cut
            // 
            edit_cut.Name = "edit_cut";
            edit_cut.Size = new Size(122, 22);
            edit_cut.Text = "Cut";
            edit_cut.Click += edit_cut_Click;
            // 
            // edit_select_all
            // 
            edit_select_all.Name = "edit_select_all";
            edit_select_all.Size = new Size(122, 22);
            edit_select_all.Text = "Select All";
            edit_select_all.Click += edit_select_all_Click;
            // 
            // edit_clear
            // 
            edit_clear.Name = "edit_clear";
            edit_clear.Size = new Size(122, 22);
            edit_clear.Text = "Clear";
            edit_clear.Click += edit_clear_Click;
            // 
            // statsToolStripMenuItem
            // 
            statsToolStripMenuItem.BackColor = SystemColors.Window;
            statsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stats_mainstats });
            statsToolStripMenuItem.Name = "statsToolStripMenuItem";
            statsToolStripMenuItem.Size = new Size(44, 20);
            statsToolStripMenuItem.Text = "Stats";
            // 
            // stats_mainstats
            // 
            stats_mainstats.BackColor = SystemColors.Window;
            stats_mainstats.Name = "stats_mainstats";
            stats_mainstats.Size = new Size(129, 22);
            stats_mainstats.Text = "Main Stats";
            stats_mainstats.Click += stats_mainstats_Click;
            // 
            // about_menu
            // 
            about_menu.BackColor = SystemColors.Window;
            about_menu.Name = "about_menu";
            about_menu.Size = new Size(52, 20);
            about_menu.Text = "About";
            about_menu.Click += about_menu_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 53);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 7;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.Location = new Point(114, 53);
            label2.Name = "label2";
            label2.Size = new Size(276, 24);
            label2.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(828, 505);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(source);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox source;
        private OpenFileDialog openFileDialog;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem file_menu;
        private ToolStripMenuItem file_open;
        private ToolStripMenuItem edit_menu;
        private ToolStripMenuItem about_menu;
        private ToolStripMenuItem file_new;
        private ToolStripMenuItem file_save;
        private ToolStripMenuItem file_save_as;
        private SaveFileDialog saveFileDialog;
        private ToolStripMenuItem edit_undo;
        private ToolStripMenuItem edit_copy;
        private ToolStripMenuItem edit_paste;
        private ToolStripMenuItem edit_cut;
        private ToolStripMenuItem edit_select_all;
        private ToolStripMenuItem edit_clear;
        private ToolStripMenuItem statsToolStripMenuItem;
        private ToolStripMenuItem stats_mainstats;
        private ContextMenuStrip contextMenuStrip1;
        private Label label1;
        private Label label2;
    }
}
