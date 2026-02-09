using System;
using System.Collections;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000852 RID: 2130
	internal class GlobalPageThemeBuildProvider : PageThemeBuildProvider
	{
		// Token: 0x06006509 RID: 25865 RVA: 0x00162CAE File Offset: 0x00160EAE
		internal GlobalPageThemeBuildProvider(VirtualPath virtualDirPath) : base(virtualDirPath)
		{
			this._virtualDirPath = virtualDirPath;
		}

		// Token: 0x17001C6A RID: 7274
		// (get) Token: 0x0600650A RID: 25866 RVA: 0x00162CBE File Offset: 0x00160EBE
		internal override string AssemblyNamePrefix
		{
			get
			{
				return "App_GlobalTheme_";
			}
		}

		// Token: 0x17001C6B RID: 7275
		// (get) Token: 0x0600650B RID: 25867 RVA: 0x00162CC8 File Offset: 0x00160EC8
		public override ICollection VirtualPathDependencies
		{
			get
			{
				ICollection virtualPathDependencies = base.VirtualPathDependencies;
				string fileName = this._virtualDirPath.FileName;
				CaseInsensitiveStringSet caseInsensitiveStringSet = new CaseInsensitiveStringSet();
				caseInsensitiveStringSet.AddCollection(virtualPathDependencies);
				string text = UrlPath.SimpleCombine(HttpRuntime.AppDomainAppVirtualPathString, "App_Themes");
				string text2 = text + "/" + fileName;
				if (HostingEnvironment.VirtualPathProvider.DirectoryExists(text2))
				{
					caseInsensitiveStringSet.Add(text2);
				}
				else
				{
					caseInsensitiveStringSet.Add(text);
				}
				return caseInsensitiveStringSet;
			}
		}

		// Token: 0x04003418 RID: 13336
		private VirtualPath _virtualDirPath;
	}
}
