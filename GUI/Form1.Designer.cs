namespace GUI
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cboServerType = new System.Windows.Forms.ComboBox();
            this.txtPassSAP = new System.Windows.Forms.TextBox();
            this.txtUserSAP = new System.Windows.Forms.TextBox();
            this.txtNameBD = new System.Windows.Forms.TextBox();
            this.txtServerLicense = new System.Windows.Forms.TextBox();
            this.txtPassBD = new System.Windows.Forms.TextBox();
            this.txtUserBD = new System.Windows.Forms.TextBox();
            this.txtServerBD = new System.Windows.Forms.TextBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnObtenerItem = new System.Windows.Forms.Button();
            this.chbArticuloCompra = new System.Windows.Forms.CheckBox();
            this.chbArticuloVenta = new System.Windows.Forms.CheckBox();
            this.chbArticuloInventario = new System.Windows.Forms.CheckBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtItemFabricante = new System.Windows.Forms.TextBox();
            this.btnCrearItem = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtItemGroupCode = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSocioCrear = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.txtAsientoAnular = new System.Windows.Forms.TextBox();
            this.txtAsientoCreado = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnAsientoAnular = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.btnAsientoCrear = new System.Windows.Forms.Button();
            this.cboInstanciasSQL = new System.Windows.Forms.ComboBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(776, 426);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(768, 400);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Login";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cboInstanciasSQL);
            this.panel1.Controls.Add(this.cboServerType);
            this.panel1.Controls.Add(this.txtPassSAP);
            this.panel1.Controls.Add(this.txtUserSAP);
            this.panel1.Controls.Add(this.txtNameBD);
            this.panel1.Controls.Add(this.txtServerLicense);
            this.panel1.Controls.Add(this.txtPassBD);
            this.panel1.Controls.Add(this.txtUserBD);
            this.panel1.Controls.Add(this.txtServerBD);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnLogin);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(756, 388);
            this.panel1.TabIndex = 0;
            // 
            // cboServerType
            // 
            this.cboServerType.FormattingEnabled = true;
            this.cboServerType.Items.AddRange(new object[] {
            "SQL_2012",
            "SQL_2014",
            "HANA"});
            this.cboServerType.Location = new System.Drawing.Point(161, 257);
            this.cboServerType.Name = "cboServerType";
            this.cboServerType.Size = new System.Drawing.Size(150, 21);
            this.cboServerType.TabIndex = 25;
            // 
            // txtPassSAP
            // 
            this.txtPassSAP.Location = new System.Drawing.Point(161, 227);
            this.txtPassSAP.Name = "txtPassSAP";
            this.txtPassSAP.PasswordChar = '*';
            this.txtPassSAP.Size = new System.Drawing.Size(150, 20);
            this.txtPassSAP.TabIndex = 24;
            this.txtPassSAP.Text = "1234";
            // 
            // txtUserSAP
            // 
            this.txtUserSAP.Location = new System.Drawing.Point(161, 201);
            this.txtUserSAP.Name = "txtUserSAP";
            this.txtUserSAP.Size = new System.Drawing.Size(150, 20);
            this.txtUserSAP.TabIndex = 23;
            this.txtUserSAP.Text = "manager";
            // 
            // txtNameBD
            // 
            this.txtNameBD.Location = new System.Drawing.Point(161, 175);
            this.txtNameBD.Name = "txtNameBD";
            this.txtNameBD.Size = new System.Drawing.Size(150, 20);
            this.txtNameBD.TabIndex = 22;
            this.txtNameBD.Text = "SAP92SDK";
            // 
            // txtServerLicense
            // 
            this.txtServerLicense.Location = new System.Drawing.Point(161, 149);
            this.txtServerLicense.Name = "txtServerLicense";
            this.txtServerLicense.Size = new System.Drawing.Size(200, 20);
            this.txtServerLicense.TabIndex = 21;
            // 
            // txtPassBD
            // 
            this.txtPassBD.Location = new System.Drawing.Point(161, 122);
            this.txtPassBD.Name = "txtPassBD";
            this.txtPassBD.PasswordChar = '*';
            this.txtPassBD.Size = new System.Drawing.Size(150, 20);
            this.txtPassBD.TabIndex = 20;
            this.txtPassBD.Text = "1234";
            // 
            // txtUserBD
            // 
            this.txtUserBD.Location = new System.Drawing.Point(161, 95);
            this.txtUserBD.Name = "txtUserBD";
            this.txtUserBD.Size = new System.Drawing.Size(150, 20);
            this.txtUserBD.TabIndex = 19;
            this.txtUserBD.Text = "sa";
            // 
            // txtServerBD
            // 
            this.txtServerBD.Location = new System.Drawing.Point(161, 68);
            this.txtServerBD.Name = "txtServerBD";
            this.txtServerBD.Size = new System.Drawing.Size(150, 20);
            this.txtServerBD.TabIndex = 18;
            this.txtServerBD.Text = "ERICSON\\SERVERSAP92";
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(161, 314);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 23);
            this.btnLogout.TabIndex = 17;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(80, 314);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(75, 23);
            this.btnLogin.TabIndex = 16;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(78, 260);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "Server Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(78, 233);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Password SAP";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(78, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "User SAP";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(78, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Name BD";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(78, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Server License";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(78, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Password BD";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "User BD";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(78, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Server BD";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(768, 400);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Items";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnLimpiar);
            this.panel2.Controls.Add(this.btnEliminar);
            this.panel2.Controls.Add(this.btnObtenerItem);
            this.panel2.Controls.Add(this.chbArticuloCompra);
            this.panel2.Controls.Add(this.chbArticuloVenta);
            this.panel2.Controls.Add(this.chbArticuloInventario);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.txtItemFabricante);
            this.panel2.Controls.Add(this.btnCrearItem);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtItemGroupCode);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtItemName);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txtItemCode);
            this.panel2.Location = new System.Drawing.Point(6, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(756, 388);
            this.panel2.TabIndex = 0;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(346, 151);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 14;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(265, 151);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 13;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnObtenerItem
            // 
            this.btnObtenerItem.Location = new System.Drawing.Point(184, 151);
            this.btnObtenerItem.Name = "btnObtenerItem";
            this.btnObtenerItem.Size = new System.Drawing.Size(75, 23);
            this.btnObtenerItem.TabIndex = 12;
            this.btnObtenerItem.Text = "Obtener";
            this.btnObtenerItem.UseVisualStyleBackColor = true;
            this.btnObtenerItem.Click += new System.EventHandler(this.btnObtenerItem_Click);
            // 
            // chbArticuloCompra
            // 
            this.chbArticuloCompra.AutoSize = true;
            this.chbArticuloCompra.Location = new System.Drawing.Point(491, 107);
            this.chbArticuloCompra.Name = "chbArticuloCompra";
            this.chbArticuloCompra.Size = new System.Drawing.Size(115, 17);
            this.chbArticuloCompra.TabIndex = 11;
            this.chbArticuloCompra.Text = "Articulo de Compra";
            this.chbArticuloCompra.UseVisualStyleBackColor = true;
            // 
            // chbArticuloVenta
            // 
            this.chbArticuloVenta.AutoSize = true;
            this.chbArticuloVenta.Location = new System.Drawing.Point(491, 84);
            this.chbArticuloVenta.Name = "chbArticuloVenta";
            this.chbArticuloVenta.Size = new System.Drawing.Size(107, 17);
            this.chbArticuloVenta.TabIndex = 10;
            this.chbArticuloVenta.Text = "Articulo de Venta";
            this.chbArticuloVenta.UseVisualStyleBackColor = true;
            // 
            // chbArticuloInventario
            // 
            this.chbArticuloInventario.AutoSize = true;
            this.chbArticuloInventario.Location = new System.Drawing.Point(491, 61);
            this.chbArticuloInventario.Name = "chbArticuloInventario";
            this.chbArticuloInventario.Size = new System.Drawing.Size(126, 17);
            this.chbArticuloInventario.TabIndex = 9;
            this.chbArticuloInventario.Text = "Articulo de Inventario";
            this.chbArticuloInventario.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(100, 113);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 13);
            this.label12.TabIndex = 8;
            this.label12.Text = "Fabricante";
            // 
            // txtItemFabricante
            // 
            this.txtItemFabricante.Location = new System.Drawing.Point(190, 110);
            this.txtItemFabricante.Name = "txtItemFabricante";
            this.txtItemFabricante.Size = new System.Drawing.Size(150, 20);
            this.txtItemFabricante.TabIndex = 7;
            // 
            // btnCrearItem
            // 
            this.btnCrearItem.Location = new System.Drawing.Point(103, 151);
            this.btnCrearItem.Name = "btnCrearItem";
            this.btnCrearItem.Size = new System.Drawing.Size(75, 23);
            this.btnCrearItem.TabIndex = 6;
            this.btnCrearItem.Text = "Crear";
            this.btnCrearItem.UseVisualStyleBackColor = true;
            this.btnCrearItem.Click += new System.EventHandler(this.btnCrearItem_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(100, 87);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(36, 13);
            this.label11.TabIndex = 5;
            this.label11.Text = "Grupo";
            // 
            // txtItemGroupCode
            // 
            this.txtItemGroupCode.Location = new System.Drawing.Point(190, 84);
            this.txtItemGroupCode.Name = "txtItemGroupCode";
            this.txtItemGroupCode.Size = new System.Drawing.Size(150, 20);
            this.txtItemGroupCode.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(100, 61);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Descripción";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(190, 58);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(150, 20);
            this.txtItemName.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(100, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 13);
            this.label9.TabIndex = 1;
            this.label9.Text = "Codigo";
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(190, 32);
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.Size = new System.Drawing.Size(150, 20);
            this.txtItemCode.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.panel3);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(768, 400);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Socios Negocio";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.textBox1);
            this.panel3.Controls.Add(this.btnSocioCrear);
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(762, 394);
            this.panel3.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(55, 68);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 2;
            // 
            // btnSocioCrear
            // 
            this.btnSocioCrear.Location = new System.Drawing.Point(55, 94);
            this.btnSocioCrear.Name = "btnSocioCrear";
            this.btnSocioCrear.Size = new System.Drawing.Size(75, 23);
            this.btnSocioCrear.TabIndex = 1;
            this.btnSocioCrear.Text = "Crear";
            this.btnSocioCrear.UseVisualStyleBackColor = true;
            this.btnSocioCrear.Click += new System.EventHandler(this.btnSocioCrear_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.txtAsientoAnular);
            this.tabPage4.Controls.Add(this.txtAsientoCreado);
            this.tabPage4.Controls.Add(this.label14);
            this.tabPage4.Controls.Add(this.btnAsientoAnular);
            this.tabPage4.Controls.Add(this.label13);
            this.tabPage4.Controls.Add(this.btnAsientoCrear);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(768, 400);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Asiento";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // txtAsientoAnular
            // 
            this.txtAsientoAnular.Location = new System.Drawing.Point(136, 127);
            this.txtAsientoAnular.Name = "txtAsientoAnular";
            this.txtAsientoAnular.Size = new System.Drawing.Size(100, 20);
            this.txtAsientoAnular.TabIndex = 7;
            // 
            // txtAsientoCreado
            // 
            this.txtAsientoCreado.Location = new System.Drawing.Point(136, 96);
            this.txtAsientoCreado.Name = "txtAsientoCreado";
            this.txtAsientoCreado.Size = new System.Drawing.Size(100, 20);
            this.txtAsientoCreado.TabIndex = 6;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(25, 130);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 13);
            this.label14.TabIndex = 5;
            this.label14.Text = "Asiento Anulado";
            // 
            // btnAsientoAnular
            // 
            this.btnAsientoAnular.Location = new System.Drawing.Point(242, 125);
            this.btnAsientoAnular.Name = "btnAsientoAnular";
            this.btnAsientoAnular.Size = new System.Drawing.Size(75, 23);
            this.btnAsientoAnular.TabIndex = 4;
            this.btnAsientoAnular.Text = "Anular";
            this.btnAsientoAnular.UseVisualStyleBackColor = true;
            this.btnAsientoAnular.Click += new System.EventHandler(this.btnAsientoAnular_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(25, 99);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 13);
            this.label13.TabIndex = 2;
            this.label13.Text = "Asiento";
            // 
            // btnAsientoCrear
            // 
            this.btnAsientoCrear.Location = new System.Drawing.Point(242, 96);
            this.btnAsientoCrear.Name = "btnAsientoCrear";
            this.btnAsientoCrear.Size = new System.Drawing.Size(75, 23);
            this.btnAsientoCrear.TabIndex = 1;
            this.btnAsientoCrear.Text = "Crear";
            this.btnAsientoCrear.UseVisualStyleBackColor = true;
            this.btnAsientoCrear.Click += new System.EventHandler(this.btnAsientoCrear_Click);
            // 
            // cboInstanciasSQL
            // 
            this.cboInstanciasSQL.FormattingEnabled = true;
            this.cboInstanciasSQL.Location = new System.Drawing.Point(161, 41);
            this.cboInstanciasSQL.Name = "cboInstanciasSQL";
            this.cboInstanciasSQL.Size = new System.Drawing.Size(121, 21);
            this.cboInstanciasSQL.TabIndex = 26;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Curso SDK - DI";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox txtPassSAP;
        private System.Windows.Forms.TextBox txtUserSAP;
        private System.Windows.Forms.TextBox txtNameBD;
        private System.Windows.Forms.TextBox txtServerLicense;
        private System.Windows.Forms.TextBox txtPassBD;
        private System.Windows.Forms.TextBox txtUserBD;
        private System.Windows.Forms.TextBox txtServerBD;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboServerType;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Button btnCrearItem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtItemGroupCode;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtItemFabricante;
        private System.Windows.Forms.CheckBox chbArticuloVenta;
        private System.Windows.Forms.CheckBox chbArticuloInventario;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnObtenerItem;
        private System.Windows.Forms.CheckBox chbArticuloCompra;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnSocioCrear;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnAsientoAnular;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnAsientoCrear;
        private System.Windows.Forms.TextBox txtAsientoAnular;
        private System.Windows.Forms.TextBox txtAsientoCreado;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox cboInstanciasSQL;
    }
}

