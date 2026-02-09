using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x0200025A RID: 602
	public class GridItemCollection : ICollection, IEnumerable
	{
		// Token: 0x06002457 RID: 9303 RVA: 0x000B0D09 File Offset: 0x000AEF09
		internal GridItemCollection(GridItem[] entries)
		{
			if (entries == null)
			{
				this.entries = new GridItem[0];
				return;
			}
			this.entries = entries;
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x000B0D28 File Offset: 0x000AEF28
		public int Count
		{
			get
			{
				return this.entries.Length;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008BF RID: 2239
		public GridItem this[int index]
		{
			get
			{
				return this.entries[index];
			}
		}

		// Token: 0x170008C0 RID: 2240
		public GridItem this[string label]
		{
			get
			{
				foreach (GridItem gridItem in this.entries)
				{
					if (gridItem.Label == label)
					{
						return gridItem;
					}
				}
				return null;
			}
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000B0D73 File Offset: 0x000AEF73
		void ICollection.CopyTo(Array dest, int index)
		{
			if (this.entries.Length != 0)
			{
				Array.Copy(this.entries, 0, dest, index, this.entries.Length);
			}
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000B0D94 File Offset: 0x000AEF94
		public IEnumerator GetEnumerator()
		{
			return this.entries.GetEnumerator();
		}

		// Token: 0x04000F9F RID: 3999
		public static GridItemCollection Empty = new GridItemCollection(new GridItem[0]);

		// Token: 0x04000FA0 RID: 4000
		internal GridItem[] entries;
	}
}
