using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B8 RID: 184
	internal static class DynamicWrapper
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00021136 File Offset: 0x0001F336
		private static ModuleBuilder ModuleBuilder
		{
			get
			{
				DynamicWrapper.Init();
				return DynamicWrapper._moduleBuilder;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00021144 File Offset: 0x0001F344
		private static void Init()
		{
			if (DynamicWrapper._moduleBuilder == null)
			{
				lock (DynamicWrapper._lock)
				{
					if (DynamicWrapper._moduleBuilder == null)
					{
						AssemblyName assemblyName = new AssemblyName("Newtonsoft.Json.Dynamic");
						assemblyName.KeyPair = new StrongNameKeyPair(DynamicWrapper.GetStrongKey());
						AssemblyBuilder assemblyBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
						DynamicWrapper._moduleBuilder = assemblyBuilder.DefineDynamicModule("Newtonsoft.Json.DynamicModule", false);
					}
				}
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x000211D0 File Offset: 0x0001F3D0
		private static byte[] GetStrongKey()
		{
			byte[] result;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Newtonsoft.Json.Dynamic.snk"))
			{
				if (manifestResourceStream == null)
				{
					throw new MissingManifestResourceException("Should have Newtonsoft.Json.Dynamic.snk as an embedded resource.");
				}
				int num = (int)manifestResourceStream.Length;
				byte[] array = new byte[num];
				manifestResourceStream.Read(array, 0, num);
				result = array;
			}
			return result;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00021234 File Offset: 0x0001F434
		public static Type GetWrapper(Type interfaceType, Type realObjectType)
		{
			Type type = DynamicWrapper._wrapperDictionary.GetType(interfaceType, realObjectType);
			if (type == null)
			{
				lock (DynamicWrapper._lock)
				{
					type = DynamicWrapper._wrapperDictionary.GetType(interfaceType, realObjectType);
					if (type == null)
					{
						type = DynamicWrapper.GenerateWrapperType(interfaceType, realObjectType);
						DynamicWrapper._wrapperDictionary.SetType(interfaceType, realObjectType, type);
					}
				}
			}
			return type;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x000212B0 File Offset: 0x0001F4B0
		public static object GetUnderlyingObject(object wrapper)
		{
			DynamicWrapperBase dynamicWrapperBase = wrapper as DynamicWrapperBase;
			if (dynamicWrapperBase == null)
			{
				throw new ArgumentException("Object is not a wrapper.", "wrapper");
			}
			return dynamicWrapperBase.UnderlyingObject;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000212E0 File Offset: 0x0001F4E0
		private static Type GenerateWrapperType(Type interfaceType, Type underlyingType)
		{
			TypeBuilder typeBuilder = DynamicWrapper.ModuleBuilder.DefineType("{0}_{1}_Wrapper".FormatWith(CultureInfo.InvariantCulture, interfaceType.Name, underlyingType.Name), TypeAttributes.Sealed, typeof(DynamicWrapperBase), new Type[]
			{
				interfaceType
			});
			WrapperMethodBuilder wrapperMethodBuilder = new WrapperMethodBuilder(underlyingType, typeBuilder);
			foreach (MethodInfo newMethod in interfaceType.GetAllMethods())
			{
				wrapperMethodBuilder.Generate(newMethod);
			}
			return typeBuilder.CreateType();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00021384 File Offset: 0x0001F584
		public static T CreateWrapper<T>(object realObject) where T : class
		{
			Type wrapper = DynamicWrapper.GetWrapper(typeof(T), realObject.GetType());
			DynamicWrapperBase dynamicWrapperBase = (DynamicWrapperBase)Activator.CreateInstance(wrapper);
			dynamicWrapperBase.UnderlyingObject = realObject;
			return dynamicWrapperBase as T;
		}

		// Token: 0x040002E8 RID: 744
		private static readonly object _lock = new object();

		// Token: 0x040002E9 RID: 745
		private static readonly WrapperDictionary _wrapperDictionary = new WrapperDictionary();

		// Token: 0x040002EA RID: 746
		private static ModuleBuilder _moduleBuilder;
	}
}
