string[] usernames =
[
  "Asta", "Kirito", "Goku", "Faker", "Jonas", "Rimuru", "TenZ", "Isagi", "Chihiro", "Johnny"
];
int[] scores =
{
  9998, 9997, 8761, 8131, 7131, 7001, 6081, 4025, 603, 199
};
Console.WriteLine("Welcome to the scoreboard");
Console.Write("\n");
Console.WriteLine($"{"Username",-16} {"Score",4}");
for (int i = 0; i < usernames.Length; i++)
{
  Console.WriteLine($"{usernames[i],-16} {scores[i],4}");
}
string input = "";
while (input.ToUpper() != "X")
{
  Console.WriteLine("Press [N] to enter a New Score or [X] to Exit");
  input = Console.ReadLine()!;

  if (input.ToUpper() == "N")
  {
    string newUser = "";

    while (newUser.Length < 1 || newUser.Length > 16)
    {
      Console.Write("Enter the username (1-16 characters): ");
      newUser = Console.ReadLine()!;

      if (newUser.Length < 1 || newUser.Length > 16)
      {
        Console.WriteLine("Invalid username! Must be between 1 and 16 characters.");
      }
    }

    int newScore = -1;

    while (newScore < 0 || newScore > 9999)
    {
      Console.Write("Enter the score (0-9999): ");

      if (int.TryParse(Console.ReadLine(), out newScore))
      {
        if (newScore < 0 || newScore > 9999)
        {
          Console.WriteLine("Invalid score! Must be between 0 and 9999.");
        }
      }
      else
      {
        Console.WriteLine("Invalid input! Please enter a whole number.");
        newScore = -1;
      }
    }

    Array.Resize(ref usernames, usernames.Length + 1);
    Array.Resize(ref scores, scores.Length + 1);

    int position = 0;

    while (position < scores.Length - 1 && scores[position] >= newScore)
    {
      position++;
    }

    for (int i = scores.Length - 1; i > position; i--)
    {
      scores[i] = scores[i - 1];
      usernames[i] = usernames[i - 1];
    }

    scores[position] = newScore;
    usernames[position] = newUser;

    if (scores.Length > 10)
    {
      Array.Resize(ref scores, 10);
      Array.Resize(ref usernames, 10);
    }

    Console.WriteLine("\nUpdated scoreboard:");
    for (int i = 0; i < usernames.Length; i++)
    {
      Console.WriteLine($"{usernames[i],-16} {scores[i],4}");
    }
  }
}

Console.WriteLine("Thanks for using my scoreboard");