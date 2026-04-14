namespace pokemonlista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            lblnome = new Label();
            txtbuscar = new TextBox();
            btnanterior = new Button();
            btnproximo = new Button();
            picpokemon = new PictureBox();
            pictureBox1 = new PictureBox();
            picpokemons = new PictureBox();
            pictureBox8 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picpokemon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picpokemons).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 319);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(149, 131);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(651, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(149, 131);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(651, 319);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(149, 131);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, 0);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(149, 131);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(89, 150);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(149, 131);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 5;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(551, 150);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(149, 131);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 6;
            pictureBox7.TabStop = false;
            // 
            // lblnome
            // 
            lblnome.AutoSize = true;
            lblnome.BackColor = Color.White;
            lblnome.Font = new Font("SimSun", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblnome.Location = new Point(318, 243);
            lblnome.Name = "lblnome";
            lblnome.Size = new Size(88, 24);
            lblnome.TabIndex = 8;
            lblnome.Text = "label1";
            lblnome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtbuscar
            // 
            txtbuscar.Location = new Point(318, 295);
            txtbuscar.Name = "txtbuscar";
            txtbuscar.Size = new Size(100, 23);
            txtbuscar.TabIndex = 9;
            txtbuscar.Text = "nome ou numero";
            txtbuscar.KeyDown += txtBusca_KeyDown;
            // 
            // btnanterior
            // 
            btnanterior.Location = new Point(278, 361);
            btnanterior.Name = "btnanterior";
            btnanterior.Size = new Size(75, 23);
            btnanterior.TabIndex = 10;
            btnanterior.Text = "<-Anterior";
            btnanterior.UseVisualStyleBackColor = true;
            btnanterior.Click += btnAnterior_Click;
            // 
            // btnproximo
            // 
            btnproximo.Location = new Point(409, 361);
            btnproximo.Name = "btnproximo";
            btnproximo.Size = new Size(75, 23);
            btnproximo.TabIndex = 11;
            btnproximo.Text = "Proximo->";
            btnproximo.UseVisualStyleBackColor = true;
            btnproximo.Click += btnProximo_Click;
            // 
            // picpokemon
            // 
            picpokemon.Dock = DockStyle.Fill;
            picpokemon.Location = new Point(0, 0);
            picpokemon.Name = "picpokemon";
            picpokemon.Size = new Size(800, 0);
            picpokemon.SizeMode = PictureBoxSizeMode.Zoom;
            picpokemon.TabIndex = 0;
            picpokemon.TabStop = false;
            picpokemon.Click += pictureBox1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Bottom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 450);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // picpokemons
            // 
            picpokemons.BackColor = Color.Transparent;
            picpokemons.InitialImage = (Image)resources.GetObject("picpokemons.InitialImage");
            picpokemons.Location = new Point(0, 0);
            picpokemons.Name = "picpokemons";
            picpokemons.Size = new Size(800, 0);
            picpokemons.TabIndex = 13;
            picpokemons.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.ErrorImage = (Image)resources.GetObject("pictureBox8.ErrorImage");
            pictureBox8.InitialImage = (Image)resources.GetObject("pictureBox8.InitialImage");
            pictureBox8.Location = new Point(306, 134);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(100, 50);
            pictureBox8.TabIndex = 14;
            pictureBox8.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox8);
            Controls.Add(picpokemons);
            Controls.Add(picpokemon);
            Controls.Add(btnproximo);
            Controls.Add(btnanterior);
            Controls.Add(txtbuscar);
            Controls.Add(lblnome);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)picpokemon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picpokemons).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Label lblnome;
        private TextBox txtbuscar;
        private Button btnanterior;
        private Button btnproximo;
        private PictureBox picpokemon;
        private PictureBox pictureBox1;
        private PictureBox picpokemons;
        private PictureBox pictureBox8;
    }
}
