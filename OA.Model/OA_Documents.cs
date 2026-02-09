using System;

namespace OA.Model
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public class OA_Documents
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00004B4A File Offset: 0x00002D4A
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00004B41 File Offset: 0x00002D41
		public int DocID
		{
			get
			{
				return this._docid;
			}
			set
			{
				this._docid = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00004B5B File Offset: 0x00002D5B
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00004B52 File Offset: 0x00002D52
		public string DocNum
		{
			get
			{
				return this._docnum;
			}
			set
			{
				this._docnum = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00004B6C File Offset: 0x00002D6C
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00004B63 File Offset: 0x00002D63
		public string KeyWord
		{
			get
			{
				return this._keyword;
			}
			set
			{
				this._keyword = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00004B7D File Offset: 0x00002D7D
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00004B74 File Offset: 0x00002D74
		public string DocTitle
		{
			get
			{
				return this._doctitle;
			}
			set
			{
				this._doctitle = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00004B8E File Offset: 0x00002D8E
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00004B85 File Offset: 0x00002D85
		public string SubTitle
		{
			get
			{
				return this._subtitle;
			}
			set
			{
				this._subtitle = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00004B9F File Offset: 0x00002D9F
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00004B96 File Offset: 0x00002D96
		public Guid SendUser
		{
			get
			{
				return this._senduser;
			}
			set
			{
				this._senduser = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00004BB0 File Offset: 0x00002DB0
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00004BA7 File Offset: 0x00002DA7
		public DateTime? SendTime
		{
			get
			{
				return this._sendtime;
			}
			set
			{
				this._sendtime = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00004BC1 File Offset: 0x00002DC1
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00004BB8 File Offset: 0x00002DB8
		public string SendFrom
		{
			get
			{
				return this._sendfrom;
			}
			set
			{
				this._sendfrom = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00004BD2 File Offset: 0x00002DD2
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x00004BC9 File Offset: 0x00002DC9
		public int? ToType
		{
			get
			{
				return this._totype;
			}
			set
			{
				this._totype = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00004BE3 File Offset: 0x00002DE3
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00004BDA File Offset: 0x00002DDA
		public string ToID
		{
			get
			{
				return this._toid;
			}
			set
			{
				this._toid = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00004BF4 File Offset: 0x00002DF4
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00004BEB File Offset: 0x00002DEB
		public string FileType
		{
			get
			{
				return this._filetype;
			}
			set
			{
				this._filetype = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00004C05 File Offset: 0x00002E05
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00004BFC File Offset: 0x00002DFC
		public string FilePath
		{
			get
			{
				return this._filepath;
			}
			set
			{
				this._filepath = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00004C16 File Offset: 0x00002E16
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00004C0D File Offset: 0x00002E0D
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x04000267 RID: 615
		private int _docid;

		// Token: 0x04000268 RID: 616
		private string _docnum;

		// Token: 0x04000269 RID: 617
		private string _keyword;

		// Token: 0x0400026A RID: 618
		private string _doctitle;

		// Token: 0x0400026B RID: 619
		private string _subtitle;

		// Token: 0x0400026C RID: 620
		private Guid _senduser;

		// Token: 0x0400026D RID: 621
		private DateTime? _sendtime;

		// Token: 0x0400026E RID: 622
		private string _sendfrom;

		// Token: 0x0400026F RID: 623
		private int? _totype;

		// Token: 0x04000270 RID: 624
		private string _toid;

		// Token: 0x04000271 RID: 625
		private string _filetype;

		// Token: 0x04000272 RID: 626
		private string _filepath;

		// Token: 0x04000273 RID: 627
		private string _remark;
	}
}
