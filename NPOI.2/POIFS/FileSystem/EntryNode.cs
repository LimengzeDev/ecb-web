using System;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200019E RID: 414
	[Serializable]
	public abstract class EntryNode : Entry
	{
		// Token: 0x06000FE7 RID: 4071 RVA: 0x0002A38E File Offset: 0x0002858E
		protected EntryNode(Property property, DirectoryNode parent)
		{
			this._property = property;
			this._parent = parent;
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0002A3A4 File Offset: 0x000285A4
		public Property Property
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0002A3AC File Offset: 0x000285AC
		protected bool IsRoot
		{
			get
			{
				return this._parent == null;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000FEA RID: 4074
		protected abstract bool IsDeleteOK { get; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0002A3B7 File Offset: 0x000285B7
		public string Name
		{
			get
			{
				return this._property.Name;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0002A3C4 File Offset: 0x000285C4
		public virtual bool IsDirectoryEntry
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0002A3C7 File Offset: 0x000285C7
		public virtual bool IsDocumentEntry
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0002A3CA File Offset: 0x000285CA
		public DirectoryEntry Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002A3D4 File Offset: 0x000285D4
		public bool Delete()
		{
			bool result = false;
			if (!this.IsRoot && this.IsDeleteOK)
			{
				result = this._parent.DeleteEntry(this);
			}
			return result;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002A404 File Offset: 0x00028604
		public bool RenameTo(string newName)
		{
			bool result = false;
			if (!this.IsRoot)
			{
				result = this._parent.ChangeName(this.Name, newName);
			}
			return result;
		}

		// Token: 0x040006EF RID: 1775
		private Property _property;

		// Token: 0x040006F0 RID: 1776
		private DirectoryNode _parent;
	}
}
