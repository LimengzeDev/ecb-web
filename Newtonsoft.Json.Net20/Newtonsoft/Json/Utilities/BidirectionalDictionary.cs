using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000074 RID: 116
	internal class BidirectionalDictionary<TFirst, TSecond>
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00016CC4 File Offset: 0x00014EC4
		public void Add(TFirst first, TSecond second)
		{
			if (this._firstToSecond.ContainsKey(first) || this._secondToFirst.ContainsKey(second))
			{
				throw new ArgumentException("Duplicate first or second");
			}
			this._firstToSecond.Add(first, second);
			this._secondToFirst.Add(second, first);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00016D1C File Offset: 0x00014F1C
		public bool TryGetByFirst(TFirst first, out TSecond second)
		{
			return this._firstToSecond.TryGetValue(first, out second);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00016D2C File Offset: 0x00014F2C
		public bool TryGetBySecond(TSecond second, out TFirst first)
		{
			return this._secondToFirst.TryGetValue(second, out first);
		}

		// Token: 0x040001CD RID: 461
		private readonly IDictionary<TFirst, TSecond> _firstToSecond = new Dictionary<TFirst, TSecond>();

		// Token: 0x040001CE RID: 462
		private readonly IDictionary<TSecond, TFirst> _secondToFirst = new Dictionary<TSecond, TFirst>();
	}
}
