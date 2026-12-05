const int CharMax = 65536;
const int TimeOut = 10000;
const int MaxLength = 30;
const int MinLength = 7;
Timer? timer;


void ShowMessage(string text)
{
    Console.WriteLine(text);
    return;
}


string ReadWord(int turn)
{
    string newWord;
    if (turn % 2 == 0)
    {
        timer.Change(TimeOut, TimeOut);
        Console.Write("Второй игрок, введите слово: ");
        newWord = Console.ReadLine();
        if (newWord.Length < MinLength || newWord.Length > CharMax)
        {
            Console.WriteLine("Слово не соответствует ограничениям");
            Environment.Exit(0);
        }
        return newWord;
         

    }
    else
    {
        timer.Change(TimeOut, TimeOut);
        Console.Write("Первый игрок, введите слово: ");
        newWord = Console.ReadLine();
        if (newWord.Length < MinLength || newWord.Length > MaxLength)
        {
            Console.WriteLine("Слово не соответствует ограничениям");
            Environment.Exit(0);
        }
        return newWord;


    }
}


void EndGame(object? state)                                       // Оканчивает игру              
{
    ShowMessage("Вы проиграли!");
    Environment.Exit(0);
    return;

}


bool CompareWord(string prevWord, string newWord)           // Проверяет, можно ли сделать новое слово из старого
{ 
    int[] count =  new int[CharMax]; 
    for (int i = 0; i < prevWord.Length; i++) {
        
        count[prevWord[i]]++;
    }

    for (int i = 0; i < newWord.Length; i++)
    {
        if (count[newWord[i]] == 0)
            return false;
        count[newWord[i]]--;
    }
    return true;
}


string PlayGame(string prevWord, int turn = 2)                    // Начинает игру
{
    string newWord;
    newWord = ReadWord(turn);
    
    if (!CompareWord(prevWord, newWord))
    {
        ShowMessage("Вы проиграли!");
        
        return "Вы проиграли!";
    }


    else
    { 
        return PlayGame(newWord, turn+1);
    }


}

TimerCallback timerCallback = new TimerCallback(EndGame);                
timer = new Timer(timerCallback,0,TimeOut,TimeOut);               // Таймер
string firstWord = ReadWord(1);
PlayGame(firstWord);

 
        