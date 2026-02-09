using System;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000261 RID: 609
	public sealed class ControlCachePolicy
	{
		// Token: 0x06001D10 RID: 7440 RVA: 0x000031C1 File Offset: 0x000013C1
		internal ControlCachePolicy()
		{
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0005EA34 File Offset: 0x0005CC34
		internal ControlCachePolicy(BasePartialCachingControl pcc)
		{
			this._pcc = pcc;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x0005EA43 File Offset: 0x0005CC43
		internal static ControlCachePolicy GetCachePolicyStub()
		{
			return ControlCachePolicy._cachePolicyStub;
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0005EA4A File Offset: 0x0005CC4A
		private void CheckValidCallingContext()
		{
			if (this._pcc == null)
			{
				throw new HttpException(SR.GetString("UC_not_cached"));
			}
			if (this._pcc.ControlState >= ControlState.PreRendered)
			{
				throw new HttpException(SR.GetString("UCCachePolicy_unavailable"));
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x0005EA82 File Offset: 0x0005CC82
		public bool SupportsCaching
		{
			get
			{
				return this._pcc != null;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x0005EA8D File Offset: 0x0005CC8D
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x0005EAA3 File Offset: 0x0005CCA3
		public bool Cached
		{
			get
			{
				this.CheckValidCallingContext();
				return !this._pcc._cachingDisabled;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc._cachingDisabled = !value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0005EABA File Offset: 0x0005CCBA
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x0005EACD File Offset: 0x0005CCCD
		public TimeSpan Duration
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.Duration;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.Duration = value;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x0005EAE1 File Offset: 0x0005CCE1
		public HttpCacheVaryByParams VaryByParams
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.VaryByParams;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x0005EAF4 File Offset: 0x0005CCF4
		// (set) Token: 0x06001D1B RID: 7451 RVA: 0x0005EB07 File Offset: 0x0005CD07
		public string VaryByControl
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.VaryByControl;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.VaryByControl = value;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x0005EB1B File Offset: 0x0005CD1B
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x0005EB2E File Offset: 0x0005CD2E
		public CacheDependency Dependency
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.Dependency;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.Dependency = value;
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x0005EB42 File Offset: 0x0005CD42
		public void SetVaryByCustom(string varyByCustom)
		{
			this.CheckValidCallingContext();
			this._pcc._varyByCustom = varyByCustom;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0005EB56 File Offset: 0x0005CD56
		public void SetSlidingExpiration(bool useSlidingExpiration)
		{
			this.CheckValidCallingContext();
			this._pcc._useSlidingExpiration = useSlidingExpiration;
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0005EB6A File Offset: 0x0005CD6A
		public void SetExpires(DateTime expirationTime)
		{
			this.CheckValidCallingContext();
			this._pcc._utcExpirationTime = DateTimeUtil.ConvertToUniversalTime(expirationTime);
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x0005EB83 File Offset: 0x0005CD83
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x0005EBA9 File Offset: 0x0005CDA9
		public string ProviderName
		{
			get
			{
				this.CheckValidCallingContext();
				if (this._pcc._provider == null)
				{
					return "AspNetInternalProvider";
				}
				return this._pcc._provider;
			}
			set
			{
				this.CheckValidCallingContext();
				if (value == "AspNetInternalProvider")
				{
					value = null;
				}
				OutputCache.ThrowIfProviderNotFound(value);
				this._pcc._provider = value;
			}
		}

		// Token: 0x0400193A RID: 6458
		private static ControlCachePolicy _cachePolicyStub = new ControlCachePolicy();

		// Token: 0x0400193B RID: 6459
		private BasePartialCachingControl _pcc;
	}
}
