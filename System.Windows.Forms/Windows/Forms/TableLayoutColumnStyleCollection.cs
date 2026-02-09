using System;
using System.Collections;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200038A RID: 906
	public class TableLayoutColumnStyleCollection : TableLayoutStyleCollection
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x000FEABC File Offset: 0x000FCCBC
		internal TableLayoutColumnStyleCollection(IArrangedElement Owner) : base(Owner)
		{
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000FEAC5 File Offset: 0x000FCCC5
		internal TableLayoutColumnStyleCollection() : base(null)
		{
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060038EB RID: 14571 RVA: 0x000FEACE File Offset: 0x000FCCCE
		internal override string PropertyName
		{
			get
			{
				return PropertyNames.ColumnStyles;
			}
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000FE822 File Offset: 0x000FCA22
		public int Add(ColumnStyle columnStyle)
		{
			return ((IList)this).Add(columnStyle);
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000FEAD5 File Offset: 0x000FCCD5
		public void Insert(int index, ColumnStyle columnStyle)
		{
			((IList)this).Insert(index, columnStyle);
		}

		// Token: 0x17000E3A RID: 3642
		public ColumnStyle this[int index]
		{
			get
			{
				return (ColumnStyle)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000FEAED File Offset: 0x000FCCED
		public void Remove(ColumnStyle columnStyle)
		{
			((IList)this).Remove(columnStyle);
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000FEAF6 File Offset: 0x000FCCF6
		public bool Contains(ColumnStyle columnStyle)
		{
			return ((IList)this).Contains(columnStyle);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000FEAFF File Offset: 0x000FCCFF
		public int IndexOf(ColumnStyle columnStyle)
		{
			return ((IList)this).IndexOf(columnStyle);
		}
	}
}
