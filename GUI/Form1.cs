using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using LN;

namespace GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                csCompanny objCompany = new csCompanny();
                objCompany.ServerBD = txtServerBD.Text;
                objCompany.UserBD = txtUserBD.Text;
                objCompany.PassBD = txtPassBD.Text;
                objCompany.ServerLicense = txtServerLicense.Text;
                objCompany.NameBD = txtNameBD.Text;
                objCompany.UserSAP = txtUserSAP.Text;
                objCompany.PassSAP = txtPassSAP.Text;
                objCompany.ServerType = 1;// cboServerType.SelectedIndex;

                if (csSAP.LoginSAP(objCompany))
                {
                    MessageBox.Show("Conexion a SAP exitosa");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void CargarInstanciasSQL()
        {
            try
            {
                var servidores = await Task.Run(() => SqlDataSourceEnumerator.Instance.GetDataSources());

                cboInstanciasSQL.Items.Clear();

                foreach (DataRow row in servidores.Rows)
                {
                    string serverName = row["ServerName"].ToString();
                    string instanceName = row["InstanceName"].ToString();

                    string fullName = string.IsNullOrEmpty(instanceName)
                        ? serverName
                        : $"{serverName}\\{instanceName}";

                    cboInstanciasSQL.Items.Add(fullName);
                }

                if (cboInstanciasSQL.Items.Count > 0)
                    cboInstanciasSQL.SelectedIndex = 0;
                else
                    cboInstanciasSQL.Items.Add("No se encontraron servidores");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar servidores SQL: {ex.Message}");
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cboServerType.SelectedIndex = 1;
                CargarInstanciasSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCrearItem_Click(object sender, EventArgs e)
        {
            try
            {
                bool bExiste = false;
                csOITM objOITM = new csOITM();
                objOITM.ItemCode = txtItemCode.Text;
                objOITM.ItemName = txtItemName.Text;
                objOITM.ItemGroupCode = Int32.Parse(txtItemGroupCode.Text);
                objOITM.ItemFabricante = Int32.Parse(txtItemFabricante.Text);
                objOITM.ItemInventory = chbArticuloInventario.Checked == true ? 1 : 0;
                objOITM.ItemSales = chbArticuloVenta.Checked == true ? 1 : 0;
                objOITM.ItemPurchase = chbArticuloCompra.Checked == true ? 1 : 0;
                objOITM.U_PRUEBA = "";
                if (csSAP.AddItems(objOITM, ref bExiste))
                {
                    MessageBox.Show(bExiste ? "Articulo actualizado con existo" : "Articulo creado con éxito");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnObtenerItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtItemCode.Text.Trim() == "")
                {
                    throw new Exception("El campo código de articulo es obligatorio");
                }
                csOITM objOITM = new csOITM();
                objOITM.ItemCode = txtItemCode.Text;
                if (csSAP.GetItems(ref objOITM))
                {
                    txtItemName.Text = objOITM.ItemName;
                    txtItemGroupCode.Text = objOITM.ItemGroupCode.ToString();
                    txtItemFabricante.Text = objOITM.ItemFabricante.ToString();
                    chbArticuloInventario.Checked = objOITM.ItemInventory == 1 ? true : false;
                    chbArticuloVenta.Checked = objOITM.ItemSales == 1 ? true : false;
                    chbArticuloCompra.Checked = objOITM.ItemPurchase == 1 ? true : false;
                    MessageBox.Show("Articulo cargado con exito");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtItemCode.Text.Trim() == "")
                {
                    throw new Exception("El campo código de articulo es obligatorio");
                }
                if (csSAP.RemoveItems(txtItemCode.Text.Trim()))
                {
                    MessageBox.Show("Articulo Eliminado con éxito");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtItemCode.Text = string.Empty;
            txtItemName.Text = string.Empty;
            txtItemGroupCode.Text = string.Empty;
            txtItemFabricante.Text = string.Empty;
            chbArticuloInventario.Checked = false;
            chbArticuloVenta.Checked = false;
            chbArticuloCompra.Checked = false;
        }

        private void btnSocioCrear_Click(object sender, EventArgs e)
        {
            try
            {
                bool bExiste = false;
                csCRD1 objCRD1;
                csOCPR objOCPR;
                csOCRD objOCRD = new csOCRD();
                objOCRD.CardCode = "P20555293969";
                objOCRD.CardName = "ECTECH";
                objOCRD.CardType = "S";
                objOCRD.FederalTaxID = "20555293969";
                objOCRD.GroupCode = Int32.Parse("102");

                objCRD1 = new csCRD1();
                objCRD1.AddressName = "FISCAL";
                objCRD1.Street = "";
                objCRD1.AddressType = "";
                objOCRD.BPAddresses.Add(objCRD1);

                objCRD1 = new csCRD1();
                objCRD1.AddressName = "ALMACEN";
                objCRD1.Street = "";
                objCRD1.AddressType = "";
                objOCRD.BPAddresses.Add(objCRD1);

                objOCPR = new csOCPR();
                objOCPR.Name = "CONTA1";
                objOCPR.FirstName = "CONTA1";
                objOCPR.MiddleName = "CONTA1";
                objOCPR.LastName = "CONTA1";
                objOCRD.ContactEmployees.Add(objOCPR);

                if (csSAP.AddBusinessPartners(objOCRD, ref bExiste))
                {
                    MessageBox.Show(bExiste ? "Socio actualizado con exito" : "Socio creado con exito");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnAsientoCrear_Click(object sender, EventArgs e)
        {
            try
            {
                string sTransID = "";
                csJDT1 objJDT1;
                csOJDT objOJDT = new csOJDT();
                objOJDT.ReferenceDate = DateTime.Now.ToString("yyyyMMdd");
                objOJDT.TaxDate = DateTime.Now.ToString("yyyyMMdd");
                objOJDT.DueDate = DateTime.Now.ToString("yyyyMMdd");
                objOJDT.Memo = "Created by SDK";

                objJDT1 = new csJDT1();
                objJDT1.AccountCode = "10110011";
                objJDT1.Debit = 200.00;
                objJDT1.BPLID = 1;
                objOJDT.JournalEntryLines.Add(objJDT1);

                objJDT1 = new csJDT1();
                objJDT1.AccountCode = "10110011";
                objJDT1.Credit = 100.00;
                objJDT1.BPLID = 1;
                //objJDT1.FCCurrency = "SOL";
                //objJDT1.CostingCode = "DIM1_1";
                //objJDT1.CostingCode2 = "DIM2_1";
                //objJDT1.CostingCode3 = "DIM3_1";
                //objJDT1.CostingCode4 = "DIM4_1";
                //objJDT1.CostingCode5 = "DIM5_1";
                //objJDT1.Project = "PRJ01";
                objOJDT.JournalEntryLines.Add(objJDT1);

                objJDT1 = new csJDT1();
                objJDT1.AccountCode = "10110011";
                //objJDT1.ShortName = "C20000";
                objJDT1.Credit = 100.00;
                objJDT1.BPLID = 1;
                //objJDT1.FCCurrency = "SOL";
                //objJDT1.CostingCode = "DIM1_1";
                //objJDT1.CostingCode2 = "DIM2_1";
                //objJDT1.CostingCode3 = "DIM3_1";
                //objJDT1.CostingCode4 = "DIM4_1";
                //objJDT1.CostingCode5 = "DIM5_1";
                //objJDT1.Project = "PRJ01";
                objOJDT.JournalEntryLines.Add(objJDT1);

                if (csSAP.AddJournalEntry(objOJDT, ref sTransID))
                {
                    txtAsientoCreado.Text = sTransID;
                    MessageBox.Show("Asiento creado correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAsientoAnular_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txtAsientoCreado.Text.Trim() == "")
                {
                    throw new Exception("Se debe un asiento a anular");
                }


                string sCancelTransId = "";
                if (csSAP.CancelJournalEntry(this.txtAsientoCreado.Text.Trim(), ref sCancelTransId))
                {
                    this.txtAsientoAnular.Text = sCancelTransId;
                    MessageBox.Show("Asiento cancelado correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
