using System;

namespace JSSurvey.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class jspj_survey_grade
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000025A8 File Offset: 0x000007A8
		// (set) Token: 0x0600004E RID: 78 RVA: 0x0000259B File Offset: 0x0000079B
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025CC File Offset: 0x000007CC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000025C0 File Offset: 0x000007C0
		public string GradeCode
		{
			get
			{
				return this._gradecode;
			}
			set
			{
				this._gradecode = value;
			}
		}

		// Token: 0x04000025 RID: 37
		private Guid _id;

		// Token: 0x04000026 RID: 38
		private string _gradecode;
	}
}
