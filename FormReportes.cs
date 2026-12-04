using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClosedXML.Excel;


namespace PracticaForms1
{
    public partial class FormReportes : Form
    {
        SqlConnection conexion = new SqlConnection(
            @"Server=localhost\SQLEXPRESS02;Database=BibliotecaDB1;Trusted_Connection=True;TrustServerCertificate=True;");

        public FormReportes()
        {
            InitializeComponent();
            this.Load += FormReportes_Load;
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("IdLibro", "ID");
            dgvReportes.Columns.Add("CodigoLibro", "Código");
            dgvReportes.Columns.Add("Titulo", "Título");
            dgvReportes.Columns.Add("Autor", "Autor");
            dgvReportes.Columns.Add("Genero", "Género");
            dgvReportes.Columns.Add("AnioPublicacion", "Año");
            dgvReportes.Columns.Add("Estado", "Estado");

            CargarLibros();
            dgvReportes.Columns["IdLibro"].Visible = false;
        }

        public void CargarLibros()
        {
            dgvReportes.Rows.Clear();

            try
            {
                conexion.Open();
                SqlCommand comando = new SqlCommand(
                    "SELECT IdLibro, CodigoLibro, Titulo, Autor, Genero, AnioPublicacion, Estado FROM Libros",
                    conexion);
                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    dgvReportes.Rows.Add(
                        lector["IdLibro"],
                        lector["CodigoLibro"],
                        lector["Titulo"],
                        lector["Autor"],
                        lector["Genero"],
                        lector["AnioPublicacion"],
                        lector["Estado"]
                    );
                }

                dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (dgvReportes.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar a PDF.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog guardar = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = "ReporteBiblioteca.pdf"
            };

            if (guardar.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header()
                        .Text("Reporte general de biblioteca")
                        .FontSize(18)
                        .Bold()
                        .AlignCenter();

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1);   // ID
                            columns.RelativeColumn(1.5f); // Código
                            columns.RelativeColumn(3);    // Título
                            columns.RelativeColumn(2.5f); // Autor
                            columns.RelativeColumn(2);    // Género
                            columns.RelativeColumn(1);    // Año
                            columns.RelativeColumn(1.5f); // Estado
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("ID").Bold();
                            header.Cell().Text("CÓDIGO").Bold();
                            header.Cell().Text("TÍTULO").Bold();
                            header.Cell().Text("AUTOR").Bold();
                            header.Cell().Text("GÉNERO").Bold();
                            header.Cell().Text("AÑO").Bold();
                            header.Cell().Text("ESTADO").Bold();
                        });

                        foreach (DataGridViewRow fila in dgvReportes.Rows)
                        {
                            if (!fila.IsNewRow)
                            {
                                table.Cell().Text(fila.Cells[0].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[1].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[2].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[3].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[4].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[5].Value?.ToString() ?? string.Empty);
                                table.Cell().Text(fila.Cells[6].Value?.ToString() ?? string.Empty);
                            }
                        }
                    });
                });
            }).GeneratePdf(guardar.FileName);

            MessageBox.Show("Reporte PDF generado.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEXCEL_Click(object sender, EventArgs e)
        {
            if (dgvReportes.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar a Excel.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog guardar = new SaveFileDialog
            {
                Filter = "Archivo EXCEL (*.xlsx)|*.xlsx",
                FileName = "ReporteBiblioteca.xlsx"
            };

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                using XLWorkbook libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Libros");

                // Encabezados
                for (int i = 0; i < dgvReportes.Columns.Count; i++)
                {
                    hoja.Cell(1, i + 1).Value = dgvReportes.Columns[i].HeaderText;
                    hoja.Cell(1, i + 1).Style.Font.Bold = true;
                }

                // Datos
                int filaExcel = 2;
                for (int i = 0; i < dgvReportes.Rows.Count; i++)
                {
                    if (!dgvReportes.Rows[i].IsNewRow)
                    {
                        for (int j = 0; j < dgvReportes.Columns.Count; j++)
                        {
                            hoja.Cell(filaExcel, j + 1).Value = dgvReportes.Rows[i].Cells[j].Value?.ToString() ?? string.Empty;
                        }
                        filaExcel++;
                    }
                }

                hoja.Columns().AdjustToContents();
                libro.SaveAs(guardar.FileName);
                MessageBox.Show("Reporte exportado correctamente", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}