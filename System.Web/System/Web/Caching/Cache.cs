using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x0200087B RID: 2171
	public sealed class Cache : IEnumerable
	{
		// Token: 0x0600661A RID: 26138 RVA: 0x000031C1 File Offset: 0x000013C1
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public Cache()
		{
		}

		// Token: 0x0600661B RID: 26139 RVA: 0x000031C1 File Offset: 0x000013C1
		internal Cache(int dummy)
		{
		}

		// Token: 0x17001C93 RID: 7315
		// (get) Token: 0x0600661C RID: 26140 RVA: 0x00167634 File Offset: 0x00165834
		public int Count
		{
			get
			{
				return Convert.ToInt32(this.ObjectCache.ItemCount);
			}
		}

		// Token: 0x0600661D RID: 26141 RVA: 0x00167648 File Offset: 0x00165848
		internal CacheStoreProvider GetInternalCache(bool createIfDoesNotExist)
		{
			if (Cache._internalCache == null && createIfDoesNotExist)
			{
				lock (this)
				{
					if (Cache._internalCache == null)
					{
						NameValueCollection cacheStoreProviderSettings = HostingEnvironment.CacheStoreProviderSettings;
						if (cacheStoreProviderSettings != null)
						{
							string name = cacheStoreProviderSettings["name"];
							cacheStoreProviderSettings["isPublic"] = "false";
							Cache._internalCache = (CacheStoreProvider)ProvidersHelper.InstantiateProvider(cacheStoreProviderSettings, typeof(CacheStoreProvider));
							Cache._internalCache.Initialize(name, cacheStoreProviderSettings);
						}
						else
						{
							if (Cache._objectCache is AspNetCache)
							{
								Cache._internalCache = new AspNetCache((AspNetCache)Cache._objectCache, false);
							}
							else
							{
								Cache._internalCache = new AspNetCache(false);
							}
							Cache._internalCache.Initialize(null, new NameValueCollection());
						}
					}
				}
			}
			return Cache._internalCache;
		}

		// Token: 0x0600661E RID: 26142 RVA: 0x00167728 File Offset: 0x00165928
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal CacheStoreProvider GetObjectCache(bool createIfDoesNotExist)
		{
			if (Cache._objectCache == null && createIfDoesNotExist)
			{
				lock (this)
				{
					if (Cache._objectCache == null)
					{
						NameValueCollection cacheStoreProviderSettings = HostingEnvironment.CacheStoreProviderSettings;
						if (cacheStoreProviderSettings != null)
						{
							string name = cacheStoreProviderSettings["name"];
							cacheStoreProviderSettings["isPublic"] = "true";
							Cache._objectCache = (CacheStoreProvider)ProvidersHelper.InstantiateProvider(cacheStoreProviderSettings, typeof(CacheStoreProvider));
							Cache._objectCache.Initialize(name, cacheStoreProviderSettings);
						}
						else
						{
							if (Cache._internalCache is AspNetCache)
							{
								Cache._objectCache = new AspNetCache((AspNetCache)Cache._internalCache, true);
							}
							else
							{
								Cache._objectCache = new AspNetCache(true);
							}
							Cache._objectCache.Initialize(null, new NameValueCollection());
						}
					}
				}
			}
			return Cache._objectCache;
		}

		// Token: 0x17001C94 RID: 7316
		// (get) Token: 0x0600661F RID: 26143 RVA: 0x00167808 File Offset: 0x00165A08
		internal CacheStoreProvider InternalCache
		{
			get
			{
				return this.GetInternalCache(true);
			}
		}

		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x06006620 RID: 26144 RVA: 0x00167811 File Offset: 0x00165A11
		internal CacheStoreProvider ObjectCache
		{
			get
			{
				return this.GetObjectCache(true);
			}
		}

		// Token: 0x06006621 RID: 26145 RVA: 0x0016781A File Offset: 0x00165A1A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.ObjectCache.GetEnumerator();
		}

		// Token: 0x06006622 RID: 26146 RVA: 0x0016781A File Offset: 0x00165A1A
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.ObjectCache.GetEnumerator();
		}

		// Token: 0x17001C96 RID: 7318
		public object this[string key]
		{
			get
			{
				return this.Get(key);
			}
			set
			{
				this.Insert(key, value);
			}
		}

		// Token: 0x06006625 RID: 26149 RVA: 0x0016783A File Offset: 0x00165A3A
		public object Get(string key)
		{
			return this.ObjectCache.Get(key);
		}

		// Token: 0x06006626 RID: 26150 RVA: 0x00167848 File Offset: 0x00165A48
		public void Insert(string key, object value)
		{
			this.ObjectCache.Insert(key, value, null);
		}

		// Token: 0x06006627 RID: 26151 RVA: 0x00167858 File Offset: 0x00165A58
		public void Insert(string key, object value, CacheDependency dependencies)
		{
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies
			});
		}

		// Token: 0x06006628 RID: 26152 RVA: 0x00167874 File Offset: 0x00165A74
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			DateTime absoluteExpiration2 = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = absoluteExpiration2,
				SlidingExpiration = slidingExpiration
			});
		}

		// Token: 0x06006629 RID: 26153 RVA: 0x001678B4 File Offset: 0x00165AB4
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback)
		{
			DateTime absoluteExpiration2 = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = absoluteExpiration2,
				SlidingExpiration = slidingExpiration,
				Priority = priority,
				OnRemovedCallback = onRemoveCallback
			});
		}

		// Token: 0x0600662A RID: 26154 RVA: 0x00167904 File Offset: 0x00165B04
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemUpdateCallback onUpdateCallback)
		{
			if (dependencies == null && absoluteExpiration == Cache.NoAbsoluteExpiration && slidingExpiration == Cache.NoSlidingExpiration)
			{
				throw new ArgumentException(SR.GetString("Invalid_Parameters_To_Insert"));
			}
			if (onUpdateCallback == null)
			{
				throw new ArgumentNullException("onUpdateCallback");
			}
			DateTime absoluteExpiration2 = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Priority = CacheItemPriority.NotRemovable
			});
			string[] cachekeys = new string[]
			{
				key
			};
			CacheDependency cacheDependency = new CacheDependency(null, cachekeys);
			if (dependencies == null)
			{
				dependencies = cacheDependency;
			}
			else
			{
				AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
				aggregateCacheDependency.Add(new CacheDependency[]
				{
					dependencies,
					cacheDependency
				});
				dependencies = aggregateCacheDependency;
			}
			HttpRuntime.Cache.InternalCache.Insert("w" + key, new Cache.SentinelEntry(key, cacheDependency, onUpdateCallback), new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = absoluteExpiration2,
				SlidingExpiration = slidingExpiration,
				Priority = CacheItemPriority.NotRemovable,
				OnRemovedCallback = Cache.s_sentinelRemovedCallback
			});
		}

		// Token: 0x0600662B RID: 26155 RVA: 0x001679F8 File Offset: 0x00165BF8
		public object Add(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback)
		{
			DateTime absoluteExpiration2 = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			return this.ObjectCache.Add(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = absoluteExpiration2,
				SlidingExpiration = slidingExpiration,
				Priority = priority,
				OnRemovedCallback = onRemoveCallback
			});
		}

		// Token: 0x0600662C RID: 26156 RVA: 0x00167A45 File Offset: 0x00165C45
		public object Remove(string key)
		{
			return this.ObjectCache.Remove(key, CacheItemRemovedReason.Removed);
		}

		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x0600662D RID: 26157 RVA: 0x00167A54 File Offset: 0x00165C54
		public long EffectivePrivateBytesLimit
		{
			get
			{
				return AspNetMemoryMonitor.ProcessPrivateBytesLimit;
			}
		}

		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x0600662E RID: 26158 RVA: 0x00167A5B File Offset: 0x00165C5B
		public long EffectivePercentagePhysicalMemoryLimit
		{
			get
			{
				return AspNetMemoryMonitor.PhysicalMemoryPercentageLimit;
			}
		}

		// Token: 0x0400349D RID: 13469
		public static readonly DateTime NoAbsoluteExpiration = DateTime.MaxValue;

		// Token: 0x0400349E RID: 13470
		public static readonly TimeSpan NoSlidingExpiration = TimeSpan.Zero;

		// Token: 0x0400349F RID: 13471
		private static CacheStoreProvider _objectCache = null;

		// Token: 0x040034A0 RID: 13472
		private static CacheStoreProvider _internalCache = null;

		// Token: 0x040034A1 RID: 13473
		private static CacheItemRemovedCallback s_sentinelRemovedCallback = new CacheItemRemovedCallback(Cache.SentinelEntry.OnCacheItemRemovedCallback);

		// Token: 0x02000A76 RID: 2678
		private class SentinelEntry
		{
			// Token: 0x06006F34 RID: 28468 RVA: 0x0018B658 File Offset: 0x00189858
			public SentinelEntry(string key, CacheDependency expensiveObjectDependency, CacheItemUpdateCallback callback)
			{
				this._key = key;
				this._expensiveObjectDependency = expensiveObjectDependency;
				this._cacheItemUpdateCallback = callback;
			}

			// Token: 0x17001E47 RID: 7751
			// (get) Token: 0x06006F35 RID: 28469 RVA: 0x0018B675 File Offset: 0x00189875
			public string Key
			{
				get
				{
					return this._key;
				}
			}

			// Token: 0x17001E48 RID: 7752
			// (get) Token: 0x06006F36 RID: 28470 RVA: 0x0018B67D File Offset: 0x0018987D
			public CacheDependency ExpensiveObjectDependency
			{
				get
				{
					return this._expensiveObjectDependency;
				}
			}

			// Token: 0x17001E49 RID: 7753
			// (get) Token: 0x06006F37 RID: 28471 RVA: 0x0018B685 File Offset: 0x00189885
			public CacheItemUpdateCallback CacheItemUpdateCallback
			{
				get
				{
					return this._cacheItemUpdateCallback;
				}
			}

			// Token: 0x06006F38 RID: 28472 RVA: 0x0018B690 File Offset: 0x00189890
			public static void OnCacheItemRemovedCallback(string key, object value, CacheItemRemovedReason reason)
			{
				Cache.SentinelEntry sentinelEntry = value as Cache.SentinelEntry;
				CacheItemUpdateReason reason2;
				switch (reason)
				{
				case CacheItemRemovedReason.Expired:
					reason2 = CacheItemUpdateReason.Expired;
					break;
				case CacheItemRemovedReason.Underused:
					return;
				case CacheItemRemovedReason.DependencyChanged:
					reason2 = CacheItemUpdateReason.DependencyChanged;
					if (sentinelEntry.ExpensiveObjectDependency.HasChanged)
					{
						return;
					}
					break;
				default:
					return;
				}
				CacheItemUpdateCallback cacheItemUpdateCallback = sentinelEntry.CacheItemUpdateCallback;
				try
				{
					object obj;
					CacheDependency cacheDependency;
					DateTime absoluteExpiration;
					TimeSpan slidingExpiration;
					cacheItemUpdateCallback(sentinelEntry.Key, reason2, out obj, out cacheDependency, out absoluteExpiration, out slidingExpiration);
					if (obj != null && (cacheDependency == null || !cacheDependency.HasChanged))
					{
						HttpRuntime.Cache.Insert(sentinelEntry.Key, obj, cacheDependency, absoluteExpiration, slidingExpiration, sentinelEntry.CacheItemUpdateCallback);
					}
					else
					{
						HttpRuntime.Cache.Remove(sentinelEntry.Key);
					}
				}
				catch (Exception e)
				{
					HttpRuntime.Cache.Remove(sentinelEntry.Key);
					try
					{
						WebBaseEvent.RaiseRuntimeError(e, value);
					}
					catch
					{
					}
				}
			}

			// Token: 0x04003BB2 RID: 15282
			private string _key;

			// Token: 0x04003BB3 RID: 15283
			private CacheDependency _expensiveObjectDependency;

			// Token: 0x04003BB4 RID: 15284
			private CacheItemUpdateCallback _cacheItemUpdateCallback;
		}
	}
}
