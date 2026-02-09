using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004EB RID: 1259
	[Serializable]
	public class PerformanceCounterPermissionEntryCollection : CollectionBase
	{
		// Token: 0x06002F85 RID: 12165 RVA: 0x000D679C File Offset: 0x000D499C
		internal PerformanceCounterPermissionEntryCollection(PerformanceCounterPermission owner, ResourcePermissionBaseEntry[] entries)
		{
			this.owner = owner;
			for (int i = 0; i < entries.Length; i++)
			{
				base.InnerList.Add(new PerformanceCounterPermissionEntry(entries[i]));
			}
		}

		// Token: 0x17000B85 RID: 2949
		public PerformanceCounterPermissionEntry this[int index]
		{
			get
			{
				return (PerformanceCounterPermissionEntry)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x000D67FA File Offset: 0x000D49FA
		public int Add(PerformanceCounterPermissionEntry value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x000D6808 File Offset: 0x000D4A08
		public void AddRange(PerformanceCounterPermissionEntry[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x000D683C File Offset: 0x000D4A3C
		public void AddRange(PerformanceCounterPermissionEntryCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000D6878 File Offset: 0x000D4A78
		public bool Contains(PerformanceCounterPermissionEntry value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000D6886 File Offset: 0x000D4A86
		public void CopyTo(PerformanceCounterPermissionEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000D6895 File Offset: 0x000D4A95
		public int IndexOf(PerformanceCounterPermissionEntry value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000D68A3 File Offset: 0x000D4AA3
		public void Insert(int index, PerformanceCounterPermissionEntry value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000D68B2 File Offset: 0x000D4AB2
		public void Remove(PerformanceCounterPermissionEntry value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000D68C0 File Offset: 0x000D4AC0
		protected override void OnClear()
		{
			this.owner.Clear();
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000D68CD File Offset: 0x000D4ACD
		protected override void OnInsert(int index, object value)
		{
			this.owner.AddPermissionAccess((PerformanceCounterPermissionEntry)value);
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000D68E0 File Offset: 0x000D4AE0
		protected override void OnRemove(int index, object value)
		{
			this.owner.RemovePermissionAccess((PerformanceCounterPermissionEntry)value);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000D68F3 File Offset: 0x000D4AF3
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.owner.RemovePermissionAccess((PerformanceCounterPermissionEntry)oldValue);
			this.owner.AddPermissionAccess((PerformanceCounterPermissionEntry)newValue);
		}

		// Token: 0x040027F1 RID: 10225
		private PerformanceCounterPermission owner;
	}
}
