using examenInsertEFDotNetFramework.Context;
using examenInsertEFDotNetFramework.Models;
using examenInsertEFDotNetFramework.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace examenInsertEFDotNetFramework.Controllers
{
    public class EmpleadoController : Controller
    {
        // GET: Empleado
        // Aquí no inyectamos, creamos una instancia
        private examenDotNetFrameworkContext _context = new examenDotNetFrameworkContext();

        public async Task<ActionResult> Index(int idDep = 0)
        {
            var vm = new EmpleadoVM();
            ViewBag.IdSeleccionado = idDep;

            try
            {
                vm.ListaDepartamentos = await _context.Departamentos.ToListAsync();
                if (idDep > 0)
                {
                    // 1. Traemos los empleados con el SP
                    var empleadosFiltrados = await _context.Database
                        .SqlQuery<Empleado>("exec sp_ListarEmpleadoPorIdDep @idDepartamento", new SqlParameter("@idDepartamento", idDep))
                        .ToListAsync();

                    // 2. TRUCO DE EF6: Como ya tenemos los Departamentos en vm.ListaDepartamentos, 
                    // vamos a asignarlos manualmente a cada empleado para que la vista no pinte "N/A"
                    foreach (var emp in empleadosFiltrados)
                    {
                        emp.IdDepartamentoNavigation = vm.ListaDepartamentos
                            .FirstOrDefault(d => d.idDepartamento == emp.idDepartamento);
                    }

                    vm.ListaEmpleados = empleadosFiltrados;
                }
                else
                {
                    vm.ListaEmpleados = await _context.Empleados
                        .Include(e => e.IdDepartamentoNavigation)
                        .ToListAsync();
                }
                return View(vm);
            }
            catch (Exception ex)
            {
                ViewData["Error"] = "Error: " + ex.Message;
                return View(vm);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Guardar(EmpleadoVM vm)
        {
            try
            {
                _context.Empleados.Add(vm.EmpleadoModelReference);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Guardado con éxito";
                TempData["Tipo"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error: " + ex.Message;
                TempData["Tipo"] = "danger";
            }
            return RedirectToAction("Index");
        }

        // Cerramos la conexión manualmente (Buena práctica en Framework)
        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}