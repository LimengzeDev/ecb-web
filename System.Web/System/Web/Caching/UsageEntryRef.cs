using System;

namespace System.Web.Caching
{
	// Token: 0x0200089F RID: 2207
	internal struct UsageEntryRef
	{
		// Token: 0x06006767 RID: 26471 RVA: 0x0016E4E5 File Offset: 0x0016C6E5
		internal UsageEntryRef(int pageIndex, int entryIndex)
		{
			this._ref = (uint)(pageIndex << 8 | (entryIndex & 255));
		}

		// Token: 0x06006768 RID: 26472 RVA: 0x0016E4F8 File Offset: 0x0016C6F8
		public override bool Equals(object value)
		{
			return value is UsageEntryRef && this._ref == ((UsageEntryRef)value)._ref;
		}

		// Token: 0x06006769 RID: 26473 RVA: 0x0016E517 File Offset: 0x0016C717
		public static bool operator ==(UsageEntryRef r1, UsageEntryRef r2)
		{
			return r1._ref == r2._ref;
		}

		// Token: 0x0600676A RID: 26474 RVA: 0x0016E527 File Offset: 0x0016C727
		public static bool operator !=(UsageEntryRef r1, UsageEntryRef r2)
		{
			return r1._ref != r2._ref;
		}

		// Token: 0x0600676B RID: 26475 RVA: 0x0016E53A File Offset: 0x0016C73A
		public override int GetHashCode()
		{
			return (int)this._ref;
		}

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x0600676C RID: 26476 RVA: 0x0016E544 File Offset: 0x0016C744
		internal int PageIndex
		{
			get
			{
				return (int)(this._ref >> 8);
			}
		}

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x0600676D RID: 26477 RVA: 0x0016E55C File Offset: 0x0016C75C
		internal int Ref1Index
		{
			get
			{
				return (int)((sbyte)(this._ref & 255U));
			}
		}

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x0600676E RID: 26478 RVA: 0x0016E578 File Offset: 0x0016C778
		internal int Ref2Index
		{
			get
			{
				int num = (int)((sbyte)(this._ref & 255U));
				return -num;
			}
		}

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x0600676F RID: 26479 RVA: 0x0016E595 File Offset: 0x0016C795
		internal bool IsRef1
		{
			get
			{
				return (sbyte)(this._ref & 255U) > 0;
			}
		}

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x06006770 RID: 26480 RVA: 0x0016E5A7 File Offset: 0x0016C7A7
		internal bool IsRef2
		{
			get
			{
				return (sbyte)(this._ref & 255U) < 0;
			}
		}

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x06006771 RID: 26481 RVA: 0x0016E5B9 File Offset: 0x0016C7B9
		internal bool IsInvalid
		{
			get
			{
				return this._ref == 0U;
			}
		}

		// Token: 0x04003584 RID: 13700
		internal static readonly UsageEntryRef INVALID = new UsageEntryRef(0, 0);

		// Token: 0x04003585 RID: 13701
		private const uint ENTRY_MASK = 255U;

		// Token: 0x04003586 RID: 13702
		private const uint PAGE_MASK = 4294967040U;

		// Token: 0x04003587 RID: 13703
		private const int PAGE_SHIFT = 8;

		// Token: 0x04003588 RID: 13704
		private uint _ref;
	}
}
