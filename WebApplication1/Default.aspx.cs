using System;
using System.Collections.Generic;
using System.Web.UI;

namespace WebApplication1
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEjemplo();
            }
        }

        void CargarEjemplo()
        {
            var datos = new List<object>
{
    new { ID = 1, Nombre = "Juan Pérez", Carrera = "Sistemas", Promedio = 9.5 },
    new { ID = 2, Nombre = "Maria Lopez", Carrera = "Diseño Web", Promedio = 10.0 },
    new { ID = 3, Nombre = "Carlos Ruiz", Carrera = "Programación", Promedio = 8.7 },
    new { ID = 4, Nombre = "Ana García", Carrera = "Sistemas", Promedio = 9.2 },
    new { ID = 5, Nombre = "Luis Torres", Carrera = "Seguridad Informática", Promedio = 8.0 },
    new { ID = 6, Nombre = "Elena Beltrán", Carrera = "Diseño Web", Promedio = 9.8 },
    new { ID = 7, Nombre = "Roberto Gómez", Carrera = "Sistemas", Promedio = 7.5 },
    new { ID = 8, Nombre = "Sofía Méndez", Carrera = "Programación", Promedio = 9.0 },
    new { ID = 9, Nombre = "Diego Salas", Carrera = "Inteligencia Artificial", Promedio = 8.9 },
    new { ID = 10, Nombre = "Lucía Prado", Carrera = "Sistemas", Promedio = 9.1 }
};

            GridView1.DataSource = datos;
            GridView1.DataBind();
        }
    }
}