using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class ArrayProblemSolver : MonoBehaviour
{
    public InputField inputField;
    public Button solveButton;
    public Text resultText;
    public string solveText = "2n3 2 2n1 2 1n4 3 2n1 2 3 1";
    void Start()
    {
        solveButton.onClick.AddListener(Solve);
        inputField.text = inputField.placeholder.GetComponent<Text>().text;
    }
    private void splitPrint()
    {
        string input = inputField.text;
        string[] lines = input.Split('n');
        foreach (string line in lines) 
        { 
            Debug.Log(int.Parse(line));
        }

    }
    string Solve2(int ptr,int Q, string[] lines)
    {
        List<string> results = new List<string>();
        for (int _ = 0; _ < Q; _++)
        {
            if (ptr >= lines.Length)
            {
                results.Add("NO");
                continue;
            }

            // Разбиваем строку на числа, игнорируя лишние пробелы
            string[] NMK = lines[ptr].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (NMK.Length != 3)
            {
                results.Add("NO");
                ptr++;
                continue;
            }

            int N, M, K;
            if (!int.TryParse(NMK[0], out N) || !int.TryParse(NMK[1], out M) || !int.TryParse(NMK[2], out K))
            {
                results.Add("NO");
                ptr++;
                continue;
            }
            ptr++;

            if (ptr >= lines.Length)
            {
                results.Add("NO");
                continue;
            }

            string[] arrStr = lines[ptr].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (arrStr.Length != N)
            {
                results.Add("NO");
                ptr++;
                continue;
            }

            int[] arr = new int[N];
            bool parseError = false;
            for (int i = 0; i < N; i++)
            {
                if (!int.TryParse(arrStr[i], out arr[i]))
                {
                    parseError = true;
                    break;
                }
            }
            if (parseError)
            {
                results.Add("NO");
                ptr++;
                continue;
            }
            ptr++;

            // Основная логика проверки
            if (N < K)
            {
                results.Add("NO");
                continue;
            }

            Dictionary<int, int> freq = new Dictionary<int, int>();
            bool valid = true;
            foreach (int num in arr)
            {
                if (num < 1 || num > M)
                {
                    valid = false;
                }
                if (freq.ContainsKey(num))
                {
                    freq[num]++;
                }
                else
                {
                    freq[num] = 1;
                }
            }

            if (!valid)
            {
                results.Add("NO");
                continue;
            }

            int maxFreq = freq.Values.Max();
            if (maxFreq > K)
            {
                results.Add("NO");
                continue;
            }

            List<int>[] buckets = new List<int>[32];
            for (int i = 0; i < 32; i++)
            {
                buckets[i] = new List<int>();
            }

            bool possible = true;
            foreach (int num in arr)
            {
                bool placed = false;
                for (int i = 0; i < K; i++)
                {
                    if (!buckets[i].Contains(num))
                    {
                        buckets[i].Add(num);
                        placed = true;
                        break;
                    }
                }
                if (!placed)
                {
                    possible = false;
                    break;
                }
            }

            results.Add(possible ? "YES" : "NO");
        }

        //resultText.text = string.Join("\n", results);
        return string.Join("\n", results);
    }
    void Solve()
    {
        string input = inputField.placeholder.GetComponent<Text>().text;
        // Удаляем лишние пробелы и пустые строки
        string[] lines = input.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        int ptr = 0;
        if (ptr >= lines.Length)
        {
            resultText.text = "NO INPUT";
            return;
        }

        int Q;

        for (int i = 0; i < lines.Length; i++)
        {
            if (!int.TryParse(lines[ptr], out Q))
            {
                resultText.text = "INVALID Q (FIRST LINE)";
                //return;
            }
            ptr++;
            print(ptr);
            print(Solve2(ptr, Q, lines));
        }
    }
}