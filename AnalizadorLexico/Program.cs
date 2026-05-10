using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Ingrese el bloque de código.");
        Console.WriteLine("Escriba FIN para terminar:");
        Console.WriteLine();

        List<string> lineas = new List<string>();

        while (true)
        {
            string linea = Console.ReadLine();

            if (linea == null)
                break;

            if (linea.Trim().Equals("FIN", StringComparison.OrdinalIgnoreCase))
                break;

            lineas.Add(linea);
        }

        TablaHash tablaHash = new TablaHash(10);

        for (int fila = 0; fila < lineas.Count; fila++)
        {
            AnalizarLinea(lineas[fila], fila, tablaHash);
        }

        Console.WriteLine();
        Console.WriteLine("TABLA HASH RESULTANTE");
        Console.WriteLine();

        List<TokenEntrada> entradas = tablaHash.ObtenerEntradasOrdenadas();

        DibujarTabla(entradas);

        Console.WriteLine();
        Console.WriteLine("Colisiones detectadas: " + tablaHash.Colisiones);
        Console.WriteLine();

        while (true)
        {
            Console.Write("Ingrese una clave para buscar un token, por ejemplo 1,20. ENTER para salir: ");
            string clave = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(clave))
                break;

            clave = clave.Trim();

            if (tablaHash.Buscar(clave, out string token))
            {
                Console.WriteLine("Token encontrado: " + token);
            }
            else
            {
                Console.WriteLine("No existe un token con esa clave.");
            }

            Console.WriteLine();
        }
    }

    static void AnalizarLinea(string linea, int fila, TablaHash tablaHash)
    {
        int columna = 0;

        while (columna < linea.Length)
        {
            char caracter = linea[columna];

            if (char.IsWhiteSpace(caracter))
            {
                columna++;
                continue;
            }

            int columnaInicial = columna;
            string token;

            if (char.IsLetter(caracter) || caracter == '_')
            {
                while (columna < linea.Length &&
                      (char.IsLetterOrDigit(linea[columna]) || linea[columna] == '_'))
                {
                    columna++;
                }

                token = linea.Substring(columnaInicial, columna - columnaInicial);
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
            else if (char.IsDigit(caracter))
            {
                bool tienePuntoDecimal = false;

                while (columna < linea.Length &&
                      (char.IsDigit(linea[columna]) || linea[columna] == '.'))
                {
                    if (linea[columna] == '.')
                    {
                        if (tienePuntoDecimal)
                            break;

                        tienePuntoDecimal = true;
                    }

                    columna++;
                }

                token = linea.Substring(columnaInicial, columna - columnaInicial);
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
            else if (caracter == '"')
            {
                columna++;

                while (columna < linea.Length && linea[columna] != '"')
                {
                    columna++;
                }

                if (columna < linea.Length)
                    columna++;

                token = linea.Substring(columnaInicial, columna - columnaInicial);
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
            else if (caracter == '\'')
            {
                columna++;

                while (columna < linea.Length && linea[columna] != '\'')
                {
                    columna++;
                }

                if (columna < linea.Length)
                    columna++;

                token = linea.Substring(columnaInicial, columna - columnaInicial);
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
            else if (EsSimboloValido(caracter))
            {
                token = caracter.ToString();
                columna++;
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
            else
            {
                token = caracter.ToString();
                columna++;
                InsertarToken(tablaHash, fila, columnaInicial, token);
            }
        }
    }

    static bool EsSimboloValido(char caracter)
    {
        return caracter == '=' ||
               caracter == '+' ||
               caracter == '-' ||
               caracter == '*' ||
               caracter == '/' ||
               caracter == ';' ||
               caracter == ',' ||
               caracter == '(' ||
               caracter == ')';
    }

    static void InsertarToken(TablaHash tablaHash, int fila, int columna, string token)
    {
        string clave = fila + "," + columna;
        tablaHash.Insertar(clave, token);
    }

    static void DibujarTabla(List<TokenEntrada> entradas)
    {
        int anchoClave = Math.Max("Clave Hash".Length, entradas.Any() ? entradas.Max(e => e.Clave.Length) : 0);
        int anchoToken = Math.Max("Token".Length, entradas.Any() ? entradas.Max(e => e.Token.Length) : 0);

        string separador =
            "+" + new string('-', anchoClave + 2) +
            "+" + new string('-', anchoToken + 2) + "+";

        Console.WriteLine(separador);
        Console.WriteLine(
            "| " + "Clave Hash".PadRight(anchoClave) +
            " | " + "Token".PadRight(anchoToken) + " |"
        );
        Console.WriteLine(separador);

        foreach (TokenEntrada entrada in entradas)
        {
            Console.WriteLine(
                "| " + entrada.Clave.PadRight(anchoClave) +
                " | " + entrada.Token.PadRight(anchoToken) + " |"
            );
        }

        Console.WriteLine(separador);
    }
}

class TablaHash
{
    private NodoHash[] tabla;
    private List<TokenEntrada> entradasOrdenadas;

    public int Colisiones { get; private set; }

    public TablaHash(int tamaño)
    {
        tabla = new NodoHash[tamaño];
        entradasOrdenadas = new List<TokenEntrada>();
        Colisiones = 0;
    }

    public void Insertar(string clave, string token)
    {
        int indice = ObtenerIndice(clave);

        NodoHash nuevoNodo = new NodoHash(clave, token);

        if (tabla[indice] == null)
        {
            tabla[indice] = nuevoNodo;
        }
        else
        {
            Colisiones++;

            NodoHash actual = tabla[indice];

            while (actual.Siguiente != null)
            {
                if (actual.Clave == clave)
                {
                    actual.Token = token;
                    ActualizarEntradaOrdenada(clave, token);
                    return;
                }

                actual = actual.Siguiente;
            }

            if (actual.Clave == clave)
            {
                actual.Token = token;
                ActualizarEntradaOrdenada(clave, token);
                return;
            }

            actual.Siguiente = nuevoNodo;
        }

        entradasOrdenadas.Add(new TokenEntrada(clave, token));
    }

    public bool Buscar(string clave, out string token)
    {
        clave = clave.Trim();

        int indice = ObtenerIndice(clave);
        NodoHash actual = tabla[indice];

        while (actual != null)
        {
            if (actual.Clave == clave)
            {
                token = actual.Token;
                return true;
            }

            actual = actual.Siguiente;
        }

        token = "";
        return false;
    }

    public List<TokenEntrada> ObtenerEntradasOrdenadas()
    {
        return entradasOrdenadas
            .OrderBy(e => ObtenerFila(e.Clave))
            .ThenBy(e => ObtenerColumna(e.Clave))
            .ToList();
    }

    private void ActualizarEntradaOrdenada(string clave, string token)
    {
        foreach (TokenEntrada entrada in entradasOrdenadas)
        {
            if (entrada.Clave == clave)
            {
                entrada.Token = token;
                return;
            }
        }
    }

    private int ObtenerIndice(string clave)
    {
        int hash = 0;

        foreach (char caracter in clave)
        {
            hash = (hash * 31 + caracter) % tabla.Length;
        }

        return Math.Abs(hash);
    }

    private int ObtenerFila(string clave)
    {
        return int.Parse(clave.Split(',')[0]);
    }

    private int ObtenerColumna(string clave)
    {
        return int.Parse(clave.Split(',')[1]);
    }
}

class NodoHash
{
    public string Clave { get; set; }
    public string Token { get; set; }
    public NodoHash Siguiente { get; set; }

    public NodoHash(string clave, string token)
    {
        Clave = clave;
        Token = token;
        Siguiente = null;
    }
}

class TokenEntrada
{
    public string Clave { get; set; }
    public string Token { get; set; }

    public TokenEntrada(string clave, string token)
    {
        Clave = clave;
        Token = token;
    }
}