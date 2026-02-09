using System;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000485 RID: 1157
	internal class GridEntryCollection : GridItemCollection
	{
		// Token: 0x06004E29 RID: 20009 RVA: 0x001403B6 File Offset: 0x0013E5B6
		public GridEntryCollection(GridEntry owner, GridEntry[] entries) : base(entries)
		{
			this.owner = owner;
		}

		// Token: 0x06004E2A RID: 20010 RVA: 0x001403C8 File Offset: 0x0013E5C8
		public void AddRange(GridEntry[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.entries != null)
			{
				GridEntry[] array = new GridEntry[this.entries.Length + value.Length];
				this.entries.CopyTo(array, 0);
				value.CopyTo(array, this.entries.Length);
				this.entries = array;
				return;
			}
			this.entries = (GridEntry[])value.Clone();
		}

		// Token: 0x06004E2B RID: 20011 RVA: 0x00140432 File Offset: 0x0013E632
		public void Clear()
		{
			this.entries = new GridEntry[0];
		}

		// Token: 0x06004E2C RID: 20012 RVA: 0x00140440 File Offset: 0x0013E640
		public void CopyTo(Array dest, int index)
		{
			this.entries.CopyTo(dest, index);
		}

		// Token: 0x06004E2D RID: 20013 RVA: 0x0014044F File Offset: 0x0013E64F
		internal GridEntry GetEntry(int index)
		{
			return (GridEntry)this.entries[index];
		}

		// Token: 0x06004E2E RID: 20014 RVA: 0x0014045E File Offset: 0x0013E65E
		internal int GetEntry(GridEntry child)
		{
			return Array.IndexOf<GridItem>(this.entries, child);
		}

		// Token: 0x06004E2F RID: 20015 RVA: 0x0014046C File Offset: 0x0013E66C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004E30 RID: 20016 RVA: 0x0014047C File Offset: 0x0013E67C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.owner != null && this.entries != null)
			{
				for (int i = 0; i < this.entries.Length; i++)
				{
					if (this.entries[i] != null)
					{
						((GridEntry)this.entries[i]).Dispose();
						this.entries[i] = null;
					}
				}
				this.entries = new GridEntry[0];
			}
		}

		// Token: 0x06004E31 RID: 20017 RVA: 0x001404E0 File Offset: 0x0013E6E0
		~GridEntryCollection()
		{
			this.Dispose(false);
		}

		// Token: 0x04003335 RID: 13109
		private GridEntry owner;
	}
}
