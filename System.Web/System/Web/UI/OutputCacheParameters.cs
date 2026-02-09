using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002D0 RID: 720
	public sealed class OutputCacheParameters
	{
		// Token: 0x0600205E RID: 8286 RVA: 0x00067F17 File Offset: 0x00066117
		internal bool IsParameterSet(OutputCacheParameter value)
		{
			return this._flags[(int)value];
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600205F RID: 8287 RVA: 0x00067F25 File Offset: 0x00066125
		// (set) Token: 0x06002060 RID: 8288 RVA: 0x00067F2D File Offset: 0x0006612D
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				this._flags[4] = true;
				this._enabled = value;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x00067F43 File Offset: 0x00066143
		// (set) Token: 0x06002062 RID: 8290 RVA: 0x00067F4B File Offset: 0x0006614B
		public int Duration
		{
			get
			{
				return this._duration;
			}
			set
			{
				this._flags[2] = true;
				this._duration = value;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002063 RID: 8291 RVA: 0x00067F61 File Offset: 0x00066161
		// (set) Token: 0x06002064 RID: 8292 RVA: 0x00067F69 File Offset: 0x00066169
		public OutputCacheLocation Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._flags[8] = true;
				this._location = value;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x00067F7F File Offset: 0x0006617F
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x00067F87 File Offset: 0x00066187
		public string VaryByCustom
		{
			get
			{
				return this._varyByCustom;
			}
			set
			{
				this._flags[128] = true;
				this._varyByCustom = value;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x00067FA1 File Offset: 0x000661A1
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x00067FA9 File Offset: 0x000661A9
		public string VaryByParam
		{
			get
			{
				return this._varyByParam;
			}
			set
			{
				this._flags[512] = true;
				this._varyByParam = value;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x00067FC3 File Offset: 0x000661C3
		// (set) Token: 0x0600206A RID: 8298 RVA: 0x00067FCB File Offset: 0x000661CB
		public string VaryByContentEncoding
		{
			get
			{
				return this._varyByContentEncoding;
			}
			set
			{
				this._flags[1024] = true;
				this._varyByContentEncoding = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x00067FE5 File Offset: 0x000661E5
		// (set) Token: 0x0600206C RID: 8300 RVA: 0x00067FED File Offset: 0x000661ED
		public string VaryByHeader
		{
			get
			{
				return this._varyByHeader;
			}
			set
			{
				this._flags[256] = true;
				this._varyByHeader = value;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x00068007 File Offset: 0x00066207
		// (set) Token: 0x0600206E RID: 8302 RVA: 0x0006800F File Offset: 0x0006620F
		public bool NoStore
		{
			get
			{
				return this._noStore;
			}
			set
			{
				this._flags[16] = true;
				this._noStore = value;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x00068026 File Offset: 0x00066226
		// (set) Token: 0x06002070 RID: 8304 RVA: 0x0006802E File Offset: 0x0006622E
		public string SqlDependency
		{
			get
			{
				return this._sqlDependency;
			}
			set
			{
				this._flags[32] = true;
				this._sqlDependency = value;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002071 RID: 8305 RVA: 0x00068045 File Offset: 0x00066245
		// (set) Token: 0x06002072 RID: 8306 RVA: 0x0006804D File Offset: 0x0006624D
		public string VaryByControl
		{
			get
			{
				return this._varyByControl;
			}
			set
			{
				this._flags[64] = true;
				this._varyByControl = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002073 RID: 8307 RVA: 0x00068064 File Offset: 0x00066264
		// (set) Token: 0x06002074 RID: 8308 RVA: 0x0006806C File Offset: 0x0006626C
		public string CacheProfile
		{
			get
			{
				return this._cacheProfile;
			}
			set
			{
				this._flags[1] = true;
				this._cacheProfile = value;
			}
		}

		// Token: 0x04001B22 RID: 6946
		private SimpleBitVector32 _flags;

		// Token: 0x04001B23 RID: 6947
		private bool _enabled = true;

		// Token: 0x04001B24 RID: 6948
		private int _duration;

		// Token: 0x04001B25 RID: 6949
		private OutputCacheLocation _location;

		// Token: 0x04001B26 RID: 6950
		private string _varyByCustom;

		// Token: 0x04001B27 RID: 6951
		private string _varyByParam;

		// Token: 0x04001B28 RID: 6952
		private string _varyByContentEncoding;

		// Token: 0x04001B29 RID: 6953
		private string _varyByHeader;

		// Token: 0x04001B2A RID: 6954
		private bool _noStore;

		// Token: 0x04001B2B RID: 6955
		private string _sqlDependency;

		// Token: 0x04001B2C RID: 6956
		private string _varyByControl;

		// Token: 0x04001B2D RID: 6957
		private string _cacheProfile;
	}
}
