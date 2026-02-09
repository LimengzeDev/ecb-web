using System;
using System.Reflection;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000816 RID: 2070
	internal class BuildResultResourceAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x06006338 RID: 25400 RVA: 0x0015B723 File Offset: 0x00159923
		internal BuildResultResourceAssembly()
		{
		}

		// Token: 0x06006339 RID: 25401 RVA: 0x0015BB94 File Offset: 0x00159D94
		internal BuildResultResourceAssembly(Assembly a) : base(a)
		{
		}

		// Token: 0x0600633A RID: 25402 RVA: 0x0015BB9D File Offset: 0x00159D9D
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultResourceAssembly;
		}

		// Token: 0x0600633B RID: 25403 RVA: 0x0015BBA4 File Offset: 0x00159DA4
		internal override string ComputeSourceDependenciesHashCode(VirtualPath virtualPath)
		{
			if (virtualPath == null)
			{
				virtualPath = base.VirtualPath;
			}
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddResourcesDirectory(virtualPath.MapPathInternal());
			return hashCodeCombiner.CombinedHashString;
		}

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x0600633C RID: 25404 RVA: 0x0015BBDA File Offset: 0x00159DDA
		// (set) Token: 0x0600633D RID: 25405 RVA: 0x0015BBE8 File Offset: 0x00159DE8
		internal string ResourcesDependenciesHash
		{
			get
			{
				this.EnsureResourcesDependenciesHashComputed();
				return this._resourcesDependenciesHash;
			}
			set
			{
				this._resourcesDependenciesHash = value;
			}
		}

		// Token: 0x0600633E RID: 25406 RVA: 0x0015BBF1 File Offset: 0x00159DF1
		private void EnsureResourcesDependenciesHashComputed()
		{
			if (this._resourcesDependenciesHash != null)
			{
				return;
			}
			this._resourcesDependenciesHash = HashCodeCombiner.GetDirectoryHash(base.VirtualPath);
		}

		// Token: 0x0600633F RID: 25407 RVA: 0x0015BC0D File Offset: 0x00159E0D
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResourcesDependenciesHash = pfr.GetAttribute("resHash");
		}

		// Token: 0x06006340 RID: 25408 RVA: 0x0015BC27 File Offset: 0x00159E27
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("resHash", this.ResourcesDependenciesHash);
		}

		// Token: 0x04003372 RID: 13170
		private string _resourcesDependenciesHash;
	}
}
