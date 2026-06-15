using System.Collections.Generic;

namespace zd4_Storchevaya
{
    // Класс для хранения данных одного пользователя
    public class UserData
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        // Данные кредитного калькулятора для этого пользователя
        public string LastSum { get; set; } = "";
        public string LastTerm { get; set; } = "";
        public int LastPaymentType { get; set; } = 0;
        public double LastRate { get; set; } = 5;
    }
}