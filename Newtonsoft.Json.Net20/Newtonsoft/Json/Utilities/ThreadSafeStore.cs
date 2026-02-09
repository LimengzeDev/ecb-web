using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000072 RID: 114
	internal class ThreadSafeStore<TKey, TValue>
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00016BB0 File Offset: 0x00014DB0
		public ThreadSafeStore(System.Func<TKey, TValue> creator)
		{
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			this._creator = creator;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00016BDC File Offset: 0x00014DDC
		public TValue Get(TKey key)
		{
			if (this._store == null)
			{
				return this.AddValue(key);
			}
			TValue result;
			if (!this._store.TryGetValue(key, out result))
			{
				return this.AddValue(key);
			}
			return result;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00016C1C File Offset: 0x00014E1C
		private TValue AddValue(TKey key)
		{
			TValue tvalue = this._creator(key);
			TValue result2;
			lock (this._lock)
			{
				if (this._store == null)
				{
					this._store = new Dictionary<TKey, TValue>();
					this._store[key] = tvalue;
				}
				else
				{
					TValue result;
					if (this._store.TryGetValue(key, out result))
					{
						return result;
					}
					Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._store);
					dictionary[key] = tvalue;
					this._store = dictionary;
				}
				result2 = tvalue;
			}
			return result2;
		}

		// Token: 0x040001C5 RID: 453
		private readonly object _lock = new object();

		// Token: 0x040001C6 RID: 454
		private Dictionary<TKey, TValue> _store;

		// Token: 0x040001C7 RID: 455
		private readonly System.Func<TKey, TValue> _creator;
	}
}
