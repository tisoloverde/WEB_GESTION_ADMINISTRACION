using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GestionAdministracionWeb.Models
{
	public class Gen_Centro_Costo
	{
		public decimal Gencencos_Id { get; set; }
		public string Gencencos_Codigo { get; set; }
		public string Gencencos_Descripcion { get; set; }
		public string Gencencos_Estado { get; set; }
		public DateTime? Gencencos_Fecha_Inicio_Contrato { get; set; } 
		public DateTime? Gencencos_Fecha_Termino_Contrato { get; set; }
		public DateTime? Gencencos_Fecha_Inicio_Operacion { get; set; }
		public DateTime? Gencencos_Fecha_Termino_Operacion { get; set; }
		public decimal Gencencos_Dotacion { get; set; }
		public decimal Genemp_Id { get; set; }
		public decimal Gencli_Id { get; set; }
		public DateTime? Gencencos_Fecha_Creacion { get; set; }
		public decimal Accusu_Id_Creacion { get; set; }
		public DateTime? Gencencos_Fecha_Modificacion { get; set; }
		public decimal Accusu_Id_Modifica { get; set; }
		public string Gencencos_Observacion { get; set; }
	}
}