using System.Threading.Tasks;
using System.Windows.Forms;

namespace conciliaUAU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // menu fechado
            pnlMenu.Width = 0;
            menuAberto = false;

            checkTema.Checked = false;

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

            ToggleMenu();
        }

        bool menuAberto = false;


        private void timerMenu_Tick(object sender, EventArgs e)
        {
            if (!menuAberto)
            {
                pnlMenu.Width += 20;

                if (pnlMenu.Width >= 200)
                {
                    pnlMenu.Width = 200;
                    timerMenu.Stop();
                    menuAberto = true;
                }
            }
            else
            {
                pnlMenu.Width -= 20;

                if (pnlMenu.Width <= 0)
                {
                    pnlMenu.Width = 0;
                    timerMenu.Stop();
                    menuAberto = false;
                }
            }
        }

        private void ToggleMenu()
        {
            timerMenu.Start();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (menuAberto)
                ToggleMenu();
        }


        void AplicarTema(bool escuro)
        {
            if (escuro)
                AplicarTemaEscuro();
            else
                AplicarTemaClaro();
        }

        void AplicarTemaClaro()
        {
            this.BackColor = Cores.FundoClaro;
            this.ForeColor = Cores.TextoClaro;
            pnlMenu.BackColor = Cores.MenuClaro;
            label5.ForeColor = Cores.TxtsMenusClaro;
            label6.ForeColor = Cores.TxtsMenusClaro;
            label7.ForeColor = Cores.TxtsMenusClaro;
            btPesquisar.BackColor = Cores.TxtsMenusClaro;

            tablerateios.BackgroundColor = Cores.lighttables;
            TablePagamentos.BackgroundColor = Cores.lighttables;
            Tableparcelas.BackgroundColor = Cores.lighttables;
            cboxFiltroParcela.BackColor = Color.White;

        }

        void AplicarTemaEscuro()
        {
            this.BackColor = Cores.FundoEscuro;
            this.ForeColor = Cores.TextoEscuro;
            pnlMenu.BackColor = Cores.MenuEscuro;
            label5.ForeColor = Cores.TxtsMenusEscuro;
            label6.ForeColor = Cores.TxtsMenusEscuro;
            label7.ForeColor = Cores.TxtsMenusEscuro;
            btPesquisar.BackColor = Color.Black;

            tablerateios.BackgroundColor = Cores.darktables;
            TablePagamentos.BackgroundColor = Cores.darktables;
            Tableparcelas.BackgroundColor = Cores.darktables;

            pickerinicioVenc.CalendarForeColor = Cores.TextoEscuro;
            pickerfimvenc.CalendarForeColor = Cores.TextoEscuro;
            pickerinicioVenc.CalendarMonthBackground = Color.Black;
            cboxFiltroParcela.BackColor = Color.FromArgb(96, 96, 96);

        }

        private void checkTema_CheckedChanged(object sender, EventArgs e)
        {
            AplicarTema(checkTema.Checked);

            if (checkTema.Checked)
                checkTema.Text = "Voltar pro tema claro ☀";
            else
                checkTema.Text = "Modo escuro 🌙";
        }

        private async void btPesquisar_Click(object sender, EventArgs e)
        {
            FirestoreService service = new FirestoreService();

            var lista = await service.BuscarBoletosPagosAsync();
            //---filtrar ---//

            // Filtrar por vencimento
            DateTime inicioVenc = pickerinicioVenc.Value.Date;
            DateTime fimVenc = pickerfimvenc.Value.Date;

            DateTime inicioPag = pickerInicioRec.Value.Date;
            DateTime fimPag = pickerfimRec.Value.Date;

            // convertendo datas que estao como string:
            var listaFiltrada = lista.Where(p =>
            {
                DateTime dtVenc = DateTime.Parse(p.data_vencimento);
                DateTime dtPag = DateTime.Parse(p.data_pagamento);

                return dtVenc >= inicioVenc && dtVenc <= fimVenc
                    && dtPag >= inicioPag && dtPag <= fimPag;
            }).ToList();


            if (listaFiltrada.Count == 0)
            {
                MessageBox.Show("Nenhum registro encontrado para os filtros selecionados.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TablePagamentos.DataSource = null;
                return;
            }


            TablePagamentos.DataSource = listaFiltrada;

            // ajusta a ordem e os nomes dos cabeçalhos
            TablePagamentos.Columns["idParcela"].DisplayIndex = 0;
            TablePagamentos.Columns["idParcela"].HeaderText = "ID Parcela";

            TablePagamentos.Columns["valor"].DisplayIndex = 1;
            TablePagamentos.Columns["valor"].HeaderText = "Valor (R$)";

            TablePagamentos.Columns["valor_pago"].DisplayIndex = 2;
            TablePagamentos.Columns["valor_pago"].HeaderText = "Valor Pago (R$)";

            TablePagamentos.Columns["data_vencimento"].DisplayIndex = 3;
            TablePagamentos.Columns["data_vencimento"].HeaderText = "Data de Vencimento";

            TablePagamentos.Columns["data_pagamento"].DisplayIndex = 4;
            TablePagamentos.Columns["data_pagamento"].HeaderText = "Data de Pagamento";

            TablePagamentos.Columns["data_compensacao"].DisplayIndex = 5;
            TablePagamentos.Columns["data_compensacao"].HeaderText = "Data de Compensação";

            TablePagamentos.Columns["empresa"].DisplayIndex = 6;
            TablePagamentos.Columns["empresa"].HeaderText = "Empresa";

            TablePagamentos.Columns["idProcesso"].DisplayIndex = 7;
            TablePagamentos.Columns["idProcesso"].HeaderText = "ID Processo";

            TablePagamentos.Columns["ParcelaCliente"].DisplayIndex = 8;
            TablePagamentos.Columns["ParcelaCliente"].HeaderText = "Parcela Cliente";

            TablePagamentos.Columns["VendaCliente"].DisplayIndex = 9;
            TablePagamentos.Columns["VendaCliente"].HeaderText = "Venda Cliente";

            TablePagamentos.Columns["statusBoleto"].DisplayIndex = 10;
            TablePagamentos.Columns["statusBoleto"].HeaderText = "Status Boleto";


            TablePagamentos.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            TablePagamentos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // autoajustar todas as colunas
            TablePagamentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // deixa user redimensionar as colunas
            TablePagamentos.AllowUserToOrderColumns = true; // permite arrastar colunas
            TablePagamentos.AllowUserToResizeColumns = true; // permite redimensionar colunas
            TablePagamentos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells); // ajusta inicial


        }

    }
}

