using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ORM_DOTNET_GR03.Utils
{
    /// <summary>
    /// Utilidades de seguridad para el login: hash SHA-256 de claves y generacion de tokens.
    /// </summary>
    public static class SeguridadUtil
    {
        private static readonly Regex FORMATO_SHA256 = new Regex("^[a-fA-F0-9]{64}$");

        public static string Sha256(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return AHexadecimal(hash);
            }
        }

        public static bool EsSha256(string texto)
        {
            return texto != null && FORMATO_SHA256.IsMatch(texto);
        }

        /// <summary>Compara dos hash sin cortar en el primer caracter distinto (tiempo constante).</summary>
        public static bool MismoHash(string a, string b)
        {
            if (a == null || b == null)
            {
                return false;
            }
            byte[] x = Encoding.UTF8.GetBytes(a.ToLowerInvariant());
            byte[] y = Encoding.UTF8.GetBytes(b.ToLowerInvariant());
            int diferencia = x.Length ^ y.Length;
            for (int i = 0; i < x.Length && i < y.Length; i++)
            {
                diferencia |= x[i] ^ y[i];
            }
            return diferencia == 0;
        }

        /// <summary>32 bytes aleatorios en hexadecimal (64 caracteres) para los enlaces de recuperacion.</summary>
        public static string GenerarToken()
        {
            byte[] bytes = new byte[32];
            using (RandomNumberGenerator aleatorio = RandomNumberGenerator.Create())
            {
                aleatorio.GetBytes(bytes);
            }
            return AHexadecimal(bytes);
        }

        private static string AHexadecimal(byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}
