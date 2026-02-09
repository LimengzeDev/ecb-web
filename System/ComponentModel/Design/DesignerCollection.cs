using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005DB RID: 1499
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerCollection : ICollection, IEnumerable
	{
		// Token: 0x060037B1 RID: 14257 RVA: 0x000F0312 File Offset: 0x000EE512
		public DesignerCollection(IDesignerHost[] designers)
		{
			if (designers != null)
			{
				this.designers = new ArrayList(designers);
				return;
			}
			this.designers = new ArrayList();
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x000F0335 File Offset: 0x000EE535
		public DesignerCollection(IList designers)
		{
			this.designers = designers;
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060037B3 RID: 14259 RVA: 0x000F0344 File Offset: 0x000EE544
		public int Count
		{
			get
			{
				return this.designers.Count;
			}
		}

		// Token: 0x17000D5E RID: 3422
		public virtual IDesignerHost this[int index]
		{
			get
			{
				return (IDesignerHost)this.designers[index];
			}
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000F0364 File Offset: 0x000EE564
		public IEnumerator GetEnumerator()
		{
			return this.designers.GetEnumerator();
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x000F0371 File Offset: 0x000EE571
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x060037B7 RID: 14263 RVA: 0x000F0379 File Offset: 0x000EE579
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x060037B8 RID: 14264 RVA: 0x000F037C File Offset: 0x000EE57C
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x000F037F File Offset: 0x000EE57F
		void ICollection.CopyTo(Array array, int index)
		{
			this.designers.CopyTo(array, index);
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000F038E File Offset: 0x000EE58E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04002AE0 RID: 10976
		private IList designers;
	}
}
