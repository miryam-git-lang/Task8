static string firstFourLetters(string text)
{
	string newString = "";
	int count = 0;

	foreach (char x in text)
	{
		if (x <= '@')
		{
			count++;
		}

	}

	for (int i = count + 2; i < text.Length; i++)
	{ 
		newString += text[i];
	}
	return newString;
}

string text = "test@code.edu.az";
Console.WriteLine(firstFourLetters(text));