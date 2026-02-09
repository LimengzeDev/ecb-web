using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001D RID: 29
	public interface IJC_Message
	{
		// Token: 0x06000173 RID: 371
		bool Exists(Guid Id);

		// Token: 0x06000174 RID: 372
		bool Add(JC_Message model);

		// Token: 0x06000175 RID: 373
		bool Update(JC_Message model);

		// Token: 0x06000176 RID: 374
		bool Delete(Guid Id);

		// Token: 0x06000177 RID: 375
		bool DeleteList(string Idlist);

		// Token: 0x06000178 RID: 376
		JC_Message GetModel(Guid Id);

		// Token: 0x06000179 RID: 377
		JC_Message DataRowToModel(DataRow row);

		// Token: 0x0600017A RID: 378
		DataSet GetList(string strWhere);

		// Token: 0x0600017B RID: 379
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600017C RID: 380
		int GetRecordCount(string strWhere);

		// Token: 0x0600017D RID: 381
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600017E RID: 382
		bool AddMessage(Guid userId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas);

		// Token: 0x0600017F RID: 383
		bool AddMessage(List<string> userList, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas);

		// Token: 0x06000180 RID: 384
		bool AddMessageByRole(Guid roleId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas);

		// Token: 0x06000181 RID: 385
		bool AddMessage(string messageType, string contentId, string columnId, string columnPath);

		// Token: 0x06000182 RID: 386
		JC_Message GetModel(string messageType, string contentId, Guid userId, bool unread);

		// Token: 0x06000183 RID: 387
		JC_Message GetModel(string messageType, string contentId);

		// Token: 0x06000184 RID: 388
		bool Delete(string messageType, string contentId);

		// Token: 0x06000185 RID: 389
		DataSet GetMessageCount(Guid userId, string messageTypeList, string columnPath);

		// Token: 0x06000186 RID: 390
		bool IsRead(Guid userId, string contentId);
	}
}
