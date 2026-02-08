namespace SmartStock.Core;

public class GestorInventario
{
    public List<Producto> Inventario { get; } = new List<Producto>();
    public Producto[] Escaparate { get; } = new Producto[5];
    
    public event EventHandler<StockBajoEventArgs> StockBajoDetectado;

    public void AgregarProducto(Producto producto)
    {
        Inventario.Add(producto);
    }

    public bool EliminarProducto(string id)
    {
        var p = BuscarProducto(id);
        if (p == null) return false;

        Inventario.Remove(p);
        return true;
    }

    public Producto BuscarProducto(string id)
    {
        foreach (var p in Inventario)
        {
            if (p.Id == id) return p;
        }
        return null;
    }

    public void VenderProducto(string id, int cantidad)
    {
        var p = BuscarProducto(id);
        if (p == null) throw new Exception("Producto no encontrado.");
        if (cantidad <= 0) throw new Exception("Cantidad inválida.");
        if (p.Stock < cantidad) throw new Exception("No hay stock suficiente.");

        p.Stock -= cantidad;
        
        if (p.Stock <= p.StockMinimo)
        {
            StockBajoDetectado?.Invoke(this, new StockBajoEventArgs(p));
        }
    }
}