using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002EC RID: 748
	[Serializable]
	internal class ControlCachedVary
	{
		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x0007195E File Offset: 0x0006FB5E
		internal Guid CachedVaryId
		{
			get
			{
				return this._cachedVaryId;
			}
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00071966 File Offset: 0x0006FB66
		internal ControlCachedVary(string[] varyByParams, string[] varyByControls, string varyByCustom)
		{
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._cachedVaryId = Guid.NewGuid();
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x00071990 File Offset: 0x0006FB90
		public override bool Equals(object obj)
		{
			if (!(obj is ControlCachedVary))
			{
				return false;
			}
			ControlCachedVary controlCachedVary = (ControlCachedVary)obj;
			return this._varyByCustom == controlCachedVary._varyByCustom && StringUtil.StringArrayEquals(this._varyByParams, controlCachedVary._varyByParams) && StringUtil.StringArrayEquals(this._varyByControls, controlCachedVary._varyByControls);
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000719E8 File Offset: 0x0006FBE8
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddInt(StringUtil.GetNonRandomizedHashCode(this._varyByCustom, false));
			hashCodeCombiner.AddArray(this._varyByParams);
			hashCodeCombiner.AddArray(this._varyByControls);
			return hashCodeCombiner.CombinedHash32;
		}

		// Token: 0x04001C70 RID: 7280
		private Guid _cachedVaryId;

		// Token: 0x04001C71 RID: 7281
		internal readonly string[] _varyByParams;

		// Token: 0x04001C72 RID: 7282
		internal readonly string _varyByCustom;

		// Token: 0x04001C73 RID: 7283
		internal readonly string[] _varyByControls;
	}
}
