int sum = int.Parse(Console.ReadLine()); 
int[] nominals = Console.ReadLine()
    .Split()
    .Select(int.Parse)
    .ToArray();

nominals = nominals.OrderBy(nominalValue => nominalValue).Reverse().ToArray();  //за да ги взима от най-големия номинал първо

int count = 0; //брой монети

for (int i = 0; i < nominals.Length; i++)
{
    int times = sum / nominals[i];
    Console.WriteLine($"{nominals[i]} -> {times}");
    count += times;
    sum -= times * nominals[i];
}
Console.WriteLine(count);
