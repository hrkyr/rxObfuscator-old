using dnlib.DotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rxObfuscator.Obfuscation.Utility
{
    internal class Analyzer
    {
        public bool AnalyzeType(TypeDef type)
        {
            if (type.IsRuntimeSpecialName)
            {
                return false;
            }
            return true;
        }

        public bool AnalyzeField(FieldDef field)
        {
            if (field.IsRuntimeSpecialName)
            {
                return false;
            }
            if (field.IsLiteral)
            {
                return false;
            }
            return true;
        }

        public bool analyzeProperty(PropertyDef property)
        {
            if (property.IsRuntimeSpecialName)
            {
                return false;
            }
            if (property.IsEmpty)
            {
                return false;
            }
            return true;
        }

        public bool analyzeMethod(MethodDef method)
        {
            if (method.IsRuntimeSpecialName)
            {
                return false;
            }
            return true;
        }

        public bool analyzeEvent(EventDef @event)
        {
            if (@event.IsRuntimeSpecialName) 
            {
                return false; 
            }

            if(@event.IsEmpty)
            {
                return false;   
            }
            return true;
        }

        public bool analyzeAssembly(AssemblyDef assembly)
        {
            if(assembly.IsProcessorArchitectureNoPlatform)
            {
                return false;
            }
            return true;
        }
        
    }
}
