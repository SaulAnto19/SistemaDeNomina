using System;

public class Empleado
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public double SalarioBruto { get; set; }

    public double CalcularINSS()
    {
        return SalarioBruto * 0.07;
    }

    public double CalcularIR()
    {
        double salarioMensual = SalarioBruto;
        double excedente = 0;
        double impuesto = 0;

        /* validando salario mensual*/

        if (salarioMensual >= 0  && salarioMensual <= 8333.33)
        {

        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=====SISTEMA DE NOMINA=====");
    }
}