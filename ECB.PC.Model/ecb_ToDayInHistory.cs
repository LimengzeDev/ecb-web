using System;

namespace ECB.PC.Model
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class ecb_ToDayInHistory
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x000066F4 File Offset: 0x000048F4
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x000066E8 File Offset: 0x000048E8
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00006718 File Offset: 0x00004918
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0000670C File Offset: 0x0000490C
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000673C File Offset: 0x0000493C
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00006730 File Offset: 0x00004930
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00006760 File Offset: 0x00004960
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00006754 File Offset: 0x00004954
		public string ImgUrl
		{
			get
			{
				return this._imgurl;
			}
			set
			{
				this._imgurl = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00006784 File Offset: 0x00004984
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00006778 File Offset: 0x00004978
		public string ZhaiYao
		{
			get
			{
				return this._zhaiyao;
			}
			set
			{
				this._zhaiyao = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000067A8 File Offset: 0x000049A8
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0000679C File Offset: 0x0000499C
		public DateTime ToDay
		{
			get
			{
				return this._today;
			}
			set
			{
				this._today = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000067CC File Offset: 0x000049CC
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000067C0 File Offset: 0x000049C0
		public DateTime RecordDate
		{
			get
			{
				return this._recorddate;
			}
			set
			{
				this._recorddate = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000067F0 File Offset: 0x000049F0
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x000067E4 File Offset: 0x000049E4
		public Guid RecordUserId
		{
			get
			{
				return this._recorduserid;
			}
			set
			{
				this._recorduserid = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00006814 File Offset: 0x00004A14
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00006808 File Offset: 0x00004A08
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00006838 File Offset: 0x00004A38
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0000682C File Offset: 0x00004A2C
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x04000204 RID: 516
		private Guid _id;

		// Token: 0x04000205 RID: 517
		private string _title;

		// Token: 0x04000206 RID: 518
		private string _content;

		// Token: 0x04000207 RID: 519
		private string _imgurl;

		// Token: 0x04000208 RID: 520
		private string _zhaiyao;

		// Token: 0x04000209 RID: 521
		private DateTime _today;

		// Token: 0x0400020A RID: 522
		private DateTime _recorddate;

		// Token: 0x0400020B RID: 523
		private Guid _recorduserid;

		// Token: 0x0400020C RID: 524
		private int _columnid;

		// Token: 0x0400020D RID: 525
		private string _columnpath;
	}
}
