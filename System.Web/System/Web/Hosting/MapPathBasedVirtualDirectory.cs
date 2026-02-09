using System;
using System.Collections;

namespace System.Web.Hosting
{
	// Token: 0x020007D0 RID: 2000
	internal class MapPathBasedVirtualDirectory : VirtualDirectory
	{
		// Token: 0x06006016 RID: 24598 RVA: 0x0014BDF5 File Offset: 0x00149FF5
		public MapPathBasedVirtualDirectory(string virtualPath) : base(virtualPath)
		{
		}

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x06006017 RID: 24599 RVA: 0x0014BDFE File Offset: 0x00149FFE
		public override IEnumerable Directories
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.Directories);
			}
		}

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x06006018 RID: 24600 RVA: 0x0014BE11 File Offset: 0x0014A011
		public override IEnumerable Files
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.Files);
			}
		}

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x06006019 RID: 24601 RVA: 0x0014BE24 File Offset: 0x0014A024
		public override IEnumerable Children
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.All);
			}
		}
	}
}
