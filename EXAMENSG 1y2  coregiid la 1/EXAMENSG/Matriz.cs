using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EXAMENSG
{
    class Matriz
    {

        const int MAXF = 50;
        const int MAXC = 50;

        private int[,] x;
        private int f, c;

        public Matriz()
        {
            x = new int[MAXF, MAXC];
            f = 0;
            c = 0;
        }

        public void CargarRandom(int nf, int nc, int a, int b)
        {
            int f1, c1;
            Random r = new Random();
            f = nf;
            c = nc;
            for (f1 = 1; f1 <= f; f1++)
            {
                for (c1 = 1; c1 <= c; c1++)
                {
                    x[f1, c1] = r.Next(a, b + 1);
                }
            }
        }

        public void Dim(int f1, int c1)
        {
            f = f1;
            c = c1;
        }

        public string Descargar()
        {
            int f1, c1;
            string s = "";

            for (f1 = 1; f1 <= f; f1++)
            {
                for (c1 = 1; c1 <= c; c1++)
                {
                    s = s + x[f1, c1] + "\x9";
                }
                s = s + "\xd" + "\xa";
            }
            return s;
        }


        //EXAMEN


        //PREGUNTA 1 

        //Ejercicio 1 Practico 3
        public void Ejercicio1p3()
        {
            int f1, f2;

            for (f1 = 1; f1 <= f; f1++)
                x[f1, c + 1] = ele_may(f1);
            c++;

            for (f1 = 1; f1 <= f - 1; f1++)
                for (f2 = f1 + 1; f2 <= f; f2++)
                    if (x[f1, c] > x[f2, c])
                        Intercambiarfilas(f1, f2);
        }

        public int Frec1(int ele, int f1)
        {
            int c1, c;
            c = 0;
            for (c1 = 1; c1 <= this.c; c1++)
            {
                if (x[f1, c1] == ele)
                {
                    c++;
                }
            }
            return c;
        }

        public int ele_may(int f1)
        {
            int c1, ele;
            ele = 0;
            int may = 0;
            int may2;
            for (c1 = 1; c1 <= c; c1++)
            {
                may2 = Frec1(x[f1, c1], f1);
                if (may2 > may)
                {
                    may = may2;
                    ele = x[f1, c1];
                }
            }
            return ele;
        }

        public void Intercambiar(int f1, int c1, int f2, int c2)
        {
            int aux = x[f1, c1];
            x[f1, c1] = x[f2, c2];
            x[f2, c2] = aux;
        }

        public void Intercambiarfilas(int f1, int f2)
        {
            int c1;
            for (c1 = 1; c1 <= c; c1++)
            {
                Intercambiar(f1, c1, f2, c1);
            }
        }


        //PREGUNTA 2 


        //Ejercicio 5 Practico 2
        //Ejercicio 8 Practico 2
        public void Ejercicio2()
        {
            int fp, cp, fd, cd, fIni;
            for (cp = c - 1; cp >= 1; cp--)
            {
                for (fp = f; fp >= cp + 1; fp--)
                {
                    for (cd = cp - 1; cd >= 1; cd--)
                    {
                        if (cd == cp - 1)
                            fIni = fp;
                        else
                            fIni = f;
                        for (fd = fIni; fd >= cd + 1; fd--)
                        {
                            if (x[fp, cp] > x[fd, cd])
                                Intercambiar(fp, cp, fd, cd);
                        }
                    }
                }
            }
        }

    }
}
