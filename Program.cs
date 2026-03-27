double Smayor = 10;
double Smenor = 5; 
double Sradio = 3;

double perimetro = Figura262E06.Perimetro(Smayor,Smenor);
double area = Figura262E06.Area(Smayor, Smenor);
double volumen = Figura262E06.Volumen(Smayor, Smenor, Sradio);


Console.WriteLine($"El perímetro de una elipse con semieje mayor {Smayor}cm y semieje menor {Smenor}cm es {perimetro}cm");
Console.WriteLine($"El área de una elipse con semieje mayor {Smayor}cm y semieje menor {Smenor}cm es {area}cm2");
Console.WriteLine($"El volumen de una elipse con semieje mayor {Smayor}cm, semieje menor {Smenor}cm y radio {Sradio}cm es {volumen}cm3");