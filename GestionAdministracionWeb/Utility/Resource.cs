using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionAdministracionWeb.Utility
{
	public class Resource
	{
        //SERVICIOS DE API DE ACCOUNT
        public const string Account_LoginUsuario = "api/LoginUsuario";
        public const string Account_UsuarioMail = "api/Usuario/GetUsuarioEmail";
        public const string Account_Acceso = "api/Acceso";
        public const string Account_Usuario = "api/Usuario";
        public const string Account_Perfil = "api/Perfil";
        public const string Gen_Area = "api/Area";
        public const string Gen_Empresa = "api/Empresa";
        public const string Gen_Cliente = "api/Cliente";
        public const string Gen_CentroCosto = "api/CentroCosto";
        public const string Account_Sistema = "api/Sistema";


        //SERVICIOS DE API DE ABASTECIMIENTO
        public const string Gesaba_Requisiciones = "api/Requisicion";
        public const string Gesaba_OrdenCompra = "api/OrdenCompra";
        public const string Gesaba_Graphic = "api/Graphics";



        //SERVICIOS DE API GENERICA
        public const string Generica_CentrosCosto = "api/CentroCosto";
        public const string Generica_Mes = "api/Mes";
        public const string Generica_Ano = "api/Ano";
    }
}