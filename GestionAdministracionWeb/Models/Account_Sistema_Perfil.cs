using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionAdministracionWeb.Models
{
	public class Account_Sistema_Perfil
	{
		public decimal Accsis_Id { get; set; }
		public string Accsis_Codigo { get; set; }
		public string Accsis_Descripcion { get; set; }
		public decimal Accper_Id { get; set; }
		public string Accper_Descripcion { get; set; }
	}
}