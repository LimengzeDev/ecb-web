using System;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x020006F0 RID: 1776
	internal class HostingPreferredMapPath : IConfigMapPath
	{
		// Token: 0x0600554D RID: 21837 RVA: 0x0012A694 File Offset: 0x00128894
		internal static IConfigMapPath GetInstance()
		{
			IConfigMapPath instance = IISMapPath.GetInstance();
			IConfigMapPath configMapPath = HostingEnvironment.ConfigMapPath;
			if (configMapPath == null || instance.GetType() == configMapPath.GetType())
			{
				return instance;
			}
			return new HostingPreferredMapPath(instance, configMapPath);
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x0012A6CC File Offset: 0x001288CC
		private HostingPreferredMapPath(IConfigMapPath iisConfigMapPath, IConfigMapPath hostingConfigMapPath)
		{
			this._iisConfigMapPath = iisConfigMapPath;
			this._hostingConfigMapPath = hostingConfigMapPath;
		}

		// Token: 0x0600554F RID: 21839 RVA: 0x0012A6E4 File Offset: 0x001288E4
		public string GetMachineConfigFilename()
		{
			string machineConfigFilename = this._hostingConfigMapPath.GetMachineConfigFilename();
			if (string.IsNullOrEmpty(machineConfigFilename))
			{
				machineConfigFilename = this._iisConfigMapPath.GetMachineConfigFilename();
			}
			return machineConfigFilename;
		}

		// Token: 0x06005550 RID: 21840 RVA: 0x0012A714 File Offset: 0x00128914
		public string GetRootWebConfigFilename()
		{
			string rootWebConfigFilename = this._hostingConfigMapPath.GetRootWebConfigFilename();
			if (string.IsNullOrEmpty(rootWebConfigFilename))
			{
				rootWebConfigFilename = this._iisConfigMapPath.GetRootWebConfigFilename();
			}
			return rootWebConfigFilename;
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x0012A742 File Offset: 0x00128942
		public void GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this._hostingConfigMapPath.GetPathConfigFilename(siteID, path, out directory, out baseName);
			if (string.IsNullOrEmpty(directory))
			{
				this._iisConfigMapPath.GetPathConfigFilename(siteID, path, out directory, out baseName);
			}
		}

		// Token: 0x06005552 RID: 21842 RVA: 0x0012A76D File Offset: 0x0012896D
		public void GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			this._hostingConfigMapPath.GetDefaultSiteNameAndID(out siteName, out siteID);
			if (string.IsNullOrEmpty(siteID))
			{
				this._iisConfigMapPath.GetDefaultSiteNameAndID(out siteName, out siteID);
			}
		}

		// Token: 0x06005553 RID: 21843 RVA: 0x0012A792 File Offset: 0x00128992
		public void ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			this._hostingConfigMapPath.ResolveSiteArgument(siteArgument, out siteName, out siteID);
			if (string.IsNullOrEmpty(siteID))
			{
				this._iisConfigMapPath.ResolveSiteArgument(siteArgument, out siteName, out siteID);
			}
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x0012A7BC File Offset: 0x001289BC
		public string MapPath(string siteID, string path)
		{
			string text = this._hostingConfigMapPath.MapPath(siteID, path);
			if (string.IsNullOrEmpty(text))
			{
				text = this._iisConfigMapPath.MapPath(siteID, path);
			}
			return text;
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x0012A7F0 File Offset: 0x001289F0
		public string GetAppPathForPath(string siteID, string path)
		{
			string appPathForPath = this._hostingConfigMapPath.GetAppPathForPath(siteID, path);
			if (appPathForPath == null)
			{
				appPathForPath = this._iisConfigMapPath.GetAppPathForPath(siteID, path);
			}
			return appPathForPath;
		}

		// Token: 0x04002CB6 RID: 11446
		private IConfigMapPath _iisConfigMapPath;

		// Token: 0x04002CB7 RID: 11447
		private IConfigMapPath _hostingConfigMapPath;
	}
}
