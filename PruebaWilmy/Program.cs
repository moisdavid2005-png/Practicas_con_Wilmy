using PruebaWilmy;
//clase
public class Wilmy
{
    public string nombre { get; set; }

    public Wilmy(string nombre)
    {
        this.nombre = nombre;
    }

    public string Hablar()

    {        return $"{this.nombre} esta hablando y es mayor que tu ";
        //return f"{wilmy} esta hablando"
    }

    

}
//flujo
public class Program
{
    static void Main(string[] args)
    {
        Wilmy wilmy = new Wilmy("el mello");

        Console.WriteLine(wilmy.Hablar());

    }
}