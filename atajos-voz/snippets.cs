// Atajos de voz para Handy.
// Handy invoca este exe con el texto dictado como argumento; el programa
// aplica los reemplazos de snippets.txt y pega el resultado (Ctrl+V) en la
// ventana activa. Con --test escribe el resultado en test-output.txt en vez
// de pegarlo.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

static class Program
{
    // Minúsculas y sin tildes; map[i] = índice en el texto original.
    static string Normalize(string input, List<int> map)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < input.Length; i++)
        {
            string d = input[i].ToString().Normalize(NormalizationForm.FormD);
            for (int j = 0; j < d.Length; j++)
            {
                char ch = d[j];
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(char.ToLowerInvariant(ch));
                if (map != null) map.Add(i);
            }
        }
        return sb.ToString();
    }

    // snippets.txt: "frase dicha => texto a pegar", una por línea, # comenta.
    static List<string[]> LoadRules(string path)
    {
        List<string[]> rules = new List<string[]>();
        if (!File.Exists(path)) return rules;
        foreach (string raw in File.ReadAllLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            int sep = line.IndexOf("=>", StringComparison.Ordinal);
            if (sep <= 0) continue;
            string phrase = line.Substring(0, sep).Trim();
            string replacement = line.Substring(sep + 2).Trim();
            if (phrase.Length > 0) rules.Add(new string[] { phrase, replacement });
        }
        return rules;
    }

    const string TrailingPunct = ".,;:!?…";

    static string Apply(string text, List<string[]> rules)
    {
        foreach (string[] rule in rules)
        {
            string normPhrase = Normalize(rule[0], null);
            if (normPhrase.Length == 0) continue;
            int minOrig = 0;
            while (true)
            {
                List<int> map = new List<int>();
                string norm = Normalize(text, map);
                int from = 0;
                while (from < map.Count && map[from] < minOrig) from++;
                if (from >= norm.Length) break;
                int idx = norm.IndexOf(normPhrase, from, StringComparison.Ordinal);
                if (idx < 0) break;
                int startOrig = map[idx];
                int endOrig = map[idx + normPhrase.Length - 1];
                // La puntuación pegada a la frase ("...permisos.") se descarta
                // para que el snippet quede limpio (útil para comandos).
                int after = endOrig + 1;
                while (after < text.Length && TrailingPunct.IndexOf(text[after]) >= 0) after++;
                text = text.Substring(0, startOrig) + rule[1] + text.Substring(after);
                minOrig = startOrig + rule[1].Length;
            }
        }
        return text;
    }

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            List<string[]> rules = LoadRules(Path.Combine(exeDir, "snippets.txt"));

            bool test = args.Length > 0 && args[0] == "--test";
            List<string> parts = new List<string>();
            for (int i = test ? 1 : 0; i < args.Length; i++) parts.Add(args[i]);
            string text = string.Join(" ", parts.ToArray());

            string result = Apply(text, rules);

            if (test)
            {
                File.WriteAllText(Path.Combine(exeDir, "test-output.txt"), result, new UTF8Encoding(false));
                return 0;
            }

            if (result.Length == 0) return 0;

            string prev = null;
            try { if (Clipboard.ContainsText()) prev = Clipboard.GetText(); }
            catch (Exception) { }

            Clipboard.SetDataObject(result, true, 10, 50);
            SendKeys.SendWait("^v");
            Thread.Sleep(250);

            if (prev != null)
            {
                try { Clipboard.SetDataObject(prev, true, 10, 50); }
                catch (Exception) { }
            }
            return 0;
        }
        catch (Exception ex)
        {
            try { Console.Error.WriteLine(ex.ToString()); } catch (Exception) { }
            return 1;
        }
    }
}
