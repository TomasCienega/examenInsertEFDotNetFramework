using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace examenInsertEFDotNetFramework.Models
{
    [Table("Departamento")] // Mapeo a la tabla real
    public class Departamento
    {
            [Key]
            public int idDepartamento { get; set; }
            public string nombreDepartamento { get; set; }
            public virtual ICollection<Empleado> Empleados { get; set; }
    }
}