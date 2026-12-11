using System;
using System.Collections.Generic;
using System.Text;

namespace ZooManager1
{
    public class LionForm : AnimalBaseForm
    {
        public LionForm()
            : base()
        {
            Image lionImage = Image.FromFile("../../../../lion.jpg");
            SetAnimal("Лъв", lionImage);
        }
    }
}
