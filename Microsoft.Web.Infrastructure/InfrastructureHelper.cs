using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Reflection;
using System.Security;
using System.Web;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x02000020 RID: 32
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class InfrastructureHelper
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00004154 File Offset: 0x00002354
		[SecuritySafeCritical]
		public static void UnloadAppDomain()
		{
			if (AppDomain.CurrentDomain.IsHomogenous && AppDomain.CurrentDomain.IsFullyTrusted)
			{
				HttpRuntime.UnloadAppDomain();
				return;
			}
			InfrastructureHelper.HttpRuntimeReflectionUtil instance = InfrastructureHelper.HttpRuntimeReflectionUtil.Instance;
			if (instance != null)
			{
				instance.SetUserForcedShutdown();
				instance.ShutdownAppDomain(ApplicationShutdownReason.UnloadAppDomainCalled, "User code called UnloadAppDomain");
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000041A5 File Offset: 0x000023A5
		[SecuritySafeCritical]
		public static bool IsCodeDomDefinedExtension(string extension)
		{
			return CodeDomProvider.IsDefinedExtension(extension);
		}

		// Token: 0x02000021 RID: 33
		[SecurityCritical]
		private sealed class HttpRuntimeReflectionUtil
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600009A RID: 154 RVA: 0x000041AD File Offset: 0x000023AD
			// (set) Token: 0x0600009B RID: 155 RVA: 0x000041B5 File Offset: 0x000023B5
			public Action SetUserForcedShutdown { get; private set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600009C RID: 156 RVA: 0x000041BE File Offset: 0x000023BE
			// (set) Token: 0x0600009D RID: 157 RVA: 0x000041C6 File Offset: 0x000023C6
			public Func<ApplicationShutdownReason, string, bool> ShutdownAppDomain { get; private set; }

			// Token: 0x0600009E RID: 158 RVA: 0x000041CF File Offset: 0x000023CF
			private HttpRuntimeReflectionUtil()
			{
			}

			// Token: 0x0600009F RID: 159 RVA: 0x000041D8 File Offset: 0x000023D8
			private static InfrastructureHelper.HttpRuntimeReflectionUtil GetInstance()
			{
				InfrastructureHelper.HttpRuntimeReflectionUtil result;
				try
				{
					InfrastructureHelper.HttpRuntimeReflectionUtil httpRuntimeReflectionUtil = new InfrastructureHelper.HttpRuntimeReflectionUtil();
					Type typeFromHandle = typeof(HttpRuntime);
					string methodName = "SetUserForcedShutdown";
					bool isStatic = true;
					Type[] emptyTypes = Type.EmptyTypes;
					Type typeFromHandle2 = typeof(void);
					MethodInfo method = CommonReflectionUtil.FindMethod(typeFromHandle, methodName, isStatic, emptyTypes, typeFromHandle2);
					httpRuntimeReflectionUtil.SetUserForcedShutdown = CommonReflectionUtil.MakeDelegate<Action>(method);
					CommonReflectionUtil.Assert(httpRuntimeReflectionUtil.SetUserForcedShutdown != null);
					Type typeFromHandle3 = typeof(HttpRuntime);
					string methodName2 = "ShutdownAppDomain";
					bool isStatic2 = true;
					Type[] argumentTypes = new Type[]
					{
						typeof(ApplicationShutdownReason),
						typeof(string)
					};
					Type typeFromHandle4 = typeof(bool);
					MethodInfo method2 = CommonReflectionUtil.FindMethod(typeFromHandle3, methodName2, isStatic2, argumentTypes, typeFromHandle4);
					httpRuntimeReflectionUtil.ShutdownAppDomain = CommonReflectionUtil.MakeDelegate<Func<ApplicationShutdownReason, string, bool>>(method2);
					CommonReflectionUtil.Assert(httpRuntimeReflectionUtil.ShutdownAppDomain != null);
					result = httpRuntimeReflectionUtil;
				}
				catch
				{
					result = null;
				}
				return result;
			}

			// Token: 0x04000056 RID: 86
			public static readonly InfrastructureHelper.HttpRuntimeReflectionUtil Instance = InfrastructureHelper.HttpRuntimeReflectionUtil.GetInstance();
		}
	}
}
