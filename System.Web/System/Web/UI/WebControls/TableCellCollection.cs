using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004E5 RID: 1253
	[Editor("System.Web.UI.Design.WebControls.TableCellsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class TableCellCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003E99 RID: 16025 RVA: 0x000C9940 File Offset: 0x000C7B40
		internal TableCellCollection(TableRow owner)
		{
			this.owner = owner;
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06003E9A RID: 16026 RVA: 0x000C994F File Offset: 0x000C7B4F
		public int Count
		{
			get
			{
				if (this.owner.HasControls())
				{
					return this.owner.Controls.Count;
				}
				return 0;
			}
		}

		// Token: 0x1700123F RID: 4671
		public TableCell this[int index]
		{
			get
			{
				return (TableCell)this.owner.Controls[index];
			}
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x000C9988 File Offset: 0x000C7B88
		public int Add(TableCell cell)
		{
			this.AddAt(-1, cell);
			return this.owner.Controls.Count - 1;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x000C99A4 File Offset: 0x000C7BA4
		public void AddAt(int index, TableCell cell)
		{
			this.owner.Controls.AddAt(index, cell);
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x000C99B8 File Offset: 0x000C7BB8
		public void AddRange(TableCell[] cells)
		{
			if (cells == null)
			{
				throw new ArgumentNullException("cells");
			}
			foreach (TableCell cell in cells)
			{
				this.Add(cell);
			}
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x000C99EF File Offset: 0x000C7BEF
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
			}
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x000C9A0E File Offset: 0x000C7C0E
		public int GetCellIndex(TableCell cell)
		{
			if (this.owner.HasControls())
			{
				return this.owner.Controls.IndexOf(cell);
			}
			return -1;
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x000C9A30 File Offset: 0x000C7C30
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x000C9A44 File Offset: 0x000C7C44
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x000C9A74 File Offset: 0x000C7C74
		public void Remove(TableCell cell)
		{
			this.owner.Controls.Remove(cell);
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x000C9A87 File Offset: 0x000C7C87
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		// Token: 0x17001243 RID: 4675
		object IList.this[int index]
		{
			get
			{
				return this.owner.Controls[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, (TableCell)value);
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x000C9AC3 File Offset: 0x000C7CC3
		int IList.Add(object o)
		{
			return this.Add((TableCell)o);
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x000C9AD1 File Offset: 0x000C7CD1
		bool IList.Contains(object o)
		{
			return this.owner.Controls.Contains((TableCell)o);
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x000C9AE9 File Offset: 0x000C7CE9
		int IList.IndexOf(object o)
		{
			return this.owner.Controls.IndexOf((TableCell)o);
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x000C9B01 File Offset: 0x000C7D01
		void IList.Insert(int index, object o)
		{
			this.owner.Controls.AddAt(index, (TableCell)o);
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x000C9B1A File Offset: 0x000C7D1A
		void IList.Remove(object o)
		{
			this.owner.Controls.Remove((TableCell)o);
		}

		// Token: 0x04002410 RID: 9232
		private TableRow owner;
	}
}
