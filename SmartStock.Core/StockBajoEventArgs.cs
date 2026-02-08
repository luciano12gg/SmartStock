namespace SmartStock.Core;

public class StockBajoEventArgs : EventArgs
{
    public Producto Producto { get; }

    public StockBajoEventArgs(Producto producto)
    {
        Producto = producto;
    }
}
