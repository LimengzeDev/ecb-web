using System;

namespace YunEdu.Model
{
	// Token: 0x02000055 RID: 85
	[Serializable]
	public class OAuth_Config
	{
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x000071ED File Offset: 0x000061ED
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x000071E4 File Offset: 0x000061E4
		public Guid ConfigID
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000071FE File Offset: 0x000061FE
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x000071F5 File Offset: 0x000061F5
		public Guid JC_ID
		{
			get
			{
				return this._jc_id;
			}
			set
			{
				this._jc_id = value;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0000720F File Offset: 0x0000620F
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00007206 File Offset: 0x00006206
		public int? AreaID
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00007220 File Offset: 0x00006220
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00007217 File Offset: 0x00006217
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00007231 File Offset: 0x00006231
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00007228 File Offset: 0x00006228
		public bool IsOpenSSO
		{
			get
			{
				return this._isopensso;
			}
			set
			{
				this._isopensso = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00007242 File Offset: 0x00006242
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00007239 File Offset: 0x00006239
		public string SSOServicePath
		{
			get
			{
				return this._ssoservicepath;
			}
			set
			{
				this._ssoservicepath = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00007253 File Offset: 0x00006253
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0000724A File Offset: 0x0000624A
		public string SSOLoginPath
		{
			get
			{
				return this._ssologinpath;
			}
			set
			{
				this._ssologinpath = value;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00007264 File Offset: 0x00006264
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0000725B File Offset: 0x0000625B
		public string SSOLogoutPath
		{
			get
			{
				return this._ssologoutpath;
			}
			set
			{
				this._ssologoutpath = value;
			}
		}

		// Token: 0x040004B8 RID: 1208
		private Guid _configid;

		// Token: 0x040004B9 RID: 1209
		private Guid _jc_id;

		// Token: 0x040004BA RID: 1210
		private int? _areaid;

		// Token: 0x040004BB RID: 1211
		private string _areapath;

		// Token: 0x040004BC RID: 1212
		private bool _isopensso;

		// Token: 0x040004BD RID: 1213
		private string _ssoservicepath;

		// Token: 0x040004BE RID: 1214
		private string _ssologinpath;

		// Token: 0x040004BF RID: 1215
		private string _ssologoutpath;
	}
}
