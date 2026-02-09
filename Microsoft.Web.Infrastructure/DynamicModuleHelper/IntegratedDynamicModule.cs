using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Threading;
using System.Web;

namespace Microsoft.Web.Infrastructure.DynamicModuleHelper
{
	// Token: 0x02000011 RID: 17
	internal sealed class IntegratedDynamicModule : IHttpModule
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003108 File Offset: 0x00001308
		private IntegratedDynamicModule()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003110 File Offset: 0x00001310
		public void Dispose()
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003112 File Offset: 0x00001312
		[SecuritySafeCritical]
		public void Init(HttpApplication context)
		{
			IntegratedDynamicModule.CriticalStatics.Init(context);
		}

		// Token: 0x0400002A RID: 42
		internal const string ModuleName = "__ASP_IntegratedDynamicModule_Shim";

		// Token: 0x02000012 RID: 18
		[SecurityCritical]
		internal static class CriticalStatics
		{
			// Token: 0x06000051 RID: 81 RVA: 0x0000311C File Offset: 0x0000131C
			public static void Init(HttpApplication context)
			{
				if (Interlocked.Exchange(ref IntegratedDynamicModule.CriticalStatics._hasBeenInitialized, 1) == 1)
				{
					return;
				}
				if (IntegratedDynamicModule.CriticalStatics.DynamicEntries.Count == 0 || IntegratedDynamicModule.CriticalStatics._reflectionUtil == null)
				{
					return;
				}
				IntPtr integratedModeContext = IntegratedDynamicModule.CriticalStatics._reflectionUtil.GetIntegratedModeContext();
				if (integratedModeContext == IntPtr.Zero)
				{
					return;
				}
				IntegratedDynamicModule.CriticalStatics._reflectionUtil.SetModuleConfigInfo(null);
				HttpModuleCollection integratedModuleCollection = IntegratedDynamicModule.CriticalStatics._reflectionUtil.GetIntegratedModuleCollection(context, integratedModeContext);
				IList moduleConfigInfo = IntegratedDynamicModule.CriticalStatics._reflectionUtil.GetModuleConfigInfo();
				IList list = moduleConfigInfo;
				int index = 0;
				DynamicModuleReflectionUtil reflectionUtil = IntegratedDynamicModule.CriticalStatics._reflectionUtil;
				string name = "__ASP_IntegratedDynamicModule_Shim";
				string assemblyQualifiedName = typeof(IntegratedDynamicModule).AssemblyQualifiedName;
				string condition = "managedHandler";
				list.Insert(index, reflectionUtil.NewModuleConfigurationInfo(name, assemblyQualifiedName, condition));
				foreach (DynamicModuleRegistryEntry dynamicModuleRegistryEntry in IntegratedDynamicModule.CriticalStatics.DynamicEntries)
				{
					moduleConfigInfo.Add(IntegratedDynamicModule.CriticalStatics._reflectionUtil.NewModuleConfigurationInfo(dynamicModuleRegistryEntry.Name, dynamicModuleRegistryEntry.Type, "managedHandler"));
				}
				HttpModuleCollection registeredModuleCollection = IntegratedDynamicModule.CriticalStatics._reflectionUtil.GetRegisteredModuleCollection(context);
				for (int i = 0; i < integratedModuleCollection.Count; i++)
				{
					IntegratedDynamicModule.CriticalStatics._reflectionUtil.AddModuleToCollection(registeredModuleCollection, integratedModuleCollection.GetKey(i), integratedModuleCollection.Get(i));
				}
				IList list2 = IntegratedDynamicModule.CriticalStatics._reflectionUtil.NewListOfModuleConfigurationInfo();
				for (int j = moduleConfigInfo.Count - IntegratedDynamicModule.CriticalStatics.DynamicEntries.Count; j < moduleConfigInfo.Count; j++)
				{
					list2.Add(moduleConfigInfo[j]);
				}
				HttpModuleCollection httpModuleCollection = IntegratedDynamicModule.CriticalStatics._reflectionUtil.BuildIntegratedModuleCollection(context, list2);
				for (int k = 0; k < httpModuleCollection.Count; k++)
				{
					IntegratedDynamicModule.CriticalStatics._reflectionUtil.AddModuleToCollection(registeredModuleCollection, httpModuleCollection.GetKey(k), httpModuleCollection.Get(k));
				}
			}

			// Token: 0x0400002B RID: 43
			internal static readonly List<DynamicModuleRegistryEntry> DynamicEntries = new List<DynamicModuleRegistryEntry>();

			// Token: 0x0400002C RID: 44
			internal static int _hasBeenInitialized = 0;

			// Token: 0x0400002D RID: 45
			internal static readonly DynamicModuleReflectionUtil _reflectionUtil = DynamicModuleReflectionUtil.Instance;
		}
	}
}
