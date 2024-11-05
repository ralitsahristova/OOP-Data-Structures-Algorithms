using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace RationalFractions
{
    internal class Drobs
    {
        private int chislitel;
        private int znamenatel;

        public int Chislitel
        {
            get { return chislitel; }
            set { chislitel = value; }
        }
        public int Znamenatel
        {
            get { return znamenatel; }
            set { znamenatel = value; }
        }

        public Drobs(int chislitel, int znamenatel)
        {
            Chislitel = chislitel;
            Znamenatel = znamenatel;
        }

        public Drobs()
        {
            Chislitel = 0;
            Znamenatel = 0;
        }

        public override string ToString()
        {
            return $"{Chislitel}/{Znamenatel}";
        }

        public void Sum(Drobs drob1, Drobs drob2)
        {
            if (drob1.Znamenatel == drob2.Znamenatel)
            {
                Chislitel = drob1.Chislitel + drob2.Chislitel;
                Znamenatel = drob1.Znamenatel;
            }
            else
            {
                Chislitel = drob1.Chislitel * drob2.Znamenatel + drob2.Chislitel * drob1.Znamenatel;
                Znamenatel = drob1.Znamenatel * drob2.Znamenatel;
            }
        }

        public void Izv(Drobs drob1, Drobs drob2)
        {
            if (drob1.Znamenatel == drob2.Znamenatel)
            {
                Chislitel = drob1.Chislitel - drob2.Chislitel;
                Znamenatel = drob1.Znamenatel;
            }
            else
            {
                Chislitel = drob1.Chislitel * drob2.Znamenatel - drob2.Chislitel * drob1.Znamenatel;
                Znamenatel = drob1.Znamenatel * drob2.Znamenatel;
            }
        }

        public void Umn(Drobs drob1, Drobs drob2)
        {
            Chislitel = drob1.Chislitel * drob2.Chislitel;
            Znamenatel = drob1.Znamenatel * drob2.Znamenatel;
        }

        public void Del(Drobs drob1, Drobs drob2)
        {
            Chislitel = drob1.Chislitel * drob2.Znamenatel;
            Znamenatel = drob1.Znamenatel * drob2.Chislitel;
        }
        public int NOD(int a, int b)
        {
            int c;
            while (b != 0)
            {
                c = a % b;
                a = b;
                b = c;
            }
            return a;
        }
        public void Sukr(Drobs drob)
        {
            int d = NOD(drob.Chislitel, drob.Znamenatel);
            drob.Chislitel /= d;
            drob.Znamenatel /= d;
        }


    }
}
