using System;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000800 RID: 2048
	internal class ApplicationBrowserCapabilitiesBuildProvider : BuildProvider
	{
		// Token: 0x060061CE RID: 25038 RVA: 0x00156004 File Offset: 0x00154204
		internal ApplicationBrowserCapabilitiesBuildProvider()
		{
			this._codeGenerator = new ApplicationBrowserCapabilitiesCodeGenerator(this);
		}

		// Token: 0x060061CF RID: 25039 RVA: 0x00156018 File Offset: 0x00154218
		internal void AddFile(string virtualPath)
		{
			string filePath = HostingEnvironment.MapPathInternal(virtualPath);
			this._codeGenerator.AddFile(filePath);
		}

		// Token: 0x060061D0 RID: 25040 RVA: 0x00156038 File Offset: 0x00154238
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			this._codeGenerator.GenerateCode(assemblyBuilder);
		}

		// Token: 0x040032D5 RID: 13013
		private ApplicationBrowserCapabilitiesCodeGenerator _codeGenerator;
	}
}
