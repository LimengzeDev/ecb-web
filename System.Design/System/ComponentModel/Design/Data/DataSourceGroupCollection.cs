using System;
using System.Collections;

namespace System.ComponentModel.Design.Data
{
	// Token: 0x020001F9 RID: 505
	public class DataSourceGroupCollection : CollectionBase
	{
		// Token: 0x06001318 RID: 4888 RVA: 0x00057989 File Offset: 0x00055B89
		public int Add(DataSourceGroup value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00057A17 File Offset: 0x00055C17
		public int IndexOf(DataSourceGroup value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00057A08 File Offset: 0x00055C08
		public void Insert(int index, DataSourceGroup value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00057A25 File Offset: 0x00055C25
		public bool Contains(DataSourceGroup value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00057A41 File Offset: 0x00055C41
		public void CopyTo(DataSourceGroup[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00057A33 File Offset: 0x00055C33
		public void Remove(DataSourceGroup value)
		{
			base.List.Remove(value);
		}

		// Token: 0x17000431 RID: 1073
		public DataSourceGroup this[int index]
		{
			get
			{
				return (DataSourceGroup)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}
	}
}
