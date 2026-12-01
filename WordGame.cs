
Timer? timer;
void EndGame(object? state)                                       // Оканчивает игру              
{
    Console.WriteLine("Вы проиграли!");
    Environment.Exit(0);
    return;

}


 Boolean CompareWord(String prev_word, String new_word)           // Проверяет, можно ли сделать новое слово из старого
 {
     int[] count =  new int[65536];
     for (int i = 0; i < prev_word.Length; i++)
     {
         count[prev_word[i]]++;
     }

     for (int i = 0; i < new_word.Length; i++)
     {
         if (count[new_word[i]] == 0)
             return false;
         count[new_word[i]]--;
     }
     return true;
 }

 String StartGame(string prev_word, int t = 2)                    // Начинает игру
 {
     string new_word;
 
     if (t % 2 == 0)
     {
         timer.Change(10000, 10000);
         Console.Write("Второй игрок, введите слово: ");
         new_word = Console.ReadLine();
         

     }
     else
     {
         timer.Change(10000, 10000);
         Console.Write("Первый игрок, введите слово: ");
         new_word = Console.ReadLine();


     }

     if (!CompareWord(prev_word, new_word))
     {
        Console.WriteLine("Вы проиграли!");

         return "Вы проиграли!";
     }


     else
     { 
         return StartGame(new_word, t+1);
     }


 }

 TimerCallback end = new TimerCallback(EndGame);                
 timer = new Timer(end,0,10000,10000);          // Таймер

 Console.Write("Первый игрок, введите слово: ");
 string word1 = Console.ReadLine();

 
 StartGame(word1);

 
        