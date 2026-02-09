using System;

namespace YunEdu.Model
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class JC_SchoolCalendar
	{
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x000047BC File Offset: 0x000037BC
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x000047B3 File Offset: 0x000037B3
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

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000047CD File Offset: 0x000037CD
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x000047C4 File Offset: 0x000037C4
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x000047DE File Offset: 0x000037DE
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x000047D5 File Offset: 0x000037D5
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x000047EF File Offset: 0x000037EF
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x000047E6 File Offset: 0x000037E6
		public string Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00004800 File Offset: 0x00003800
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x000047F7 File Offset: 0x000037F7
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00004811 File Offset: 0x00003811
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00004808 File Offset: 0x00003808
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x04000244 RID: 580
		private Guid _id;

		// Token: 0x04000245 RID: 581
		private int? _schoolcolumnid;

		// Token: 0x04000246 RID: 582
		private string _schoolcolumnpath;

		// Token: 0x04000247 RID: 583
		private string _contents;

		// Token: 0x04000248 RID: 584
		private DateTime? _lasteditdate;

		// Token: 0x04000249 RID: 585
		private Guid _lasteditby;
	}
}
