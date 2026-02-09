using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004CC RID: 1228
	public class EventLogEntryCollection : ICollection, IEnumerable
	{
		// Token: 0x06002E5A RID: 11866 RVA: 0x000D133B File Offset: 0x000CF53B
		internal EventLogEntryCollection(EventLogInternal log)
		{
			this.log = log;
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000D134A File Offset: 0x000CF54A
		public int Count
		{
			get
			{
				return this.log.EntryCount;
			}
		}

		// Token: 0x17000B31 RID: 2865
		public virtual EventLogEntry this[int index]
		{
			get
			{
				return this.log.GetEntryAt(index);
			}
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x000D1365 File Offset: 0x000CF565
		public void CopyTo(EventLogEntry[] entries, int index)
		{
			((ICollection)this).CopyTo(entries, index);
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x000D136F File Offset: 0x000CF56F
		public IEnumerator GetEnumerator()
		{
			return new EventLogEntryCollection.EntriesEnumerator(this);
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x000D1377 File Offset: 0x000CF577
		internal EventLogEntry GetEntryAtNoThrow(int index)
		{
			return this.log.GetEntryAtNoThrow(index);
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x000D1385 File Offset: 0x000CF585
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x000D1388 File Offset: 0x000CF588
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000D138C File Offset: 0x000CF58C
		void ICollection.CopyTo(Array array, int index)
		{
			EventLogEntry[] allEntries = this.log.GetAllEntries();
			Array.Copy(allEntries, 0, array, index, allEntries.Length);
		}

		// Token: 0x0400274C RID: 10060
		private EventLogInternal log;

		// Token: 0x0200087B RID: 2171
		private class EntriesEnumerator : IEnumerator
		{
			// Token: 0x06004550 RID: 17744 RVA: 0x00120AF3 File Offset: 0x0011ECF3
			internal EntriesEnumerator(EventLogEntryCollection entries)
			{
				this.entries = entries;
			}

			// Token: 0x17000FAD RID: 4013
			// (get) Token: 0x06004551 RID: 17745 RVA: 0x00120B09 File Offset: 0x0011ED09
			public object Current
			{
				get
				{
					if (this.cachedEntry == null)
					{
						throw new InvalidOperationException(SR.GetString("NoCurrentEntry"));
					}
					return this.cachedEntry;
				}
			}

			// Token: 0x06004552 RID: 17746 RVA: 0x00120B29 File Offset: 0x0011ED29
			public bool MoveNext()
			{
				this.num++;
				this.cachedEntry = this.entries.GetEntryAtNoThrow(this.num);
				return this.cachedEntry != null;
			}

			// Token: 0x06004553 RID: 17747 RVA: 0x00120B59 File Offset: 0x0011ED59
			public void Reset()
			{
				this.num = -1;
			}

			// Token: 0x04003720 RID: 14112
			private EventLogEntryCollection entries;

			// Token: 0x04003721 RID: 14113
			private int num = -1;

			// Token: 0x04003722 RID: 14114
			private EventLogEntry cachedEntry;
		}
	}
}
