using System;
using YunEdu.DAL;

namespace YunEdu.BLL
{
	// Token: 0x02000013 RID: 19
	public class Interface_Other
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00006600 File Offset: 0x00005600
		public int GetBM_Areas_ColumnID(string OtherID)
		{
			return this.dal.GetBM_Areas_ColumnID(OtherID);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006620 File Offset: 0x00005620
		public Guid GetYunEdu_TableID(string OtherID, string YunEdu_TableName)
		{
			return this.dal.GetYunEdu_TableID(OtherID, YunEdu_TableName);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006640 File Offset: 0x00005640
		public bool Add(string OtherID, string YunEdu_TableName, string YunEdu_TableID)
		{
			return this.dal.Add(OtherID, YunEdu_TableName, YunEdu_TableID);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006660 File Offset: 0x00005660
		public bool Delete(string YunEdu_TableID, string YunEdu_TableName)
		{
			return this.dal.Delete(YunEdu_TableID, YunEdu_TableName);
		}

		// Token: 0x04000012 RID: 18
		private readonly Interface_Other dal = new Interface_Other();
	}
}
