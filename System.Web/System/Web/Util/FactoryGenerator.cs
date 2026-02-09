using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001F9 RID: 505
	internal class FactoryGenerator
	{
		// Token: 0x060018F6 RID: 6390 RVA: 0x0004CD15 File Offset: 0x0004AF15
		internal FactoryGenerator() : this(typeof(object), typeof(IWebObjectFactory))
		{
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0004CD34 File Offset: 0x0004AF34
		private FactoryGenerator(Type returnedType, Type factoryInterface)
		{
			this._returnedType = returnedType;
			this._factoryInterface = factoryInterface;
			this._methodToOverride = factoryInterface.GetMethod("CreateInstance", new Type[0]);
			if (this._methodToOverride.ReturnType != this._returnedType)
			{
				throw new ArgumentException(SR.GetString("FactoryInterface"));
			}
			this._interfacesToImplement = new Type[1];
			this._interfacesToImplement[0] = factoryInterface;
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x0004CDB8 File Offset: 0x0004AFB8
		internal static void CheckPublicParameterlessConstructor(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!type.IsPublic && !type.IsNestedPublic)
			{
				throw new InvalidOperationException(SR.GetString("FactoryGenerator_TypeNotPublic", new object[]
				{
					type.Name
				}));
			}
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			if (constructor == null)
			{
				throw new InvalidOperationException(SR.GetString("FactoryGenerator_TypeHasNoParameterlessConstructor", new object[]
				{
					type.Name
				}));
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x0004CE3C File Offset: 0x0004B03C
		private static string GetUniqueCompilationName()
		{
			return Guid.NewGuid().ToString().Replace('-', '_');
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x0004CE68 File Offset: 0x0004B068
		private Type GetFactoryTypeWithAssert(Type type)
		{
			FactoryGenerator.CheckPublicParameterlessConstructor(type);
			if (this._dynamicModule == null)
			{
				lock (this)
				{
					if (this._dynamicModule == null)
					{
						string uniqueCompilationName = FactoryGenerator.GetUniqueCompilationName();
						AssemblyName assemblyName = new AssemblyName();
						assemblyName.Name = "A_" + uniqueCompilationName;
						AssemblyBuilder assemblyBuilder = Thread.GetDomain().DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run, null, true, null);
						this._dynamicModule = assemblyBuilder.DefineDynamicModule("M_" + uniqueCompilationName);
					}
				}
			}
			string uniqueCompilationName2 = FactoryGenerator.GetUniqueCompilationName();
			TypeBuilder typeBuilder = this._dynamicModule.DefineType("T_" + uniqueCompilationName2, TypeAttributes.Public, typeof(object), this._interfacesToImplement);
			MethodBuilder methodBuilder = typeBuilder.DefineMethod("CreateInstance", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual, this._returnedType, null);
			ILGenerator ilgenerator = methodBuilder.GetILGenerator();
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			ilgenerator.Emit(OpCodes.Newobj, constructor);
			ilgenerator.Emit(OpCodes.Ret);
			typeBuilder.DefineMethodOverride(methodBuilder, this._methodToOverride);
			return typeBuilder.CreateType();
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x0004CF98 File Offset: 0x0004B198
		internal IWebObjectFactory CreateFactory(Type type)
		{
			Type factoryTypeWithAssert = this.GetFactoryTypeWithAssert(type);
			return (IWebObjectFactory)Activator.CreateInstance(factoryTypeWithAssert);
		}

		// Token: 0x04001794 RID: 6036
		private Type _factoryInterface;

		// Token: 0x04001795 RID: 6037
		private Type _returnedType;

		// Token: 0x04001796 RID: 6038
		private MethodInfo _methodToOverride;

		// Token: 0x04001797 RID: 6039
		private ModuleBuilder _dynamicModule;

		// Token: 0x04001798 RID: 6040
		private Type[] _emptyParameterList = new Type[0];

		// Token: 0x04001799 RID: 6041
		private Type[] _interfacesToImplement;
	}
}
