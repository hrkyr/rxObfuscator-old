using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dnlib.DotNet;


namespace rxObfuscator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog(); //create object
            file.Filter = "Exe Files (.exe)|*.exe"; //define filter
            file.ShowDialog(); //show dialog
            MessageBox.Show(file.FileName);
            ModuleDefMD module = ModuleDefMD.Load(file.FileName);
            Execute(module);
            module.Write(Environment.CurrentDirectory + @"\protected.exe");
        }

        private static void Execute(ModuleDefMD module)
        {

        }

    }
}
