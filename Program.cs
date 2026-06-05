// See https://aka.ms/new-console-template for more information
//Conversor de temperaturas feito por Isabella Diniz Pin 1°ano A
//Celcius para Farenheit.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("🌡️❄️Conversor de temperaturas🌡️❄️");
Console.WriteLine("Digite a temperatura em C° para conversão para Farenheit");
float.TryParse(Console.ReadLine(), out float cel);
float resultado = (cel * 9 / 5 + //32);
Console.WriteLine($"A temperatura de C°{cel} é igual a F°{resultado:F2}");
//Celcius para Kelvin.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("###########################################################");
Console.WriteLine("Digite a temperatura em C° para conversão para Kelvin");
float.TryParse(Console.ReadLine(), out float cel2);
float result2 = (cel2 + 273.15f);
Console.WriteLine($"A temperatura de C°{cel2} é igual a K°{result2:F2}");
//Farenheit para Celcius
Console.WriteLine("##########################################################");
Console.WriteLine("Digite a temperatura em F° para conversão para Celcius");
float.TryParse(Console.ReadLine(), out float far);
float result3 = (far - 32);
float result3A = (result3 * 5 / 9);
Console.WriteLine($"A temperatura de F°{far} é igual a C°{result3A:F2}");
// Farenheit para Kelvin.
Console.WriteLine("##########################################################");
Console.WriteLine("Digite a temperatura em F° para conversão para Kelvin");
float.TryParse(Console.ReadLine(), out float far2);
float result4 = (far2 - 32);
float result4b = (result4 * 5 / 9 + 273.15f);
Console.WriteLine($"A temperatura de F°{far2} é igual a K°{result4b:F2}");
// Kelvin para Farenheit.
Console.WriteLine("##########################################################");
Console.WriteLine("Digite a temperatura em K° para conversão para Farenheit");
float.TryParse(Console.ReadLine(), out float kel);
float result5 = (kel - 273.15f);
float result5b = (result5 * 9/5 + 32);
Console.WriteLine($"A temperatura de K°{kel} é igual a F°{result5b:F2}");
//Kelvin para Celcius.
Console.WriteLine("#########################################################");
Console.WriteLine("Digite a temperatura em K° para conversão para Celcius");
float.TryParse(Console.ReadLine(), out float kel2);
float result6 = (kel2 - 273.15f);
Console.WriteLine($"A temperatura de K°{kel2} é igual a C°{result6:F2}");
Console.WriteLine("❄️Obrigado por usar o conversor de temperatura!❄️");

