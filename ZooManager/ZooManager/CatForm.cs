using System;
using System.Collections.Generic;
using System.Text;

namespace ZooManager
{
    public class CatForm : AnimalBaseForm
    {
        public CatForm() : base()
        {
            Image catImage = Image.FromFile("../../../img/cat.jpg");
            SetAnimalType("Котка", catImage);
        }
    }
}
