static string[] nameArr(string[] arr)
{
	int count = 0;
	string newString = "";
	
	string [] newArr = new string[arr.Length];

	for (int i = 0; i < arr.Length; i++)
	{
		for (int j = 0; j < arr[i].Length; j++)
		{


			if (arr[i][j] != ' ')
			{
				newString += arr[i][j];
				
			}
			else if (arr[i][j] == ' ')
			{
				break;
			}
				
		}

		newArr[i] = newString;
		newString = "";
	}

	return newArr;
}

	


string[] fullName = { "Miriam Abdullazade", "Emin Abdullayev"};
string[] result = nameArr(fullName);

foreach (string i in result)
{
	Console.WriteLine(i);
}