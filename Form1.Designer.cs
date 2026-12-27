namespace MouseEvents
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
            pnlDrawing = new Panel();
            lblStatus = new Label();
            btnOK = new Button();
            lblButton = new Label();
            SuspendLayout();
            // 
            // pnlDrawing
            // 
            pnlDrawing.Location = new Point(12, 12);
            pnlDrawing.Name = "pnlDrawing";
            pnlDrawing.Size = new Size(754, 281);
            pnlDrawing.TabIndex = 0;
            pnlDrawing.MouseDoubleClick += pnlDrawing_MouseDoubleClick;
            pnlDrawing.MouseDown += pnlDrawing_MouseDown;
            pnlDrawing.MouseMove += pnlDrawing_MouseMove;
            pnlDrawing.MouseUp += pnlDrawing_MouseUp;
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(227, 322);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(156, 38);
            lblStatus.TabIndex = 1;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(426, 328);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(112, 34);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.MouseEnter += btnOK_MouseEnter;
            btnOK.MouseLeave += btnOK_MouseLeave;
            btnOK.MouseHover += btnOK_MouseHover;
            // 
            // lblButton
            // 
            lblButton.BorderStyle = BorderStyle.FixedSingle;
            lblButton.Location = new Point(49, 322);
            lblButton.Name = "lblButton";
            lblButton.Size = new Size(156, 38);
            lblButton.TabIndex = 3;
            lblButton.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblButton);
            Controls.Add(btnOK);
            Controls.Add(lblStatus);
            Controls.Add(pnlDrawing);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDrawing;
        private Label lblStatus;
        private Button btnOK;
        private Label lblButton;
    }
}
