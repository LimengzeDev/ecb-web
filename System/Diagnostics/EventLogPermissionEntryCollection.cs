using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004D2 RID: 1234
	[Serializable]
	public class EventLogPermissionEntryCollection : CollectionBase
	{
		// Token: 0x06002E77 RID: 11895 RVA: 0x000D15C0 File Offset: 0x000CF7C0
		internal EventLogPermissionEntryCollection(EventLogPermission owner, ResourcePermissionBaseEntry[] entries)
		{
			this.owner = owner;
			for (int i = 0; i < entries.Length; i++)
			{
				base.InnerList.Add(new EventLogPermissionEntry(entries[i]));
			}
		}

		// Token: 0x17000B39 RID: 2873
		public EventLogPermissionEntry this[int index]
		{
			get
			{
				return (EventLogPermissionEntry)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x000D161E File Offset: 0x000CF81E
		public int Add(EventLogPermissionEntry value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x000D162C File Offset: 0x000CF82C
		public void AddRange(EventLogPermissionEntry[] value)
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

		// Token: 0x06002E7C RID: 11900 RVA: 0x000D1660 File Offset: 0x000CF860
		public void AddRange(EventLogPermissionEntryCollection value)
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

		// Token: 0x06002E7D RID: 11901 RVA: 0x000D169C File Offset: 0x000CF89C
		public bool Contains(EventLogPermissionEntry value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000D16AA File Offset: 0x000CF8AA
		public void CopyTo(EventLogPermissionEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000D16B9 File Offset: 0x000CF8B9
		public int IndexOf(EventLogPermissionEntry value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000D16C7 File Offset: 0x000CF8C7
		public void Insert(int index, EventLogPermissionEntry value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x000D16D6 File Offset: 0x000CF8D6
		public void Remove(EventLogPermissionEntry value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000D16E4 File Offset: 0x000CF8E4
		protected override void OnClear()
		{
			this.owner.Clear();
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000D16F1 File Offset: 0x000CF8F1
		protected override void OnInsert(int index, object value)
		{
			this.owner.AddPermissionAccess((EventLogPermissionEntry)value);
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000D1704 File Offset: 0x000CF904
		protected override void OnRemove(int index, object value)
		{
			this.owner.RemovePermissionAccess((EventLogPermissionEntry)value);
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000D1717 File Offset: 0x000CF917
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.owner.RemovePermissionAccess((EventLogPermissionEntry)oldValue);
			this.owner.AddPermissionAccess((EventLogPermissionEntry)newValue);
		}

		// Token: 0x0400275F RID: 10079
		private EventLogPermission owner;
	}
}
