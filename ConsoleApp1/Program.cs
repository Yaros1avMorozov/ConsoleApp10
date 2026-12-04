namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {int totalExercises = 8;

for (int number = totalExercises; number >= 1; number--) {
    Console.WriteLine($"Упражнение {number}");
}

Console.WriteLine("Домашнее задание готово");



         for (int room = 5; room <= 50; room += 5) {
    Console.WriteLine($"Кабинет {room}");
}



         int totalWeeks = 3;

for (int week = 1; week <= totalWeeks; week++) {
    for (int day = 1; day <= 5; day++) {
        Console.WriteLine($"Неделя {week}, день {day}");
    }
    Console.WriteLine("^_^");
}



         int skippedTickets = 0;

for (int ticket = 1; ticket <= 30; ticket++) {
    if (ticket == 4 || ticket == 12 || ticket == 19) {
        skippedTickets++;
        continue; // билет уже вытянут
    }

    Console.WriteLine($"Первый доступный билет: {ticket}. Пропущено билетов: {skippedTickets}");
    break;
}





         int n = 15;
for (int i = 1; i <= n; i += 2) {
    Console.WriteLine(i);
}




         for (int i = 1; i <= 9; i++) {
    for (int j = 1; j <= 9; j++) {
        Console.WriteLine($"{i} * {j} = {i * j}");
    }
    Console.WriteLine();
}


            
        }
    }
}
