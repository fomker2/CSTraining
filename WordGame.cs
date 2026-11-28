Timer? timer;
void EndGame(object? state)
{
    Console.WriteLine("Вы проиграли!");
    Environment.Exit(0);
    return;

}


 Boolean CompareWord(String prev_word, String new_word)
 {
     char[] c = prev_word.ToArray();
     Array.Sort(c);
     prev_word = new string(c);

     c = new_word.ToArray();
     Array.Sort(c);
     new_word = new string(c);
     
     return prev_word.Contains(new_word);
 }

 String StartGame(string prev_word, int t = 2)
 {
     string new_word;
 
     if (t % 2 == 0)
     {
         timer.Change(5000, 5000);
         Console.Write("Второй игрок, введите слово: ");
         new_word = Console.ReadLine();
         

     }
     else
     {
         timer.Change(5000, 5000);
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
 timer = new Timer(end,0,5000,5000);
 Console.Write("Первый игрок, введите слово: ");
 string word1 = Console.ReadLine();

 
 StartGame(word1);

 
        