using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020001BF RID: 447
	public class DesignerActionItemCollection : CollectionBase
	{
		// Token: 0x170003C9 RID: 969
		public DesignerActionItem this[int index]
		{
			get
			{
				return (DesignerActionItem)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0005B7B8 File Offset: 0x000599B8
		public int Add(DesignerActionItem value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00057A25 File Offset: 0x00055C25
		public bool Contains(DesignerActionItem value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00057A41 File Offset: 0x00055C41
		public void CopyTo(DesignerActionItem[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00057A17 File Offset: 0x00055C17
		public int IndexOf(DesignerActionItem value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00057A08 File Offset: 0x00055C08
		public void Insert(int index, DesignerActionItem value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00057A33 File Offset: 0x00055C33
		public void Remove(DesignerActionItem value)
		{
			base.List.Remove(value);
		}
	}
}
