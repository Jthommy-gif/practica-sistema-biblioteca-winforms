using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace PracticaForms1
{
    public partial class Form1 : Form
    {
        int filaSeleccionada = -1;
        SqlConnection conexion = new SqlConnection(
            @"Server=localhost\SQLEXPRESS02;Database=BibliotecaDB1;Trusted_Connection=True;TrustServerCertificate=True;");

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        public void CargarLibros()
        {
            dgvLibros.Rows.Clear();

            try
            {
                conexion.Open();
                SqlCommand comando = new SqlCommand("SELECT IdLibro, CodigoLibro, Titulo, Autor, Genero, AnioPublicacion, Estado FROM Libros", conexion);
                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    dgvLibros.Rows.Add(
                        lector["IdLibro"],
                        lector["CodigoLibro"],
                        lector["Titulo"],
                        lector["Autor"],
                        lector["Genero"],
                        lector["AnioPublicacion"],
                        lector["Estado"]
                    );
                }

                dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lector.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar los libros: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvLibros.Columns.Add("IdLibro", "ID");
            dgvLibros.Columns.Add("CodigoLibro", "Código");
            dgvLibros.Columns.Add("Titulo", "Título");
            dgvLibros.Columns.Add("Autor", "Autor");
            dgvLibros.Columns.Add("Genero", "Género");
            dgvLibros.Columns.Add("AnioPublicacion", "Año");
            dgvLibros.Columns.Add("Estado", "Estado");

            cboGenero.Items.Add("Tecnología");
            cboGenero.Items.Add("Ficción");
            cboGenero.Items.Add("Ciencia");
            cboGenero.Items.Add("Historia");
            cboGenero.Items.Add("Educación");

            CargarLibros();
            dgvLibros.Columns["IdLibro"].Visible = false;
        }

        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvLibros.Rows[e.RowIndex].IsNewRow)
            {
                filaSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];

                txtCodigo.Text = fila.Cells[1].Value?.ToString() ?? string.Empty;
                txtTitulo.Text = fila.Cells[2].Value?.ToString() ?? string.Empty;
                txtAutor.Text = fila.Cells[3].Value?.ToString() ?? string.Empty;
                cboGenero.Text = fila.Cells[4].Value?.ToString() ?? string.Empty;

                if (decimal.TryParse(fila.Cells[5].Value?.ToString(), out decimal anio))
                {
                    anhioPublicaacion.Minimum = 0;
                    anhioPublicaacion.Maximum = 2026;
                    if (anio < anhioPublicaacion.Minimum) anio = anhioPublicaacion.Minimum;
                    if (anio > anhioPublicaacion.Maximum) anio = anhioPublicaacion.Maximum;
                    anhioPublicaacion.Value = anio;
                }
                else
                {
                    anhioPublicaacion.Value = anhioPublicaacion.Minimum;
                }

                string estado = fila.Cells[6].Value?.ToString() ?? string.Empty;
                chkDisponible.Checked = estado == "Disponible";
            }
        }

        private void bntRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Ingresa al menos el código y el título del libro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int anio = Convert.ToInt32(anhioPublicaacion.Value);
            string estado = chkDisponible.Checked ? "Disponible" : "Prestado";

            try
            {
                conexion.Open();
                SqlCommand comando = new SqlCommand(
                    "INSERT INTO Libros (CodigoLibro, Titulo, Autor, Genero, AnioPublicacion, Estado) " +
                    "VALUES (@CodigoLibro, @Titulo, @Autor, @Genero, @AnioPublicacion, @Estado)", conexion);

                comando.Parameters.AddWithValue("@CodigoLibro", txtCodigo.Text.Trim());
                comando.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                comando.Parameters.AddWithValue("@Autor", txtAutor.Text.Trim());
                comando.Parameters.AddWithValue("@Genero", cboGenero.Text);
                comando.Parameters.AddWithValue("@AnioPublicacion", anio);
                comando.Parameters.AddWithValue("@Estado", estado);

                comando.ExecuteNonQuery();
                conexion.Close();

                MessageBox.Show("Libro registrado correctamente", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarLibros();
            }
            catch (SqlException ex)
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();

                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ese código de libro ya existe. Ingresa un código diferente.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (ex.Number == 547)
                    MessageBox.Show("Verifica que el año de publicación esté dentro del rango permitido.", "Dato fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al registrar el libro: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            cboGenero.SelectedIndex = -1;
            cboGenero.Text = string.Empty;
            anhioPublicaacion.Value = anhioPublicaacion.Minimum;
            chkDisponible.Checked = false;
            filaSeleccionada = -1;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada >= 0 && filaSeleccionada < dgvLibros.Rows.Count)
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Ingresa al menos el código y el título del libro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int anio = Convert.ToInt32(anhioPublicaacion.Value);
                string estado = chkDisponible.Checked ? "Disponible" : "Prestado";

                try
                {
                    conexion.Open();
                    SqlCommand comando = new SqlCommand(
                        "UPDATE Libros SET CodigoLibro = @CodigoLibro, Titulo = @Titulo, Autor = @Autor, " +
                        "Genero = @Genero, AnioPublicacion = @AnioPublicacion, Estado = @Estado WHERE IdLibro = @IdLibro", conexion);

                    comando.Parameters.AddWithValue("@IdLibro", dgvLibros.Rows[filaSeleccionada].Cells[0].Value);
                    comando.Parameters.AddWithValue("@CodigoLibro", txtCodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                    comando.Parameters.AddWithValue("@Autor", txtAutor.Text.Trim());
                    comando.Parameters.AddWithValue("@Genero", cboGenero.Text);
                    comando.Parameters.AddWithValue("@AnioPublicacion", anio);
                    comando.Parameters.AddWithValue("@Estado", estado);

                    comando.ExecuteNonQuery();
                    conexion.Close();

                    MessageBox.Show("Libro actualizado correctamente", "Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarLibros();
                }
                catch (SqlException ex)
                {
                    if (conexion.State == ConnectionState.Open)
                        conexion.Close();

                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Ya existe otro libro con ese código.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else if (ex.Number == 547)
                        MessageBox.Show("Verifica que el año de publicación esté dentro del rango permitido.", "Dato fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Error al actualizar el libro: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro de la tabla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada >= 0)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de eliminar el libro seleccionado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    try
                    {
                        conexion.Open();
                        SqlCommand comando = new SqlCommand("DELETE FROM Libros WHERE IdLibro = @IdLibro", conexion);
                        comando.Parameters.AddWithValue("@IdLibro", dgvLibros.Rows[filaSeleccionada].Cells[0].Value);

                        comando.ExecuteNonQuery();
                        conexion.Close();

                        MessageBox.Show("Libro eliminado correctamente", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        CargarLibros();
                    }
                    catch (SqlException ex)
                    {
                        if (conexion.State == ConnectionState.Open)
                            conexion.Close();

                        MessageBox.Show("Error al eliminar el libro: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Eliminación cancelada");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btn1Reporte_Click(object sender, EventArgs e)
        {
            FormReportes ventanaReportes = new FormReportes();
            ventanaReportes.ShowDialog(); 
        }
    }
}