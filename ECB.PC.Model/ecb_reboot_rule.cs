using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class ecb_reboot_rule
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00005734 File Offset: 0x00003934
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00005728 File Offset: 0x00003928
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00005758 File Offset: 0x00003958
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000574C File Offset: 0x0000394C
		public int? ColumnId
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000577C File Offset: 0x0000397C
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00005770 File Offset: 0x00003970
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000057A0 File Offset: 0x000039A0
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00005794 File Offset: 0x00003994
		public string RuleName
		{
			get
			{
				return this._rulename;
			}
			set
			{
				this._rulename = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000349 RID: 841 RVA: 0x000057C4 File Offset: 0x000039C4
		// (set) Token: 0x06000348 RID: 840 RVA: 0x000057B8 File Offset: 0x000039B8
		public string Ids
		{
			get
			{
				return this._ids;
			}
			set
			{
				this._ids = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600034B RID: 843 RVA: 0x000057E8 File Offset: 0x000039E8
		// (set) Token: 0x0600034A RID: 842 RVA: 0x000057DC File Offset: 0x000039DC
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000580C File Offset: 0x00003A0C
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00005800 File Offset: 0x00003A00
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x04000192 RID: 402
		private Guid _id;

		// Token: 0x04000193 RID: 403
		private int? _columnid;

		// Token: 0x04000194 RID: 404
		private string _columnpath;

		// Token: 0x04000195 RID: 405
		private string _rulename;

		// Token: 0x04000196 RID: 406
		private string _ids;

		// Token: 0x04000197 RID: 407
		private DateTime? _lastedittime;

		// Token: 0x04000198 RID: 408
		private Guid _lasteditor;

		// Token: 0x04000199 RID: 409
		public bool IsUpdate;
	}
}
