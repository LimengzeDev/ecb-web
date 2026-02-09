using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003F RID: 63
	public interface IJC_TestScores
	{
		// Token: 0x06000332 RID: 818
		bool Exists(Guid ID);

		// Token: 0x06000333 RID: 819
		bool Add(JC_TestScores model);

		// Token: 0x06000334 RID: 820
		bool Update(JC_TestScores model);

		// Token: 0x06000335 RID: 821
		bool Delete(Guid ID);

		// Token: 0x06000336 RID: 822
		bool DeleteList(string IDlist);

		// Token: 0x06000337 RID: 823
		bool Update(string strSet, string strWhere);

		// Token: 0x06000338 RID: 824
		JC_TestScores GetModel(Guid ID);

		// Token: 0x06000339 RID: 825
		JC_TestScores DataRowToModel(DataRow row);

		// Token: 0x0600033A RID: 826
		DataSet GetList(string strWhere);

		// Token: 0x0600033B RID: 827
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600033C RID: 828
		int GetRecordCount(string strWhere);

		// Token: 0x0600033D RID: 829
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600033E RID: 830
		bool DeleteByTestId(Guid testId);

		// Token: 0x0600033F RID: 831
		bool DeleteByTestIdAndUserId(Guid testId, Guid UserId);

		// Token: 0x06000340 RID: 832
		bool DeleteByTestIdOrClassId(Guid testId, Guid classId);

		// Token: 0x06000341 RID: 833
		bool DeleteByStudentId(Guid studentId);

		// Token: 0x06000342 RID: 834
		DataSet GetScores(string testId, string schoolid, string keyword);

		// Token: 0x06000343 RID: 835
		DataSet GetScores(Guid userId, string testId);

		// Token: 0x06000344 RID: 836
		DataSet GetAvg(Guid userId, string testId);

		// Token: 0x06000345 RID: 837
		DataSet GetYxl(Guid userId, string testId);

		// Token: 0x06000346 RID: 838
		DataSet GetScoresSort(Guid gradeId, string classId, string testId, string classProp);

		// Token: 0x06000347 RID: 839
		DataSet GetScoresSort(string testId, string schoolid, string keyword);

		// Token: 0x06000348 RID: 840
		DataSet GetScores(Guid gradeId, string classId, string testId, string classProp);

		// Token: 0x06000349 RID: 841
		DataSet GetAvg(Guid gradeId, string classId, string testId, string classProp);

		// Token: 0x0600034A RID: 842
		DataSet GetAvg(string testId, string schoolid);

		// Token: 0x0600034B RID: 843
		DataSet GetYxl(Guid gradeId, string classId, string testId, string classProp);

		// Token: 0x0600034C RID: 844
		DataSet GetYxl(string testId, string schoolid);

		// Token: 0x0600034D RID: 845
		DataSet GetUserRank(string userId, string classId, string gradeId, out Dictionary<string, StringBuilder> splineData);

		// Token: 0x0600034E RID: 846
		DataSet GetScoreByClassIdAndTestId(Guid classId, Guid testId);

		// Token: 0x0600034F RID: 847
		DataSet GetSubjects(string classId);

		// Token: 0x06000350 RID: 848
		DataSet GetScoreRank(string classId, string gradeId, string testId, string subjectcode);

		// Token: 0x06000351 RID: 849
		DataSet GetNumAvg(string testId, string gradeId, string classId);

		// Token: 0x06000352 RID: 850
		DataSet GetSchoolNumAvg(string testId, string schoolid);

		// Token: 0x06000353 RID: 851
		DataSet GetTestsBySubject(string classId, string gradeId, string testId);

		// Token: 0x06000354 RID: 852
		DataSet GetScoresRanklist(string testId, string classId, string classProCode);

		// Token: 0x06000355 RID: 853
		DataSet GetMyScores(string testId, string userId);

		// Token: 0x06000356 RID: 854
		int GetScoresRecordCount(string testId, string schoolid, string keyword);

		// Token: 0x06000357 RID: 855
		DataSet GetScoresByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex);

		// Token: 0x06000358 RID: 856
		DataSet GetScoresSortByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex);

		// Token: 0x06000359 RID: 857
		DataSet GetStudyWarning(string userId, string TestList);

		// Token: 0x0600035A RID: 858
		DataSet GetStudyWarningTopTestlit(int schoolid, string userid, int top, string testid);

		// Token: 0x0600035B RID: 859
		Dictionary<string, StringBuilder> GetUserRank(string userId, string TestIdList, string subjectName);

		// Token: 0x0600035C RID: 860
		DataSet GetScoresTotalByTestidList(string testidList, string userid);

		// Token: 0x0600035D RID: 861
		DataSet GetTotleAvg(Guid TestId, List<Guid> lstClass = null);

		// Token: 0x0600035E RID: 862
		DataSet GetSLB(Guid gradeId, string testId, List<Guid> classIds = null);

		// Token: 0x0600035F RID: 863
		DataSet GetTotleSLB(string testId, string SubjectCode, List<Guid> lstClass);

		// Token: 0x06000360 RID: 864
		DataSet GetStageStat(Guid testId, string classId, int startScore, int endScore, int stage);
	}
}
