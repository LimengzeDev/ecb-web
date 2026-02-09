using System;

namespace YunEdu.Model
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public class User_Honors
	{
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0000B753 File Offset: 0x0000A753
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0000B74A File Offset: 0x0000A74A
		public Guid HonorID
		{
			get
			{
				return this._honorid;
			}
			set
			{
				this._honorid = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0000B764 File Offset: 0x0000A764
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0000B75B File Offset: 0x0000A75B
		public Guid UserID
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0000B775 File Offset: 0x0000A775
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0000B76C File Offset: 0x0000A76C
		public string LevelName
		{
			get
			{
				return this._levelname;
			}
			set
			{
				this._levelname = value;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0000B786 File Offset: 0x0000A786
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0000B77D File Offset: 0x0000A77D
		public string HonorName
		{
			get
			{
				return this._honorname;
			}
			set
			{
				this._honorname = value;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0000B797 File Offset: 0x0000A797
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0000B78E File Offset: 0x0000A78E
		public DateTime HonorTime
		{
			get
			{
				return this._honortime;
			}
			set
			{
				this._honortime = value;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0000B7A8 File Offset: 0x0000A7A8
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x0000B79F File Offset: 0x0000A79F
		public string ConferDepartment
		{
			get
			{
				return this._conferdepartment;
			}
			set
			{
				this._conferdepartment = value;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0000B7B9 File Offset: 0x0000A7B9
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0000B7B0 File Offset: 0x0000A7B0
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x0000B7CA File Offset: 0x0000A7CA
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0000B7C1 File Offset: 0x0000A7C1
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

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x0000B7DB File Offset: 0x0000A7DB
		// (set) Token: 0x060011BC RID: 4540 RVA: 0x0000B7D2 File Offset: 0x0000A7D2
		public DateTime LastEditDate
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

		// Token: 0x040008A0 RID: 2208
		private Guid _honorid;

		// Token: 0x040008A1 RID: 2209
		private Guid _userid;

		// Token: 0x040008A2 RID: 2210
		private string _levelname;

		// Token: 0x040008A3 RID: 2211
		private string _honorname;

		// Token: 0x040008A4 RID: 2212
		private DateTime _honortime;

		// Token: 0x040008A5 RID: 2213
		private string _conferdepartment;

		// Token: 0x040008A6 RID: 2214
		private bool _isdelete;

		// Token: 0x040008A7 RID: 2215
		private Guid _lasteditby;

		// Token: 0x040008A8 RID: 2216
		private DateTime _lasteditdate = DateTime.Now;
	}
}
