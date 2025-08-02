using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GestionAdministracionWeb.Models
{
	public class Account_Perfil
	{
		public decimal Accper_Id { get; set; }
		[Display(Name = "Descripción Perfil")]
		[Required(ErrorMessage = "*")]
		[StringLength(40, ErrorMessage = "max 40")]
		public string Accper_Descripcion { get; set; }
		public decimal Accsis_Id { get; set; }
	}
}