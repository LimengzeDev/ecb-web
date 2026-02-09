using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.Configuration;

namespace Microsoft.Web.Infrastructure.DynamicModuleHelper
{
	// Token: 0x0200000E RID: 14
	[SecurityCritical]
	internal sealed class DynamicModuleReflectionUtil
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002970 File Offset: 0x00000B70
		private static Action<Type> GetFx45RegisterModuleDelegate()
		{
			MethodInfo method = typeof(HttpApplication).GetMethod("RegisterModule", BindingFlags.Static | BindingFlags.Public, null, new Type[]
			{
				typeof(Type)
			}, null);
			if (!(method != null))
			{
				return null;
			}
			return (Action<Type>)Delegate.CreateDelegate(typeof(Action<Type>), method);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000029CB File Offset: 0x00000BCB
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000029D3 File Offset: 0x00000BD3
		public Action ThrowIfPreAppStartNotRunning { get; private set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000029DC File Offset: 0x00000BDC
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000029E4 File Offset: 0x00000BE4
		public Func<object> GetAppConfig { get; private set; }

		// Token: 0x06000038 RID: 56 RVA: 0x000029F0 File Offset: 0x00000BF0
		public HttpModulesSection GetHttpModulesFromAppConfig(object target)
		{
			Func<HttpModulesSection> func = CommonReflectionUtil.MakeDelegate<Func<HttpModulesSection>>(target, this._mi_RuntimeConfig_getHttpModules);
			return func();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002A10 File Offset: 0x00000C10
		public void SetConfigurationElementCollectionReadOnlyBit(ConfigurationElementCollection target, bool value)
		{
			CommonReflectionUtil.WriteField(this._fi_ConfigurationElementCollection_bReadOnly, target, value);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002A24 File Offset: 0x00000C24
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public object NewModuleConfigurationInfo(string name, string type, string condition)
		{
			return this._ci_ModuleConfigurationInfo.Invoke(new object[]
			{
				name,
				type,
				condition
			});
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002A50 File Offset: 0x00000C50
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public IList NewListOfModuleConfigurationInfo()
		{
			return (IList)this._ci_ListOfModuleConfigurationInfo.Invoke(null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002A63 File Offset: 0x00000C63
		public IList GetModuleConfigInfo()
		{
			return (IList)CommonReflectionUtil.ReadField(this._fi_HttpApplication_moduleConfigInfo, null);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002A76 File Offset: 0x00000C76
		public void SetModuleConfigInfo(IList value)
		{
			CommonReflectionUtil.WriteField(this._fi_HttpApplication_moduleConfigInfo, null, value);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002A85 File Offset: 0x00000C85
		public HttpModuleCollection GetRegisteredModuleCollection(HttpApplication target)
		{
			return (HttpModuleCollection)CommonReflectionUtil.ReadField(this._fi_HttpApplication_moduleCollection, target);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002A98 File Offset: 0x00000C98
		public IntPtr GetIntegratedModeContext()
		{
			return (IntPtr)CommonReflectionUtil.ReadField(this._fi_PipelineRuntime_s_ApplicationContext, null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002AAC File Offset: 0x00000CAC
		public HttpModuleCollection GetIntegratedModuleCollection(HttpApplication target, IntPtr appContext)
		{
			Func<IntPtr, HttpModuleCollection> func = CommonReflectionUtil.MakeDelegate<Func<IntPtr, HttpModuleCollection>>(target, this._mi_HttpApplication_GetModuleCollection);
			return func(appContext);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public HttpModuleCollection BuildIntegratedModuleCollection(HttpApplication target, IList moduleList)
		{
			Type delegateType = typeof(Func<, >).MakeGenericType(new Type[]
			{
				this._type_ListOfModuleConfigurationInfo,
				typeof(HttpModuleCollection)
			});
			Delegate @delegate = CommonReflectionUtil.MakeDelegate(delegateType, target, this._mi_HttpApplication_BuildIntegratedModuleCollection);
			return (HttpModuleCollection)@delegate.DynamicInvoke(new object[]
			{
				moduleList
			});
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002B30 File Offset: 0x00000D30
		public void AddModuleToCollection(HttpModuleCollection target, string name, IHttpModule m)
		{
			Action<string, IHttpModule> action = CommonReflectionUtil.MakeDelegate<Action<string, IHttpModule>>(target, this._mi_HttpModuleCollection_AddModule);
			action(name, m);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002B52 File Offset: 0x00000D52
		private DynamicModuleReflectionUtil()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002B5C File Offset: 0x00000D5C
		private static DynamicModuleReflectionUtil GetInstance()
		{
			DynamicModuleReflectionUtil result;
			try
			{
				if (DynamicModuleReflectionUtil.Fx45RegisterModuleDelegate != null)
				{
					result = null;
				}
				else
				{
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil = new DynamicModuleReflectionUtil();
					MethodInfo method = typeof(BuildManager).GetMethod("ThrowIfPreAppStartNotRunning", BindingFlags.Static | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
					dynamicModuleReflectionUtil.ThrowIfPreAppStartNotRunning = CommonReflectionUtil.MakeDelegate<Action>(method);
					CommonReflectionUtil.Assert(dynamicModuleReflectionUtil.ThrowIfPreAppStartNotRunning != null);
					Type type = CommonAssemblies.SystemWeb.GetType("System.Web.Configuration.RuntimeConfig");
					MethodInfo method2 = type.GetMethod("GetAppConfig", BindingFlags.Static | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
					dynamicModuleReflectionUtil.GetAppConfig = CommonReflectionUtil.MakeDelegate<Func<object>>(method2);
					CommonReflectionUtil.Assert(dynamicModuleReflectionUtil.GetAppConfig != null);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil2 = dynamicModuleReflectionUtil;
					Type containingType = type;
					string methodName = "get_HttpModules";
					bool isStatic = false;
					Type[] emptyTypes = Type.EmptyTypes;
					Type typeFromHandle = typeof(HttpModulesSection);
					dynamicModuleReflectionUtil2._mi_RuntimeConfig_getHttpModules = CommonReflectionUtil.FindMethod(containingType, methodName, isStatic, emptyTypes, typeFromHandle);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil3 = dynamicModuleReflectionUtil;
					Type typeFromHandle2 = typeof(ConfigurationElementCollection);
					string fieldName = "bReadOnly";
					bool isStatic2 = false;
					Type typeFromHandle3 = typeof(bool);
					dynamicModuleReflectionUtil3._fi_ConfigurationElementCollection_bReadOnly = CommonReflectionUtil.FindField(typeFromHandle2, fieldName, isStatic2, typeFromHandle3);
					Type type2 = CommonAssemblies.SystemWeb.GetType("System.Web.ModuleConfigurationInfo");
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil4 = dynamicModuleReflectionUtil;
					Type type3 = type2;
					bool isStatic3 = false;
					Type[] argumentTypes = new Type[]
					{
						typeof(string),
						typeof(string),
						typeof(string)
					};
					dynamicModuleReflectionUtil4._ci_ModuleConfigurationInfo = CommonReflectionUtil.FindConstructor(type3, isStatic3, argumentTypes);
					Type type4 = typeof(List<>).MakeGenericType(new Type[]
					{
						type2
					});
					dynamicModuleReflectionUtil._type_ListOfModuleConfigurationInfo = type4;
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil5 = dynamicModuleReflectionUtil;
					Type type5 = type4;
					bool isStatic4 = false;
					Type[] emptyTypes2 = Type.EmptyTypes;
					dynamicModuleReflectionUtil5._ci_ListOfModuleConfigurationInfo = CommonReflectionUtil.FindConstructor(type5, isStatic4, emptyTypes2);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil6 = dynamicModuleReflectionUtil;
					Type typeFromHandle4 = typeof(HttpApplication);
					string fieldName2 = "_moduleConfigInfo";
					bool isStatic5 = true;
					Type fieldType = type4;
					dynamicModuleReflectionUtil6._fi_HttpApplication_moduleConfigInfo = CommonReflectionUtil.FindField(typeFromHandle4, fieldName2, isStatic5, fieldType);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil7 = dynamicModuleReflectionUtil;
					Type typeFromHandle5 = typeof(HttpApplication);
					string fieldName3 = "_moduleCollection";
					bool isStatic6 = false;
					Type typeFromHandle6 = typeof(HttpModuleCollection);
					dynamicModuleReflectionUtil7._fi_HttpApplication_moduleCollection = CommonReflectionUtil.FindField(typeFromHandle5, fieldName3, isStatic6, typeFromHandle6);
					Type type6 = CommonAssemblies.SystemWeb.GetType("System.Web.Hosting.PipelineRuntime");
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil8 = dynamicModuleReflectionUtil;
					Type containingType2 = type6;
					string fieldName4 = "s_ApplicationContext";
					bool isStatic7 = true;
					Type typeFromHandle7 = typeof(IntPtr);
					dynamicModuleReflectionUtil8._fi_PipelineRuntime_s_ApplicationContext = CommonReflectionUtil.FindField(containingType2, fieldName4, isStatic7, typeFromHandle7);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil9 = dynamicModuleReflectionUtil;
					Type typeFromHandle8 = typeof(HttpApplication);
					string methodName2 = "GetModuleCollection";
					bool isStatic8 = false;
					Type[] argumentTypes2 = new Type[]
					{
						typeof(IntPtr)
					};
					Type typeFromHandle9 = typeof(HttpModuleCollection);
					dynamicModuleReflectionUtil9._mi_HttpApplication_GetModuleCollection = CommonReflectionUtil.FindMethod(typeFromHandle8, methodName2, isStatic8, argumentTypes2, typeFromHandle9);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil10 = dynamicModuleReflectionUtil;
					Type typeFromHandle10 = typeof(HttpApplication);
					string methodName3 = "BuildIntegratedModuleCollection";
					bool isStatic9 = false;
					Type[] argumentTypes3 = new Type[]
					{
						type4
					};
					Type typeFromHandle11 = typeof(HttpModuleCollection);
					dynamicModuleReflectionUtil10._mi_HttpApplication_BuildIntegratedModuleCollection = CommonReflectionUtil.FindMethod(typeFromHandle10, methodName3, isStatic9, argumentTypes3, typeFromHandle11);
					DynamicModuleReflectionUtil dynamicModuleReflectionUtil11 = dynamicModuleReflectionUtil;
					Type typeFromHandle12 = typeof(HttpModuleCollection);
					string methodName4 = "AddModule";
					bool isStatic10 = false;
					Type[] argumentTypes4 = new Type[]
					{
						typeof(string),
						typeof(IHttpModule)
					};
					Type typeFromHandle13 = typeof(void);
					dynamicModuleReflectionUtil11._mi_HttpModuleCollection_AddModule = CommonReflectionUtil.FindMethod(typeFromHandle12, methodName4, isStatic10, argumentTypes4, typeFromHandle13);
					result = dynamicModuleReflectionUtil;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000017 RID: 23
		public static readonly Action<Type> Fx45RegisterModuleDelegate = DynamicModuleReflectionUtil.GetFx45RegisterModuleDelegate();

		// Token: 0x04000018 RID: 24
		private MethodInfo _mi_RuntimeConfig_getHttpModules;

		// Token: 0x04000019 RID: 25
		private FieldInfo _fi_ConfigurationElementCollection_bReadOnly;

		// Token: 0x0400001A RID: 26
		private ConstructorInfo _ci_ModuleConfigurationInfo;

		// Token: 0x0400001B RID: 27
		private ConstructorInfo _ci_ListOfModuleConfigurationInfo;

		// Token: 0x0400001C RID: 28
		private FieldInfo _fi_HttpApplication_moduleConfigInfo;

		// Token: 0x0400001D RID: 29
		private FieldInfo _fi_HttpApplication_moduleCollection;

		// Token: 0x0400001E RID: 30
		private FieldInfo _fi_PipelineRuntime_s_ApplicationContext;

		// Token: 0x0400001F RID: 31
		private MethodInfo _mi_HttpApplication_GetModuleCollection;

		// Token: 0x04000020 RID: 32
		private MethodInfo _mi_HttpApplication_BuildIntegratedModuleCollection;

		// Token: 0x04000021 RID: 33
		private Type _type_ListOfModuleConfigurationInfo;

		// Token: 0x04000022 RID: 34
		private MethodInfo _mi_HttpModuleCollection_AddModule;

		// Token: 0x04000023 RID: 35
		public static readonly DynamicModuleReflectionUtil Instance = DynamicModuleReflectionUtil.GetInstance();
	}
}
