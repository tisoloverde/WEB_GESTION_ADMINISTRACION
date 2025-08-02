using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionAdministracionWeb.Models
{
	public class Gen_Cliente
	{
		public decimal Gencli_Id { get; set; }
		public decimal Gencli_Rut { get; set; }
		public string Gencli_Dv { get; set; }
		public string Gencli_Nombre { get; set; }
		public string Gencli_Razon_Social { get; set; }
		public DateTime Gencli_Fecha_Creacion { get; set; }
		public DateTime gencli_Fecha_Modificacion { get; set; }
		public string Gencli_Vigencia { get; set; }
	}
}