Console.Write("Enter the total number of chocolate eggs:");
int totalEggs = Convert.ToInt32(Console.ReadLine());
int eggsPerSister = totalEggs / 4;
int leftoverEggs = totalEggs % 4;

Console.WriteLine($"Eggs per sister: {eggsPerSister}"); 
Console.WriteLine($"Eggs for the duckbear: {leftoverEggs}");

//Yumurtaların sayı 1,2, 3, 6, 7, 11 olanda duckbear-a düşən yumurta payı çox olur 


