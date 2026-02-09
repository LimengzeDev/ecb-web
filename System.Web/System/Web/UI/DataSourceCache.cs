using System;
using System.ComponentModel;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x02000275 RID: 629
	internal class DataSourceCache : IStateManager
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x00060ADC File Offset: 0x0005ECDC
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x00060B05 File Offset: 0x0005ED05
		public virtual int Duration
		{
			get
			{
				object obj = this.ViewState["Duration"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("DataSourceCache_InvalidDuration"));
				}
				this.ViewState["Duration"] = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x00060B38 File Offset: 0x0005ED38
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x00060B61 File Offset: 0x0005ED61
		public virtual bool Enabled
		{
			get
			{
				object obj = this.ViewState["Enabled"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00060B7C File Offset: 0x0005ED7C
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x00060BA5 File Offset: 0x0005EDA5
		public virtual DataSourceCacheExpiry ExpirationPolicy
		{
			get
			{
				object obj = this.ViewState["ExpirationPolicy"];
				if (obj != null)
				{
					return (DataSourceCacheExpiry)obj;
				}
				return DataSourceCacheExpiry.Absolute;
			}
			set
			{
				if (value < DataSourceCacheExpiry.Absolute || value > DataSourceCacheExpiry.Sliding)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("DataSourceCache_InvalidExpiryPolicy"));
				}
				this.ViewState["ExpirationPolicy"] = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x00060BD8 File Offset: 0x0005EDD8
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x00060C05 File Offset: 0x0005EE05
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataSourceCache_KeyDependency")]
		public virtual string KeyDependency
		{
			get
			{
				object obj = this.ViewState["KeyDependency"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["KeyDependency"] = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x00060C18 File Offset: 0x0005EE18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00060C46 File Offset: 0x0005EE46
		public void Invalidate(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			HttpRuntime.Cache.InternalCache.Remove(key);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00060C84 File Offset: 0x0005EE84
		public object LoadDataFromCache(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			return HttpRuntime.Cache.InternalCache.Get(key);
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00060CC1 File Offset: 0x0005EEC1
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x00060CD2 File Offset: 0x0005EED2
		public void SaveDataToCache(string key, object data)
		{
			this.SaveDataToCache(key, data, null);
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x00060CDD File Offset: 0x0005EEDD
		public void SaveDataToCache(string key, object data, CacheDependency dependency)
		{
			this.SaveDataToCacheInternal(key, data, dependency);
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x00060CE8 File Offset: 0x0005EEE8
		protected virtual void SaveDataToCacheInternal(string key, object data, CacheDependency dependency)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			DateTime absoluteExpiration = Cache.NoAbsoluteExpiration;
			TimeSpan slidingExpiration = Cache.NoSlidingExpiration;
			DataSourceCacheExpiry expirationPolicy = this.ExpirationPolicy;
			if (expirationPolicy != DataSourceCacheExpiry.Absolute)
			{
				if (expirationPolicy == DataSourceCacheExpiry.Sliding)
				{
					slidingExpiration = TimeSpan.FromSeconds((double)this.Duration);
				}
			}
			else
			{
				absoluteExpiration = DateTime.UtcNow.AddSeconds((double)((this.Duration == 0) ? int.MaxValue : this.Duration));
			}
			AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
			if (this.KeyDependency.Length > 0)
			{
				string[] cachekeys = new string[]
				{
					this.KeyDependency
				};
				aggregateCacheDependency.Add(new CacheDependency[]
				{
					new CacheDependency(null, cachekeys)
				});
			}
			if (dependency != null)
			{
				aggregateCacheDependency.Add(new CacheDependency[]
				{
					dependency
				});
			}
			HttpRuntime.Cache.InternalCache.Insert(key, data, new CacheInsertOptions
			{
				Dependencies = aggregateCacheDependency,
				AbsoluteExpiration = absoluteExpiration,
				SlidingExpiration = slidingExpiration
			});
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x00060DED File Offset: 0x0005EFED
		protected virtual object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return ((IStateManager)this._viewState).SaveViewState();
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00060E04 File Offset: 0x0005F004
		protected void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x00060E20 File Offset: 0x0005F020
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x00060E28 File Offset: 0x0005F028
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x00060E31 File Offset: 0x0005F031
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00060E39 File Offset: 0x0005F039
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400196C RID: 6508
		public const int Infinite = 0;

		// Token: 0x0400196D RID: 6509
		private bool _tracking;

		// Token: 0x0400196E RID: 6510
		private StateBag _viewState;
	}
}
