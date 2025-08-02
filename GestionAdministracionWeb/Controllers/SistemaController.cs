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
    public class SistemaController : BaseController
    {
        List<Object> myModel = new List<object>();

        // GET: Usuario
        [HttpGet]
        public async Task<ActionResult> Index()
        {


            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);

            Account_Sistema sistemaEdit = new Account_Sistema();
            Account_Sistema sistemaNew = new Account_Sistema();

            myModel.Add(sistemaList);
            myModel.Add(sistemaEdit);
            myModel.Add(sistemaNew);

            ViewBag.Message2 = "SISTEMAS";
            return View(myModel);

        }

        [HttpPost]
        public async Task<ActionResult> IngresaModifica(Account_Sistema sistemaEdit, Account_Sistema sistemaNew)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            Account_Sistema sistemaEnvia = new Account_Sistema();
            string contents;

            if (sistemaEdit.Accsis_Id > 0)
            {
                sistemaEnvia.Accsis_Id = sistemaEdit.Accsis_Id;
                sistemaEnvia.Accsis_Codigo = sistemaEdit.Accsis_Codigo;
                sistemaEnvia.Accsis_Descripcion = sistemaEdit.Accsis_Descripcion;
                response = await client.PostAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema + "/UpdateSistema", sistemaEnvia);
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
                    TempData["Mensaje"] = "Ha ocurrido un error al actualizar los datos. " + resultadoExe.Mensaje;
                }
            }
            else
            {
                sistemaEnvia.Accsis_Id = sistemaNew.Accsis_Id;
                sistemaEnvia.Accsis_Codigo = sistemaNew.Accsis_Codigo;
                sistemaEnvia.Accsis_Descripcion = sistemaNew.Accsis_Descripcion;
                response = await client.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Generica_CentrosCosto + "/NewSistema", sistemaEnvia);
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
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al crear el sistema." + response.StatusCode.ToString();
                }

            }

            ViewBag.Message2 = "SISTEMAS";
            return RedirectToAction("Index", "Sistema");

        }
    }
}