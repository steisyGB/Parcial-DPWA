using System;
using System.Collections.Generic;

namespace DPWA_P1.ViewModels
{
    public class AdminDashboardVm
    {
        public string? Query { get; set; }

        // KPIs
        public int TotalEnvios { get; set; }
        public int EnTransito { get; set; }
        public int Entregados { get; set; }
        public decimal PagosPendientesMonto { get; set; }
        public int PagosPendientesCantidad { get; set; }

        public int TotalRegistros { get; set; }       // total filtrado
        public int Mostrando { get; set; }            // cantidad mostrada (ej: 8)

        public List<EnvioRowVm> Envios { get; set; } = new();
    }

    public class EnvioRowVm
    {
        public int EnvioId { get; set; }
        public string CodigoSeguimiento { get; set; } = "";
        public string Remitente { get; set; } = "";
        public string Destinatario { get; set; } = "";
        public string Departamento { get; set; } = "";
        public string Estado { get; set; } = "";
        public string PagoEstado { get; set; } = ""; // "Pagado" o "Pendiente"
        public DateTime FechaEnvio { get; set; }
        public decimal Costo { get; set; }
    }
}