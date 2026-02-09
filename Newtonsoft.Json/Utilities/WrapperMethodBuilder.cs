using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B9 RID: 185
	internal class WrapperMethodBuilder
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x000213DB File Offset: 0x0001F5DB
		public WrapperMethodBuilder(Type realObjectType, TypeBuilder proxyBuilder)
		{
			this._realObjectType = realObjectType;
			this._wrapperBuilder = proxyBuilder;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00021404 File Offset: 0x0001F604
		public void Generate(MethodInfo newMethod)
		{
			if (newMethod.IsGenericMethod)
			{
				newMethod = newMethod.GetGenericMethodDefinition();
			}
			FieldInfo field = typeof(DynamicWrapperBase).GetField("UnderlyingObject", BindingFlags.Instance | BindingFlags.NonPublic);
			ParameterInfo[] parameters = newMethod.GetParameters();
			Type[] parameterTypes = (from parameter in parameters
			select parameter.ParameterType).ToArray<Type>();
			MethodBuilder methodBuilder = this._wrapperBuilder.DefineMethod(newMethod.Name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual, newMethod.ReturnType, parameterTypes);
			if (newMethod.IsGenericMethod)
			{
				methodBuilder.DefineGenericParameters((from arg in newMethod.GetGenericArguments()
				select arg.Name).ToArray<string>());
			}
			ILGenerator ilgenerator = methodBuilder.GetILGenerator();
			WrapperMethodBuilder.LoadUnderlyingObject(ilgenerator, field);
			WrapperMethodBuilder.PushParameters(parameters, ilgenerator);
			this.ExecuteMethod(newMethod, parameterTypes, ilgenerator);
			WrapperMethodBuilder.Return(ilgenerator);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000214E8 File Offset: 0x0001F6E8
		private static void Return(ILGenerator ilGenerator)
		{
			ilGenerator.Emit(OpCodes.Ret);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000214F8 File Offset: 0x0001F6F8
		private void ExecuteMethod(MethodBase newMethod, Type[] parameterTypes, ILGenerator ilGenerator)
		{
			MethodInfo method = this.GetMethod(newMethod, parameterTypes);
			if (method == null)
			{
				throw new MissingMethodException("Unable to find method " + newMethod.Name + " on " + this._realObjectType.FullName);
			}
			ilGenerator.Emit(OpCodes.Call, method);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00021549 File Offset: 0x0001F749
		private MethodInfo GetMethod(MethodBase realMethod, Type[] parameterTypes)
		{
			if (realMethod.IsGenericMethod)
			{
				return this._realObjectType.GetGenericMethod(realMethod.Name, parameterTypes);
			}
			return this._realObjectType.GetMethod(realMethod.Name, parameterTypes);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00021578 File Offset: 0x0001F778
		private static void PushParameters(ICollection<ParameterInfo> parameters, ILGenerator ilGenerator)
		{
			for (int i = 1; i < parameters.Count + 1; i++)
			{
				ilGenerator.Emit(OpCodes.Ldarg, i);
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000215A4 File Offset: 0x0001F7A4
		private static void LoadUnderlyingObject(ILGenerator ilGenerator, FieldInfo srcField)
		{
			ilGenerator.Emit(OpCodes.Ldarg_0);
			ilGenerator.Emit(OpCodes.Ldfld, srcField);
		}

		// Token: 0x040002EB RID: 747
		private readonly Type _realObjectType;

		// Token: 0x040002EC RID: 748
		private readonly TypeBuilder _wrapperBuilder;
	}
}
