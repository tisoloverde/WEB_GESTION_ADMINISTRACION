using GestionAdministracionWeb.Models;
using GestionAdministracionWeb.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GestionAdministracionWeb.Controllers
{
    public class AccesoController : BaseController
    {
        List<Object> myModel = new List<object>();

        // GET: Usuario
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);
            Account_Sistema sistema = new Account_Sistema();
            Account_Perfil perfil = new Account_Perfil();
            myModel.Add(sistemaList);
            myModel.Add(perfilList);
            myModel.Add(sistema);
            myModel.Add(perfil);
            ViewBag.Message2 = "ACCESOS_PERFIL";
            return View(myModel);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<ActionResult> Cargar(Account_Sistema sistema, Account_Perfil perfil)
        {
            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);


            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] +  Resource.Account_Acceso + "/GetMenuDisponiblesPerfil?sistemaId=" + sistema.Accsis_Id + "&perfilId=" + perfil.Accper_Id );
            List<Account_Menu_Opcion> menusDisponiblesList = JsonConvert.DeserializeObject<List<Account_Menu_Opcion>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] +  Resource.Account_Acceso + "/GetMenuAsociadosPerfil?sistemaId=" + sistema.Accsis_Id +"&perfilId=" + perfil.Accper_Id);
            List<Account_Menu_Opcion> menusAsociadosList = JsonConvert.DeserializeObject<List<Account_Menu_Opcion>>(json);



            myModel.Add(sistemaList);
            myModel.Add(perfilList);
            myModel.Add(sistema);
            myModel.Add(perfil);
            myModel.Add(menusDisponiblesList);
            myModel.Add(menusAsociadosList);
            ViewBag.Message2 = "ACCESOS_PERFIL";
            return View(myModel);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public async Task<ActionResult> Cargar(decimal sistemaId, decimal perfilId)
        {
            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Sistema);
            List<Account_Sistema> sistemaList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);


            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/GetMenuDisponiblesPerfil?sistemaId=" + sistemaId + "&perfilId=" + perfilId);
            List<Account_Menu_Opcion> menusDisponiblesList = JsonConvert.DeserializeObject<List<Account_Menu_Opcion>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/GetMenuAsociadosPerfil?sistemaId=" + sistemaId + "&perfilId=" + perfilId);
            List<Account_Menu_Opcion> menusAsociadosList = JsonConvert.DeserializeObject<List<Account_Menu_Opcion>>(json);

            Account_Sistema sistema = new Account_Sistema();
            sistema.Accsis_Id = sistemaId;
            Account_Perfil perfil = new Account_Perfil();
            perfil.Accper_Id = perfilId;


            myModel.Add(sistemaList);
            myModel.Add(perfilList);
            myModel.Add(sistema);
            myModel.Add(perfil);
            myModel.Add(menusDisponiblesList);
            myModel.Add(menusAsociadosList);
            ViewBag.Message2 = "ACCESOS_PERFIL";
            return View(myModel);
        }

        [HttpGet]
        public async Task<ActionResult> AsociarMenuPerfil(decimal perfilId, decimal sistemaId, decimal opcionMenuId)
        {
            var httpClient = new HttpClient();
            Account_Menu_Perfil_Opcion menuPerfilOpcion = new Account_Menu_Perfil_Opcion();
            HttpResponseMessage response;
            string contents;
            menuPerfilOpcion.Accper_Id = perfilId;
            menuPerfilOpcion.Accmenopc_Id = opcionMenuId;
            response = await httpClient.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/NewAccesoMenuPerfil", menuPerfilOpcion);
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


            return RedirectToAction("Cargar", "Acceso", new { sistemaId = sistemaId, perfilId = perfilId });
        }

        [HttpGet]
        public async Task<ActionResult> EliminaMenuPerfil(decimal perfilId, decimal sistemaId, decimal opcionMenuId)
        {
            var httpClient = new HttpClient();
            Account_Menu_Perfil_Opcion menuPerfilOpcion = new Account_Menu_Perfil_Opcion();
            Resultado resultadoExe = new Resultado();
            HttpResponseMessage response;
            string contents;
            menuPerfilOpcion.Accper_Id = perfilId;
            menuPerfilOpcion.Accmenopc_Id = opcionMenuId;
            using (HttpClient client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/EliminaAccesoMenuPerfil"),
                    Content = new StringContent(JsonConvert.SerializeObject(menuPerfilOpcion), Encoding.UTF8, "application/json")
                };

                response = await client.SendAsync(request);
                contents = await response.Content.ReadAsStringAsync();
                resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
            }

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

            return RedirectToAction("Cargar", "Acceso", new { sistemaId = sistemaId, perfilId = perfilId });
        }

        [HttpGet]
        public async Task<ActionResult> AsociarPerilUsuario(decimal perfilId, decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Account_Usuario_Perfil usuarioPerfil = new Account_Usuario_Perfil();
            HttpResponseMessage response;
            string contents;
            usuarioPerfil.Accper_Id = perfilId;
            usuarioPerfil.Accusu_Id = usuarioId;
            response = await httpClient.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/NewPerfilUsuario", usuarioPerfil);
            contents = await response.Content.ReadAsStringAsync();
            Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);

            var ResultJson = Json(new { status = "succes", data = resultadoExe }, JsonRequestBehavior.AllowGet);
            return ResultJson;

        }

        [HttpGet]
        public async Task<ActionResult> EliminaPerfilUsuario(decimal perfilId, decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Account_Usuario_Perfil usuarioPerfil = new Account_Usuario_Perfil();
            Resultado resultadoExe = new Resultado();
            HttpResponseMessage response;
            string contents;
            usuarioPerfil.Accper_Id = perfilId;
            usuarioPerfil.Accusu_Id = usuarioId;
            using (HttpClient client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/EliminaPerfilUsuario"),
                    Content = new StringContent(JsonConvert.SerializeObject(usuarioPerfil), Encoding.UTF8, "application/json")
                };

                response = await client.SendAsync(request);
                contents = await response.Content.ReadAsStringAsync();
                resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
            }

            var ResultJson = Json(new { status = "succes", data = resultadoExe }, JsonRequestBehavior.AllowGet);
            return ResultJson;

        }

        [AcceptVerbs(HttpVerbs.Get)]
        public async Task<ActionResult> AccesosUsuario(decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Account_Sistema sistema = new Account_Sistema();
            Account_Perfil perfil = new Account_Perfil();

            // Rescatamos datos del usuario
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/GetUsuarioId?accusu_Id=" + usuarioId);
            Account_Usuario usuario = JsonConvert.DeserializeObject<Account_Usuario>(json);

            // Rescatamos sistemas Asociados con el perfil 
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/GetSistemasAsociadosUsuario?usuarioId=" + usuarioId);
            List<Account_Sistema_Perfil> sistemasAsociadosList = JsonConvert.DeserializeObject<List<Account_Sistema_Perfil>>(json);

            // recstamos sistemas no asociados (disponibles)
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Acceso + "/GetSistemasDisponiblesUsuario?usuarioId=" + usuarioId);
            List<Account_Sistema> sistemasNoAsociadosList = JsonConvert.DeserializeObject<List<Account_Sistema>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilesList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Area);
            List<Gen_Area> areasList = JsonConvert.DeserializeObject<List<Gen_Area>>(json);

            myModel.Add(usuario);
            myModel.Add(sistemasAsociadosList);
            myModel.Add(sistemasNoAsociadosList);
            myModel.Add(perfilesList);
            myModel.Add(areasList);
            myModel.Add(sistema);
            myModel.Add(perfil);

            ViewBag.Message2 = "USUARIOS";
            return View(myModel);
        }

    }
}