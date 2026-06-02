using System;
using System.Collections.Generic;

public class Tarea
{
    // Campos privados para la validación
    private int duracion;

    // Propiedades
    public int TareaID { get; set; }
    public string Descripcion { get; set; }

    public int Duracion
    {
        get => duracion;
        set
        {
            // Validar que esté entre 10 y 100
            if (value < 10 || value > 100)
            {
                throw new ArgumentOutOfRangeException("La duración debe estar entre 10 y 100 minutos.");
            }
            duracion = value;
        }
    }

    public List<Tarea> tareasPendientes = new List<Tarea>()
    {
        new Tarea{TareaID=1,Descripcion="Ordenar",Duracion=30},
        new Tarea{TareaID=1,Descripcion="Controlar",Duracion=40},
        new Tarea{TareaID=3,Descripcion="Vender",Duracion=60},
        new Tarea{TareaID=4,Descripcion="Cobrar",Duracion=20}
    };
    public List<Tarea> tareasRealizadas = new List<Tarea>();
}


