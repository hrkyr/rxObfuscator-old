using dnlib.DotNet;
using rxObfuscator.Obfuscation.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rxObfuscator.Obfuscation.Protections
{
    internal class Renamer : Randomizer
    {
        public static void Execute(ModuleDefMD module)
        {
            Analyzer analyzer = new Analyzer();
            foreach (var type in module.Types)
            {
                if (analyzer.AnalyzeType(type))
                    type.Name = RandomString();
                    type.Namespace = RandomString();
                    

                foreach (var method in type.Methods)
                {
                    if (analyzer.analyzeMethod(method))
                        method.Name = RandomString();
                    foreach (var para in method.Parameters)
                        para.Name = RandomString();
                }

                foreach (var @event in type.Events)
                {
                    if (analyzer.analyzeEvent(@event))
                        @event.Name = RandomString();
                }

                foreach (var property in type.Properties)
                {
                    if (analyzer.analyzeProperty(property))
                        property.Name = RandomString();
                }
                foreach (var field in type.Fields)
                {
                    if (analyzer.AnalyzeField(field))
                        field.Name = RandomString();
                }

                
            }
        }
    }
}
