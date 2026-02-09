using System;

namespace JSSurvey.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class jspj_survey_items
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025EF File Offset: 0x000007EF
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002620 File Offset: 0x00000820
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002614 File Offset: 0x00000814
		public string content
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002644 File Offset: 0x00000844
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002638 File Offset: 0x00000838
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002668 File Offset: 0x00000868
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000265C File Offset: 0x0000085C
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000268C File Offset: 0x0000088C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002680 File Offset: 0x00000880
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026B0 File Offset: 0x000008B0
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A4 File Offset: 0x000008A4
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D4 File Offset: 0x000008D4
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C8 File Offset: 0x000008C8
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026EC File Offset: 0x000008EC
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x04000027 RID: 39
		private Guid _id;

		// Token: 0x04000028 RID: 40
		private string _content;

		// Token: 0x04000029 RID: 41
		private bool _isenable;

		// Token: 0x0400002A RID: 42
		private int _columnid;

		// Token: 0x0400002B RID: 43
		private string _columnpath;

		// Token: 0x0400002C RID: 44
		private int? _orderid;

		// Token: 0x0400002D RID: 45
		private DateTime _createdate;

		// Token: 0x0400002E RID: 46
		private Guid _createuserid;
	}
}
