using System;
using System.Collections.Generic;
using System.Text;

namespace ZooManager
{
    public class DogForm : AnimalBaseForm
    {
        public DogForm() : base()
        {
            Image dogImage = Image.FromFile("../../../img/dog.jpg");
            SetAnimalType("Куче", dogImage);
        }
    }
}
