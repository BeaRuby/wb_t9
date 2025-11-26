using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using UniversityStudentManagement.Models;

namespace UniversityStudentManagement.Controllers
{
    public class CampusesController : Controller
    {
       
        private static List<UniversityCampus> _campuses = new List<UniversityCampus>
        {
            new UniversityCampus { Id = 1, Name = "Main Campus" },
            new UniversityCampus { Id = 2, Name = "East Campus" },
            new UniversityCampus { Id = 3, Name = "West Campus" }
        };

       
        public ActionResult Index()
        {
            return View(_campuses);
        }

       
        public ActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public ActionResult Create(UniversityCampus campus)
        {
            if (ModelState.IsValid)
            {
                campus.Id = _campuses.Max(c => c.Id) + 1; 
                _campuses.Add(campus);
                return RedirectToAction("Index");
            }
            return View(campus);
        }

        
        public ActionResult Edit(int id)
        {
            var campus = _campuses.FirstOrDefault(c => c.Id == id);
            if (campus == null) return HttpNotFound();
            return View(campus);
        }

       
        [HttpPost]
        public ActionResult Edit(UniversityCampus campus)
        {
            if (ModelState.IsValid)
            {
                var existing = _campuses.FirstOrDefault(c => c.Id == campus.Id);
                if (existing != null)
                {
                    existing.Name = campus.Name;
                }
                return RedirectToAction("Index");
            }
            return View(campus);
        }
    }
}