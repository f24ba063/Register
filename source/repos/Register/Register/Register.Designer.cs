namespace Register
{
    partial class Register
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.daikon_p = new System.Windows.Forms.Label();
            this.tsumire_p = new System.Windows.Forms.Label();
            this.hanpen_p = new System.Windows.Forms.Label();
            this.ganmo_p = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Tax = new System.Windows.Forms.RadioButton();
            this.noTax = new System.Windows.Forms.RadioButton();
            this.pay = new System.Windows.Forms.Button();
            this.price = new System.Windows.Forms.Label();
            this.daikon = new System.Windows.Forms.CheckBox();
            this.hanpen = new System.Windows.Forms.CheckBox();
            this.ganmo = new System.Windows.Forms.CheckBox();
            this.tsumire = new System.Windows.Forms.CheckBox();
            this.tsuyu = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // daikon_p
            // 
            this.daikon_p.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.daikon_p.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.daikon_p.Location = new System.Drawing.Point(177, 48);
            this.daikon_p.Name = "daikon_p";
            this.daikon_p.Size = new System.Drawing.Size(131, 32);
            this.daikon_p.TabIndex = 5;
            this.daikon_p.Text = "100";
            // 
            // tsumire_p
            // 
            this.tsumire_p.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.tsumire_p.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.tsumire_p.Location = new System.Drawing.Point(177, 135);
            this.tsumire_p.Name = "tsumire_p";
            this.tsumire_p.Size = new System.Drawing.Size(131, 32);
            this.tsumire_p.TabIndex = 6;
            this.tsumire_p.Text = "120";
            // 
            // hanpen_p
            // 
            this.hanpen_p.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.hanpen_p.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.hanpen_p.Location = new System.Drawing.Point(177, 228);
            this.hanpen_p.Name = "hanpen_p";
            this.hanpen_p.Size = new System.Drawing.Size(131, 32);
            this.hanpen_p.TabIndex = 7;
            this.hanpen_p.Text = "80";
            // 
            // ganmo_p
            // 
            this.ganmo_p.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ganmo_p.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.ganmo_p.Location = new System.Drawing.Point(177, 316);
            this.ganmo_p.Name = "ganmo_p";
            this.ganmo_p.Size = new System.Drawing.Size(131, 32);
            this.ganmo_p.TabIndex = 8;
            this.ganmo_p.Text = "130";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.label5.Location = new System.Drawing.Point(177, 406);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 32);
            this.label5.TabIndex = 9;
            this.label5.Text = "無料";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Tax);
            this.groupBox1.Controls.Add(this.noTax);
            this.groupBox1.Location = new System.Drawing.Point(551, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 166);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // Tax
            // 
            this.Tax.AutoSize = true;
            this.Tax.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.Tax.Location = new System.Drawing.Point(32, 108);
            this.Tax.Name = "Tax";
            this.Tax.Size = new System.Drawing.Size(97, 37);
            this.Tax.TabIndex = 12;
            this.Tax.TabStop = true;
            this.Tax.Text = "税込";
            this.Tax.UseVisualStyleBackColor = true;
            this.Tax.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // noTax
            // 
            this.noTax.AutoSize = true;
            this.noTax.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.noTax.Location = new System.Drawing.Point(32, 32);
            this.noTax.Name = "noTax";
            this.noTax.Size = new System.Drawing.Size(97, 37);
            this.noTax.TabIndex = 11;
            this.noTax.TabStop = true;
            this.noTax.Text = "税抜";
            this.noTax.UseVisualStyleBackColor = true;
            this.noTax.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // pay
            // 
            this.pay.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.pay.Location = new System.Drawing.Point(551, 228);
            this.pay.Name = "pay";
            this.pay.Size = new System.Drawing.Size(205, 70);
            this.pay.TabIndex = 11;
            this.pay.Text = "確認";
            this.pay.UseVisualStyleBackColor = true;
            this.pay.Click += new System.EventHandler(this.pay_Click);
            // 
            // price
            // 
            this.price.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.price.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.price.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.price.Location = new System.Drawing.Point(625, 406);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(131, 32);
            this.price.TabIndex = 12;
            this.price.Text = "0";
            this.price.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.price.Click += new System.EventHandler(this.price_Click);
            // 
            // daikon
            // 
            this.daikon.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.daikon.Location = new System.Drawing.Point(12, 25);
            this.daikon.Name = "daikon";
            this.daikon.Size = new System.Drawing.Size(140, 68);
            this.daikon.TabIndex = 13;
            this.daikon.Text = "大根";
            this.daikon.UseVisualStyleBackColor = true;
            this.daikon.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // hanpen
            // 
            this.hanpen.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.hanpen.Location = new System.Drawing.Point(12, 192);
            this.hanpen.Name = "hanpen";
            this.hanpen.Size = new System.Drawing.Size(140, 68);
            this.hanpen.TabIndex = 14;
            this.hanpen.Text = "はんぺん";
            this.hanpen.UseVisualStyleBackColor = true;
            this.hanpen.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // ganmo
            // 
            this.ganmo.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.ganmo.Location = new System.Drawing.Point(22, 280);
            this.ganmo.Name = "ganmo";
            this.ganmo.Size = new System.Drawing.Size(140, 68);
            this.ganmo.TabIndex = 15;
            this.ganmo.Text = "がんも";
            this.ganmo.UseVisualStyleBackColor = true;
            this.ganmo.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tsumire
            // 
            this.tsumire.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.tsumire.Location = new System.Drawing.Point(12, 108);
            this.tsumire.Name = "tsumire";
            this.tsumire.Size = new System.Drawing.Size(140, 68);
            this.tsumire.TabIndex = 16;
            this.tsumire.Text = "つみれ";
            this.tsumire.UseVisualStyleBackColor = true;
            this.tsumire.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tsuyu
            // 
            this.tsuyu.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.tsuyu.Location = new System.Drawing.Point(22, 378);
            this.tsuyu.Name = "tsuyu";
            this.tsuyu.Size = new System.Drawing.Size(158, 60);
            this.tsuyu.TabIndex = 17;
            this.tsuyu.Text = "つゆ増量";
            this.tsuyu.UseVisualStyleBackColor = true;
            this.tsuyu.CheckedChanged += new System.EventHandler(this.tsuyu_CheckedChanged);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.label1.Location = new System.Drawing.Point(463, 228);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 73);
            this.label1.TabIndex = 18;
            this.label1.Text = "つゆ増量";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 24F);
            this.label2.Location = new System.Drawing.Point(747, 406);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 43);
            this.label2.TabIndex = 19;
            this.label2.Text = "円";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("MS UI Gothic", 20F);
            this.label3.Location = new System.Drawing.Point(493, 316);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(275, 72);
            this.label3.TabIndex = 20;
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tsuyu);
            this.Controls.Add(this.tsumire);
            this.Controls.Add(this.ganmo);
            this.Controls.Add(this.hanpen);
            this.Controls.Add(this.daikon);
            this.Controls.Add(this.price);
            this.Controls.Add(this.pay);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.ganmo_p);
            this.Controls.Add(this.hanpen_p);
            this.Controls.Add(this.tsumire_p);
            this.Controls.Add(this.daikon_p);
            this.Name = "Register";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Register_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label daikon_p;
        private System.Windows.Forms.Label tsumire_p;
        private System.Windows.Forms.Label hanpen_p;
        private System.Windows.Forms.Label ganmo_p;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton noTax;
        private System.Windows.Forms.RadioButton Tax;
        private System.Windows.Forms.Button pay;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.CheckBox daikon;
        private System.Windows.Forms.CheckBox hanpen;
        private System.Windows.Forms.CheckBox ganmo;
        private System.Windows.Forms.CheckBox tsumire;
        private System.Windows.Forms.CheckBox tsuyu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

