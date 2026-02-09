using System;

namespace OA.Model
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class OA_GongWen_Outer_Files
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000367B File Offset: 0x0000187B
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00003672 File Offset: 0x00001872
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000368C File Offset: 0x0000188C
		// (set) Token: 0x06000299 RID: 665 RVA: 0x00003683 File Offset: 0x00001883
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000369D File Offset: 0x0000189D
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00003694 File Offset: 0x00001894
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

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000036AE File Offset: 0x000018AE
		// (set) Token: 0x0600029D RID: 669 RVA: 0x000036A5 File Offset: 0x000018A5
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000036BF File Offset: 0x000018BF
		// (set) Token: 0x0600029F RID: 671 RVA: 0x000036B6 File Offset: 0x000018B6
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000036D0 File Offset: 0x000018D0
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x000036C7 File Offset: 0x000018C7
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000036E1 File Offset: 0x000018E1
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x000036D8 File Offset: 0x000018D8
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

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x000036F2 File Offset: 0x000018F2
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x000036E9 File Offset: 0x000018E9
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00003703 File Offset: 0x00001903
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x000036FA File Offset: 0x000018FA
		public int Node
		{
			get
			{
				return this._node;
			}
			set
			{
				this._node = value;
			}
		}

		// Token: 0x0400013C RID: 316
		private Guid _id;

		// Token: 0x0400013D RID: 317
		private int _columnid;

		// Token: 0x0400013E RID: 318
		private string _columnpath;

		// Token: 0x0400013F RID: 319
		private Guid _gongwenid;

		// Token: 0x04000140 RID: 320
		private string _filename;

		// Token: 0x04000141 RID: 321
		private string _filepath;

		// Token: 0x04000142 RID: 322
		private DateTime _createtime;

		// Token: 0x04000143 RID: 323
		private Guid _createuser;

		// Token: 0x04000144 RID: 324
		private int _node;
	}
}
