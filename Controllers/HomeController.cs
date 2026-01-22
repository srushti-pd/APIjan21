using APIjan21.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using APIjan21.Models;

namespace APIjan21.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        HttpClient cc1 = new HttpClient();
        [HttpGet]
        public ActionResult userregister()
        {
            return View();
        }
        [HttpPost]
        public ActionResult userregister(manager m1)
        {
            cc1.BaseAddress = new Uri("https://localhost:44374/api/Sample");
            var postdata = cc1.PostAsJsonAsync<manager>("Sample", m1);
            postdata.Wait();

            //https://localhost:44374/api/Sample
            //return View();
            return RedirectToAction("index");
        }
        public ActionResult index()
        {
           
            return View();
        }
    }
}