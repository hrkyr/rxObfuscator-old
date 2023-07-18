using dnlib.DotNet;
using rxObfuscator.Obfuscation.Protections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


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
            OpenFileDialog file = new OpenFileDialog
            {
                Filter = "Exe Files (.exe)|*.exe"
            };
            file.ShowDialog(); //show dialog

            string getFolder = file.FileName.Replace(file.SafeFileName, "");
            MessageBox.Show(getFolder);
            ModuleDefMD module = ModuleDefMD.Load(file.FileName);
            Execute(module);
            module.Write(getFolder + "protectedbyrxobf.exe");
        }

        private static void Execute(ModuleDefMD module)
        {
            Renamer.Execute(module);
            RandomMethods.Execute(module);
            WatermarkAdder.Execute(module);
            MethodProxy.Execute(module);
            MetaStrip.Execute(module);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
