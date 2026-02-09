using System;

namespace System.Web.UI
{
	// Token: 0x020002E6 RID: 742
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class PartialCachingAttribute : Attribute
	{
		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x00070A90 File Offset: 0x0006EC90
		// (set) Token: 0x0600228F RID: 8847 RVA: 0x00070A98 File Offset: 0x0006EC98
		public int Duration
		{
			get
			{
				return this._duration;
			}
			set
			{
				this._duration = value;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x00070AA1 File Offset: 0x0006ECA1
		// (set) Token: 0x06002291 RID: 8849 RVA: 0x00070AA9 File Offset: 0x0006ECA9
		public string VaryByParams
		{
			get
			{
				return this._varyByParams;
			}
			set
			{
				this._varyByParams = value;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x00070AB2 File Offset: 0x0006ECB2
		// (set) Token: 0x06002293 RID: 8851 RVA: 0x00070ABA File Offset: 0x0006ECBA
		public string VaryByControls
		{
			get
			{
				return this._varyByControls;
			}
			set
			{
				this._varyByControls = value;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x00070AC3 File Offset: 0x0006ECC3
		// (set) Token: 0x06002295 RID: 8853 RVA: 0x00070ACB File Offset: 0x0006ECCB
		public string VaryByCustom
		{
			get
			{
				return this._varyByCustom;
			}
			set
			{
				this._varyByCustom = value;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x00070AD4 File Offset: 0x0006ECD4
		// (set) Token: 0x06002297 RID: 8855 RVA: 0x00070ADC File Offset: 0x0006ECDC
		public string SqlDependency
		{
			get
			{
				return this._sqlDependency;
			}
			set
			{
				this._sqlDependency = value;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x00070AE5 File Offset: 0x0006ECE5
		// (set) Token: 0x06002299 RID: 8857 RVA: 0x00070AED File Offset: 0x0006ECED
		public bool Shared
		{
			get
			{
				return this._shared;
			}
			set
			{
				this._shared = value;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x00070AF6 File Offset: 0x0006ECF6
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x00070B0C File Offset: 0x0006ED0C
		public string ProviderName
		{
			get
			{
				if (this._providerName == null)
				{
					return "AspNetInternalProvider";
				}
				return this._providerName;
			}
			set
			{
				if (value == "AspNetInternalProvider")
				{
					value = null;
				}
				this._providerName = value;
			}
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x00070B25 File Offset: 0x0006ED25
		public PartialCachingAttribute(int duration)
		{
			this._duration = duration;
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x00070B34 File Offset: 0x0006ED34
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom) : this(duration, varyByParams, varyByControls, varyByCustom, null, false)
		{
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x00070B43 File Offset: 0x0006ED43
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, bool shared) : this(duration, varyByParams, varyByControls, varyByCustom, null, shared)
		{
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x00070B53 File Offset: 0x0006ED53
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, bool shared)
		{
			this._duration = duration;
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._shared = shared;
			this._sqlDependency = sqlDependency;
		}

		// Token: 0x04001C44 RID: 7236
		private int _duration;

		// Token: 0x04001C45 RID: 7237
		private string _varyByParams;

		// Token: 0x04001C46 RID: 7238
		private string _varyByControls;

		// Token: 0x04001C47 RID: 7239
		private string _varyByCustom;

		// Token: 0x04001C48 RID: 7240
		private string _sqlDependency;

		// Token: 0x04001C49 RID: 7241
		private bool _shared;

		// Token: 0x04001C4A RID: 7242
		private string _providerName;
	}
}
