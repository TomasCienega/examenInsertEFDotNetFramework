using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace examenInsertEFDotNetFramework.Models
{
    [Table("Empleado")]
    public class Empleado
    {
        [Key]
        public int idEmpleado { get; set; }
        public string nombreEmpleado { get; set; }
        public int idDepartamento { get; set; }

        [ForeignKey("idDepartamento")]
        public virtual Departamento IdDepartamentoNavigation { get; set; }
    }
}