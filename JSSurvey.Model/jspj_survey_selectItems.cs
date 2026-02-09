using System;

namespace JSSurvey.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class jspj_survey_selectItems
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002728 File Offset: 0x00000928
		// (set) Token: 0x06000064 RID: 100 RVA: 0x0000271B File Offset: 0x0000091B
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000274C File Offset: 0x0000094C
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002740 File Offset: 0x00000940
		public Guid SelectItemId
		{
			get
			{
				return this._selectitemid;
			}
			set
			{
				this._selectitemid = value;
			}
		}

		// Token: 0x0400002F RID: 47
		private Guid _id;

		// Token: 0x04000030 RID: 48
		private Guid _selectitemid;
	}
}
