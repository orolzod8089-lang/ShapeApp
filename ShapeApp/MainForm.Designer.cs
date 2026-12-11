using System.Drawing;
using System.Windows.Forms;

namespace ShapeApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem shapeMenuItem;
        private ToolStripMenuItem lineMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem clearMenuItem;
        private PictureBox canvas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            shapeMenuItem = new ToolStripMenuItem();
            lineMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            тэгшӨнцөгтToolStripMenuItem = new ToolStripMenuItem();
            дугуйToolStripMenuItem = new ToolStripMenuItem();
            pieToolStripMenuItem = new ToolStripMenuItem();
            олонӨнцөгтToolStripMenuItem = new ToolStripMenuItem();
            муруйToolStripMenuItem = new ToolStripMenuItem();
            clearMenuItem = new ToolStripMenuItem();
            canvas = new PictureBox();
            pictureBoxDiagram = new PictureBox();
            btnDiagram = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)canvas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDiagram).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { shapeMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 2;
            // 
            // shapeMenuItem
            // 
            shapeMenuItem.DropDownItems.AddRange(new ToolStripItem[] { lineMenuItem, toolStripSeparator1, тэгшӨнцөгтToolStripMenuItem, дугуйToolStripMenuItem, pieToolStripMenuItem, олонӨнцөгтToolStripMenuItem, муруйToolStripMenuItem, clearMenuItem });
            shapeMenuItem.Name = "shapeMenuItem";
            shapeMenuItem.Size = new Size(56, 24);
            shapeMenuItem.Text = "Дүрс";
            // 
            // lineMenuItem
            // 
            lineMenuItem.Name = "lineMenuItem";
            lineMenuItem.Size = new Size(181, 26);
            lineMenuItem.Text = "Шулуун";
            lineMenuItem.Click += lineMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(178, 6);
            // 
            // тэгшӨнцөгтToolStripMenuItem
            // 
            тэгшӨнцөгтToolStripMenuItem.Name = "тэгшӨнцөгтToolStripMenuItem";
            тэгшӨнцөгтToolStripMenuItem.Size = new Size(181, 26);
            тэгшӨнцөгтToolStripMenuItem.Text = "Тэгш өнцөгт";
            тэгшӨнцөгтToolStripMenuItem.Click += тэгшӨнцөгтToolStripMenuItem_Click;
            // 
            // дугуйToolStripMenuItem
            // 
            дугуйToolStripMenuItem.Name = "дугуйToolStripMenuItem";
            дугуйToolStripMenuItem.Size = new Size(181, 26);
            дугуйToolStripMenuItem.Text = "Дугуй";
            дугуйToolStripMenuItem.Click += дугуйToolStripMenuItem_Click;
            // 
            // pieToolStripMenuItem
            // 
            pieToolStripMenuItem.Name = "pieToolStripMenuItem";
            pieToolStripMenuItem.Size = new Size(181, 26);
            pieToolStripMenuItem.Text = "Pie";
            pieToolStripMenuItem.Click += pieToolStripMenuItem_Click;
            // 
            // олонӨнцөгтToolStripMenuItem
            // 
            олонӨнцөгтToolStripMenuItem.Name = "олонӨнцөгтToolStripMenuItem";
            олонӨнцөгтToolStripMenuItem.Size = new Size(181, 26);
            олонӨнцөгтToolStripMenuItem.Text = "Олон өнцөгт";
            олонӨнцөгтToolStripMenuItem.Click += олонӨнцөгтToolStripMenuItem_Click;
            // 
            // муруйToolStripMenuItem
            // 
            муруйToolStripMenuItem.Name = "муруйToolStripMenuItem";
            муруйToolStripMenuItem.Size = new Size(181, 26);
            муруйToolStripMenuItem.Text = "Муруй";
            муруйToolStripMenuItem.Click += муруйToolStripMenuItem_Click;
            // 
            // clearMenuItem
            // 
            clearMenuItem.Name = "clearMenuItem";
            clearMenuItem.Size = new Size(181, 26);
            clearMenuItem.Text = "Цэвэрлэх";
            clearMenuItem.Click += clearMenuItem_Click;
            // 
            // canvas
            // 
            canvas.BackColor = Color.White;
            canvas.Dock = DockStyle.Fill;
            canvas.Location = new Point(0, 28);
            canvas.Name = "canvas";
            canvas.Size = new Size(800, 422);
            canvas.TabIndex = 1;
            canvas.TabStop = false;
            canvas.Click += canvas_Click;
            canvas.Paint += canvas_Paint;
            canvas.Resize += canvas_Resize;
            // 
            // pictureBoxDiagram
            // 
            pictureBoxDiagram.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBoxDiagram.Image = Properties.Resources.ClassDiagram;
            pictureBoxDiagram.Location = new Point(443, 192);
            pictureBoxDiagram.Name = "pictureBoxDiagram";
            pictureBoxDiagram.Size = new Size(345, 246);
            pictureBoxDiagram.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxDiagram.TabIndex = 3;
            pictureBoxDiagram.TabStop = false;
            pictureBoxDiagram.Visible = false;
            // 
            // btnDiagram
            // 
            btnDiagram.Location = new Point(42, 393);
            btnDiagram.Name = "btnDiagram";
            btnDiagram.Size = new Size(127, 29);
            btnDiagram.TabIndex = 4;
            btnDiagram.Text = "UML диаграмм";
            btnDiagram.UseVisualStyleBackColor = true;
            btnDiagram.Click += btnDiagram_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDiagram);
            Controls.Add(pictureBoxDiagram);
            Controls.Add(canvas);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "ShapeApp";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)canvas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDiagram).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolStripMenuItem тэгшӨнцөгтToolStripMenuItem;
        private ToolStripMenuItem дугуйToolStripMenuItem;
        private ToolStripMenuItem pieToolStripMenuItem;
        private ToolStripMenuItem олонӨнцөгтToolStripMenuItem;
        private ToolStripMenuItem муруйToolStripMenuItem;
        private PictureBox pictureBoxDiagram;
        private Button btnDiagram;
    }
}