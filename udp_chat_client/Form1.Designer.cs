namespace udp_chat_client
{
    partial class Form1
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
            this.tb_print_message = new System.Windows.Forms.TextBox();
            this.tb_message = new System.Windows.Forms.TextBox();
            this.btn_open_picture = new System.Windows.Forms.Button();
            this.btn_send = new System.Windows.Forms.Button();
            this.picture_box = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picture_box)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_print_message
            // 
            this.tb_print_message.Location = new System.Drawing.Point(12, 12);
            this.tb_print_message.Multiline = true;
            this.tb_print_message.Name = "tb_print_message";
            this.tb_print_message.Size = new System.Drawing.Size(284, 426);
            this.tb_print_message.TabIndex = 0;
            // 
            // tb_message
            // 
            this.tb_message.Location = new System.Drawing.Point(302, 297);
            this.tb_message.Multiline = true;
            this.tb_message.Name = "tb_message";
            this.tb_message.Size = new System.Drawing.Size(486, 69);
            this.tb_message.TabIndex = 1;
            // 
            // btn_open_picture
            // 
            this.btn_open_picture.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_open_picture.Location = new System.Drawing.Point(302, 372);
            this.btn_open_picture.Name = "btn_open_picture";
            this.btn_open_picture.Size = new System.Drawing.Size(246, 66);
            this.btn_open_picture.TabIndex = 2;
            this.btn_open_picture.Text = "Open picture";
            this.btn_open_picture.UseVisualStyleBackColor = true;
            this.btn_open_picture.Click += new System.EventHandler(this.btn_open_picture_Click);
            // 
            // btn_send
            // 
            this.btn_send.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_send.Location = new System.Drawing.Point(554, 372);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(234, 66);
            this.btn_send.TabIndex = 3;
            this.btn_send.Text = "Send";
            this.btn_send.UseVisualStyleBackColor = true;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // picture_box
            // 
            this.picture_box.Location = new System.Drawing.Point(302, 12);
            this.picture_box.Name = "picture_box";
            this.picture_box.Size = new System.Drawing.Size(486, 279);
            this.picture_box.TabIndex = 4;
            this.picture_box.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picture_box);
            this.Controls.Add(this.btn_send);
            this.Controls.Add(this.btn_open_picture);
            this.Controls.Add(this.tb_message);
            this.Controls.Add(this.tb_print_message);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picture_box)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_print_message;
        private System.Windows.Forms.TextBox tb_message;
        private System.Windows.Forms.Button btn_open_picture;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.PictureBox picture_box;
    }
}

