using System;
using System.Collections.Generic;
using System.Text;

namespace BotEnel.Config
{
    public static class EnvironmentConfig
    {
        public static string Login =>
            Environment.GetEnvironmentVariable("ENEL_LOGIN")
            ?? throw new Exception("Variável ENEL_LOGIN não definida");

        public static string Password =>
            Environment.GetEnvironmentVariable("ENEL_PASSWORD")
            ?? throw new Exception("Variável ENEL_PASSWORD não definida");
    }
}
