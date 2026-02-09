using System;
using System.Collections.Generic;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C2 RID: 194
	internal class ThreadSafeStore<TKey, TValue>
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x0002205E File Offset: 0x0002025E
		public ThreadSafeStore(Func<TKey, TValue> creator)
		{
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			this._creator = creator;
			this._store = new Dictionary<TKey, TValue>();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00022094 File Offset: 0x00020294
		public TValue Get(TKey key)
		{
			TValue result;
			if (!this._store.TryGetValue(key, out result))
			{
				return this.AddValue(key);
			}
			return result;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000220BC File Offset: 0x000202BC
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
					Thread.MemoryBarrier();
					this._store = dictionary;
				}
				result2 = tvalue;
			}
			return result2;
		}

		// Token: 0x040002F5 RID: 757
		private readonly object _lock = new object();

		// Token: 0x040002F6 RID: 758
		private Dictionary<TKey, TValue> _store;

		// Token: 0x040002F7 RID: 759
		private readonly Func<TKey, TValue> _creator;
	}
}
