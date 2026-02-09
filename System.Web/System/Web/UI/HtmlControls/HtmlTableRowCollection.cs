using System;
using System.Collections;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035E RID: 862
	public sealed class HtmlTableRowCollection : ICollection, IEnumerable
	{
		// Token: 0x060027EB RID: 10219 RVA: 0x000813CA File Offset: 0x0007F5CA
		internal HtmlTableRowCollection(HtmlTable owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x000813D9 File Offset: 0x0007F5D9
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

		// Token: 0x17000B0D RID: 2829
		public HtmlTableRow this[int index]
		{
			get
			{
				return (HtmlTableRow)this.owner.Controls[index];
			}
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x00081412 File Offset: 0x0007F612
		public void Add(HtmlTableRow row)
		{
			this.Insert(-1, row);
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x0008141C File Offset: 0x0007F61C
		public void Insert(int index, HtmlTableRow row)
		{
			this.owner.Controls.AddAt(index, row);
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x00081430 File Offset: 0x0007F630
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
			}
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x00081450 File Offset: 0x0007F650
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060027F2 RID: 10226 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x00081480 File Offset: 0x0007F680
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x00081492 File Offset: 0x0007F692
		public void Remove(HtmlTableRow row)
		{
			this.owner.Controls.Remove(row);
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x000814A5 File Offset: 0x0007F6A5
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		// Token: 0x04001DDC RID: 7644
		private HtmlTable owner;
	}
}
