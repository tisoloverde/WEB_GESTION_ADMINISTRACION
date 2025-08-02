using GestionAdministracionWeb.Models;
using GestionAdministracionWeb.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GestionAdministracionWeb.Controllers
{
    public class UsuarioController : BaseController
    {
        List<Object> myModel = new List<object>();

        // GET: Usuario
        [HttpGet]
        public async Task<ActionResult> Index()
        {


            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario);
            List<Account_Usuario> usuarioList = JsonConvert.DeserializeObject<List<Account_Usuario>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Area);
            List<Gen_Area> areaList = JsonConvert.DeserializeObject<List<Gen_Area>>(json);


            Account_Usuario userEdit = new Account_Usuario();
            Account_Usuario userNew = new Account_Usuario();

            myModel.Add(usuarioList);
            myModel.Add(userEdit);
            myModel.Add(userNew);
            myModel.Add(perfilList);
            myModel.Add(areaList);

            ViewBag.Message2 = "USUARIOS";
            return View(myModel);

        }

        [HttpPost]
        public async Task<ActionResult> IngresaModifica(Account_Usuario usuarioEdit, Account_Usuario usuarioNew)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            Account_Usuario usuarioEnvia = new Account_Usuario();
            Account_Usuario usuarioMail = new Account_Usuario();
            string contents;
            string[] arreg_rut;

            DateTime fechaActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second, 0);

            if (usuarioEdit.Accusu_Id > 0)
            {
                arreg_rut = usuarioEdit.Rut_Compuesto.ToString().Replace(".", "").Split('-');
                usuarioEnvia.Accusu_Id = usuarioEdit.Accusu_Id;
                usuarioEnvia.Accusu_Rut = Convert.ToInt32(arreg_rut[0]);
                usuarioEnvia.Accusu_Dv = arreg_rut[1];
                usuarioEnvia.Accusu_Nombre = usuarioEdit.Accusu_Nombre;
                usuarioEnvia.Accusu_Apel_Pater = usuarioEdit.Accusu_Apel_Pater;
                usuarioEnvia.Accusu_Apel_Mater = usuarioEdit.Accusu_Apel_Mater;
                usuarioEnvia.Accusu_Email = usuarioEdit.Accusu_Email;
                usuarioEnvia.Accusu_Fono = usuarioEdit.Accusu_Fono;
                usuarioEnvia.Accusu_Fono_Movil = usuarioEdit.Accusu_Fono_Movil;
                usuarioEnvia.Accusu_Vigencia = usuarioEdit.Accusu_Vigencia;
                usuarioEnvia.Genara_Id = usuarioEdit.Genara_Id;
                response = await client.PostAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/UpdateUsuario", usuarioEnvia);
                contents = await response.Content.ReadAsStringAsync();
                Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
                if (response.StatusCode.ToString().Equals("OK"))
                {
                    TempData["Estado"] = resultadoExe.Estado;
                    TempData["Mensaje"] = resultadoExe.Mensaje;
                }
                else
                {
                    TempData["Estado"] = "ERROR";
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al actualizar los datos." + response.StatusCode.ToString();
                }
            }
            else
            {
                arreg_rut = usuarioNew.Rut_Compuesto.ToString().Replace(".", "").Split('-');
                usuarioEnvia.Accusu_Id = 0;
                usuarioEnvia.Accusu_Rut = Convert.ToInt32(arreg_rut[0]);
                usuarioEnvia.Accusu_Dv = arreg_rut[1];
                usuarioEnvia.Accusu_Nombre = usuarioNew.Accusu_Nombre;
                usuarioEnvia.Accusu_Apel_Pater = usuarioNew.Accusu_Apel_Pater;
                usuarioEnvia.Accusu_Apel_Mater = usuarioNew.Accusu_Apel_Mater;
                usuarioEnvia.Accusu_Email = usuarioNew.Accusu_Email;
                usuarioEnvia.Accusu_Fono = usuarioNew.Accusu_Fono;
                usuarioEnvia.Accusu_Fono_Movil = usuarioNew.Accusu_Fono_Movil;
                usuarioEnvia.Accestlog_Id = 2;
                usuarioEnvia.Genara_Id = usuarioNew.Genara_Id;
                usuarioEnvia.Password = "12345678"; // GeneraClaveProvisoria();
                usuarioEnvia.Accusu_Vigencia = "S";
                response = await client.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/NewUsuario", usuarioEnvia);
                contents = await response.Content.ReadAsStringAsync();
                Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
                if (response.StatusCode.ToString().Equals("OK"))
                {
                    usuarioMail.Accusu_Nombre = usuarioEnvia.Accusu_Nombre;
                    usuarioMail.Accusu_Apel_Pater = usuarioEnvia.Accusu_Apel_Pater;
                    usuarioMail.Accusu_Apel_Mater = usuarioEnvia.Accusu_Apel_Mater;
                    usuarioMail.Accusu_Email = usuarioEnvia.Accusu_Email;
                    usuarioMail.Password = usuarioEnvia.Password;
                    //Utility.Mail mail = new Mail();
                    //Task respuestaMail = mail.SendEmailAsync("Envío de clave provisoria", 2, usuarioMail);
                    TempData["Estado"] = resultadoExe.Estado;
                    TempData["Mensaje"] = resultadoExe.Mensaje;
                }
                else
                {
                    TempData["Estado"] = "ERROR";
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al crear usuario." + response.StatusCode.ToString();
                }

            }

            ViewBag.Message = "Mantenedores";
            ViewBag.Message2 = "Usuarios";
            return RedirectToAction("Index", "Usuario");

        }

        private string GeneraClaveProvisoria()
        {

            var characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var Charsarr = new char[8];
            var random = new Random();

            for (int i = 0; i < Charsarr.Length; i++)
            {
                Charsarr[i] = characters[random.Next(characters.Length)];
            }
            string resultString = new String(Charsarr);
            return resultString;
        }

    }
}