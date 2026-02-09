using System;

namespace WPSL.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class wpsl_apply_records
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021D0 File Offset: 0x000003D0
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000021C7 File Offset: 0x000003C7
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000021E1 File Offset: 0x000003E1
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000021D8 File Offset: 0x000003D8
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000021F2 File Offset: 0x000003F2
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000021E9 File Offset: 0x000003E9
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002203 File Offset: 0x00000403
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000021FA File Offset: 0x000003FA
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002214 File Offset: 0x00000414
		// (set) Token: 0x06000034 RID: 52 RVA: 0x0000220B File Offset: 0x0000040B
		public Guid FlowId
		{
			get
			{
				return this._flowid;
			}
			set
			{
				this._flowid = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002225 File Offset: 0x00000425
		// (set) Token: 0x06000036 RID: 54 RVA: 0x0000221C File Offset: 0x0000041C
		public string FlowCode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002236 File Offset: 0x00000436
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000222D File Offset: 0x0000042D
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002247 File Offset: 0x00000447
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000223E File Offset: 0x0000043E
		public Guid Modifier
		{
			get
			{
				return this._modifier;
			}
			set
			{
				this._modifier = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002258 File Offset: 0x00000458
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000224F File Offset: 0x0000044F
		public DateTime? ModifTime
		{
			get
			{
				return this._modiftime;
			}
			set
			{
				this._modiftime = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002269 File Offset: 0x00000469
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002260 File Offset: 0x00000460
		public Guid CheckId
		{
			get
			{
				return this._checkId;
			}
			set
			{
				this._checkId = value;
			}
		}

		// Token: 0x04000015 RID: 21
		private Guid _id;

		// Token: 0x04000016 RID: 22
		private string _applyno;

		// Token: 0x04000017 RID: 23
		private int _columnid;

		// Token: 0x04000018 RID: 24
		private string _columnpath;

		// Token: 0x04000019 RID: 25
		private Guid _flowid;

		// Token: 0x0400001A RID: 26
		private string _flowcode;

		// Token: 0x0400001B RID: 27
		private string _statuscode;

		// Token: 0x0400001C RID: 28
		private Guid _modifier;

		// Token: 0x0400001D RID: 29
		private DateTime? _modiftime;

		// Token: 0x0400001E RID: 30
		private Guid _checkId;
	}
}
