static string[] textWithoutSapace(string text)
{
	
	string newString = "";
	int count = 0;
	int saveIndex = 0;

	foreach (char s in text)
	{
		if (s == ' ')
		{
			count++;
		}
	}

	string[] newArr = new string[count + 1];

	for (int i = 0; i < newArr.Length; i++)
	{
		for (int j = saveIndex; j < text.Length; j++)
		{
			if (text[j] != ' ')
			{
				newString += text[j];
			}
			if (text[j] == ' ')
			{
				saveIndex = j + 1;
				break;

			}

		}
		
			newArr[i] = newString;
			newString = "";


	}

	return newArr;
}

string text = "salam necesen sagol";
string[] result = textWithoutSapace(text);

foreach (string i in result)
{
	Console.WriteLine(i);
}