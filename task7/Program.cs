

// Выводит на экран наибольшее число из списка.
Console.WriteLine("=====Task7 1=====");
List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};

int ma = -9999999;
for(int i=0; i<list.Count(); i++)
{
    ma = Math.Max(ma, list[i]);
}

Console.WriteLine($"In this list the greatest number is {ma}");

//Удалите все повторяющиеся элементы из списка.
Console.WriteLine("=====Task7 2=====");
List<int> list1 = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
Console.WriteLine("The given numbers in list");
foreach (var item in list1)
{
    Console.Write($"{item} ");
}
List<int> ints = new List<int>();
int len = list1.Count();

for (int i = 0; i < len; i++)
{
    int c = 0;
    for (int j = 0; j < len; j++)
    {
        if (list1[i] == list1[j])
        {
            c++;
        }
    }
    if (c == 1)
    {
        ints.Add(list1[i]);
    }
}
Console.WriteLine("");
Console.WriteLine("The elements that does not have duplicate");
foreach (var item in ints)
{
    Console.Write($"{item} ");
}
Console.WriteLine("");

//Отсортируйте его в порядке возрастанию.
Console.WriteLine("======Task7 3=====");
List<int> list2 = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
list2.Sort();
Console.WriteLine("After doing sort the list");
foreach (var item in list2)
{
    Console.Write($"{item} ");
}
Console.WriteLine("");
//Замените все отрицательные числа на 0.
Console.WriteLine("======Task7 4=====");
List<int> list3 = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
for (int i = 0; i < len; i++)
{
    if (list3[i] < 0)
    {
        list3[i] = list3[i]*(-1);
    }
}
Console.WriteLine("After making negative number positive");
foreach (var item in list3)
{
    Console.Write($"{item} ");
}