using System;

namespace OA.Model
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class OA_GongWen_Files_New
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00003319 File Offset: 0x00001519
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000332B File Offset: 0x0000152B
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00003322 File Offset: 0x00001522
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000333C File Offset: 0x0000153C
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00003333 File Offset: 0x00001533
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000334D File Offset: 0x0000154D
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00003344 File Offset: 0x00001544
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000335E File Offset: 0x0000155E
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00003355 File Offset: 0x00001555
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000336F File Offset: 0x0000156F
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00003366 File Offset: 0x00001566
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00003380 File Offset: 0x00001580
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00003377 File Offset: 0x00001577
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00003391 File Offset: 0x00001591
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00003388 File Offset: 0x00001588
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000033A2 File Offset: 0x000015A2
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00003399 File Offset: 0x00001599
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

		// Token: 0x0400010B RID: 267
		private Guid _id;

		// Token: 0x0400010C RID: 268
		private int _columnid;

		// Token: 0x0400010D RID: 269
		private string _columnpath;

		// Token: 0x0400010E RID: 270
		private Guid _gongwenid;

		// Token: 0x0400010F RID: 271
		private string _filename;

		// Token: 0x04000110 RID: 272
		private string _filepath;

		// Token: 0x04000111 RID: 273
		private DateTime _createtime;

		// Token: 0x04000112 RID: 274
		private Guid _createuser;

		// Token: 0x04000113 RID: 275
		private string _typecode;
	}
}
