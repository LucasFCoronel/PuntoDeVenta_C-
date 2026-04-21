namespace PuntoDeVenta
{
    partial class FormUser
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textNombre = new System.Windows.Forms.TextBox();
            this.textApellido = new System.Windows.Forms.TextBox();
            this.textDni = new System.Windows.Forms.TextBox();
            this.textTelef = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textUsuario = new System.Windows.Forms.TextBox();
            this.textContraseña = new System.Windows.Forms.TextBox();
            this.Nuevo_Usuario = new System.Windows.Forms.Button();
            this.Modificar_usuario = new System.Windows.Forms.Button();
            this.Eliminar_Usuario = new System.Windows.Forms.Button();
            this.btcerrrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(176, 287);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Apellidos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(322, 287);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Dni";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(450, 287);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Telefono";
            // 
            // textNombre
            // 
            this.textNombre.Location = new System.Drawing.Point(47, 327);
            this.textNombre.Name = "textNombre";
            this.textNombre.Size = new System.Drawing.Size(100, 22);
            this.textNombre.TabIndex = 4;
            // 
            // textApellido
            // 
            this.textApellido.Location = new System.Drawing.Point(179, 327);
            this.textApellido.Name = "textApellido";
            this.textApellido.Size = new System.Drawing.Size(100, 22);
            this.textApellido.TabIndex = 5;
            // 
            // textDni
            // 
            this.textDni.Location = new System.Drawing.Point(325, 327);
            this.textDni.Name = "textDni";
            this.textDni.Size = new System.Drawing.Size(100, 22);
            this.textDni.TabIndex = 6;
            // 
            // textTelef
            // 
            this.textTelef.Location = new System.Drawing.Point(453, 327);
            this.textTelef.Name = "textTelef";
            this.textTelef.Size = new System.Drawing.Size(100, 22);
            this.textTelef.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(721, 287);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Usuario ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(866, 287);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Contraseña";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(58, 29);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(988, 202);
            this.dataGridView1.TabIndex = 10;
            // 
            // textUsuario
            // 
            this.textUsuario.Location = new System.Drawing.Point(724, 327);
            this.textUsuario.Name = "textUsuario";
            this.textUsuario.Size = new System.Drawing.Size(100, 22);
            this.textUsuario.TabIndex = 11;
            // 
            // textContraseña
            // 
            this.textContraseña.Location = new System.Drawing.Point(869, 326);
            this.textContraseña.Name = "textContraseña";
            this.textContraseña.Size = new System.Drawing.Size(100, 22);
            this.textContraseña.TabIndex = 12;
            // 
            // Nuevo_Usuario
            // 
            this.Nuevo_Usuario.Location = new System.Drawing.Point(47, 383);
            this.Nuevo_Usuario.Name = "Nuevo_Usuario";
            this.Nuevo_Usuario.Size = new System.Drawing.Size(100, 54);
            this.Nuevo_Usuario.TabIndex = 13;
            this.Nuevo_Usuario.Text = "Nuevo Usuario";
            this.Nuevo_Usuario.UseVisualStyleBackColor = true;
            this.Nuevo_Usuario.Click += new System.EventHandler(this.Nuevo_Usuario_Click);
            // 
            // Modificar_usuario
            // 
            this.Modificar_usuario.Location = new System.Drawing.Point(179, 383);
            this.Modificar_usuario.Name = "Modificar_usuario";
            this.Modificar_usuario.Size = new System.Drawing.Size(100, 54);
            this.Modificar_usuario.TabIndex = 14;
            this.Modificar_usuario.Text = "Modificar Usuario";
            this.Modificar_usuario.UseVisualStyleBackColor = true;
            this.Modificar_usuario.Click += new System.EventHandler(this.Modificar_usuario_Click);
            // 
            // Eliminar_Usuario
            // 
            this.Eliminar_Usuario.Location = new System.Drawing.Point(325, 383);
            this.Eliminar_Usuario.Name = "Eliminar_Usuario";
            this.Eliminar_Usuario.Size = new System.Drawing.Size(100, 54);
            this.Eliminar_Usuario.TabIndex = 15;
            this.Eliminar_Usuario.Text = "Eliminar Usuario ";
            this.Eliminar_Usuario.UseVisualStyleBackColor = true;
            this.Eliminar_Usuario.Click += new System.EventHandler(this.button3_Click);
            // 
            // btcerrrar
            // 
            this.btcerrrar.Location = new System.Drawing.Point(869, 383);
            this.btcerrrar.Name = "btcerrrar";
            this.btcerrrar.Size = new System.Drawing.Size(100, 54);
            this.btcerrrar.TabIndex = 16;
            this.btcerrrar.Text = "Cerrar";
            this.btcerrrar.UseVisualStyleBackColor = true;
            this.btcerrrar.Click += new System.EventHandler(this.button4_Click);
            // 
            // FormUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 471);
            this.Controls.Add(this.btcerrrar);
            this.Controls.Add(this.Eliminar_Usuario);
            this.Controls.Add(this.Modificar_usuario);
            this.Controls.Add(this.Nuevo_Usuario);
            this.Controls.Add(this.textContraseña);
            this.Controls.Add(this.textUsuario);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textTelef);
            this.Controls.Add(this.textDni);
            this.Controls.Add(this.textApellido);
            this.Controls.Add(this.textNombre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormUser";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textNombre;
        private System.Windows.Forms.TextBox textApellido;
        private System.Windows.Forms.TextBox textDni;
        private System.Windows.Forms.TextBox textTelef;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textUsuario;
        private System.Windows.Forms.TextBox textContraseña;
        private System.Windows.Forms.Button Nuevo_Usuario;
        private System.Windows.Forms.Button Modificar_usuario;
        private System.Windows.Forms.Button Eliminar_Usuario;
        private System.Windows.Forms.Button btcerrrar;
    }
}