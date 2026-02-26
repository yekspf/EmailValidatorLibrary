using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace EmailValidatorLibrary
{
    public class EmailValidator
    {
        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

           
            email = email.ToLowerInvariant();

            int atCount = email.Count(c => c == '@');
            if (atCount != 1)
                return false;

            string[] parts = email.Split('@');
            string localPart = parts[0];
            string domainPart = parts[1];


            if (!ValidateLocalPart(localPart))
                return false;

            if (!ValidateDomainPart(domainPart))
                return false;

            return true;
        }
        private static bool ValidateLocalPart(string localPart)
        {
   
            if (localPart.Length < 1 || localPart.Length > 64)
                return false;

            if (localPart.StartsWith(".") || localPart.EndsWith("."))
                return false;

            if (localPart.Contains(".."))
                return false;

            string allowedPattern = @"^[a-z0-9!#$%&'*+\-/=?^_{|}~.]+$";
            if (!Regex.IsMatch(localPart, allowedPattern))
                return false;

            return true;
        }
        private static bool ValidateDomainPart(string domainPart)
        {

            if (domainPart.Length < 1 || domainPart.Length > 255)
                return false;

            string[] labels = domainPart.Split('.');

            if (labels.Length < 2 || labels.Any(string.IsNullOrEmpty))
                return false;

            foreach (string label in labels)
            {
                if (!ValidateLabel(label))
                    return false;
            }

            string tld = labels[labels.Length - 1];
            if (tld.Length < 2 || !Regex.IsMatch(tld, @"^[a-z]+$"))
                return false;

            return true;
        }
        private static bool ValidateLabel(string label)
        {

            if (label.Length < 1 || label.Length > 63)
                return false;

            if (!char.IsLetterOrDigit(label[0]) || !char.IsLetterOrDigit(label[label.Length - 1]))
                return false;

            if (!Regex.IsMatch(label, @"^[a-z0-9-]+$"))
                return false;

            if (label.Contains("--"))
                return false;

            return true;
        }
        public static (bool IsValid, string ErrorMessage) ValidateEmailWithDetails(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email не может быть пустым");

            email = email.ToLowerInvariant();

            int atCount = email.Count(c => c == '@');
            if (atCount != 1)
                return (false, "Email должен содержать ровно один символ @");

            string[] parts = email.Split('@');
            string localPart = parts[0];
            string domainPart = parts[1];

            var localResult = ValidateLocalPartWithDetails(localPart);
            if (!localResult.IsValid)
                return localResult;


            var domainResult = ValidateDomainPartWithDetails(domainPart);
            if (!domainResult.IsValid)
                return domainResult;

            return (true, "Email корректен");
        }
        private static (bool IsValid, string ErrorMessage) ValidateLocalPartWithDetails(string localPart)
        {
            if (localPart.Length < 1 || localPart.Length > 64)
                return (false, $"Локальная часть должна содержать от 1 до 64 символов (текущая длина: {localPart.Length})");

            if (localPart.StartsWith("."))
                return (false, "Локальная часть не может начинаться с точки");

            if (localPart.EndsWith("."))
                return (false, "Локальная часть не может заканчиваться точкой");

            if (localPart.Contains(".."))
                return (false, "Локальная часть не может содержать две точки подряд");

            string allowedPattern = @"^[a-z0-9!#$%&'*+\-/=?^_{|}~.]+$";
            if (!Regex.IsMatch(localPart, allowedPattern))
                return (false, "Локальная часть содержит недопустимые символы");

            return (true, "");
        }
        private static (bool IsValid, string ErrorMessage) ValidateDomainPartWithDetails(string domainPart)
        {
            if (domainPart.Length < 1 || domainPart.Length > 255)
                return (false, $"Доменная часть должна содержать от 1 до 255 символов (текущая длина: {domainPart.Length})");

            string[] labels = domainPart.Split('.');

            if (labels.Length < 2)
                return (false, "Доменная часть должна содержать как минимум две метки (например: example.com)");

            if (labels.Any(string.IsNullOrEmpty))
                return (false, "Доменная часть не может содержать пустые метки");

            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                var labelResult = ValidateLabelWithDetails(label);
                if (!labelResult.IsValid)
                    return (false, $"Метка {i + 1}: {labelResult.ErrorMessage}");
            }

            string tld = labels[labels.Length - 1];
            if (tld.Length < 2)
                return (false, $"TLD (последняя метка) должна содержать минимум 2 символа (текущая: {tld})");

            if (!Regex.IsMatch(tld, @"^[a-z]+$"))
                return (false, $"TLD должна состоять только из букв (текущая: {tld})");

            return (true, "");
        }
        private static (bool IsValid, string ErrorMessage) ValidateLabelWithDetails(string label)
        {
            if (label.Length < 1 || label.Length > 63)
                return (false, $"Метка должна содержать от 1 до 63 символов (текущая длина: {label.Length})");

            if (!char.IsLetterOrDigit(label[0]))
                return (false, $"Метка должна начинаться с буквы или цифры (текущий первый символ: '{label[0]}')");

            if (!char.IsLetterOrDigit(label[label.Length - 1]))
                return (false, $"Метка должна заканчиваться буквой или цифрой (текущий последний символ: '{label[label.Length - 1]}')");

            if (!Regex.IsMatch(label, @"^[a-z0-9-]+$"))
                return (false, "Метка содержит недопустимые символы. Разрешены: буквы, цифры и дефис");

            if (label.Contains("--"))
                return (false, "Метка не может содержать два дефиса подряд");

            return (true, "");
        }

    }
}
