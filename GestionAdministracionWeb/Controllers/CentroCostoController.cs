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
    public class CentroCostoController : BaseController
    {
        List<Object> myModel = new List<object>();

        [HttpGet]
        public async Task<ActionResult> Index()
        {

            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_CentroCosto);
            List<Gen_Centro_Costo> centrosCostoList = JsonConvert.DeserializeObject<List<Gen_Centro_Costo>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Empresa);
            List<Gen_Empresa> empresasList = JsonConvert.DeserializeObject<List<Gen_Empresa>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Cliente);
            List<Gen_Cliente> clientesList = JsonConvert.DeserializeObject<List<Gen_Cliente>>(json);

            Gen_Centro_Costo centroCostoEdit = new Gen_Centro_Costo();
            Gen_Centro_Costo centroCostoNew = new Gen_Centro_Costo();

            myModel.Add(centrosCostoList);
            myModel.Add(empresasList);
            myModel.Add(clientesList);
            myModel.Add(centroCostoEdit);
            myModel.Add(centroCostoNew);


            ViewBag.Message2 = "CENTROS_COSTO";
            return View(myModel);

        }

        [HttpPost]
        public async Task<ActionResult> IngresaModifica(Gen_Centro_Costo centroCostoEdit, Gen_Centro_Costo centroCostoNew)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            Gen_Centro_Costo centroCostoEnvia = new Gen_Centro_Costo();
            string contents;
            string[] arreg_rut;
                       
            if (centroCostoEdit.Gencencos_Id > 0)
            {
                centroCostoEnvia.Gencencos_Id = centroCostoEdit.Gencencos_Id;
                centroCostoEnvia.Gencencos_Codigo = centroCostoEdit.Gencencos_Codigo;
                centroCostoEnvia.Gencencos_Descripcion = centroCostoEdit.Gencencos_Descripcion;
                centroCostoEnvia.Gencencos_Estado = centroCostoEdit.Gencencos_Estado;
                centroCostoEnvia.Gencencos_Fecha_Inicio_Contrato = centroCostoEdit.Gencencos_Fecha_Inicio_Contrato;
                centroCostoEnvia.Gencencos_Fecha_Termino_Contrato = centroCostoEdit.Gencencos_Fecha_Termino_Contrato;
                centroCostoEnvia.Gencencos_Fecha_Inicio_Operacion = centroCostoEdit.Gencencos_Fecha_Inicio_Operacion;
                centroCostoEnvia.Gencencos_Fecha_Termino_Operacion = centroCostoEdit.Gencencos_Fecha_Termino_Operacion;
                centroCostoEnvia.Gencencos_Dotacion = centroCostoEdit.Gencencos_Dotacion;
                centroCostoEnvia.Genemp_Id = centroCostoEdit.Genemp_Id;
                centroCostoEnvia.Gencli_Id = centroCostoEdit.Gencli_Id;
                centroCostoEnvia.Accusu_Id_Modifica = centroCostoEdit.Accusu_Id_Modifica;
                centroCostoEnvia.Gencencos_Observacion = centroCostoEdit.Gencencos_Observacion;
                centroCostoEnvia.Accusu_Id_Modifica = Convert.ToDecimal(Session["user_Id"]);
                response = await client.PostAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Generica_CentrosCosto + "/UpdateCentroCosto", centroCostoEnvia);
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
                centroCostoEnvia.Gencencos_Id = centroCostoNew.Gencencos_Id;
                centroCostoEnvia.Gencencos_Codigo = centroCostoNew.Gencencos_Codigo;
                centroCostoEnvia.Gencencos_Descripcion = centroCostoNew.Gencencos_Descripcion;
                centroCostoEnvia.Gencencos_Estado = centroCostoNew.Gencencos_Estado;
                centroCostoEnvia.Gencencos_Dotacion = centroCostoNew.Gencencos_Dotacion;
                centroCostoEnvia.Genemp_Id = centroCostoNew.Genemp_Id;
                centroCostoEnvia.Gencli_Id = centroCostoNew.Gencli_Id;
                centroCostoEnvia.Accusu_Id_Modifica = centroCostoNew.Accusu_Id_Modifica;
                centroCostoEnvia.Gencencos_Observacion = centroCostoNew.Gencencos_Observacion;

                response = await client.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Generica_CentrosCosto + "/NewCentroCosto", centroCostoEnvia);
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
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al crear el cebtro de costo." + response.StatusCode.ToString();
                }

            }

            ViewBag.Message2 = "CENTROS_COSTO";
            return RedirectToAction("Index", "CentroCosto");

        }


        [AcceptVerbs(HttpVerbs.Get)]
        public async Task<ActionResult> CentrosCostoUsuario(decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Gen_Centro_Costo centroCosto = new Gen_Centro_Costo();

            // Rescatamos datos del usuario
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/GetUsuarioId?accusu_Id=" + usuarioId);
            Account_Usuario usuario = JsonConvert.DeserializeObject<Account_Usuario>(json);

            // Rescatamos centros de costo asociados 
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_CentroCosto + "/GetCentrosCostoAsociadosUsuario?usuarioId=" + usuarioId);
            List<Gen_Centro_Costo> centrosCostoAsociadosList = JsonConvert.DeserializeObject<List<Gen_Centro_Costo>>(json);

            // rescatamos centros de costo no asociados (disponibles)
            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_CentroCosto + "/GetCentrosCostoDisponiblesUsuario?usuarioId=" + usuarioId);
            List<Gen_Centro_Costo> centrosCostoNoAsociadosList = JsonConvert.DeserializeObject<List<Gen_Centro_Costo>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Area);
            List<Gen_Area> areasList = JsonConvert.DeserializeObject<List<Gen_Area>>(json);

            myModel.Add(usuario);
            myModel.Add(centrosCostoAsociadosList);
            myModel.Add(centrosCostoNoAsociadosList);
            myModel.Add(areasList);
            myModel.Add(centroCosto);

            ViewBag.Message2 = "USUARIOS";
            return View(myModel);
        }

        [HttpGet]
        public async Task<ActionResult> AsociarCentroCostoUsuario(decimal centroCostoId, decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Account_Usuario_Centro_Costo usuarioCentroCosto = new Account_Usuario_Centro_Costo();
            HttpResponseMessage response;
            string contents;
            usuarioCentroCosto.Gencencos_Id = centroCostoId;
            usuarioCentroCosto.Accusu_Id = usuarioId;
            response = await httpClient.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_CentroCosto + "/NewCentroCostoUsuario", usuarioCentroCosto);
            contents = await response.Content.ReadAsStringAsync();
            Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);

            var ResultJson = Json(new { status = "succes", data = resultadoExe }, JsonRequestBehavior.AllowGet);
            return ResultJson;

        }

        [HttpGet]
        public async Task<ActionResult> EliminaCentroCostoUsuario(decimal centroCostoId, decimal usuarioId)
        {
            var httpClient = new HttpClient();
            Account_Usuario_Centro_Costo usuarioCentroCosto = new Account_Usuario_Centro_Costo();
            Resultado resultadoExe = new Resultado();
            HttpResponseMessage response;
            string contents;
            usuarioCentroCosto.Gencencos_Id = centroCostoId;
            usuarioCentroCosto.Accusu_Id = usuarioId;
            using (HttpClient client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_CentroCosto + "/EliminaCentroCostoUsuario"),
                    Content = new StringContent(JsonConvert.SerializeObject(usuarioCentroCosto), Encoding.UTF8, "application/json")
                };

                response = await client.SendAsync(request);
                contents = await response.Content.ReadAsStringAsync();
                resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
            }

            var ResultJson = Json(new { status = "succes", data = resultadoExe }, JsonRequestBehavior.AllowGet);
            return ResultJson;

        }
    }
}