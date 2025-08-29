// See https://aka.ms/new-console-template for more information
public class Coche
{
    public string Marca { get; set; }
    public int Velocidad { get; set; }
    // crear el constructor
    public Coche(string marca, int velocidad)
    {
        Marca = marca;
        Velocidad = velocidad;
    }
    // metodos
    public void Acelerar(int incremento)
    {
        Velocidad += incremento;
        Console.WriteLine($"Coche {Marca} acelera a: {Velocidad} km/h ");
    }

}

// clase principal

class Program
{

    static void Main(string[] args)
    {
        Coche coche1 = new Coche("Toyota", 30);
        coche1.Acelerar(20);

        Coche coche2 = new Coche("Ford", 40);
        coche2.Acelerar(40);

        Coche1 cochenuevo = new Coche1();
        cochenuevo.Acelerar(30);

    }
}

// Encapsulamiento
public class Coche1
{
    private int _velocidad;
    public int Velocidad
    {
        get { return _velocidad; }
        set
        {
            if (value >= 0)
                _velocidad = value;
            else
                Console.WriteLine("Velocidad no puede ser negativo");
        }
    }
    public void Acelerar(int incremento)
    {
        Velocidad += incremento;
        Console.WriteLine($"La velocidad es: {Velocidad} ");
    }
}
