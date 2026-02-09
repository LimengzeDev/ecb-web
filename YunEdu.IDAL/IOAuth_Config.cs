using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000048 RID: 72
	public interface IOAuth_Config
	{
		// Token: 0x060003BD RID: 957
		bool Exists(Guid ConfigID);

		// Token: 0x060003BE RID: 958
		bool Add(OAuth_Config model);

		// Token: 0x060003BF RID: 959
		bool Update(OAuth_Config model);

		// Token: 0x060003C0 RID: 960
		bool Delete(Guid ConfigID);

		// Token: 0x060003C1 RID: 961
		bool DeleteList(string ConfigIDlist);

		// Token: 0x060003C2 RID: 962
		OAuth_Config GetModel(Guid ConfigID);

		// Token: 0x060003C3 RID: 963
		OAuth_Config DataRowToModel(DataRow row);

		// Token: 0x060003C4 RID: 964
		DataSet GetList(string strWhere);

		// Token: 0x060003C5 RID: 965
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003C6 RID: 966
		int GetRecordCount(string strWhere);

		// Token: 0x060003C7 RID: 967
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003C8 RID: 968
		OAuth_Config GetModelBySiteConfigId(Guid configId);
	}
}
