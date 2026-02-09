using System;

namespace System.Web.Hosting
{
	// Token: 0x020007EB RID: 2027
	public abstract class VirtualFileBase : MarshalByRefObject
	{
		// Token: 0x060060DA RID: 24794 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x060060DB RID: 24795 RVA: 0x0014E09D File Offset: 0x0014C29D
		public virtual string Name
		{
			get
			{
				return this._virtualPath.FileName;
			}
		}

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x060060DC RID: 24796 RVA: 0x0014E0AA File Offset: 0x0014C2AA
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x060060DD RID: 24797 RVA: 0x0014E0B7 File Offset: 0x0014C2B7
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x060060DE RID: 24798
		public abstract bool IsDirectory { get; }

		// Token: 0x04003266 RID: 12902
		internal VirtualPath _virtualPath;
	}
}
