using System;
using System.Collections;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035C RID: 860
	public sealed class HtmlTableCellCollection : ICollection, IEnumerable
	{
		// Token: 0x060027CB RID: 10187 RVA: 0x000811A8 File Offset: 0x0007F3A8
		internal HtmlTableCellCollection(HtmlTableRow owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x000811B7 File Offset: 0x0007F3B7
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

		// Token: 0x17000B00 RID: 2816
		public HtmlTableCell this[int index]
		{
			get
			{
				return (HtmlTableCell)this.owner.Controls[index];
			}
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x000811F0 File Offset: 0x0007F3F0
		public void Add(HtmlTableCell cell)
		{
			this.Insert(-1, cell);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x000811FA File Offset: 0x0007F3FA
		public void Insert(int index, HtmlTableCell cell)
		{
			this.owner.Controls.AddAt(index, cell);
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0008120E File Offset: 0x0007F40E
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
			}
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0008122D File Offset: 0x0007F42D
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x00081240 File Offset: 0x0007F440
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x00081270 File Offset: 0x0007F470
		public void Remove(HtmlTableCell cell)
		{
			this.owner.Controls.Remove(cell);
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x00081283 File Offset: 0x0007F483
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		// Token: 0x04001DDA RID: 7642
		private HtmlTableRow owner;
	}
}
