
do
{


    Console.WriteLine("==================");
    Console.WriteLine("Liquidacion Nomina");
    Console.WriteLine("==================");
    Console.WriteLine("Ingrese su nombre");
    string Nombre = Console.ReadLine();
    Console.WriteLine("Ingrese su Documento");
    string Documento = Console.ReadLine();
    Console.WriteLine("Ingrese su salario mensual:");
    double SM = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese cantidad de horas trabajadas:");
    int HT = int.Parse(Console.ReadLine());
    Console.WriteLine("Cantidad horas dominicales trabajadas:");
    double CHD = int.Parse(Console.ReadLine());
    Console.WriteLine("Cantidad horas festivas trabajadas:");
    int CHF = int.Parse(Console.ReadLine());
    Console.WriteLine("Cantidad horas nocturnas trabajadas:");
    int CHN = int.Parse(Console.ReadLine());
    double Devengado = 0;
    double RecargoDominical = 0;
    double RecargoFestivo = 0;
    double RecargoNocturno = 0;
    double ValorHora = SM / 200;
    double CantidadHorasExtras = 0;
    double TotalHorasExtras = 0;

    if (HT > 200)
    {
        CantidadHorasExtras = HT - 200;
        TotalHorasExtras = (ValorHora * 1.25 * CantidadHorasExtras);
    }
    RecargoDominical = ValorHora * CHD * 1.75;
    RecargoFestivo = ValorHora * CHF * 2;
    RecargoNocturno = ValorHora * CHN * 1.25;


    Console.WriteLine("LIQUIDACION NOMINA");
    Console.WriteLine("==========================================");
    Console.WriteLine($"Liquidacion: {Nombre} ");
    Console.WriteLine($"Documento: {Documento}");
    Console.WriteLine("fecha:" + DateTime.Today);
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine("DESCRIPCION  |      TOTAL HORAS        |      SUBTOTAL");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine($"Salario base:        {HT}                  {SM}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine($"Horas Extras:        {CantidadHorasExtras}                           {TotalHorasExtras}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine($"Horas Nocturnas:     {CHN}                            {RecargoNocturno}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine($"Horas Domini:        {CHD}                             {RecargoDominical}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine($"Horas Festivas:      {CHF}                              {RecargoFestivo}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");

    double DEVENGADO = SM + TotalHorasExtras + RecargoNocturno + RecargoDominical + RecargoFestivo;
    Console.WriteLine($"DEVENGADO: {DEVENGADO}");


    
















}
while (true);