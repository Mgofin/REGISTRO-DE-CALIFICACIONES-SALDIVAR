namespace REGISTRO_DE_CALIFICACIONES
{
    public partial class Form1 : Form
    {
        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;
        double sumaPromedios = 0;
        double promedioMayor = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
    "¿Desea salir de la aplicación?",
    "Salir",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

           
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorProvider1.SetError(txtMatricula, "La matrícula es obligatoria.");
                valido = false;
            }

          
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio.");
                valido = false;
            }
            else
            {
                foreach (char c in nombre)
                {
                    if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                    {
                        errorProvider1.SetError(txtNombre, "Solo se permiten letras y espacios.");
                        valido = false;
                        break;
                    }
                }
            }

           
            double nota1, nota2, nota3;

            if (!double.TryParse(txtNota1.Text, out nota1) || nota1 < 0 || nota1 > 100)
            {
                errorProvider1.SetError(txtNota1, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

            if (!double.TryParse(txtNota2.Text, out nota2) || nota2 < 0 || nota2 > 100)
            {
                errorProvider1.SetError(txtNota2, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

            if (!double.TryParse(txtNota3.Text, out nota3) || nota3 < 0 || nota3 > 100)
            {
                errorProvider1.SetError(txtNota3, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

           
            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            
            double promedio = (nota1 + nota2 + nota3) / 3.0;
            estudiantes++;
            sumaPromedios += promedio;

            if (estudiantes == 1 || promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

            string estado;
            if (promedio >= 70)
            {
                estado = "Aprobado";
                aprobados++;
            }
            else
            {
                estado = "Reprobado";
                reprobados++;
                MessageBox.Show(
                    "El estudiante registró un promedio menor de 70.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

           
            lblPromedio.Text = "Promedio: " + promedio.ToString("F2");
            lblEstado.Text = "Estado: " + estado;

            double promedioCurso = sumaPromedios / estudiantes;
            lblAprobados.Text = "Aprobados: " + aprobados;
            lblReprobados.Text = "Reprobados: " + reprobados;
            lblPromedioCurso.Text = "Promedio del curso: " + promedioCurso.ToString("F2");
            lblMayor.Text = "Mayor: " + promedioMayor.ToString("F2");

            btnRegistrar.Enabled = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();

            lblPromedio.Text = "Promedio: 0.00";
            lblEstado.Text = "Estado:";

            errorProvider1.Clear();

            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show(
                    "No hay estudiantes registrados.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            double promedioCurso = sumaPromedios / estudiantes;

            lblAprobados.Text = "Aprobados: " + aprobados;
            lblReprobados.Text = "Reprobados: " + reprobados;
            lblPromedioCurso.Text = "Promedio del curso: " + promedioCurso.ToString("F2");
            lblMayor.Text = "Mayor: " + promedioMayor.ToString("F2");

            string resumen = "Aprobados: " + aprobados +
                             "\nReprobados: " + reprobados +
                             "\nPromedio del curso: " + promedioCurso.ToString("F2") +
                             "\nPromedio mayor: " + promedioMayor.ToString("F2");

            MessageBox.Show(
                resumen,
                "Resumen del curso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
