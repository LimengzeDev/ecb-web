using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x0200079F RID: 1951
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class AppManagerAppDomainFactory : IAppManagerAppDomainFactory
	{
		// Token: 0x06005CB6 RID: 23734 RVA: 0x0014076D File Offset: 0x0013E96D
		public AppManagerAppDomainFactory()
		{
			this._appManager = ApplicationManager.GetApplicationManager();
			this._appManager.Open();
		}

		// Token: 0x06005CB7 RID: 23735 RVA: 0x0014078C File Offset: 0x0013E98C
		[return: MarshalAs(UnmanagedType.Interface)]
		public object Create(string appId, string appPath)
		{
			object result;
			try
			{
				if (appPath[0] == '.')
				{
					FileInfo fileInfo = new FileInfo(appPath);
					appPath = fileInfo.FullName;
				}
				if (!StringUtil.StringEndsWith(appPath, '\\'))
				{
					appPath += "\\";
				}
				ISAPIApplicationHost appHost = new ISAPIApplicationHost(appId, appPath, false);
				ISAPIRuntime isapiruntime = (ISAPIRuntime)this._appManager.CreateObjectInternal(appId, typeof(ISAPIRuntime), appHost, false, null);
				isapiruntime.StartProcessing();
				result = new ObjectHandle(isapiruntime);
			}
			catch (Exception ex)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06005CB8 RID: 23736 RVA: 0x00140818 File Offset: 0x0013EA18
		public void Stop()
		{
			this._appManager.Close();
		}

		// Token: 0x06005CB9 RID: 23737 RVA: 0x00140825 File Offset: 0x0013EA25
		internal static string ConstructSimpleAppName(string virtPath, bool isDevEnvironment)
		{
			if (virtPath.Length > 1)
			{
				return virtPath.Substring(1).ToLower(CultureInfo.InvariantCulture).Replace('/', '_');
			}
			if (!BuildManagerHost.InClientBuildManager && isDevEnvironment)
			{
				return "vs";
			}
			return "root";
		}

		// Token: 0x040030CF RID: 12495
		private ApplicationManager _appManager;
	}
}
