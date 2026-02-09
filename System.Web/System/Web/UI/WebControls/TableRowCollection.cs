using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004EC RID: 1260
	[Editor("System.Web.UI.Design.WebControls.TableRowsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class TableRowCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003ED5 RID: 16085 RVA: 0x000CA16D File Offset: 0x000C836D
		internal TableRowCollection(Table owner)
		{
			this.owner = owner;
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x000CA17C File Offset: 0x000C837C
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

		// Token: 0x17001252 RID: 4690
		public TableRow this[int index]
		{
			get
			{
				return (TableRow)this.owner.Controls[index];
			}
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x000CA1B5 File Offset: 0x000C83B5
		public int Add(TableRow row)
		{
			this.AddAt(-1, row);
			return this.owner.Controls.Count - 1;
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x000CA1D1 File Offset: 0x000C83D1
		public void AddAt(int index, TableRow row)
		{
			this.owner.Controls.AddAt(index, row);
			if (row.TableSection != TableRowSection.TableBody)
			{
				this.owner.HasRowSections = true;
			}
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x000CA1FC File Offset: 0x000C83FC
		public void AddRange(TableRow[] rows)
		{
			if (rows == null)
			{
				throw new ArgumentNullException("rows");
			}
			foreach (TableRow row in rows)
			{
				this.Add(row);
			}
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x000CA233 File Offset: 0x000C8433
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
				this.owner.HasRowSections = false;
			}
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x000CA25E File Offset: 0x000C845E
		public int GetRowIndex(TableRow row)
		{
			if (this.owner.HasControls())
			{
				return this.owner.Controls.IndexOf(row);
			}
			return -1;
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x000CA280 File Offset: 0x000C8480
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x000CA294 File Offset: 0x000C8494
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x000CA2C4 File Offset: 0x000C84C4
		public void Remove(TableRow row)
		{
			this.owner.Controls.Remove(row);
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x000CA2D7 File Offset: 0x000C84D7
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		// Token: 0x17001256 RID: 4694
		object IList.this[int index]
		{
			get
			{
				return this.owner.Controls[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, (TableRow)value);
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x000CA313 File Offset: 0x000C8513
		int IList.Add(object o)
		{
			return this.Add((TableRow)o);
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x000CA321 File Offset: 0x000C8521
		bool IList.Contains(object o)
		{
			return this.owner.Controls.Contains((TableRow)o);
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x000CA339 File Offset: 0x000C8539
		int IList.IndexOf(object o)
		{
			return this.owner.Controls.IndexOf((TableRow)o);
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x000CA351 File Offset: 0x000C8551
		void IList.Insert(int index, object o)
		{
			this.AddAt(index, (TableRow)o);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x000CA360 File Offset: 0x000C8560
		void IList.Remove(object o)
		{
			this.Remove((TableRow)o);
		}

		// Token: 0x04002419 RID: 9241
		private Table owner;
	}
}
