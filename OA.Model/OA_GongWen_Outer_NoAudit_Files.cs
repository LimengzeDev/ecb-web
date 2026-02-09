using System;

namespace OA.Model
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class OA_GongWen_Outer_NoAudit_Files
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x000037DF File Offset: 0x000019DF
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x000037D6 File Offset: 0x000019D6
		public Guid Id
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x000037F0 File Offset: 0x000019F0
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x000037E7 File Offset: 0x000019E7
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

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00003801 File Offset: 0x00001A01
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x000037F8 File Offset: 0x000019F8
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00003812 File Offset: 0x00001A12
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x00003809 File Offset: 0x00001A09
		public Guid GongWenId
		{
			get
			{
				return this._gongwenid;
			}
			set
			{
				this._gongwenid = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00003823 File Offset: 0x00001A23
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000381A File Offset: 0x00001A1A
		public string FileName
		{
			get
			{
				return this._filename;
			}
			set
			{
				this._filename = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00003834 File Offset: 0x00001A34
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000382B File Offset: 0x00001A2B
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

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00003845 File Offset: 0x00001A45
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000383C File Offset: 0x00001A3C
		public DateTime CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003856 File Offset: 0x00001A56
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000384D File Offset: 0x00001A4D
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x04000150 RID: 336
		private Guid _id;

		// Token: 0x04000151 RID: 337
		private int _columnid;

		// Token: 0x04000152 RID: 338
		private string _columnpath;

		// Token: 0x04000153 RID: 339
		private Guid _gongwenid;

		// Token: 0x04000154 RID: 340
		private string _filename;

		// Token: 0x04000155 RID: 341
		private string _filepath;

		// Token: 0x04000156 RID: 342
		private DateTime _createtime;

		// Token: 0x04000157 RID: 343
		private Guid _createuser;
	}
}
