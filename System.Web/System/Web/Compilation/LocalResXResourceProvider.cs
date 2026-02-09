using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x02000848 RID: 2120
	internal class LocalResXResourceProvider : BaseResXResourceProvider
	{
		// Token: 0x060064B5 RID: 25781 RVA: 0x0016099D File Offset: 0x0015EB9D
		internal LocalResXResourceProvider(VirtualPath virtualPath)
		{
			this._virtualPath = virtualPath;
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x001609AC File Offset: 0x0015EBAC
		protected override ResourceManager CreateResourceManager()
		{
			Assembly localResourceAssembly = this.GetLocalResourceAssembly();
			if (localResourceAssembly != null)
			{
				string fileName = this._virtualPath.FileName;
				return new ResourceManager(fileName, localResourceAssembly)
				{
					IgnoreCase = true
				};
			}
			throw new InvalidOperationException(SR.GetString("ResourceExpresionBuilder_PageResourceNotFound"));
		}

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x060064B7 RID: 25783 RVA: 0x001609FC File Offset: 0x0015EBFC
		public override IResourceReader ResourceReader
		{
			get
			{
				Assembly localResourceAssembly = this.GetLocalResourceAssembly();
				if (localResourceAssembly == null)
				{
					return null;
				}
				string text = this._virtualPath.FileName + ".resources";
				text = text.ToLower(CultureInfo.InvariantCulture);
				Stream manifestResourceStream = localResourceAssembly.GetManifestResourceStream(text);
				if (manifestResourceStream == null)
				{
					return null;
				}
				return new ResourceReader(manifestResourceStream);
			}
		}

		// Token: 0x060064B8 RID: 25784 RVA: 0x00160A50 File Offset: 0x0015EC50
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Assembly GetLocalResourceAssembly()
		{
			VirtualPath parent = this._virtualPath.Parent;
			string localResourcesAssemblyName = BuildManager.GetLocalResourcesAssemblyName(parent);
			BuildResult buildResultFromCache = BuildManager.GetBuildResultFromCache(localResourcesAssemblyName);
			if (buildResultFromCache != null)
			{
				return ((BuildResultCompiledAssembly)buildResultFromCache).ResultAssembly;
			}
			return null;
		}

		// Token: 0x040033F3 RID: 13299
		private VirtualPath _virtualPath;
	}
}
