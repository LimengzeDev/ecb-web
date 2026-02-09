using System;
using System.Collections;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200038B RID: 907
	public class TableLayoutRowStyleCollection : TableLayoutStyleCollection
	{
		// Token: 0x060038F3 RID: 14579 RVA: 0x000FEABC File Offset: 0x000FCCBC
		internal TableLayoutRowStyleCollection(IArrangedElement Owner) : base(Owner)
		{
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000FEAC5 File Offset: 0x000FCCC5
		internal TableLayoutRowStyleCollection() : base(null)
		{
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060038F5 RID: 14581 RVA: 0x000FEB08 File Offset: 0x000FCD08
		internal override string PropertyName
		{
			get
			{
				return PropertyNames.RowStyles;
			}
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000FE822 File Offset: 0x000FCA22
		public int Add(RowStyle rowStyle)
		{
			return ((IList)this).Add(rowStyle);
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x000FEAD5 File Offset: 0x000FCCD5
		public void Insert(int index, RowStyle rowStyle)
		{
			((IList)this).Insert(index, rowStyle);
		}

		// Token: 0x17000E3C RID: 3644
		public RowStyle this[int index]
		{
			get
			{
				return (RowStyle)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x000FEAED File Offset: 0x000FCCED
		public void Remove(RowStyle rowStyle)
		{
			((IList)this).Remove(rowStyle);
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x000FEAF6 File Offset: 0x000FCCF6
		public bool Contains(RowStyle rowStyle)
		{
			return ((IList)this).Contains(rowStyle);
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x000FEAFF File Offset: 0x000FCCFF
		public int IndexOf(RowStyle rowStyle)
		{
			return ((IList)this).IndexOf(rowStyle);
		}
	}
}
