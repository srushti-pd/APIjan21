using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;
using APIjan21.Models;
namespace APIjan21.Controllers
{
    public class SampleController : ApiController
    {
        managerContext m1= new managerContext();


        [System.Web.Http.HttpPost]
        [System.Web.Mvc.HttpPost]
        public String apione(manager mr)
        {
            m1.managers.Add(mr);
            m1.SaveChanges();

            return "sucessfully!";
        }
        //[HttpGet]
        //public String name()
        //{
        //    return "Hello, I am Srushti";
        //}
        //[HttpGet]
        //public int number()
        //{
        //               return 42;
        //}

        public List<manager> Get()
        {
            return m1.managers.ToList();
        }
        //[HttpDelete]

        //public String oppdel(int id)
        //{
        //  var x=  m1.managers.Find(id);
        //    m1.managers.Remove(x);
       
        //    return "Deleted data Successfully";
        //}
        
    }
}
