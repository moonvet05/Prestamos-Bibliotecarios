
using System;
using System.Windows.Forms;

namespace frmPrestamo___2026_0953
{
    public partial class Form1 : Form
    {
        bool prestamo = false;
        DateTime fechaLimite;
        decimal moraAcumulada = 0;

        public Form1()
        {
            InitializeComponent();

            btnPrestar.Click += btnPrestar_Click;
            btnDevolver.Click += btnDevolver_Click;
            btnSalir.Click += btnSalir_Click;

            lblFechaLimite.Text = "Fecha límite: Pendiente";
            label3.Text = "Devuelto el:";
            lblMoraAcumulada.Text = "Mora acumulada: RD$0.00";

            label4.Visible = false;
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            bool correcto = true;
            int dias;

            if (txtEstudiante.Text.Trim() == "")
            {
                errorProvider1.SetError(txtEstudiante, "Ingrese el nombre");
                correcto = false;
            }
            else
            {
                foreach (char letra in txtEstudiante.Text)
                {
                    if (!char.IsLetter(letra) && letra != ' ')
                    {
                        errorProvider1.SetError(txtEstudiante, "Solo se permiten letras");
                        correcto = false;
                        break;
                    }
                }
            }

            if (txtCodigo.Text.Length != 4)
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener 4 dígitos");
                correcto = false;
            }
            else
            {
                foreach (char numero in txtCodigo.Text)
                {
                    if (!char.IsDigit(numero))
                    {
                        errorProvider1.SetError(txtCodigo, "El código debe tener 4 dígitos");
                        correcto = false;
                        break;
                    }
                }
            }

            if (txtTitulo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTitulo, "Ingrese el título del libro");
                correcto = false;
            }

            if (!int.TryParse(txtDias.Text, out dias) || dias <= 0)
            {
                errorProvider1.SetError(txtDias, "Ingrese días válidos");
                correcto = false;
            }

            if (!correcto)
            {
                MessageBox.Show("Hay campos inválidos. Revise los datos.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (prestamo)
            {
                MessageBox.Show("Ya existe un préstamo registrado.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            fechaLimite = dtpFechaPrestamo.Value.Date.AddDays(dias);

            lblFechaLimite.Text = "Fecha límite: " +
                fechaLimite.ToString("dd/MM/yyyy");

            prestamo = true;

            MessageBox.Show("Préstamo registrado correctamente.",
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (!prestamo)
            {
                MessageBox.Show("No hay ningún préstamo registrado.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime fechaDevolucion = dtpDevolucion.Value.Date;

            if (fechaDevolucion < dtpFechaPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion,
                    "La devolución no puede ser anterior al préstamo");

                MessageBox.Show("La fecha de devolución no es válida.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            errorProvider1.SetError(dtpDevolucion, "");

            int retraso = 0;

            if (fechaDevolucion > fechaLimite)
            {
                retraso = (fechaDevolucion - fechaLimite).Days;
            }

            decimal mora = retraso * 25;

            if (retraso > 0)
            {
                MessageBox.Show("El libro tiene " + retraso +
                    " días de retraso.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                DialogResult respuesta = MessageBox.Show(
                    "Debe pagar RD$" + mora.ToString("N2") +
                    "\n¿Desea confirmar el cobro?",
                    "Confirmar cobro",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    moraAcumulada += mora;
                }
            }

            MessageBox.Show(
                "Días de retraso: " + retraso +
                "\nMora a pagar: RD$" + mora.ToString("N2") +
                "\nMora acumulada: RD$" + moraAcumulada.ToString("N2"),
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblMoraAcumulada.Text = "Mora acumulada: RD$" +
                moraAcumulada.ToString("N2");

            prestamo = false;

            txtEstudiante.Clear();
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtDias.Clear();

            lblFechaLimite.Text = "Fecha límite: Pendiente";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir del programa?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void textTitulo_TextChanged(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
    }
}
