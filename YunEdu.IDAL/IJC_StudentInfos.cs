using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000031 RID: 49
	public interface IJC_StudentInfos
	{
		// Token: 0x0600025D RID: 605
		bool Exists(Guid ID);

		// Token: 0x0600025E RID: 606
		bool Add(JC_StudentInfos model);

		// Token: 0x0600025F RID: 607
		bool Update(JC_StudentInfos model);

		// Token: 0x06000260 RID: 608
		bool Delete(Guid ID);

		// Token: 0x06000261 RID: 609
		bool DeleteList(string IDlist);

		// Token: 0x06000262 RID: 610
		JC_StudentInfos GetModel(Guid ID);

		// Token: 0x06000263 RID: 611
		JC_StudentInfos DataRowToModel(DataRow row);

		// Token: 0x06000264 RID: 612
		DataSet GetList(string strWhere);

		// Token: 0x06000265 RID: 613
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000266 RID: 614
		int GetRecordCount(string strWhere);

		// Token: 0x06000267 RID: 615
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000268 RID: 616
		bool ExistsByClassID(Guid ClassID);

		// Token: 0x06000269 RID: 617
		JC_StudentInfos GetModel(string idCardNo);

		// Token: 0x0600026A RID: 618
		JC_StudentInfos GetModelByCode(string StudentCode);

		// Token: 0x0600026B RID: 619
		JC_StudentInfos GetModelByUserName(string userName);

		// Token: 0x0600026C RID: 620
		bool Exists(string StudentCode);

		// Token: 0x0600026D RID: 621
		DataSet GetListByParentsUserID(string UserId);

		// Token: 0x0600026E RID: 622
		DataSet GetListByDict(string strWhere);

		// Token: 0x0600026F RID: 623
		string GetUserName(string columnId, string enterSchoolYear);

		// Token: 0x06000270 RID: 624
		DataSet GetAccountList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000271 RID: 625
		JC_StudentInfos GetModelByIdCard(string IdCard);

		// Token: 0x06000272 RID: 626
		DataSet GetListByClass(int top, string field, Guid classId);

		// Token: 0x06000273 RID: 627
		DataSet GetListByClass(Guid classId);

		// Token: 0x06000274 RID: 628
		DataSet GetListByGrade(Guid gradeId);

		// Token: 0x06000275 RID: 629
		DataSet GetListHavingParent(int top, Guid classId);

		// Token: 0x06000276 RID: 630
		void CreateTimetable(Guid termId, Guid studentId);

		// Token: 0x06000277 RID: 631
		void DeleteTimetable(Guid termId, Guid studentId);
	}
}
