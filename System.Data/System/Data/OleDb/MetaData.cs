using System;

namespace System.Data.OleDb
{
	// Token: 0x0200024C RID: 588
	internal sealed class MetaData : IComparable
	{
		// Token: 0x06002594 RID: 9620 RVA: 0x00101728 File Offset: 0x00100B28
		int IComparable.CompareTo(object obj)
		{
			if (this.isHidden == (obj as MetaData).isHidden)
			{
				long num = (long)this.ordinal - (long)(obj as MetaData).ordinal;
				if (0L < num)
				{
					return 1;
				}
				if (num >= 0L)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (!this.isHidden)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x00101780 File Offset: 0x00100B80
		internal MetaData()
		{
		}

		// Token: 0x040015E8 RID: 5608
		internal Bindings bindings;

		// Token: 0x040015E9 RID: 5609
		internal ColumnBinding columnBinding;

		// Token: 0x040015EA RID: 5610
		internal string columnName;

		// Token: 0x040015EB RID: 5611
		internal Guid guid;

		// Token: 0x040015EC RID: 5612
		internal int kind;

		// Token: 0x040015ED RID: 5613
		internal IntPtr propid;

		// Token: 0x040015EE RID: 5614
		internal string idname;

		// Token: 0x040015EF RID: 5615
		internal NativeDBType type;

		// Token: 0x040015F0 RID: 5616
		internal IntPtr ordinal;

		// Token: 0x040015F1 RID: 5617
		internal int size;

		// Token: 0x040015F2 RID: 5618
		internal int flags;

		// Token: 0x040015F3 RID: 5619
		internal byte precision;

		// Token: 0x040015F4 RID: 5620
		internal byte scale;

		// Token: 0x040015F5 RID: 5621
		internal bool isAutoIncrement;

		// Token: 0x040015F6 RID: 5622
		internal bool isUnique;

		// Token: 0x040015F7 RID: 5623
		internal bool isKeyColumn;

		// Token: 0x040015F8 RID: 5624
		internal bool isHidden;

		// Token: 0x040015F9 RID: 5625
		internal string baseSchemaName;

		// Token: 0x040015FA RID: 5626
		internal string baseCatalogName;

		// Token: 0x040015FB RID: 5627
		internal string baseTableName;

		// Token: 0x040015FC RID: 5628
		internal string baseColumnName;
	}
}
