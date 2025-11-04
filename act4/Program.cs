using System;

public class StockEventArgs : EventArgs
{
    public string Producto { get; set; }
    public int Nivel { get; set; }
}

public class ControlStock
{
    public event EventHandler<StockEventArgs> StockBajo;

    public void VerificarStock(string producto, int nivel)
    {
        if (nivel < 10)
            StockBajo?.Invoke(this, new StockEventArgs { Producto = producto, Nivel = nivel });
    }
}

public class ServicioPedidoReposicion
{
    public void GenerarPedido(object sender, StockEventArgs e)
    {
        Console.WriteLine($"Pedido para {e.Producto}. Nivel actual: {e.Nivel}");
    }
}

public class ServicioAlertaStock
{
    public void EnviarAlerta(object sender, StockEventArgs e)
    {
        Console.WriteLine($"Stock bajo para {e.Producto} ({e.Nivel} unidades)");
    }
}

class Program
{
    static void Main()
    {
        var control = new ControlStock();
        var reposicion = new ServicioPedidoReposicion();
        var alerta = new ServicioAlertaStock();

        control.StockBajo += reposicion.GenerarPedido;
        control.StockBajo += alerta.EnviarAlerta;

        control.VerificarStock("producto", 5);
    }
}
