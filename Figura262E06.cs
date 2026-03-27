public class Figura262E06 
{
    public static double Perimetro(double Smayor, double Smenor) 
    {
         return 3.14*(Smayor+Smenor);
    }

    public static double Area(double Smayor, double Smenor) 
    {
         return 3.14*(Smayor*Smenor);
    }

    public static double Volumen(double Smayor, double Smenor, double Sradio) 
    { 
        return 4/3*3.14*(Smayor*Smenor*Sradio); 
    }
}