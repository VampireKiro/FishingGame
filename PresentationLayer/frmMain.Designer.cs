namespace PresentationLayer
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
            picCaughtFish = new PictureBox();
            lblCaughtFish = new Label();
            btnFish = new Button();
            pictureBox1 = new PictureBox();
            lblFishCaught = new Label();
            btnSellFish = new Button();
            lblMoney = new Label();
            prgFishBar = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)picCaughtFish).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // picCaughtFish
            // 
            picCaughtFish.Location = new Point(12, 314);
            picCaughtFish.Name = "picCaughtFish";
            picCaughtFish.Size = new Size(166, 107);
            picCaughtFish.SizeMode = PictureBoxSizeMode.StretchImage;
            picCaughtFish.TabIndex = 0;
            picCaughtFish.TabStop = false;
            // 
            // lblCaughtFish
            // 
            lblCaughtFish.AutoSize = true;
            lblCaughtFish.Location = new Point(49, 424);
            lblCaughtFish.Name = "lblCaughtFish";
            lblCaughtFish.Size = new Size(94, 15);
            lblCaughtFish.TabIndex = 1;
            lblCaughtFish.Text = "Go Catch A Fish!";
            // 
            // btnFish
            // 
            btnFish.Location = new Point(369, 325);
            btnFish.Name = "btnFish";
            btnFish.Size = new Size(75, 23);
            btnFish.TabIndex = 2;
            btnFish.Text = "Fish";
            btnFish.UseVisualStyleBackColor = true;
            btnFish.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(171, 88);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(476, 220);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // lblFishCaught
            // 
            lblFishCaught.AutoSize = true;
            lblFishCaught.Location = new Point(17, 14);
            lblFishCaught.Name = "lblFishCaught";
            lblFishCaught.Size = new Size(82, 15);
            lblFishCaught.TabIndex = 4;
            lblFishCaught.Text = "Fish Caught: 0";
            // 
            // btnSellFish
            // 
            btnSellFish.Location = new Point(17, 58);
            btnSellFish.Name = "btnSellFish";
            btnSellFish.Size = new Size(75, 23);
            btnSellFish.TabIndex = 5;
            btnSellFish.Text = "Sell";
            btnSellFish.UseVisualStyleBackColor = true;
            btnSellFish.Click += btnSellFish_Click;
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.Location = new Point(17, 29);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(85, 15);
            lblMoney.TabIndex = 6;
            lblMoney.Text = "Total Money: 0";
            // 
            // prgFishBar
            // 
            prgFishBar.Location = new Point(215, 376);
            prgFishBar.Name = "prgFishBar";
            prgFishBar.Size = new Size(536, 23);
            prgFishBar.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(prgFishBar);
            Controls.Add(lblMoney);
            Controls.Add(btnSellFish);
            Controls.Add(lblFishCaught);
            Controls.Add(pictureBox1);
            Controls.Add(btnFish);
            Controls.Add(lblCaughtFish);
            Controls.Add(picCaughtFish);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picCaughtFish).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picCaughtFish;
        private Label lblCaughtFish;
        private Button btnFish;
        private PictureBox pictureBox1;
        private Label lblFishCaught;
        private Button btnSellFish;
        private Label lblMoney;
        private ProgressBar prgFishBar;
    }
}
