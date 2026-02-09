using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006D RID: 109
	internal static class DynamicWrapper
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00015D34 File Offset: 0x00013F34
		private static ModuleBuilder ModuleBuilder
		{
			get
			{
				DynamicWrapper.Init();
				return DynamicWrapper._moduleBuilder;
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00015D40 File Offset: 0x00013F40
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

		// Token: 0x0600056E RID: 1390 RVA: 0x00015DC4 File Offset: 0x00013FC4
		private static byte[] GetStrongKey()
		{
			byte[] result;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Newtonsoft.Json.Dynamic.snk"))
			{
				if (manifestResourceStream == null)
				{
					throw new MissingManifestResourceException("Should have a Newtonsoft.Json.Dynamic.snk as an embedded resource.");
				}
				int num = (int)manifestResourceStream.Length;
				byte[] array = new byte[num];
				manifestResourceStream.Read(array, 0, num);
				result = array;
			}
			return result;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00015E30 File Offset: 0x00014030
		public static Type GetWrapper(Type interfaceType, Type realObjectType)
		{
			Type type = DynamicWrapper._wrapperDictionary.GetType(interfaceType, realObjectType);
			if (type == null)
			{
				type = DynamicWrapper.GenerateWrapperType(interfaceType, realObjectType);
				DynamicWrapper._wrapperDictionary.SetType(interfaceType, realObjectType, type);
			}
			return type;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00015E6C File Offset: 0x0001406C
		public static object GetUnderlyingObject(object wrapper)
		{
			DynamicWrapperBase dynamicWrapperBase = wrapper as DynamicWrapperBase;
			if (dynamicWrapperBase == null)
			{
				throw new ArgumentException("Object is not a wrapper.", "wrapper");
			}
			return dynamicWrapperBase.UnderlyingObject;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00015EA0 File Offset: 0x000140A0
		private static Type GenerateWrapperType(Type interfaceType, Type underlyingType)
		{
			TypeBuilder typeBuilder = DynamicWrapper.ModuleBuilder.DefineType("{0}_{1}_Wrapper".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				interfaceType.Name,
				underlyingType.Name
			}), TypeAttributes.Sealed, typeof(DynamicWrapperBase), new Type[]
			{
				interfaceType
			});
			WrapperMethodBuilder wrapperMethodBuilder = new WrapperMethodBuilder(underlyingType, typeBuilder);
			foreach (MethodInfo newMethod in interfaceType.AllMethods())
			{
				wrapperMethodBuilder.Generate(newMethod);
			}
			return typeBuilder.CreateType();
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00015F68 File Offset: 0x00014168
		public static T CreateWrapper<T>(object realObject) where T : class
		{
			Type wrapper = DynamicWrapper.GetWrapper(typeof(T), realObject.GetType());
			DynamicWrapperBase dynamicWrapperBase = (DynamicWrapperBase)Activator.CreateInstance(wrapper);
			dynamicWrapperBase.UnderlyingObject = realObject;
			return dynamicWrapperBase as T;
		}

		// Token: 0x040001BA RID: 442
		private static readonly object _lock = new object();

		// Token: 0x040001BB RID: 443
		private static readonly WrapperDictionary _wrapperDictionary = new WrapperDictionary();

		// Token: 0x040001BC RID: 444
		private static ModuleBuilder _moduleBuilder;
	}
}
