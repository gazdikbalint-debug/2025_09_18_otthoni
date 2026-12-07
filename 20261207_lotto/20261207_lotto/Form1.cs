using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _20261207_lotto
{
    public partial class Form1 : Form
    {
        static int szamokDb = 0;
        static int kivDb = 0;
        static int sor = 0;
        static int oszlop = 0;
        static System.Windows.Forms.ComboBox[] comboBox = new System.Windows.Forms.ComboBox[1];
        static List<System.Windows.Forms.Button> buttonList = new List<System.Windows.Forms.Button>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < comboBox.Length; i++)
            {
                comboBox[i] = new System.Windows.Forms.ComboBox();
                comboBox[i].FormattingEnabled = true;
                comboBox[i].Location = new System.Drawing.Point(12, 12 + (i * 25));
                comboBox[i].Size = new System.Drawing.Size(121, 21);
                comboBox[i].Name = $"comboBox{i}";
                comboBox[i].TabIndex = i;
                comboBox[i].Items.AddRange(new object[] { "5/90", "6/45", "7/35" });
                this.Controls.Add(comboBox[i]);
                comboBox[i].SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox[0].SelectedItem.ToString() == "5/90")
            {
                szamokDb = 90;
                kivDb = 5;
                sor = 6;
                oszlop = 15;
                gombok();
                
            }
            else if (comboBox[0].SelectedItem.ToString() == "6/45")
            {
                szamokDb = 45;
                kivDb = 6;
                sor = 5;
                oszlop = 9;
                gombok();
            }
            else if (comboBox[0].SelectedItem.ToString() == "7/35")
            {
                szamokDb = 35;
                kivDb = 7;
                sor = 5;
                oszlop = 7;
                gombok();
            }
            else return;
        }
        private void gombok()
        {
            buttonList.Clear();
            for (int i = 0; i < szamokDb; i++)
            {
                System.Windows.Forms.Button tmp = new System.Windows.Forms.Button();
                tmp.Location = new System.Drawing.Point(12, 39);
                tmp.Size = new System.Drawing.Size(30, 30);
                tmp.Name = $"button{i}";
                tmp.TabIndex = i;
                tmp.Text = (i + 1).ToString();
                tmp.UseVisualStyleBackColor = true;
                tmp.Click += new System.EventHandler(this.button1_Click);
                for (int j = 0; j < sor; j++)
                {
                    for (int k = 0; k < oszlop; k++)
                    {
                        if (i == (j * oszlop + k))
                        {
                            tmp.Location = new System.Drawing.Point(12 + (k * 35), 39 + (j * 35));
                        }
                    }
                }
                buttonList.Add(tmp);
            }
            Controls.AddRange(buttonList.ToArray());
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
