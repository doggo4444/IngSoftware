// Archivo: ./src/ConsoleApp2XXE00/Program.cs

// 1. Declaración de variables
double lado = 5;
double altura = 10; 

// 2. Consumo de la Librería de Clases
double perimetro = Figura262E06.Perimetro(lado);
double area = Figura262E06.Area(lado);

// NUEVO: Consumo de la función Volumen inyectando el resultado de Area
double volumen = Figura262E06.Volumen(area, altura);

// 3. Salidas en Consola
Console.WriteLine($"El perímetro de la base de un Prisma Cuadrangular de {lado}cm por lado es {perimetro}cm");
Console.WriteLine($"El área de la base de un Prisma Cuadrangular de {lado}cm por lado es {area}cm2");

// NUEVO: Impresión del volumen
Console.WriteLine($"El volumen de un Prisma Cuadrangular con un área de la base de {area}cm2 y {altura}cm de altura es {volumen}cm3");