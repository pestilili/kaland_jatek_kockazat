using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static kaland_jatek_kockazat.Form1;

namespace kaland_jatek_kockazat
{
    
    public partial class Form1 : Form
    {
        public static Random r = new Random();
        /*public static int gezaUgyesseg = r.Next(1, 6) + 6;
        public static int gezaHP = r.Next(1, 6) + 12 + r.Next(1, 6);
        public static int gezaSzerencse = r.Next(1, 6) + 6;*/
        public static karakter karakter1 = new karakter("Géza", 25, 8, 6);


        karakter csöves = new karakter("Csöves", 25, 8);
        public class karakter
        {
            public string nev;
            public int eletero;
            public int ugyesseg;
            public int szerencse = 0;
            public karakter(string nev, int eletero, int ugyesseg, int szerencse)
            {
                this.nev = nev;
                this.eletero = eletero;
                this.ugyesseg = ugyesseg;
                this.szerencse = szerencse;
            }
            public karakter(string nev, int eletero, int ugyesseg)
            {
                this.nev = nev;
                this.eletero = eletero;
                this.ugyesseg = ugyesseg;
            }
            public int TamadoEro()
            {
                Random r = new Random();
                return r.Next(1, 6) + r.Next(1, 6) + this.ugyesseg;
            }

        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

                int csövesTamadoEro = csöves.TamadoEro();
                int karakter1TamadoEro = karakter1.TamadoEro();
                if (karakter1TamadoEro > csövesTamadoEro)
                {
                    label1.Text = karakter1.nev + " támadott és sebezte " + csöves.nev + " -t 2 életerővel. \n";
                    csöves.eletero -= 2;
                }
                else
                {
                    label1.Text = csöves.nev + " támadott és sebezte " + karakter1.nev + " -t 2 életerővel. \n";
                    karakter1.eletero -= 2;
                }

            if (csöves.eletero <= 0) label1.Text = csöves.nev + " Meghalt.";
            else if (karakter1.eletero <= 0) label1.Text = karakter1.nev + " Meghalt.";

        }
    }
}
