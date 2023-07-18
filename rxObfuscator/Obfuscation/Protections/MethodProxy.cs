using dnlib.DotNet;
using dnlib.DotNet.Emit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using rxObfuscator.Obfuscation.Utility;
using System.Runtime.Remoting.Messaging;

namespace rxObfuscator.Obfuscation.Protections
{
    internal class MethodProxy
    {
        public static void Execute(ModuleDefMD module)
        {
            foreach (var type in module.Types)
            {
                var methods = new List<MethodDef>(type.Methods);

                foreach (var method in methods)
                {
                    if (!method.HasBody)
                    {
                        continue;
                    }

                    foreach (var instruction in method.Body.Instructions)
                    {
                        if (!(instruction.OpCode == OpCodes.Call && instruction.Operand is MethodDef methodToCall && methodToCall.FullName.Contains(module.Assembly.Name)))
                        {
                            continue;
                        }

                        var newMethod = new MethodDefUser(Randomizer.RandomInt().ToString(), methodToCall.MethodSig, methodToCall.Attributes);
                        var newMethodBody = new CilBody();

                        for (ushort j = 0; j < newMethod.Parameters.Count; j++)
                        {
                            newMethodBody.Instructions.Add(new Instruction(OpCodes.Ldarg, j));
                        }

                        newMethodBody.Instructions.Add(OpCodes.Call.ToInstruction(newMethod));
                        newMethodBody.Instructions.Add(OpCodes.Ret.ToInstruction());
                        newMethodBody.OptimizeMacros();

                        type.Methods.Add(newMethod);
                    }
                }
            }
        }

    }
}
