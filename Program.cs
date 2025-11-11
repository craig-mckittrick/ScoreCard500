//Two teams 'us' vs 'them'
string team1 = "us";
string team2 = "them";

//who gets the bid? 
Console.WriteLine($"Who won the bid, '{team1}' or '{team2}'?");
while (true)
{
    string? bid1 = Console.ReadLine()?.ToLower();

    if (bid1 == "us" || bid1 == "them")
    {
        Console.WriteLine();
        Console.WriteLine($"Team '{bid1}' received the bid.");
        break;
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine($"Please choose '{team1}' or '{team2}'.");
    }
}

//what is the suit?
string suit1 = "Spades";
string suit2 = "Clubs";
string suit3 = "Diamonds";
string suit4 = "Hearts";
string chosenSuit="";
int suitKey=0;

Console.WriteLine($"What is the suit, '{suit1}', '{suit2}', '{suit3}', or '{suit4}'?");
while (true)
{
    string? suit = Console.ReadLine()?.ToLower();

    if (suit == "spades" || suit == "clubs" || suit == "diamonds" || suit == "hearts")
    {
        chosenSuit = suit;
        switch (chosenSuit)
        {
            case "spades":
                suitKey = 0;
                break;
            case "clubs":
                suitKey = 1;
                break;
            case "diamonds":
                suitKey = 2;
                break;
            case "hearts":
                suitKey = 3;
                break;
        }
        Console.WriteLine();
        Console.WriteLine($"The chosen suit is '{suit}'.");
        break;
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine($"Please choose '{suit1}', '{suit2}', '{suit3}', or '{suit4}.");
    }
}

// how many of the suit?
//int[] bidNumber = { 6, 7, 8, 9, 10 };
int bidKey=0;
Console.WriteLine();
Console.WriteLine($"How many {chosenSuit} (6,7,8,9,10)?");

while (true)
{
    int? chosenBid = int.TryParse(Console.ReadLine(), out int chosenBidNumber) ? chosenBidNumber : null;

    if (chosenBid == 6 || chosenBid == 7 || chosenBid == 8 || chosenBid == 9 || chosenBid == 10)
    {
        switch (chosenBid)
        {
            case 6:
                bidKey = 0;
                break;
            case 7:
                bidKey = 1;
                break;
            case 8:
                bidKey = 2;
                break;
            case 9:
                bidKey = 3;
                break;
            case 10:
                bidKey = 4;
                break;                
        }
        Console.WriteLine();
        Console.WriteLine($"The suit and bid is '{chosenSuit} {chosenBidNumber}'.");
        break;
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine($"Please choose 6,7,8,9, or 10.");
    }

}

//scorecard 
int[,] scoreCard = new int[4, 5];
//spades
scoreCard[0, 0] = 40;
scoreCard[0, 1] = 140;
scoreCard[0, 2] = 240;
scoreCard[0, 3] = 340;
scoreCard[0, 4] = 440;
//clubs
scoreCard[1, 0] = 60;
scoreCard[1, 1] = 160;
scoreCard[1, 2] = 260;
scoreCard[1, 3] = 360;
scoreCard[1, 4] = 460;
//diamonds
scoreCard[2, 0] = 80;
scoreCard[2, 1] = 180;
scoreCard[2, 2] = 280;
scoreCard[2, 3] = 380;
scoreCard[2, 4] = 480;
//hearts
scoreCard[3, 0] = 100;
scoreCard[3, 1] = 200;
scoreCard[3, 2] = 300;
scoreCard[3, 3] = 400;
scoreCard[3, 4] = 500;

Console.WriteLine();
Console.WriteLine($"Possible winning score is {scoreCard[suitKey, bidKey]}");

Console.WriteLine();
Console.WriteLine("Press any key to exit.");
Console.ReadKey();