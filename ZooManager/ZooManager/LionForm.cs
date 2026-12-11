using System;
using System.Collections.Generic;
using System.Text;

namespace ZooManager
{
    public class LionForm : AnimalBaseForm
    {
        public LionForm() : base()
        {
            Image lionImage = Image.FromFile("../../../img/lion.jpg");
            SetAnimalType("Лъв", lionImage);
        }
    }
}
