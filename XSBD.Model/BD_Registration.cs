using System;

namespace XSBD.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class BD_Registration
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000226B File Offset: 0x0000046B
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000229C File Offset: 0x0000049C
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000022E4 File Offset: 0x000004E4
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002308 File Offset: 0x00000508
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		public string RegistrationSms
		{
			get
			{
				return this._registrationsms;
			}
			set
			{
				this._registrationsms = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002350 File Offset: 0x00000550
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		public string RegisteredSms
		{
			get
			{
				return this._registeredsms;
			}
			set
			{
				this._registeredsms = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002374 File Offset: 0x00000574
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002368 File Offset: 0x00000568
		public string AdmissionTips
		{
			get
			{
				return this._admissiontips;
			}
			set
			{
				this._admissiontips = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000030 RID: 48 RVA: 0x0000238C File Offset: 0x0000058C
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000023BC File Offset: 0x000005BC
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000023B0 File Offset: 0x000005B0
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000023E0 File Offset: 0x000005E0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023D4 File Offset: 0x000005D4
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000023F8 File Offset: 0x000005F8
		public string GradeCode
		{
			get
			{
				return this._gradeCode;
			}
			set
			{
				this._gradeCode = value;
			}
		}

		// Token: 0x0400000F RID: 15
		private Guid _id;

		// Token: 0x04000010 RID: 16
		private string _name;

		// Token: 0x04000011 RID: 17
		private int? _columnid;

		// Token: 0x04000012 RID: 18
		private string _columnpath;

		// Token: 0x04000013 RID: 19
		private string _schoolyear;

		// Token: 0x04000014 RID: 20
		private string _registrationsms;

		// Token: 0x04000015 RID: 21
		private string _registeredsms;

		// Token: 0x04000016 RID: 22
		private string _admissiontips;

		// Token: 0x04000017 RID: 23
		private bool _isenable;

		// Token: 0x04000018 RID: 24
		private Guid _creator;

		// Token: 0x04000019 RID: 25
		private DateTime? _createtime;

		// Token: 0x0400001A RID: 26
		private string _gradeCode;
	}
}
