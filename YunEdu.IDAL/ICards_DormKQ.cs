using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000007 RID: 7
	public interface ICards_DormKQ
	{
		// Token: 0x06000050 RID: 80
		bool Exists(Guid ID);

		// Token: 0x06000051 RID: 81
		bool Add(Cards_DormKQ model);

		// Token: 0x06000052 RID: 82
		bool Update(Cards_DormKQ model);

		// Token: 0x06000053 RID: 83
		bool Delete(Guid ID);

		// Token: 0x06000054 RID: 84
		bool DeleteList(string IDlist);

		// Token: 0x06000055 RID: 85
		Cards_DormKQ GetModel(Guid ID);

		// Token: 0x06000056 RID: 86
		Cards_DormKQ DataRowToModel(DataRow row);

		// Token: 0x06000057 RID: 87
		DataSet GetList(string strWhere);

		// Token: 0x06000058 RID: 88
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000059 RID: 89
		int GetRecordCount(string strWhere);

		// Token: 0x0600005A RID: 90
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600005B RID: 91
		DataTable GetDaysSendInfos(int ColumnID, DateTime date);

		// Token: 0x0600005C RID: 92
		DataTable GetDaysSendInfos(int ColumnID, DateTime dtBegin, DateTime dtEnd);
	}
}
