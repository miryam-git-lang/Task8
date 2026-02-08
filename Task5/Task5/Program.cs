static string firstFourLetters(string text)
{
	string newString = "";

	for(int i = 0; i < 4;  i++)
	{
		newString += text[i];
	}
	return newString;
}

string text = "Necesen";
Console.WriteLine(firstFourLetters(text));