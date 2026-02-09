using System;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007E7 RID: 2023
	internal class SimpleApplicationHost : MarshalByRefObject, IApplicationHost
	{
		// Token: 0x0600608E RID: 24718 RVA: 0x0014D904 File Offset: 0x0014BB04
		internal SimpleApplicationHost(VirtualPath virtualPath, string physicalPath)
		{
			if (string.IsNullOrEmpty(physicalPath))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("physicalPath");
			}
			if (FileUtil.IsSuspiciousPhysicalPath(physicalPath))
			{
				throw ExceptionUtil.ParameterInvalid(physicalPath);
			}
			this._appVirtualPath = virtualPath;
			this._appPhysicalPath = (StringUtil.StringEndsWith(physicalPath, "\\") ? physicalPath : (physicalPath + "\\"));
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x0014D961 File Offset: 0x0014BB61
		public string GetVirtualPath()
		{
			return this._appVirtualPath.VirtualPathString;
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x0014D96E File Offset: 0x0014BB6E
		string IApplicationHost.GetPhysicalPath()
		{
			return this._appPhysicalPath;
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x0014D976 File Offset: 0x0014BB76
		IConfigMapPathFactory IApplicationHost.GetConfigMapPathFactory()
		{
			return new SimpleConfigMapPathFactory();
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x0002E6C6 File Offset: 0x0002C8C6
		IntPtr IApplicationHost.GetConfigToken()
		{
			return IntPtr.Zero;
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x0014D97D File Offset: 0x0014BB7D
		string IApplicationHost.GetSiteName()
		{
			return WebConfigurationHost.DefaultSiteName;
		}

		// Token: 0x06006095 RID: 24725 RVA: 0x0014D984 File Offset: 0x0014BB84
		string IApplicationHost.GetSiteID()
		{
			return "1";
		}

		// Token: 0x06006096 RID: 24726 RVA: 0x00003A85 File Offset: 0x00001C85
		public void MessageReceived()
		{
		}

		// Token: 0x0400325B RID: 12891
		private VirtualPath _appVirtualPath;

		// Token: 0x0400325C RID: 12892
		private string _appPhysicalPath;
	}
}
