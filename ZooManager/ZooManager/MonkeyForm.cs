using System;
using System.Collections.Generic;
using System.Text;

namespace ZooManager
{
    public class MonkeyForm : AnimalBaseForm
    {
        public MonkeyForm() : base()
        {
            Image monkeyImage = Image.FromFile("../../../img/monkey.jpg");
            SetAnimalType("Маймуна", monkeyImage);
        }
    }
}
