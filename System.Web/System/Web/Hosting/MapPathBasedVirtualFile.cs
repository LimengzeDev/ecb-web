using System;
using System.IO;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007CF RID: 1999
	internal class MapPathBasedVirtualFile : VirtualFile
	{
		// Token: 0x06006010 RID: 24592 RVA: 0x0014BD51 File Offset: 0x00149F51
		internal MapPathBasedVirtualFile(string virtualPath) : base(virtualPath)
		{
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x0014BD5A File Offset: 0x00149F5A
		internal MapPathBasedVirtualFile(string virtualPath, string physicalPath, FindFileData ffd) : base(virtualPath)
		{
			this._physicalPath = physicalPath;
			this._ffd = ffd;
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x0014BD71 File Offset: 0x00149F71
		private void EnsureFileInfoObtained()
		{
			if (this._physicalPath == null)
			{
				this._physicalPath = HostingEnvironment.MapPathInternal(base.VirtualPath);
				FindFileData.FindFile(this._physicalPath, out this._ffd);
			}
		}

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x06006013 RID: 24595 RVA: 0x0014BD9E File Offset: 0x00149F9E
		public override string Name
		{
			get
			{
				this.EnsureFileInfoObtained();
				if (this._ffd == null)
				{
					return base.Name;
				}
				return this._ffd.FileNameLong;
			}
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x0014BDC0 File Offset: 0x00149FC0
		public override Stream Open()
		{
			this.EnsureFileInfoObtained();
			TimeStampChecker.AddFile(base.VirtualPath, this._physicalPath);
			return new FileStream(this._physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x06006015 RID: 24597 RVA: 0x0014BDE7 File Offset: 0x00149FE7
		internal string PhysicalPath
		{
			get
			{
				this.EnsureFileInfoObtained();
				return this._physicalPath;
			}
		}

		// Token: 0x04003233 RID: 12851
		private string _physicalPath;

		// Token: 0x04003234 RID: 12852
		private FindFileData _ffd;
	}
}
