using System;

namespace NXWRZ.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class nxwrz_bracket
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002181 File Offset: 0x00000381
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002178 File Offset: 0x00000378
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002192 File Offset: 0x00000392
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002189 File Offset: 0x00000389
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000021A3 File Offset: 0x000003A3
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000219A File Offset: 0x0000039A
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000003B4
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000021AB File Offset: 0x000003AB
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000003C5
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000021BC File Offset: 0x000003BC
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000021D6 File Offset: 0x000003D6
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000021CD File Offset: 0x000003CD
		public DateTime? CreateTime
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

		// Token: 0x04000011 RID: 17
		private Guid _id;

		// Token: 0x04000012 RID: 18
		private int? _columnid;

		// Token: 0x04000013 RID: 19
		private string _columnpath;

		// Token: 0x04000014 RID: 20
		private string _name;

		// Token: 0x04000015 RID: 21
		private Guid _creator;

		// Token: 0x04000016 RID: 22
		private DateTime? _createtime;
	}
}
