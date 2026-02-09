using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000060 RID: 96
	public interface Iwx_config
	{
		// Token: 0x060004E1 RID: 1249
		bool Exists(Guid ConfigId);

		// Token: 0x060004E2 RID: 1250
		bool Add(wx_config model);

		// Token: 0x060004E3 RID: 1251
		bool Update(wx_config model);

		// Token: 0x060004E4 RID: 1252
		bool Delete(Guid ConfigId);

		// Token: 0x060004E5 RID: 1253
		bool DeleteList(string ConfigIdlist);

		// Token: 0x060004E6 RID: 1254
		wx_config GetModel(Guid ConfigId);

		// Token: 0x060004E7 RID: 1255
		wx_config DataRowToModel(DataRow row);

		// Token: 0x060004E8 RID: 1256
		DataSet GetList(string strWhere);

		// Token: 0x060004E9 RID: 1257
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004EA RID: 1258
		int GetRecordCount(string strWhere);

		// Token: 0x060004EB RID: 1259
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004EC RID: 1260
		DataSet GetWxList(string strWhere);
	}
}
