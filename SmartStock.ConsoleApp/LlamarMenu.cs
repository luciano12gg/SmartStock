using SmartStock.Core;

namespace SmartStock.ConsoleApp;

public class LlamarMenu
{
    private GestorInventario _gestor;

    public LlamarMenu()
    {
        _gestor = new GestorInventario();

        // Suscripción al evento (como harías tú)
        _gestor.StockBajoDetectado += AvisoStockBajo;
    }

    public void Usar()
    {
        int? opcion;
        bool ok = false;

        do
        {
            MostrarMenu();
            opcion = EntradaTeclado.LeerEntero("elige una opción: ", ok);
            MenuOpcion(opcion);

        } while (opcion != 0);

        Console.WriteLine("saliendo...");
    }

    private void MostrarMenu()
    {
        Console.WriteLine("=========== MENU SMARTSTOCK ===========");
        Console.WriteLine("1. Crear producto");
        Console.WriteLine("2. Eliminar producto");
        Console.WriteLine("3. Buscar producto");
        Console.WriteLine("4. Vender producto");
        Console.WriteLine("5. Mostrar inventario");
        Console.WriteLine("0. Salir");
        Console.WriteLine("=======================================");
    }

    private void MenuOpcion(int? opcion)
    {
        switch (opcion)
        {
            case 1:
                CrearProducto();
                break;
            case 2:
                EliminarProducto();
                break;
            case 3:
                BuscarProducto();
                break;
            case 4:
                VenderProducto();
                break;
            case 5:
                MostrarInventario();
                break;
            case 0:
                break;
            default:
                EntradaTeclado.Error("opción no válida");
                break;
        }
    }

    private void CrearProducto()
    {
        bool ok = false;

        string? id = EntradaTeclado.LeerTexto("id: ", ok);
        string? nombre = EntradaTeclado.LeerTexto("nombre: ", ok);
        decimal? precio = EntradaTeclado.LeerDecimal("precio: ", ok);
        int? stock = EntradaTeclado.LeerEntero("stock: ", ok);
        int? stockMin = EntradaTeclado.LeerEntero("stock mínimo: ", ok);

        Console.WriteLine("elige la categoría:");
        Console.WriteLine("0. Electrónica");
        Console.WriteLine("1. Hogar");
        Console.WriteLine("2. Ropa");

        int? categoriaNumero = EntradaTeclado.LeerCategoria("categoría: ", ok);
        CategoriaProducto categoria = (CategoriaProducto)categoriaNumero!;

        var producto = new Producto(id!, nombre!, (decimal)precio!, (int)stock!, (int)stockMin!, categoria);

        try
        {
            _gestor.AgregarProducto(producto);
            EntradaTeclado.Correcto("producto creado correctamente");
        }
        catch (Exception ex)
        {
            EntradaTeclado.Error(ex.Message);
        }
    }

    private void EliminarProducto()
    {
        bool ok = false;
        string? id = EntradaTeclado.LeerTexto("id del producto a eliminar: ", ok);

        bool eliminado = _gestor.EliminarProducto(id!);

        if (eliminado)
            EntradaTeclado.Correcto("producto eliminado");
        else
            EntradaTeclado.Error("no existe un producto con ese id");
    }

    private void BuscarProducto()
    {
        bool ok = false;
        string? id = EntradaTeclado.LeerTexto("id del producto: ", ok);
        var p = _gestor.BuscarProducto(id!);

        if (p == null)
        {
            EntradaTeclado.Error("producto no encontrado");
            return;
        }

        EntradaTeclado.Correcto(
            $"id: {p.Id}, nombre: {p.Nombre}, precio: {p.Precio}, stock: {p.Stock}, mínimo: {p.StockMinimo}"
        );
    }

    private void VenderProducto()
    {
        bool ok = false;
        string? id = EntradaTeclado.LeerTexto("id del producto: ", ok);
        int? cantidad = EntradaTeclado.LeerEntero("cantidad a vender: ", ok);

        try
        {
            _gestor.VenderProducto(id!, (int)cantidad!);
            EntradaTeclado.Correcto("venta realizada");
        }
        catch (Exception ex)
        {
            EntradaTeclado.Error(ex.Message);
        }
    }

    private void MostrarInventario()
    {
        if (_gestor.Inventario.Count == 0)
        {
            EntradaTeclado.Error("no hay productos en el inventario");
            return;
        }

        Console.WriteLine("======= INVENTARIO =======");

        foreach (var p in _gestor.Inventario)
        {
            EntradaTeclado.Correcto(
                $"id: {p.Id}, nombre: {p.Nombre}, stock: {p.Stock}, mínimo: {p.StockMinimo}, categoria: {p.Categoria}"
            );
        }
    }

    private void AvisoStockBajo(object sender, StockBajoEventArgs e)
    {
        EntradaTeclado.Error(
            $"ALERTA: stock bajo del producto {e.Producto.Nombre} (stock: {e.Producto.Stock})"
        );
    }

}