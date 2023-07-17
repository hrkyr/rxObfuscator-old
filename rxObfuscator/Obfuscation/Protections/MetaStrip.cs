using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using dnlib.DotNet;
using rxObfuscator.Obfuscation.Utility;

namespace rxObfuscator.Obfuscation.Protections
{
    internal class MetaStrip
    {
        public static void Execute(ModuleDefMD module)
        {
            Analyzer analyzer = new Analyzer();
            
            

            module.Mvid = null;
            module.Name = null;

            foreach (var type in module.Types)
            {
                foreach (var attribute in type.CustomAttributes)
                {
                    if (analyzer.analyzeAssembly(module.Assembly))
                    {
                        type.CustomAttributes.Remove(attribute);
                    }
                }

                foreach (var method in type.Methods)
                {
                    foreach (var attribute in method.CustomAttributes)
                    {
                        method.CustomAttributes.Remove(attribute);
                    }

                }

                foreach (var property in type.Properties)
                {
                    foreach (var attribute in property.CustomAttributes)
                    {
                        property.CustomAttributes.Remove(attribute);
                    }
                }



                foreach (var field in type.Fields)
                {
                    foreach (var attribute in field.CustomAttributes)
                    {
                        field.CustomAttributes.Remove(attribute);
                    }
                }

                foreach (var @event in type.Events)
                {
                    foreach (var attribute in @event.CustomAttributes)
                    {
                        @event.CustomAttributes.Remove(attribute);
                    }
                }
            }


        }
    }
}
