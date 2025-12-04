using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;

namespace Utility
{
    public interface IGeneral
    {
        public byte ValidateByte(object posibleNumero);
        public short ValidateShort(object posibleNumero);
        public int ValidateInt(object posibleNumero);
        public Int64 ValidateInt64(object posibleNumero);
        public decimal ValidateDecimal(object? posibleNumero);
        public float ValidateFloat(object posibleNumero);
        public bool ValidateBool(object posibleBool);
        public bool ValidateEmail(string? email);

    }
    public class General : IGeneral
    {
        public byte ValidateByte(object posibleNumero)
        {
            byte numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (byte.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public short ValidateShort(object posibleNumero)
        {
            short numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (short.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public int ValidateInt(object posibleNumero)
        {
            int numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (int.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public Int64 ValidateInt64(object posibleNumero)
        {
            Int64 numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (Int64.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public decimal ValidateDecimal(object? posibleNumero)
        {
            decimal numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (decimal.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public float ValidateFloat(object posibleNumero)
        {
            float numero = 0;
            if (posibleNumero != null)
            {
                string? auxiliar = Convert.ToString(posibleNumero);
                if (float.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public bool ValidateBool(object posibleBool)
        {
            bool numero = false;
            if (posibleBool != null)
            {
                string? auxiliar = Convert.ToString(posibleBool);
                if (bool.TryParse(auxiliar, out numero))
                {
                    return numero;
                }
            }
            return numero;
        }
        public bool ValidateEmail(string? email)
        {
            if (!(string.IsNullOrEmpty(email) || string.IsNullOrWhiteSpace(email)))
            {
                if (email.Length > 0)
                {
                    string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                    return Regex.IsMatch(email, pattern);
                }
            }
            return false;
        }
    }

}

