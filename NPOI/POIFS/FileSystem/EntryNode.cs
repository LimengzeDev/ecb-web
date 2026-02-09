using System;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200030A RID: 778
	[Serializable]
	public abstract class EntryNode : Entry
	{
		// Token: 0x06001D5F RID: 7519 RVA: 0x00066EFF File Offset: 0x000650FF
		protected EntryNode() : this(null, null)
		{
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00066F09 File Offset: 0x00065109
		protected EntryNode(Property property, DirectoryNode parent)
		{
			this._property = property;
			this._parent = parent;
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x00066F1F File Offset: 0x0006511F
		public Property Property
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x00066F27 File Offset: 0x00065127
		protected bool IsRoot
		{
			get
			{
				return this._parent == null;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001D63 RID: 7523
		protected abstract bool IsDeleteOK { get; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x00066F32 File Offset: 0x00065132
		public string Name
		{
			get
			{
				return this._property.Name;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x00066F3F File Offset: 0x0006513F
		public virtual bool IsDirectoryEntry
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x00066F42 File Offset: 0x00065142
		public virtual bool IsDocumentEntry
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x00066F45 File Offset: 0x00065145
		public DirectoryEntry Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x00066F50 File Offset: 0x00065150
		public bool Delete()
		{
			bool result = false;
			if (!this.IsRoot && this.IsDeleteOK)
			{
				result = this._parent.DeleteEntry(this);
			}
			return result;
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x00066F80 File Offset: 0x00065180
		public bool RenameTo(string newName)
		{
			bool result = false;
			if (!this.IsRoot)
			{
				result = this._parent.ChangeName(this.Name, newName);
			}
			return result;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x00066FAB File Offset: 0x000651AB
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0400109F RID: 4255
		protected Property _property;

		// Token: 0x040010A0 RID: 4256
		protected DirectoryNode _parent;
	}
}
