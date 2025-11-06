using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    class HuffmanNode : IComparable<HuffmanNode>
    {
        public char Character { get; set; }
        public int Frequency { get; set; }
        public HuffmanNode Left { get; set; }
        public HuffmanNode Right { get; set; }
        public bool IsLeaf => Left == null && Right == null;

        public int CompareTo(HuffmanNode other) => Frequency.CompareTo(other.Frequency);
    }

    static void Main()
    {
        Console.WriteLine("Введите строку для кодирования:");
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Строка не может быть пустой!");
            return;
        }

        // 1. Составление списка символов алфавита в порядке убывания вероятностей
        var frequencies = CalculateFrequencies(input);
        Console.WriteLine("\n1. Частоты символов (по убыванию):");
        foreach (var f in frequencies.OrderByDescending(x => x.Value))
        {
            Console.WriteLine($"'{f.Key}': {f.Value}");
        }

        // 2-3. Построение дерева Хаффмана
        HuffmanNode root = BuildHuffmanTree(frequencies);

        // 4-5. Построение кодов (1 - левое ребро, 0 - правое ребро)
        var codes = BuildHuffmanCodes(root);

        Console.WriteLine("\n4-5. Таблица кодов Хаффмана:");
        foreach (var code in codes.OrderBy(x => x.Value.Length))
        {
            Console.WriteLine($"'{code.Key}': {code.Value}");
        }

        // 6-7. Кодирование строки
        string encoded = EncodeString(input, codes);
        Console.WriteLine($"\n6-7. Закодированная строка:\n{encoded}");

        // 8. Декодирование
        string decoded = DecodeString(encoded, root);
        Console.WriteLine($"\n8. Раскодированная строка: {decoded}");
        Console.WriteLine($"Совпадает с исходной: {input == decoded}");
    }

    // 1. Подсчет частот символов
    static Dictionary<char, int> CalculateFrequencies(string input)
    {
        var frequencies = new Dictionary<char, int>();
        foreach (char c in input)
        {
            frequencies[c] = frequencies.ContainsKey(c) ? frequencies[c] + 1 : 1;
        }
        return frequencies;
    }

    // 2-3. Построение дерева Хаффмана
    static HuffmanNode BuildHuffmanTree(Dictionary<char, int> frequencies)
    {
        // Создаем список узлов (листьев) - исходные символы
        var nodes = new List<HuffmanNode>();
        foreach (var kvp in frequencies)
        {
            nodes.Add(new HuffmanNode
            {
                Character = kvp.Key,
                Frequency = kvp.Value
            });
        }

        Console.WriteLine("\n2-3. Построение дерева Хаффмана:");
        int step = 1;

        // Пока не останется один узел (корень дерева)
        while (nodes.Count > 1)
        {
            // Сортируем по возрастанию частот (наименьшие первые)
            nodes.Sort();

            // Берем два узла с наименьшими частотами
            var left = nodes[0];
            var right = nodes[1];

            Console.WriteLine($"Шаг {step}: объединяем '{GetNodeChars(left)}'({left.Frequency}) + '{GetNodeChars(right)}'({right.Frequency}) = {left.Frequency + right.Frequency}");

            // Создаем вспомогательный узел
            var parent = new HuffmanNode
            {
                Frequency = left.Frequency + right.Frequency,
                Left = left,
                Right = right
            };

            // Удаляем два выбранных узла и добавляем вспомогательный
            nodes.RemoveAt(0);
            nodes.RemoveAt(0);
            nodes.Add(parent);

            step++;
        }

        Console.WriteLine($"Дерево построено! Корень: {nodes[0].Frequency}");
        return nodes[0];
    }

    // Вспомогательный метод для отображения символов в узле
    static string GetNodeChars(HuffmanNode node)
    {
        if (node.IsLeaf) return node.Character.ToString();

        var chars = new List<char>();
        CollectLeafChars(node, chars);
        return new string(chars.ToArray());
    }

    static void CollectLeafChars(HuffmanNode node, List<char> chars)
    {
        if (node == null) return;
        if (node.IsLeaf)
        {
            chars.Add(node.Character);
            return;
        }
        CollectLeafChars(node.Left, chars);
        CollectLeafChars(node.Right, chars);
    }

    // 4-5. Построение кодов обходом дерева
    static Dictionary<char, string> BuildHuffmanCodes(HuffmanNode root)
    {
        var codes = new Dictionary<char, string>();
        BuildCodesRecursive(root, "", codes);
        return codes;
    }

    static void BuildCodesRecursive(HuffmanNode node, string currentCode, Dictionary<char, string> codes)
    {
        if (node == null) return;

        // 4. Приписываем биты: 1 - левое ребро, 0 - правое ребро
        if (node.IsLeaf)
        {
            codes[node.Character] = currentCode;
            return;
        }

        // 5. Рекурсивно строим коды для левого и правого поддеревьев
        BuildCodesRecursive(node.Left, currentCode + "1", codes);  // Левое ребро = 1
        BuildCodesRecursive(node.Right, currentCode + "0", codes); // Правое ребро = 0
    }

    // 6-7. Кодирование строки
    static string EncodeString(string input, Dictionary<char, string> codes)
    {
        var result = new StringBuilder();
        foreach (char c in input)
        {
            result.Append(codes[c]);
        }
        return result.ToString();
    }

    // 8. Декодирование
    static string DecodeString(string encoded, HuffmanNode root)
    {
        var result = new StringBuilder();
        var currentNode = root;

        foreach (char bit in encoded)
        {
            // Двигаемся по дереву согласно битам
            if (bit == '1') // 1 - левое ребро
                currentNode = currentNode.Left;
            else // 0 - правое ребро
                currentNode = currentNode.Right;

            // Если достигли листа - добавляем символ и возвращаемся к корню
            if (currentNode.IsLeaf)
            {
                result.Append(currentNode.Character);
                currentNode = root;
            }
        }

        return result.ToString();
    }
}