using examenInsertEFDotNetFramework.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace examenInsertEFDotNetFramework.Context
{
    public class examenDotNetFrameworkContext : DbContext
    {
        public examenDotNetFrameworkContext() : base("name=CadenaSQL")
        {

        }

        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
    }
}