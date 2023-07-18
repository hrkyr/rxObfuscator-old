using dnlib.DotNet.Emit;
using dnlib.DotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rxObfuscator.Obfuscation.Protections
{
    internal class WatermarkAdder
    {
        public static void Execute(ModuleDefMD module)
        {
            MethodDef cctor = module.GlobalType.FindOrCreateStaticConstructor();
            string value = "confusedbyrx";
            Random rand = new Random();
            int index = rand.Next(value.Length);
            MethodDef strings = CreateReturnMethodDef(value, cctor);
            module.GlobalType.Methods.Add(strings);
        }

        private static MethodDef CreateReturnMethodDef(string value, MethodDef source_method)
        {
            CorLibTypeSig corlib = source_method.Module.CorLibTypes.String;
            MethodDef newMethod = new MethodDefUser("rxobfuscator",
                    MethodSig.CreateStatic(corlib),
                    MethodImplAttributes.IL | MethodImplAttributes.Managed,
                    MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig)
            {
                Body = new CilBody()
            };

            newMethod.Body.Instructions.Add(Instruction.Create(OpCodes.Ldstr, value));
            newMethod.Body.Instructions.Add(new Instruction(OpCodes.Ret));
            return newMethod;
        }
    }
}
