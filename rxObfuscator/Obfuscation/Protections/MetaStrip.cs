using dnlib.DotNet;
using rxObfuscator.Obfuscation.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rxObfuscator.Obfuscation.Protections
{
    internal class MetaStrip
    {
        public static void Execute(ModuleDefMD module)
        {
            Analyzer analyzer = new Analyzer();
            foreach (var attribute in module.Assembly.CustomAttributes)
            {
                if(!module.Assembly.IsProcessorArchitectureNoPlatform)
                module.CustomAttributes.Remove(attribute);
            }

            module.Mvid = null;
            module.Name = null;

            foreach (var type in module.Types)
            {
                foreach (var attribute in type.CustomAttributes)
                {
                    if (analyzer.AnalyzeType(type))
                        type.CustomAttributes.Remove(attribute);
                }

                foreach (var method in type.Methods)
                {
                    foreach(var attribute in method.CustomAttributes)
                    {
                        if (analyzer.analyzeMethod(method))
                            method.CustomAttributes.Remove(attribute);
                        
                    }
                }

                foreach(var field in type.Fields)
                {
                    foreach (var attribute in field.CustomAttributes)
                    {
                        if(analyzer.AnalyzeField(field))
                            field.CustomAttributes.Remove(attribute);
                    }
                }

                foreach(var property in type.Properties)
                {
                    foreach (var attribute in property.CustomAttributes)
                    {
                        if(analyzer.analyzeProperty(property))
                            property.CustomAttributes.Remove(attribute);
                    }
                }

                foreach(var @event in type.Events)
                {
                    foreach(var attribute in @event.CustomAttributes)
                    {
                        if(analyzer.analyzeEvent(@event))
                            @event.CustomAttributes.Remove(attribute);
                    }
                }
            }
        }
    }
}
