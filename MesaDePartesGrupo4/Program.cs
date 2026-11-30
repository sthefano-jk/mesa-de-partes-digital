using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static string archivoTxt = "expedientes.txt";
    static string sep = " | ";

    // Arreglos paralelos: la posicion i de cada lista describe el MISMO documento.
    static List<string> codigos = new(), nombres = new(), dnis = new(), tipos = new(),
                        asuntos = new(), fechas = new(), estados = new(), encargados = new();

    // Todas las columnas juntas (mismo orden que en el archivo de texto).
    static List<string>[] columnas = { codigos, nombres, dnis, tipos, asuntos, fechas, estados, encargados };

    static int siguienteCodigo = 1;

    static string[] listaAsuntos =
    {
        "Matricula y traslado de estudiantes", "Solicitud de certificados y constancias",
        "Solicitud de documentos academicos", "Reclamos sobre docentes",
        "Problemas de conducta y disciplina", "Problemas de infraestructura y mantenimiento",
        "Solicitud de becas y apoyo economico", "Justificacion de inasistencias"
    };

    static string[] listaEncargados =
    {
        "Secretaria academica", "Secretaria academica", "Direccion", "Direccion",
        "Coordinacion de tutoria", "Administracion", "Direccion", "Coordinacion academica"
    };

    static string[] tiposTramite =
    {
        "Matricula o traslado", "Solicitud de certificados o constancias",
        "Solicitud de documentos academicos", "Reclamo o sugerencia"
    };

    static string[] listaEstados = { "Registrado", "Observado", "Aprobado", "Desaprobado" };

    static string FechaHoy() => DateTime.Now.ToString("dd/MM/yyyy");

    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();
            if (texto != "") return texto;
            Console.WriteLine("Este campo no puede estar vacio.");
        }
    }

    static bool EsDniValido(string dni) => dni.Length == 8 && dni.All(c => c >= '0' && c <= '9');

    static string LeerDni(string mensaje)
    {
        string dni = LeerTexto(mensaje);
        while (!EsDniValido(dni))
        {
            Console.WriteLine("DNI invalido.");
            dni = LeerTexto("Ingrese nuevamente el DNI: ");
        }
        return dni;
    }

    static int LeerOpcion(string titulo, string[] opciones)
    {
        Console.WriteLine(titulo);
        for (int i = 0; i < opciones.Length; i++)
            Console.WriteLine($"{i + 1}. {opciones[i]}");

        while (true)
        {
            if (int.TryParse(LeerTexto("Seleccione una opcion: "), out int n) && n >= 1 && n <= opciones.Length)
            {
                Console.Clear();
                return n - 1;
            }
            Console.WriteLine("Opcion invalida.");
        }
    }

    static int BuscarPosicionCodigo(string buscado) => codigos.IndexOf(buscado);

    // Agrega un documento completo: un dato por cada lista (siempre del mismo tamano).
    static void Agregar(params string[] fila)
    {
        for (int k = 0; k < columnas.Length; k++)
            columnas[k].Add(fila[k]);
    }

    static void GuardarArchivo()
    {
        List<string> lineas = new();
        for (int i = 0; i < codigos.Count; i++)
            lineas.Add(string.Join(sep, columnas.Select(c => c[i])));
        File.WriteAllLines(archivoTxt, lineas);
    }

    static void CargarArchivo()
    {
        if (!File.Exists(archivoTxt)) return;

        int maxCod = 0;
        foreach (string linea in File.ReadAllLines(archivoTxt))
        {
            if (string.IsNullOrWhiteSpace(linea)) continue;

            string[] partes = linea.Split(new string[] { sep }, StringSplitOptions.None);
            if (partes.Length != 8) continue;

            Agregar(partes.Select(p => p.Trim()).ToArray());

            if (int.TryParse(partes[0].Trim(), out int numCod) && numCod > maxCod)
                maxCod = numCod;
        }
        siguienteCodigo = maxCod + 1;
    }

    static void MostrarDocumento(int p)
    {
        Console.WriteLine("\n===== INFORMACION DEL DOCUMENTO =====");
        Console.WriteLine($"Codigo    : {codigos[p]}\nNombre    : {nombres[p]}\nDNI       : {dnis[p]}\nTipo      : {tipos[p]}");
        Console.WriteLine($"Asunto    : {asuntos[p]}\nFecha     : {fechas[p]}\nEstado    : {estados[p]}\nEncargado : {encargados[p]}");
        Console.WriteLine("=====================================");
    }

    static void Intercambiar(int i, int j)
    {
        foreach (var lista in columnas)
            (lista[i], lista[j]) = (lista[j], lista[i]);
    }

    static void ordenar_y_listar()
    {
        Console.WriteLine("\n--- LISTADO ORDENADO POR CODIGO ---");

        if (codigos.Count == 0)
        {
            Console.WriteLine("No hay documentos registrados.");
            return;
        }

        // Ordenamiento por burbuja (compara los codigos como numeros).
        for (int i = 0; i < codigos.Count - 1; i++)
            for (int j = 0; j < codigos.Count - 1 - i; j++)
            {
                int a = int.TryParse(codigos[j], out int na) ? na : 0;
                int b = int.TryParse(codigos[j + 1], out int nb) ? nb : 0;
                if (a > b) Intercambiar(j, j + 1);
            }

        for (int i = 0; i < codigos.Count; i++)
            MostrarDocumento(i);
    }

    static void registrar_documento()
    {
        Console.WriteLine("\n--- REGISTRAR DOCUMENTO ---");

        string nombre = LeerTexto("Nombre y apellidos: ");
        string dni = LeerDni("DNI (8 digitos): ");
        int idxTipo = LeerOpcion("\nTipo de tramite:", tiposTramite);
        int idxAsunto = LeerOpcion("\n--- SELECCIONE EL ASUNTO ---", listaAsuntos);

        string asunto = listaAsuntos[idxAsunto];
        string encargado = listaEncargados[idxAsunto];
        string fecha = FechaHoy();
        string codigo = (siguienteCodigo++).ToString();

        Agregar(codigo, nombre, dni, tiposTramite[idxTipo], asunto, fecha, "Registrado", encargado);
        GuardarArchivo();

        Console.WriteLine($"\n===== CARGO DE RECEPCION =====\nCodigo    : {codigo}\nNombre    : {nombre}\nDNI       : {dni}");
        Console.WriteLine($"Asunto    : {asunto}\nFecha     : {fecha}\nEstado    : Registrado\nEncargado : {encargado}");
        Console.WriteLine("==============================\nDocumento registrado y guardado.");
    }

    static void buscar_documento()
    {
        Console.WriteLine("\n--- BUSCAR POR CODIGO ---");
        int p = BuscarPosicionCodigo(LeerTexto("Codigo a buscar: "));

        if (p == -1) Console.WriteLine("No existe ese documento.");
        else MostrarDocumento(p);
    }

    static void buscar_por_dni()
    {
        Console.WriteLine("\n--- BUSCAR POR DNI ---");
        string dni = LeerDni("Ingrese el DNI: ");
        bool encontrado = false;

        for (int i = 0; i < dnis.Count; i++)
            if (dnis[i] == dni)
            {
                MostrarDocumento(i);
                encontrado = true;
            }

        if (!encontrado) Console.WriteLine("No se encontraron documentos con ese DNI.");
    }

    static void cambiar_estado()
    {
        Console.WriteLine("\n--- ACTUALIZAR ESTADO ---");
        int p = BuscarPosicionCodigo(LeerTexto("Codigo del documento: "));

        if (p == -1)
        {
            Console.WriteLine("Documento no encontrado.");
            return;
        }

        Console.WriteLine($"\nEstado actual: {estados[p]}");
        estados[p] = listaEstados[LeerOpcion("\nSeleccione el nuevo estado:", listaEstados)];
        GuardarArchivo();
        Console.WriteLine($"\nEstado actualizado correctamente.\nNuevo estado: {estados[p]}");
    }

    static void derivar_documento()
    {
        Console.WriteLine("\n--- DERIVAR DOCUMENTO ---");
        int p = BuscarPosicionCodigo(LeerTexto("Codigo del documento: "));

        if (p == -1)
        {
            Console.WriteLine("Documento no encontrado.");
            return;
        }

        Console.WriteLine($"\nAsunto: {asuntos[p]}\nEncargado actual: {encargados[p]}\n\nEl documento sera derivado al area correspondiente.");

        int idx = Array.IndexOf(listaAsuntos, asuntos[p]);
        if (idx != -1) encargados[p] = listaEncargados[idx];

        GuardarArchivo();
        Console.WriteLine($"\nDocumento derivado correctamente.\nResponsable: {encargados[p]}");
    }

    static void eliminar_documento()
    {
        Console.WriteLine("\n--- ELIMINAR DOCUMENTO RESUELTO ---");
        int p = BuscarPosicionCodigo(LeerTexto("Codigo del documento: "));

        if (p == -1)
        {
            Console.WriteLine("Documento no encontrado.");
            return;
        }

        MostrarDocumento(p);

        if (estados[p] != "Aprobado")
        {
            Console.WriteLine("\nNo se puede eliminar.\nEl documento debe estar aprobado.");
            return;
        }

        Console.Write("\nDesea eliminar este documento? (S/N): ");

        if ((Console.ReadLine() ?? "").Trim().ToUpper() == "S")
        {
            foreach (var lista in columnas) lista.RemoveAt(p);
            GuardarArchivo();
            Console.WriteLine("Documento eliminado correctamente.");
        }
        else
            Console.WriteLine("Operacion cancelada.");
    }

    static void Main()
    {
        CargarArchivo();

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"\n==================================\n MESA DE PARTES DIGITAL ({FechaHoy()})\n==================================");
            Console.WriteLine("1. Registrar documento\n2. Buscar por codigo\n3. Buscar por DNI");
            Console.WriteLine("4. Actualizar estado del proceso\n5. Derivar documento al encargado");
            Console.WriteLine("6. Eliminar documento resuelto\n7. Ordenar y listar documentos\n8. Salir\n==================================");

            string opcion = LeerTexto("Elige una opcion: ");
            Console.Clear();

            switch (opcion)
            {
                case "1": registrar_documento(); break;
                case "2": buscar_documento(); break;
                case "3": buscar_por_dni(); break;
                case "4": cambiar_estado(); break;
                case "5": derivar_documento(); break;
                case "6": eliminar_documento(); break;
                case "7": ordenar_y_listar(); break;
                case "8": GuardarArchivo(); Console.WriteLine("Hasta luego."); return;
                default: Console.WriteLine("Opcion no valida."); break;
            }
        }
    }
}
