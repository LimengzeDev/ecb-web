using System;
using System.Data;
using YunEdu.DAL;

namespace YunEdu.BLL
{
	// Token: 0x02000014 RID: 20
	public class Interface_User
	{
		// Token: 0x06000135 RID: 309 RVA: 0x00006694 File Offset: 0x00005694
		public bool Add(string YunEdu_TableID, string OtherID, string OtherStudentID = "")
		{
			return this.dal.Add(YunEdu_TableID, OtherID, OtherStudentID);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000066B4 File Offset: 0x000056B4
		public Guid GetYunEduTableID(string OtherID, string OtherStudentID = "")
		{
			return this.dal.GetYunEduTableID(OtherID, OtherStudentID);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000066D4 File Offset: 0x000056D4
		public bool Delete(string YunEdu_TableID)
		{
			return this.dal.Delete(YunEdu_TableID);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000066F4 File Offset: 0x000056F4
		public DataTable GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006714 File Offset: 0x00005714
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x04000013 RID: 19
		private readonly Interface_User dal = new Interface_User();
	}
}
