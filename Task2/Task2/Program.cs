
//Пусть будет метод с названием `Repeat`, который принимает два параметра: один — `word`, другой — `count`, то есть в таком виде `Repeat(string word, int count)`. Этот метод должен выводить переданное слово подряд столько раз, сколько указано в `count`, и возвращать результат.
//  Пример:
//  `Repeat("Ha!")` - `Ha!`
//  `Repeat("Ha!", 2)` - `Ha!Ha!`
//  `Repeat("Ha!", 3)` - `Ha!Ha!Ha!`

using System.Text;

static void repeat(string text, int count)
{
	int localCount = 0;
	string newString = "";


	while (localCount != count)
	{

		newString += text;

		localCount++;

	}

	Console.WriteLine(newString + "," + ' ' + count);

}

string text = "Ha!";
int count = 4;	

repeat(text, count);