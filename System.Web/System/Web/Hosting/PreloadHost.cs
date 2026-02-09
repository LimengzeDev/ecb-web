using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007D5 RID: 2005
	internal sealed class PreloadHost : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x0600602C RID: 24620 RVA: 0x000475B8 File Offset: 0x000457B8
		public PreloadHost()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x0014C404 File Offset: 0x0014A604
		public void CreateIProcessHostPreloadClientInstanceAndCallPreload(string preloadObjTypeName, string[] paramsForStartupObj)
		{
			using (new ApplicationImpersonationContext())
			{
				Type type = null;
				try
				{
					type = Type.GetType(preloadObjTypeName, true);
				}
				catch (Exception e)
				{
					throw new InvalidOperationException(Misc.FormatExceptionMessage(e, new string[]
					{
						SR.GetString("Failure_Create_Application_Preload_Provider_Type", new object[]
						{
							preloadObjTypeName
						})
					}));
				}
				if (!typeof(IProcessHostPreloadClient).IsAssignableFrom(type))
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_Application_Preload_Provider_Type", new object[]
					{
						preloadObjTypeName
					}));
				}
				IProcessHostPreloadClient processHostPreloadClient = (IProcessHostPreloadClient)Activator.CreateInstance(type);
				processHostPreloadClient.Preload(paramsForStartupObj);
			}
		}

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x0600602E RID: 24622 RVA: 0x0014343C File Offset: 0x0014163C
		internal Exception InitializationException
		{
			get
			{
				return HttpRuntime.InitializationException;
			}
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x0004777F File Offset: 0x0004597F
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}
	}
}
