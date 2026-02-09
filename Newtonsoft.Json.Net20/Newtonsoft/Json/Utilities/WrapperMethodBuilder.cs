using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006E RID: 110
	internal class WrapperMethodBuilder
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x00015FC8 File Offset: 0x000141C8
		public WrapperMethodBuilder(Type realObjectType, TypeBuilder proxyBuilder)
		{
			this._realObjectType = realObjectType;
			this._wrapperBuilder = proxyBuilder;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00015FE0 File Offset: 0x000141E0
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

		// Token: 0x06000576 RID: 1398 RVA: 0x000160D4 File Offset: 0x000142D4
		private static void Return(ILGenerator ilGenerator)
		{
			ilGenerator.Emit(OpCodes.Ret);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x000160E4 File Offset: 0x000142E4
		private void ExecuteMethod(MethodBase newMethod, Type[] parameterTypes, ILGenerator ilGenerator)
		{
			MethodInfo method = this.GetMethod(newMethod, parameterTypes);
			if (method == null)
			{
				throw new MissingMethodException("Unable to find method " + newMethod.Name + " on " + this._realObjectType.FullName);
			}
			ilGenerator.Emit(OpCodes.Call, method);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00016138 File Offset: 0x00014338
		private MethodInfo GetMethod(MethodBase realMethod, Type[] parameterTypes)
		{
			if (realMethod.IsGenericMethod)
			{
				return this._realObjectType.GetGenericMethod(realMethod.Name, parameterTypes);
			}
			return this._realObjectType.GetMethod(realMethod.Name, parameterTypes);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001616C File Offset: 0x0001436C
		private static void PushParameters(ICollection<ParameterInfo> parameters, ILGenerator ilGenerator)
		{
			for (int i = 1; i < parameters.Count + 1; i++)
			{
				ilGenerator.Emit(OpCodes.Ldarg, i);
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000161A0 File Offset: 0x000143A0
		private static void LoadUnderlyingObject(ILGenerator ilGenerator, FieldInfo srcField)
		{
			ilGenerator.Emit(OpCodes.Ldarg_0);
			ilGenerator.Emit(OpCodes.Ldfld, srcField);
		}

		// Token: 0x040001BD RID: 445
		private readonly Type _realObjectType;

		// Token: 0x040001BE RID: 446
		private readonly TypeBuilder _wrapperBuilder;
	}
}
