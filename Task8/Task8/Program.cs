static string firstUp (string text)
{
	string newText = "";

	char upperLetter = text[0];
	char upper = char.ToUpper(upperLetter);
	newText += upper;


	for (int i = 1; i < text.Length; i++)
	{

		char lowerText = text[i];
		char lower = char.ToLower(lowerText);
		newText += lower;
	}

	return newText;
}

string text = "saLAm nEceSen";
Console.WriteLine (firstUp(text));
