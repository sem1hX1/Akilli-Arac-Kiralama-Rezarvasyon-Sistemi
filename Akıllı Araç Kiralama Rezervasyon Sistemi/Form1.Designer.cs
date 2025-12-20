namespace Akıllı_Araç_Kiralama_Rezervasyon_Sistemi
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
            TabControl = new TabControl();
            tabPage1 = new TabPage();
            tabControl1 = new TabControl();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            button1 = new Button();
            label1 = new Label();
            güvenlikKoduDoğrulamaTXt = new TextBox();
            label2 = new Label();
            güvenlikkodutxt = new TextBox();
            txtKulanıcıAdı = new TextBox();
            label4 = new Label();
            label3 = new Label();
            linkLabel1 = new LinkLabel();
            txtSifre = new TextBox();
            checkBox1 = new CheckBox();
            tabPage2 = new TabPage();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            checkBox2 = new CheckBox();
            textBox5 = new TextBox();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            groupBox1 = new GroupBox();
            richTextBox1 = new RichTextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            tabPage3 = new TabPage();
            TabControl.SuspendLayout();
            tabPage1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // TabControl
            // 
            TabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabControl.Controls.Add(tabPage1);
            TabControl.Controls.Add(tabPage2);
            TabControl.Controls.Add(tabPage3);
            TabControl.Location = new Point(0, 0);
            TabControl.Name = "TabControl";
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(606, 502);
            TabControl.TabIndex = 10;
            TabControl.Selecting += TabControl_Selecting;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tabControl1);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(güvenlikKoduDoğrulamaTXt);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(güvenlikkodutxt);
            tabPage1.Controls.Add(txtKulanıcıAdı);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(linkLabel1);
            tabPage1.Controls.Add(txtSifre);
            tabPage1.Controls.Add(checkBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(598, 469);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Login Panel";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(447, 141);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(8, 8);
            tabControl1.TabIndex = 21;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(0, 0);
            tabPage4.TabIndex = 0;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(0, 0);
            tabPage5.TabIndex = 1;
            tabPage5.Text = "tabPage5";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(253, 288);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 20;
            button1.Text = "Giriş Yap";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 192, 192);
            label1.Font = new Font("Tempus Sans ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(210, 35);
            label1.Name = "label1";
            label1.Size = new Size(167, 30);
            label1.TabIndex = 10;
            label1.Text = "Kulanıcı Giriş ";
            // 
            // güvenlikKoduDoğrulamaTXt
            // 
            güvenlikKoduDoğrulamaTXt.Location = new Point(308, 187);
            güvenlikKoduDoğrulamaTXt.Name = "güvenlikKoduDoğrulamaTXt";
            güvenlikKoduDoğrulamaTXt.Size = new Size(61, 27);
            güvenlikKoduDoğrulamaTXt.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.Location = new Point(127, 115);
            label2.Name = "label2";
            label2.Size = new Size(111, 23);
            label2.TabIndex = 11;
            label2.Text = "Kulanıcı Adı:";
            // 
            // güvenlikkodutxt
            // 
            güvenlikkodutxt.Enabled = false;
            güvenlikkodutxt.Location = new Point(244, 187);
            güvenlikkodutxt.Name = "güvenlikkodutxt";
            güvenlikkodutxt.Size = new Size(61, 27);
            güvenlikkodutxt.TabIndex = 18;
            // 
            // txtKulanıcıAdı
            // 
            txtKulanıcıAdı.Location = new Point(244, 114);
            txtKulanıcıAdı.Name = "txtKulanıcıAdı";
            txtKulanıcıAdı.Size = new Size(125, 27);
            txtKulanıcıAdı.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.Location = new Point(111, 188);
            label4.Name = "label4";
            label4.Size = new Size(132, 23);
            label4.TabIndex = 17;
            label4.Text = "Güvenlik Kodu:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.Location = new Point(176, 158);
            label3.Name = "label3";
            label3.Size = new Size(53, 23);
            label3.TabIndex = 13;
            label3.Text = "Şifre:";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            linkLabel1.LinkColor = Color.FromArgb(192, 0, 0);
            linkLabel1.Location = new Point(230, 262);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(139, 23);
            linkLabel1.TabIndex = 16;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Şifremi Unutum";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(244, 150);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(125, 27);
            txtSifre.TabIndex = 14;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            checkBox1.Location = new Point(244, 232);
            checkBox1.Name = "checkBox1";
            checkBox1.RightToLeft = RightToLeft.Yes;
            checkBox1.Size = new Size(122, 27);
            checkBox1.TabIndex = 15;
            checkBox1.Text = "Beni Hatrla";
            checkBox1.TextAlign = ContentAlignment.TopCenter;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(pictureBox1);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Controls.Add(groupBox1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(598, 469);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Ana Sayfa";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = Properties.Resources.FIORINO;
            pictureBox1.Location = new Point(727, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(390, 240);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9 });
            dataGridView1.Location = new Point(5, 252);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1122, 188);
            dataGridView1.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "Ad";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Soyad";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Telefon";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Tc";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Adres";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Marka";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "Model";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // Column8
            // 
            Column8.HeaderText = "Gün";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.Width = 125;
            // 
            // Column9
            // 
            Column9.HeaderText = "Ücret";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.Width = 125;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(checkBox2);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(dateTimePicker2);
            groupBox2.Controls.Add(dateTimePicker1);
            groupBox2.Controls.Add(comboBox2);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Location = new Point(285, 6);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(436, 240);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Araç Bilgileri";
            // 
            // button4
            // 
            button4.Location = new Point(319, 113);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 24;
            button4.Text = "Temizle";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // button3
            // 
            button3.Location = new Point(319, 66);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 23;
            button3.Text = "Kaydet";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // button2
            // 
            button2.Location = new Point(319, 26);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 22;
            button2.Text = "Hesapla";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(92, 191);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(59, 24);
            checkBox2.TabIndex = 21;
            checkBox2.Text = "Evet";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(92, 158);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 20;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(92, 125);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(151, 27);
            dateTimePicker2.TabIndex = 19;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(92, 92);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(151, 27);
            dateTimePicker1.TabIndex = 18;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(92, 58);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 17;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "BMW", "MERCEDES", "RENAULT", "FIAT" });
            comboBox1.Location = new Point(92, 23);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 16;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(4, 191);
            label15.Name = "label15";
            label15.Size = new Size(55, 20);
            label15.TabIndex = 15;
            label15.Text = "Kasko :";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(4, 161);
            label14.Name = "label14";
            label14.Size = new Size(68, 20);
            label14.TabIndex = 14;
            label14.Text = "G. Ücret :";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(4, 33);
            label13.Name = "label13";
            label13.Size = new Size(57, 20);
            label13.TabIndex = 10;
            label13.Text = "Marka :";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 66);
            label12.Name = "label12";
            label12.Size = new Size(59, 20);
            label12.TabIndex = 11;
            label12.Text = "Model :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(4, 99);
            label11.Name = "label11";
            label11.Size = new Size(47, 20);
            label11.TabIndex = 12;
            label11.Text = "Alım :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(4, 132);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 13;
            label10.Text = "Teslim :";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(8, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(255, 240);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Müşteri Bilgileri";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(86, 157);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(125, 75);
            richTextBox1.TabIndex = 9;
            richTextBox1.Text = "";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(86, 122);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(86, 90);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(86, 58);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(86, 26);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(0, 151);
            label9.Name = "label9";
            label9.Size = new Size(54, 20);
            label9.TabIndex = 4;
            label9.Text = "Adres :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(0, 122);
            label8.Name = "label8";
            label8.Size = new Size(30, 20);
            label8.TabIndex = 3;
            label8.Text = "Tc :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(0, 89);
            label7.Name = "label7";
            label7.Size = new Size(65, 20);
            label7.TabIndex = 2;
            label7.Text = "Telefon :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(-3, 58);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 1;
            label6.Text = "Soyad :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(-3, 26);
            label5.Name = "label5";
            label5.Size = new Size(35, 20);
            label5.TabIndex = 0;
            label5.Text = "Ad :";
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(598, 469);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "FİRMA DURUM RAPORU";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 500);
            Controls.Add(TabControl);
            Name = "Form1";
            Text = ",";
            Load += Form1_Load;
            TabControl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TabControl TabControl;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button button1;
        private Label label1;
        private TextBox güvenlikKoduDoğrulamaTXt;
        private Label label2;
        private TextBox güvenlikkodutxt;
        private TextBox txtKulanıcıAdı;
        private Label label4;
        private Label label3;
        private LinkLabel linkLabel1;
        private TextBox txtSifre;
        private CheckBox checkBox1;
        private TabPage tabPage3;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private GroupBox groupBox2;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private RichTextBox richTextBox1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label9;
        private Label label8;
        private Label label7;
        private CheckBox checkBox2;
        private TextBox textBox5;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Label label15;
        private DataGridView dataGridView1;
        private Button button4;
        private Button button3;
        private Button button2;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private TabControl tabControl1;
        private TabPage tabPage4;
        private TabPage tabPage5;
    }
}
