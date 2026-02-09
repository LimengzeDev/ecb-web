using System;

namespace System.Web.Caching
{
	// Token: 0x02000899 RID: 2201
	internal struct ExpiresEntryRef
	{
		// Token: 0x0600673A RID: 26426 RVA: 0x0016D22C File Offset: 0x0016B42C
		internal ExpiresEntryRef(int pageIndex, int entryIndex)
		{
			this._ref = (uint)(pageIndex << 8 | (entryIndex & 255));
		}

		// Token: 0x0600673B RID: 26427 RVA: 0x0016D23F File Offset: 0x0016B43F
		public override bool Equals(object value)
		{
			return value is ExpiresEntryRef && this._ref == ((ExpiresEntryRef)value)._ref;
		}

		// Token: 0x0600673C RID: 26428 RVA: 0x0016D25E File Offset: 0x0016B45E
		public static bool operator !=(ExpiresEntryRef r1, ExpiresEntryRef r2)
		{
			return r1._ref != r2._ref;
		}

		// Token: 0x0600673D RID: 26429 RVA: 0x0016D271 File Offset: 0x0016B471
		public static bool operator ==(ExpiresEntryRef r1, ExpiresEntryRef r2)
		{
			return r1._ref == r2._ref;
		}

		// Token: 0x0600673E RID: 26430 RVA: 0x0016D281 File Offset: 0x0016B481
		public override int GetHashCode()
		{
			return (int)this._ref;
		}

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x0600673F RID: 26431 RVA: 0x0016D28C File Offset: 0x0016B48C
		internal int PageIndex
		{
			get
			{
				return (int)(this._ref >> 8);
			}
		}

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x06006740 RID: 26432 RVA: 0x0016D2A4 File Offset: 0x0016B4A4
		internal int Index
		{
			get
			{
				return (int)(this._ref & 255U);
			}
		}

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x06006741 RID: 26433 RVA: 0x0016D2BF File Offset: 0x0016B4BF
		internal bool IsInvalid
		{
			get
			{
				return this._ref == 0U;
			}
		}

		// Token: 0x04003558 RID: 13656
		internal static readonly ExpiresEntryRef INVALID = new ExpiresEntryRef(0, 0);

		// Token: 0x04003559 RID: 13657
		private const uint ENTRY_MASK = 255U;

		// Token: 0x0400355A RID: 13658
		private const uint PAGE_MASK = 4294967040U;

		// Token: 0x0400355B RID: 13659
		private const int PAGE_SHIFT = 8;

		// Token: 0x0400355C RID: 13660
		private uint _ref;
	}
}
