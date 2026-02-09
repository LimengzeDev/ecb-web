using System;

namespace YunEdu.Model
{
	// Token: 0x02000098 RID: 152
	[Serializable]
	public class UserInfo_KaoHes
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0000B415 File Offset: 0x0000A415
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x0000B40C File Offset: 0x0000A40C
		public int KaoHeId
		{
			get
			{
				return this._kaoheid;
			}
			set
			{
				this._kaoheid = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0000B426 File Offset: 0x0000A426
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0000B41D File Offset: 0x0000A41D
		public Guid UserId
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

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0000B437 File Offset: 0x0000A437
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0000B42E File Offset: 0x0000A42E
		public int? Year
		{
			get
			{
				return this._year;
			}
			set
			{
				this._year = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0000B448 File Offset: 0x0000A448
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0000B43F File Offset: 0x0000A43F
		public DateTime? CreateDate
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

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x0000B459 File Offset: 0x0000A459
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0000B450 File Offset: 0x0000A450
		public string Result
		{
			get
			{
				return this._result;
			}
			set
			{
				this._result = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x0000B46A File Offset: 0x0000A46A
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x0000B461 File Offset: 0x0000A461
		public string ResultSummary
		{
			get
			{
				return this._resultsummary;
			}
			set
			{
				this._resultsummary = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x0000B47B File Offset: 0x0000A47B
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x0000B472 File Offset: 0x0000A472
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

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x0000B48C File Offset: 0x0000A48C
		// (set) Token: 0x0600115C RID: 4444 RVA: 0x0000B483 File Offset: 0x0000A483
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

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0000B49D File Offset: 0x0000A49D
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x0000B494 File Offset: 0x0000A494
		public string PersonSummary
		{
			get
			{
				return this._personsummary;
			}
			set
			{
				this._personsummary = value;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x0000B4AE File Offset: 0x0000A4AE
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x0000B4A5 File Offset: 0x0000A4A5
		public int? SumScore
		{
			get
			{
				return this._sumscore;
			}
			set
			{
				this._sumscore = value;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0000B4BF File Offset: 0x0000A4BF
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x0000B4B6 File Offset: 0x0000A4B6
		public bool IsSubmit
		{
			get
			{
				return this._issubmit;
			}
			set
			{
				this._issubmit = value;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x0000B4D0 File Offset: 0x0000A4D0
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x0000B4C7 File Offset: 0x0000A4C7
		public bool IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0000B4E1 File Offset: 0x0000A4E1
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x0000B4D8 File Offset: 0x0000A4D8
		public DateTime? PassedDate
		{
			get
			{
				return this._passeddate;
			}
			set
			{
				this._passeddate = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0000B4F2 File Offset: 0x0000A4F2
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x0000B4E9 File Offset: 0x0000A4E9
		public DateTime? SubmitDate
		{
			get
			{
				return this._submitdate;
			}
			set
			{
				this._submitdate = value;
			}
		}

		// Token: 0x04000871 RID: 2161
		private int _kaoheid;

		// Token: 0x04000872 RID: 2162
		private Guid _userid;

		// Token: 0x04000873 RID: 2163
		private int? _year;

		// Token: 0x04000874 RID: 2164
		private DateTime? _createdate;

		// Token: 0x04000875 RID: 2165
		private string _result;

		// Token: 0x04000876 RID: 2166
		private string _resultsummary;

		// Token: 0x04000877 RID: 2167
		private int? _columnid;

		// Token: 0x04000878 RID: 2168
		private string _columnpath;

		// Token: 0x04000879 RID: 2169
		private string _personsummary;

		// Token: 0x0400087A RID: 2170
		private int? _sumscore;

		// Token: 0x0400087B RID: 2171
		private bool _issubmit;

		// Token: 0x0400087C RID: 2172
		private bool _ispassed;

		// Token: 0x0400087D RID: 2173
		private DateTime? _passeddate;

		// Token: 0x0400087E RID: 2174
		private DateTime? _submitdate;
	}
}
