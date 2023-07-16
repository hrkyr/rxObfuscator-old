using dnlib.DotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using rxObfuscator.Obfuscation.Protections;
using System.Security.Cryptography;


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
            OpenFileDialog file = new OpenFileDialog();
            file.Filter = "Exe Files (.exe)|*.exe";
            file.ShowDialog(); //show dialog

            string getFolder = file.FileName.Replace(file.SafeFileName, "");
            MessageBox.Show(getFolder);
            ModuleDefMD module = ModuleDefMD.Load(file.FileName);
            Execute(module);
            module.Write(getFolder + "protected.exe");
        }

        private static void Execute(ModuleDefMD module)
        {
            Renamer.Execute(module);
            RandomMethods.Execute(module);
        }

    }
}
