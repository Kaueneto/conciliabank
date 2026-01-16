using System;
using System.Collections.Generic;
using System.Text;

namespace conciliaUAU
{
    public static class EnvLoader
    {
        public static void Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException(".env não encontrado");

            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                var parts = line.Split('=', 2);
                Environment.SetEnvironmentVariable(parts[0], parts[1]);
            }
        }
    }

}
