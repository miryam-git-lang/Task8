using System.Security.Cryptography;

static string removeSameLetter(string text)
{
	string firstLetter = "";

	foreach (char letter in text)
	{
		firstLetter += letter;
		break;
	}

	for (int i = 0; i < text.Length; i++)
	{
		bool find = false;

		for (int j = 0; j < firstLetter.Length; j++)
		{
			if (text[i] == firstLetter[j])
			{

				find = true;
				break;
			
			}
			
		}

		if (find == false)
		{
			firstLetter += text[i];
		}
		
	}

	return firstLetter;
}

string text = "aabbee";
Console.WriteLine(removeSameLetter(text));
