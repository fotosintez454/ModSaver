using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Entry
{
    public class Dll
    {
        public static byte[] dllBytes;
        public static object loadedAssembly;
        public static Type targetType;
        public static MethodInfo fileReadMethod;
        public static MethodInfo assemblyLoadMethod;
        public static MethodInfo getTypeMethod;
        public static Type modType;
        
        public static void OnLoad()
        {
            var assemblyType = Type.GetType("System.Reflection.Assembly");
            assemblyLoadMethod = assemblyType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(method => method.Name == "Load")
                .Where(method => method.GetParameters()[0].ParameterType.Name == "Byte[]")
                .First();
                
            getTypeMethod = assemblyType.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance)
                .Where(method => method.Name == "GetType" && 
                       method.GetParameters().Count() == 1 && 
                       method.GetParameters()[0].ParameterType.ToString() == "System.String")
                .First();
                
            fileReadMethod = Type.GetType("System.IO.File").GetMethod("ReadAllBytes", BindingFlags.Public | BindingFlags.Static);
            
            dllBytes = (byte[])fileReadMethod.Invoke(null, new object[] { Path.Combine(ModAPI.Metadata.MetaLocation, "WOLVERINE.dll") });
            loadedAssembly = assemblyLoadMethod.Invoke(null, new object[] { dllBytes });
            
            modType = (Type)getTypeMethod.Invoke(loadedAssembly, new object[] { "Mod.Mod" });
            modType.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { });
        }
        
        public static void Main()
        {
            modType.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { });
        }
    }
	
}
