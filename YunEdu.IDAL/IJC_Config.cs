using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000E RID: 14
	public interface IJC_Config
	{
		// Token: 0x060000A7 RID: 167
		int GetMaxId();

		// Token: 0x060000A8 RID: 168
		bool Exists(int AreaId, string DomainName);

		// Token: 0x060000A9 RID: 169
		bool Add(JC_Config model);

		// Token: 0x060000AA RID: 170
		bool Update(JC_Config model);

		// Token: 0x060000AB RID: 171
		bool Delete(int AreaId, string DomainName);

		// Token: 0x060000AC RID: 172
		JC_Config GetModel(int AreaId, string DomainName);

		// Token: 0x060000AD RID: 173
		JC_Config DataRowToModel(DataRow row);

		// Token: 0x060000AE RID: 174
		DataSet GetList(string strWhere);

		// Token: 0x060000AF RID: 175
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000B0 RID: 176
		int GetRecordCount(string strWhere);

		// Token: 0x060000B1 RID: 177
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000B2 RID: 178
		bool Delete(Guid Id);

		// Token: 0x060000B3 RID: 179
		JC_Config GetModel(Guid Id);

		// Token: 0x060000B4 RID: 180
		bool Exists(string DomainName);

		// Token: 0x060000B5 RID: 181
		JC_Config GetModel(int AreaId);

		// Token: 0x060000B6 RID: 182
		JC_Config GetModel(string AreaPath);

		// Token: 0x060000B7 RID: 183
		JC_Config GetModel(string AreaPath, string DomainName);
	}
}
