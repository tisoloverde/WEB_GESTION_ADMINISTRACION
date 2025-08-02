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
    public class PerfilController : BaseController
    {
        List<Object> myModel = new List<object>();

        // GET: Usuario
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var httpClient = new HttpClient();

            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);

            myModel.Add(sistemaList);

            ViewBag.Message2 = "PERFILES";
            return View(myModel);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<ActionResult> Cargar(Account_Sistema sistema)
        {

            var httpClient = new HttpClient();
            
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);

            perfilList.RemoveAll(x => !x.Accsis_Id.Equals(sistema.Accsis_Id)); //Removemos los perfiles que no pertenecen al sistema


            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);


            Account_Perfil perfilEdit = new Account_Perfil();
            Account_Perfil perfilNew = new Account_Perfil();

            myModel.Add(sistemaList);
            myModel.Add(perfilList);
            myModel.Add(perfilEdit);
            myModel.Add(perfilNew);
            myModel.Add(sistema);

            ViewBag.Message2 = "PERFILES";
            return View(myModel);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public async Task<ActionResult> Cargar(decimal sistemaId)
        {

            var httpClient = new HttpClient();

            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);

            perfilList.RemoveAll(x => !x.Accsis_Id.Equals(sistemaId)); //Removemos los perfiles que no pertenecen al sistema


            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);

            Account_Sistema sistema = new Account_Sistema();
            sistema.Accsis_Id = sistemaId;
            Account_Perfil perfilEdit = new Account_Perfil();
            Account_Perfil perfilNew = new Account_Perfil();

            myModel.Add(sistemaList);
            myModel.Add(perfilList);
            myModel.Add(perfilEdit);
            myModel.Add(perfilNew);
            myModel.Add(sistema);

            ViewBag.Message2 = "PERFILES";
            return View(myModel);
        }

        [HttpPost]
        public async Task<ActionResult> IngresaModifica(Account_Perfil perfilSistemaEdit, Account_Perfil perfilSistemaNew)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            Account_Perfil perfilSistemaEnvia = new Account_Perfil();
            string contents;

            if (perfilSistemaEdit.Accsis_Id > 0)
            {
                perfilSistemaEnvia.Accper_Id = perfilSistemaEdit.Accper_Id;
                perfilSistemaEnvia.Accper_Descripcion = perfilSistemaEdit.Accper_Descripcion;
                perfilSistemaEnvia.Accsis_Id = perfilSistemaEdit.Accsis_Id;
                response = await client.PostAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil + "/UpdatePerfilSistema", perfilSistemaEnvia);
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
                perfilSistemaEnvia.Accper_Id = perfilSistemaNew.Accper_Id;
                perfilSistemaEnvia.Accper_Descripcion = perfilSistemaNew.Accper_Descripcion;
                perfilSistemaEnvia.Accsis_Id = perfilSistemaNew.Accsis_Id;
                response = await client.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil + "/NewPerfilSistema", perfilSistemaEnvia);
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
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al crear el perfil." + resultadoExe.Mensaje;
                }

            }

            ViewBag.Message2 = "PERFILES";
            return RedirectToAction("Cargar", "Perfil", new { sistemaId = perfilSistemaEnvia.Accsis_Id });

        }

    }
}