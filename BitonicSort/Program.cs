
Console.WriteLine("Iniciando organização bitônica");

//static void GenerateRandomNumbers()
//{
//    Random rng = new Random();
//    int[] dataArr = new int[8];

//    for (int i = 0; i < dataArr.Length; i++)
//        dataArr[i] = rng.Next(1, 50);

//    Console.WriteLine("Valores inicias da ordenação: " + string.Join(", ", dataArr));
//}

static void CompareAndSwap(int[] arr, int i, int j, bool ascending)
{
    int temp;
    bool wrongOrder;

    if (ascending)
    {
        wrongOrder = arr[i] > arr[j];
    }
    else
    {
        wrongOrder = arr[i] < arr[j];
    }

    if (wrongOrder)
    {
        temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }
}

static void BitonicMerge(int[] arr, int low, int count, bool ascending)
{
    if (count > 1)
    {
        int k = count / 2;

        for (int i = low; i < low + k; i++)
            CompareAndSwap(arr, i, i + k, ascending);

        BitonicMerge(arr, low, k, ascending);
        BitonicMerge(arr, low + k, k, ascending);
    }
}

static void BitonicSortRecursive(int[] arr, int low, int count, bool ascending)
{
    if (count >1)
    {
        int k = count / 2;

        BitonicSortRecursive(arr, low, k, ascending: true);
        BitonicSortRecursive(arr, low + k, k, ascending: false);

        BitonicMerge(arr, low, count, ascending);
    }
}

static void Sort(int[] arr)
{
    BitonicSortRecursive(arr, low: 0, count: arr.Length, ascending: true);
}

static void Main()
{
    Random rng = new Random();

    int[] data = new int[8];

    for (int i = 0; i < data.Length; i++)
        data[i] = rng.Next(1, 50);

    Console.WriteLine("Posição Original: " + string.Join(", ", data));
    Sort(data);
    Console.WriteLine("Posição Ordenada: " + string.Join(", ", data));
}

Main();



