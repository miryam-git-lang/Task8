//Пусть будет массив типа `int`, внутри которого есть положительные и отрицательные числа.
//Напишите такой метод, который принимает этот массив как параметр (обязательное условие — массив должен быть заранее обьявлен),
//затем преобразует находящиеся в нём отрицательные числа в положительные и возвращает этот массив обратно.

static int[] makePositiveArray(int[] arr)
{
	int[] positiveArray = new int[arr.Length];
	for (int i = 0; i < arr.Length; i++)
	{
		if (arr[i] < 0)
		{
			positiveArray[i] = arr[i] * -1;
		}
		else
		{
			positiveArray[i] = arr[i];
		}
	}
	return positiveArray;
}

int[] array = { -1, -2, 4, -5 };

foreach (int i in makePositiveArray(array))
{
	Console.WriteLine(i);
}
