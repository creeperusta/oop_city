using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace oop_city
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int clicknumber = 0;

        private void coloring_Click(object sender, EventArgs e)
        {
            webcolor = new ColorDialog();
            if (webcolor.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = webcolor.Color;
                coloring.ForeColor = webcolor.Color;
                citybutton.ForeColor = webcolor.Color;
            }

        }

        private void citybutton_Click(object sender, EventArgs e)
        {
            clicknumber++;
            if (clicknumber == 1)
            {
                cityclass cityclass = new cityclass();
                cityclass.cityname = "Istanbul";
                cityclass.population = 15;
                cityclass.country = "Turkey";
                cityclass.buildnumber = 1000;
                cityclass.citycode = "34";
                cityclass.level = "metropolitan";
                citynames.Text = cityclass.cityname + " \r " + cityclass.population +
                    "\r " + cityclass.country + "\r " + cityclass.buildnumber + "\r "
                    + cityclass.citycode + " \r" + cityclass.level;
            }
            if (clicknumber == 2)
            {
                cityclass cityclass = new cityclass();
                cityclass.cityname = "Ankara";
                cityclass.population = 5;
                cityclass.country = "Turkey";
                cityclass.buildnumber = 500;
                cityclass.citycode = "06";
                cityclass.level = "metropolitan";
                citynames.Text = cityclass.cityname + " \r " + cityclass.population +
                    "\r " + cityclass.country + "\r " + cityclass.buildnumber + "\r "
                    + cityclass.citycode + " \r" + cityclass.level;
            }
            if (clicknumber == 3) 
            {
                cityclass cityclass = new cityclass();
                cityclass.cityname = "Izmir";
                cityclass.population = 40;
                cityclass.country = "Turkey";
                cityclass.buildnumber = 500;
                cityclass.citycode = "35";
                cityclass.level = "metropolitan";
                citynames.Text = cityclass.cityname + " \r " + cityclass.population +
                    "\r " + cityclass.country + "\r " + cityclass.buildnumber + "\r "
                    + cityclass.citycode + " \r" + cityclass.level;
            }
            for (int i = 0; i < 1; i++)
            {
                if (clicknumber == 4)
                {
                    clicknumber = 0;
                }
            }
        }
        
    }
}
