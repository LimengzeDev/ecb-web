using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000047 RID: 71
	public interface IKQ_RemoteConfigs
	{
		// Token: 0x060003B1 RID: 945
		bool Exists(Guid ConfigID);

		// Token: 0x060003B2 RID: 946
		bool Add(KQ_RemoteConfigs model);

		// Token: 0x060003B3 RID: 947
		bool Update(KQ_RemoteConfigs model);

		// Token: 0x060003B4 RID: 948
		bool Delete(Guid ConfigID);

		// Token: 0x060003B5 RID: 949
		bool DeleteList(string ConfigIDlist);

		// Token: 0x060003B6 RID: 950
		KQ_RemoteConfigs GetModel(Guid ConfigID);

		// Token: 0x060003B7 RID: 951
		KQ_RemoteConfigs DataRowToModel(DataRow row);

		// Token: 0x060003B8 RID: 952
		DataSet GetList(string strWhere);

		// Token: 0x060003B9 RID: 953
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003BA RID: 954
		int GetRecordCount(string strWhere);

		// Token: 0x060003BB RID: 955
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003BC RID: 956
		bool Delete(string columnId, DateTime begin, DateTime end);
	}
}
