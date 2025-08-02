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
    public class AreaController : BaseController
    {
        List<Object> myModel = new List<object>();

        [HttpGet]
        public async Task<ActionResult> Index()
        {

            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Area);
            List<Gen_Area> areaList = JsonConvert.DeserializeObject<List<Gen_Area>>(json);

            Gen_Area areaEdit = new Gen_Area();
            Gen_Area areaNew = new Gen_Area();

            myModel.Add(areaList);
            myModel.Add(areaEdit);
            myModel.Add(areaNew);

            ViewBag.Message2 = "AREAS";
            return View(myModel);

        }
    }
}