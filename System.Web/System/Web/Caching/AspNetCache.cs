using System;
using System.Collections;
using System.Collections.Specialized;
using System.Threading;
using System.Web.Configuration;

namespace System.Web.Caching
{
	// Token: 0x0200086C RID: 2156
	internal sealed class AspNetCache : CacheStoreProvider
	{
		// Token: 0x0600659F RID: 26015 RVA: 0x00165F04 File Offset: 0x00164104
		public AspNetCache()
		{
			this._cacheInternal = CacheInternal.Create();
			Interlocked.Exchange(ref this._cacheInternal._refCount, 1);
		}

		// Token: 0x060065A0 RID: 26016 RVA: 0x00165F30 File Offset: 0x00164130
		internal AspNetCache(bool isPublic)
		{
			this._isPublic = isPublic;
			this._cacheInternal = CacheInternal.Create();
			Interlocked.Exchange(ref this._cacheInternal._refCount, 1);
		}

		// Token: 0x060065A1 RID: 26017 RVA: 0x00165F63 File Offset: 0x00164163
		internal AspNetCache(AspNetCache cache, bool isPublic)
		{
			this._isPublic = isPublic;
			this._cacheInternal = cache._cacheInternal;
			Interlocked.Increment(ref this._cacheInternal._refCount);
		}

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x060065A2 RID: 26018 RVA: 0x00165F96 File Offset: 0x00164196
		public override long ItemCount
		{
			get
			{
				if (this._isPublic)
				{
					return (long)this._cacheInternal.PublicCount;
				}
				return this._cacheInternal.TotalCount - (long)this._cacheInternal.PublicCount;
			}
		}

		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x060065A3 RID: 26019 RVA: 0x00165FC5 File Offset: 0x001641C5
		public override long SizeInBytes
		{
			get
			{
				return this._cacheInternal.ApproximateSize;
			}
		}

		// Token: 0x060065A4 RID: 26020 RVA: 0x00165FD4 File Offset: 0x001641D4
		public override void Initialize(string name, NameValueCollection config)
		{
			bool isPublic = this._isPublic;
			if (bool.TryParse(config["isPublic"], out isPublic))
			{
				this._isPublic = isPublic;
			}
			CacheSection cache = RuntimeConfig.GetAppConfig().Cache;
			this._cacheInternal.ReadCacheInternalConfig(cache);
		}

		// Token: 0x060065A5 RID: 26021 RVA: 0x0016601C File Offset: 0x0016421C
		public override object Add(string key, object item, CacheInsertOptions options)
		{
			CacheInsertOptions cacheInsertOptions = options ?? AspNetCache.DefaultInsertOptions;
			return this._cacheInternal.DoInsert(this._isPublic, key, item, cacheInsertOptions.Dependencies, cacheInsertOptions.AbsoluteExpiration, cacheInsertOptions.SlidingExpiration, cacheInsertOptions.Priority, cacheInsertOptions.OnRemovedCallback, false);
		}

		// Token: 0x060065A6 RID: 26022 RVA: 0x00166066 File Offset: 0x00164266
		public override object Get(string key)
		{
			return this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.None);
		}

		// Token: 0x060065A7 RID: 26023 RVA: 0x0016607C File Offset: 0x0016427C
		public override void Insert(string key, object item, CacheInsertOptions options)
		{
			CacheInsertOptions cacheInsertOptions = options ?? AspNetCache.DefaultInsertOptions;
			this._cacheInternal.DoInsert(this._isPublic, key, item, cacheInsertOptions.Dependencies, cacheInsertOptions.AbsoluteExpiration, cacheInsertOptions.SlidingExpiration, cacheInsertOptions.Priority, cacheInsertOptions.OnRemovedCallback, true);
		}

		// Token: 0x060065A8 RID: 26024 RVA: 0x001660C7 File Offset: 0x001642C7
		public override object Remove(string key)
		{
			return this.Remove(key, CacheItemRemovedReason.Removed);
		}

		// Token: 0x060065A9 RID: 26025 RVA: 0x001660D4 File Offset: 0x001642D4
		public override object Remove(string key, CacheItemRemovedReason reason)
		{
			CacheKey cacheKey = new CacheKey(key, this._isPublic);
			return this._cacheInternal.Remove(cacheKey, reason);
		}

		// Token: 0x060065AA RID: 26026 RVA: 0x001660FB File Offset: 0x001642FB
		public override long Trim(int percent)
		{
			return this._cacheInternal.TrimCache(percent);
		}

		// Token: 0x060065AB RID: 26027 RVA: 0x0016610C File Offset: 0x0016430C
		public override bool AddDependent(string key, CacheDependency dependency, out DateTime utcLastUpdated)
		{
			CacheEntry cacheEntry = (CacheEntry)this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.ReturnCacheEntry);
			if (cacheEntry != null)
			{
				utcLastUpdated = cacheEntry.UtcCreated;
				cacheEntry.AddDependent(dependency);
				if (cacheEntry.State == CacheEntry.EntryState.AddedToCache)
				{
					return true;
				}
			}
			utcLastUpdated = DateTime.MinValue;
			return false;
		}

		// Token: 0x060065AC RID: 26028 RVA: 0x00166160 File Offset: 0x00164360
		public override void RemoveDependent(string key, CacheDependency dependency)
		{
			CacheEntry cacheEntry = (CacheEntry)this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.ReturnCacheEntry);
			if (cacheEntry != null)
			{
				cacheEntry.RemoveDependent(dependency);
			}
		}

		// Token: 0x060065AD RID: 26029 RVA: 0x00166190 File Offset: 0x00164390
		public override IDictionaryEnumerator GetEnumerator()
		{
			return this._cacheInternal.CreateEnumerator(!this._isPublic, CacheGetOptions.None);
		}

		// Token: 0x060065AE RID: 26030 RVA: 0x001661A8 File Offset: 0x001643A8
		public override bool Equals(object obj)
		{
			AspNetCache aspNetCache = obj as AspNetCache;
			if (aspNetCache != null)
			{
				return this._cacheInternal == aspNetCache._cacheInternal;
			}
			return base.Equals(obj);
		}

		// Token: 0x060065AF RID: 26031 RVA: 0x001661D5 File Offset: 0x001643D5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060065B0 RID: 26032 RVA: 0x001661E0 File Offset: 0x001643E0
		public override void Dispose()
		{
			if (!this._isDisposed)
			{
				lock (this)
				{
					if (!this._isDisposed)
					{
						this._isDisposed = true;
						Interlocked.Decrement(ref this._cacheInternal._refCount);
						this._cacheInternal.Dispose();
					}
				}
			}
		}

		// Token: 0x04003440 RID: 13376
		private static CacheInsertOptions DefaultInsertOptions = new CacheInsertOptions();

		// Token: 0x04003441 RID: 13377
		internal CacheInternal _cacheInternal;

		// Token: 0x04003442 RID: 13378
		private bool _isPublic = true;

		// Token: 0x04003443 RID: 13379
		private bool _isDisposed;
	}
}
