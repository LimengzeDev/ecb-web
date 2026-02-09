using System;

namespace ECB.PC.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class ecb_class_honor_attachement
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000035C4 File Offset: 0x000017C4
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000035B8 File Offset: 0x000017B8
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000035E8 File Offset: 0x000017E8
		// (set) Token: 0x06000144 RID: 324 RVA: 0x000035DC File Offset: 0x000017DC
		public Guid HonorCode
		{
			get
			{
				return this._honorcode;
			}
			set
			{
				this._honorcode = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000360C File Offset: 0x0000180C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00003600 File Offset: 0x00001800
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00003630 File Offset: 0x00001830
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00003624 File Offset: 0x00001824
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00003654 File Offset: 0x00001854
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00003648 File Offset: 0x00001848
		public DateTime? UploadDate
		{
			get
			{
				return this._uploaddate;
			}
			set
			{
				this._uploaddate = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00003678 File Offset: 0x00001878
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000366C File Offset: 0x0000186C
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000369C File Offset: 0x0000189C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00003690 File Offset: 0x00001890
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

		// Token: 0x040000A0 RID: 160
		private Guid _id;

		// Token: 0x040000A1 RID: 161
		private Guid _honorcode;

		// Token: 0x040000A2 RID: 162
		private string _filename;

		// Token: 0x040000A3 RID: 163
		private string _filepath;

		// Token: 0x040000A4 RID: 164
		private DateTime? _uploaddate;

		// Token: 0x040000A5 RID: 165
		private int? _schoolcolumnid;

		// Token: 0x040000A6 RID: 166
		private string _schoolcolumnpath;
	}
}
