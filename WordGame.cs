const int charmax = 65536;
const int timeout = 10000;
const int maxlength = 30;
const int minlength = 7;
Timer? _timer;
void EndGame(object? state)                                       // Оканчивает игру              
{
    Console.WriteLine("Вы проиграли!");
    Environment.Exit(0);
    return;

}


 bool CompareWord(string prevword, string newword)           // Проверяет, можно ли сделать новое слово из старого
 {
     int[] count =  new int[charmax];
     for (int i = 0; i < prevword.Length; i++)
     {
         count[prevword[i]]++;
     }

     for (int i = 0; i < newword.Length; i++)
     {
         if (count[newword[i]] == 0)
             return false;
         count[newword[i]]--;
     }
     return true;
 }

 string PlayGame(string prevword, int t = 2)                    // Начинает игру
 {
     string newword;
 
     if (t % 2 == 0)
     {
         _timer.Change(timeout, timeout);
         Console.Write("Второй игрок, введите слово: ");
         newword = Console.ReadLine();
         

     }
     else
     {
         _timer.Change(timeout, timeout);
         Console.Write("Первый игрок, введите слово: ");
         newword = Console.ReadLine();


     }

     if (!CompareWord(prevword, newword))
     {
        Console.WriteLine("Вы проиграли!");

         return "Вы проиграли!";
     }


     else
     { 
         return PlayGame(newword, t+1);
     }


 }

 TimerCallback OnTimeout = new TimerCallback(EndGame);                
 _timer = new Timer(OnTimeout,0,10000,10000);          // Таймер

 Console.Write("Первый игрок, введите слово: ");
 string word1 = Console.ReadLine();

 
 PlayGame(word1);

 
        