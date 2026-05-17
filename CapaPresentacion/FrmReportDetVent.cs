using CapaEntidades;
using CapaNegocio;
using Microsoft.Reporting.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmReportDetVent : Form
    {
        private int idDetalle; // almacena el id pasado por el constructor
        private readonly DetalleMovimientosBL detBL = new DetalleMovimientosBL();

        public FrmReportDetVent()
        {
            InitializeComponent();
        }

        // Constructor añadido para aceptar el id del detalle
        public FrmReportDetVent(int idDetalle) : this()
        {
            this.idDetalle = idDetalle;
        }

        private void FrmReportDetVent_Load(object sender, EventArgs e)
        {
            var lista = detBL.ListarDetMov();

            var datosParaReporte = (idDetalle > 0)
                ? lista.Where(x => x.id_detalle == idDetalle).ToList()
                : lista.ToList();

            if (datosParaReporte == null || datosParaReporte.Count == 0)
            {
                MessageBox.Show("No se encontraron datos para el detalle seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            reportViewer1.LocalReport.ReportEmbeddedResource = "CapaPresentacion.Reportes.ReporteDetalle.rdlc";

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("DataSetDetMov", datosParaReporte)
            );

            // Obtener valores estáticos de la sesión y tratarlos si son null o vacíos
            var usuNombre = UsuarioSesion.NombreUsuario;
            var nombre = string.IsNullOrWhiteSpace(usuNombre) ? "Desconocido" : usuNombre;
            var usuRol = UsuarioSesion.Rol;
            var rol = string.IsNullOrWhiteSpace(usuRol) ? "N/A" : usuRol;

            ReportParameter[] parametros = new ReportParameter[]
            {
                new ReportParameter("Usuario", nombre),
                new ReportParameter("Rol", rol)
            };

            reportViewer1.LocalReport.SetParameters(parametros);

            // REFRESH al final
            reportViewer1.RefreshReport();
            
        }
    }
}
