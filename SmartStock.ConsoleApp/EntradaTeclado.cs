namespace SmartStock.ConsoleApp;

public class EntradaTeclado
{
    public static int? LeerEntero(string mensaje, bool ok)
    {
        int numero = 0;
        do
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (string.IsNullOrEmpty(texto))
            {
                Error("no se puede dejar vacio");
                ok = false;
            }
            else
            {
                if (int.TryParse(texto, out numero))
                {
                    if (numero < 0)
                    {
                        Error("el numero no puede ser menos a cero");
                        ok = false;
                    }
                    else
                    {
                        ok = true;
                    }
                }
                else
                {
                    Error("no es un numero");
                    ok = false;
                }
            }
        } while (!ok);
        return numero;
    }
    
    public static decimal? LeerDecimal(string mensaje, bool ok)
    {
        decimal numero = 0;
        do
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (string.IsNullOrEmpty(texto))
            {
                Error("no se puede dejar vacio");
                ok = false;
            }
            else
            {
                if (decimal.TryParse(texto, out numero))
                {
                    if (numero < 0)
                    {
                        Error("el numero no puede ser menos a cero");
                        ok = false;
                    }
                    else
                    {
                        ok = true;
                    }
                }
                else
                {
                    Error("no es un numero");
                    ok = false;
                }
            }
        } while (!ok);
        return numero;
    }
    
    public static int? LeerCategoria(string mensaje, bool ok)
    {
        int numero = 0;
        do
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (string.IsNullOrEmpty(texto))
            {
                Error("no se puede dejar vacio");
                ok = false;
            }
            else
            {
                if (int.TryParse(texto, out numero))
                {
                    if (numero < 0 || numero > 2)
                    {
                        Error("el numero introducido no esta dentro del rango entre 0 y 2");
                        ok = false;
                    }
                    else ok = true;
                }
                else
                {
                    Error("no es un numero");
                    ok = false;
                }
            }
        } while (!ok);
        return numero;
    }
    
    public static string? LeerTexto(string mensaje, bool ok)
    {
        string? texto;
        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (string.IsNullOrEmpty(texto))
            {
                Error(" no se puede dejar vacio");
                ok = false;
            }
            else
            {
                ok = true;
            }
            
        } while (!ok);

        return texto;
    }
    
    public static void Error(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine("X Error: " + mensaje);
        Console.ResetColor();
    }

    public static void Correcto(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(mensaje);
        Console.ResetColor();
    }
}