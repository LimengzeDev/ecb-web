using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security;
using System.Web;
using System.Web.Configuration;

namespace Microsoft.Web.Infrastructure.DynamicModuleHelper
{
	// Token: 0x0200000F RID: 15
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class DynamicModuleUtility
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002EE6 File Offset: 0x000010E6
		[SecuritySafeCritical]
		public static void RegisterModule(Type moduleType)
		{
			if (DynamicModuleReflectionUtil.Fx45RegisterModuleDelegate != null)
			{
				DynamicModuleReflectionUtil.Fx45RegisterModuleDelegate(moduleType);
				return;
			}
			DynamicModuleUtility.LegacyModuleRegistrar.RegisterModule(moduleType);
		}

		// Token: 0x02000010 RID: 16
		[SecurityCritical]
		private static class LegacyModuleRegistrar
		{
			// Token: 0x06000047 RID: 71 RVA: 0x00002F04 File Offset: 0x00001104
			public static void RegisterModule(Type moduleType)
			{
				DynamicModuleUtility.LegacyModuleRegistrar.VerifyParameters(moduleType);
				if (DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil == null)
				{
					return;
				}
				lock (DynamicModuleUtility.LegacyModuleRegistrar._lockObj)
				{
					DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.ThrowIfPreAppStartNotRunning();
					DynamicModuleUtility.LegacyModuleRegistrar.AddModuleToClassicPipeline(moduleType);
					DynamicModuleUtility.LegacyModuleRegistrar.AddModuleToIntegratedPipeline(moduleType);
				}
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00002F68 File Offset: 0x00001168
			private static void AddModuleToClassicPipeline(Type moduleType)
			{
				HttpModulesSection httpModulesSection = null;
				try
				{
					object target = DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.GetAppConfig();
					httpModulesSection = DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.GetHttpModulesFromAppConfig(target);
					DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.SetConfigurationElementCollectionReadOnlyBit(httpModulesSection.Modules, false);
					DynamicModuleRegistryEntry dynamicModuleRegistryEntry = DynamicModuleUtility.LegacyModuleRegistrar.CreateDynamicModuleRegistryEntry(moduleType);
					httpModulesSection.Modules.Add(new HttpModuleAction(dynamicModuleRegistryEntry.Name, dynamicModuleRegistryEntry.Type));
				}
				finally
				{
					if (httpModulesSection != null)
					{
						DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.SetConfigurationElementCollectionReadOnlyBit(httpModulesSection.Modules, true);
					}
				}
			}

			// Token: 0x06000049 RID: 73 RVA: 0x00002FF0 File Offset: 0x000011F0
			private static void AddModuleToIntegratedPipeline(Type moduleType)
			{
				if (!DynamicModuleUtility.LegacyModuleRegistrar._integratedPipelineInitialized)
				{
					DynamicModuleUtility.LegacyModuleRegistrar._integratedPipelineInitialized = true;
					DynamicModuleUtility.LegacyModuleRegistrar.InitializeIntegratedPipeline();
				}
				DynamicModuleRegistryEntry item = DynamicModuleUtility.LegacyModuleRegistrar.CreateDynamicModuleRegistryEntry(moduleType);
				IntegratedDynamicModule.CriticalStatics.DynamicEntries.Add(item);
			}

			// Token: 0x0600004A RID: 74 RVA: 0x00003024 File Offset: 0x00001224
			private static DynamicModuleRegistryEntry CreateDynamicModuleRegistryEntry(Type moduleType)
			{
				string assemblyQualifiedName = moduleType.AssemblyQualifiedName;
				string name = string.Format(CultureInfo.InvariantCulture, "__DynamicModule_{0}_{1}", new object[]
				{
					assemblyQualifiedName,
					Guid.NewGuid()
				});
				return new DynamicModuleRegistryEntry(name, assemblyQualifiedName);
			}

			// Token: 0x0600004B RID: 75 RVA: 0x00003068 File Offset: 0x00001268
			private static void InitializeIntegratedPipeline()
			{
				IList list = DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.NewListOfModuleConfigurationInfo();
				DynamicModuleReflectionUtil reflectionUtil = DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil;
				string name = "__ASP_IntegratedDynamicModule_Shim";
				string assemblyQualifiedName = typeof(IntegratedDynamicModule).AssemblyQualifiedName;
				string condition = "managedHandler";
				object value = reflectionUtil.NewModuleConfigurationInfo(name, assemblyQualifiedName, condition);
				list.Add(value);
				DynamicModuleUtility.LegacyModuleRegistrar._reflectionUtil.SetModuleConfigInfo(list);
			}

			// Token: 0x0600004C RID: 76 RVA: 0x000030BF File Offset: 0x000012BF
			private static void VerifyParameters(Type moduleType)
			{
				if (moduleType == null)
				{
					throw new ArgumentNullException("moduleType");
				}
				if (!typeof(IHttpModule).IsAssignableFrom(moduleType))
				{
					throw new ArgumentException("moduleType");
				}
			}

			// Token: 0x04000026 RID: 38
			private const string _moduleNameFormat = "__DynamicModule_{0}_{1}";

			// Token: 0x04000027 RID: 39
			private static bool _integratedPipelineInitialized;

			// Token: 0x04000028 RID: 40
			private static readonly object _lockObj = new object();

			// Token: 0x04000029 RID: 41
			private static readonly DynamicModuleReflectionUtil _reflectionUtil = DynamicModuleReflectionUtil.Instance;
		}
	}
}
