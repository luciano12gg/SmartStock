namespace SmartStock.Core;




public class Producto
{

    private string _id;
    private string _nombre;
    private decimal _precio;
    private int _stock;
    private int _stockMinimo;


    public string Id
    {
        get => _id;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("El id no puede estar vacío");

            _id = value;
        }
    }

    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("El nombre no puede estar vacío");

            _nombre = value;
        }
    }

    /// <summary>
    /// Precio del producto
    /// </summary>
    public decimal Precio
    {
        get => _precio;
        set
        {
            if (value < 0)
                throw new Exception("El precio no puede ser negativo");

            _precio = value;
        }
    }

    /// <summary>
    /// Stock actual del producto
    /// </summary>
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
                throw new Exception("El stock no puede ser menor a 0");

            _stock = value;
        }
    }

    /// <summary>
    /// Stock mínimo del producto
    /// </summary>
    public int StockMinimo
    {
        get => _stockMinimo;
        set
        {
            if (value < 0)
                throw new Exception("El stock mínimo no puede ser negativo");

            _stockMinimo = value;
        }
    }

    /// <summary>
    /// Categoría del producto
    /// </summary>
    public CategoriaProducto Categoria { get; set; }

    /// <summary>
    /// Constructor para inicializar los datos
    /// </summary>
    public Producto(string id, string nombre, decimal precio, int stock, int stockMinimo, CategoriaProducto categoria)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Stock = stock;
        StockMinimo = stockMinimo;
        Categoria = categoria;
    }
}