using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004C8 RID: 1224
	public class EventInstance
	{
		// Token: 0x06002DA0 RID: 11680 RVA: 0x000CD151 File Offset: 0x000CB351
		public EventInstance(long instanceId, int categoryId)
		{
			this.CategoryId = categoryId;
			this.InstanceId = instanceId;
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000CD16E File Offset: 0x000CB36E
		public EventInstance(long instanceId, int categoryId, EventLogEntryType entryType) : this(instanceId, categoryId)
		{
			this.EntryType = entryType;
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x000CD17F File Offset: 0x000CB37F
		// (set) Token: 0x06002DA3 RID: 11683 RVA: 0x000CD187 File Offset: 0x000CB387
		public int CategoryId
		{
			get
			{
				return this._categoryNumber;
			}
			set
			{
				if (value > 65535 || value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._categoryNumber = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x000CD1A7 File Offset: 0x000CB3A7
		// (set) Token: 0x06002DA5 RID: 11685 RVA: 0x000CD1AF File Offset: 0x000CB3AF
		public EventLogEntryType EntryType
		{
			get
			{
				return this._entryType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(EventLogEntryType), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(EventLogEntryType));
				}
				this._entryType = value;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002DA6 RID: 11686 RVA: 0x000CD1E5 File Offset: 0x000CB3E5
		// (set) Token: 0x06002DA7 RID: 11687 RVA: 0x000CD1ED File Offset: 0x000CB3ED
		public long InstanceId
		{
			get
			{
				return this._instanceId;
			}
			set
			{
				if (value > (long)((ulong)-1) || value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._instanceId = value;
			}
		}

		// Token: 0x04002714 RID: 10004
		private int _categoryNumber;

		// Token: 0x04002715 RID: 10005
		private EventLogEntryType _entryType = EventLogEntryType.Information;

		// Token: 0x04002716 RID: 10006
		private long _instanceId;
	}
}
