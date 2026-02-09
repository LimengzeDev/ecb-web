using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004C RID: 76
	public class JC_TestScores
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00012000 File Offset: 0x00011000
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00012020 File Offset: 0x00011020
		public bool Add(JC_TestScores model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00012040 File Offset: 0x00011040
		public bool Update(JC_TestScores model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00012060 File Offset: 0x00011060
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00012080 File Offset: 0x00011080
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000120A8 File Offset: 0x000110A8
		public bool Update(string strSet, string strWhere)
		{
			return this.dal.Update(strSet, strWhere);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000120C8 File Offset: 0x000110C8
		public JC_TestScores GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000120E8 File Offset: 0x000110E8
		public JC_TestScores GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TestScoresModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_TestScores)obj;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00012184 File Offset: 0x00011184
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000121A4 File Offset: 0x000111A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000121C4 File Offset: 0x000111C4
		public List<JC_TestScores> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000121F8 File Offset: 0x000111F8
		public List<JC_TestScores> DataTableToList(DataTable dt)
		{
			List<JC_TestScores> list = new List<JC_TestScores>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TestScores jc_TestScores = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TestScores != null)
					{
						list.Add(jc_TestScores);
					}
				}
			}
			return list;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00012270 File Offset: 0x00011270
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00012290 File Offset: 0x00011290
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000122B0 File Offset: 0x000112B0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000122D4 File Offset: 0x000112D4
		public bool DeleteByTestId(Guid testId)
		{
			return this.dal.DeleteByTestId(testId);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000122F4 File Offset: 0x000112F4
		public bool DeleteByTestIdAndUserId(Guid testId, Guid UserId)
		{
			return this.dal.DeleteByTestIdAndUserId(testId, UserId);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00012314 File Offset: 0x00011314
		public bool DeleteByTestIdOrClassId(Guid testId, Guid classId)
		{
			return this.dal.DeleteByTestIdOrClassId(testId, classId);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00012334 File Offset: 0x00011334
		public bool DeleteByStudentId(Guid studentId)
		{
			return this.dal.DeleteByStudentId(studentId);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00012354 File Offset: 0x00011354
		public DataSet GetScores(Guid userId, string testId)
		{
			return this.dal.GetScores(userId, testId);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00012374 File Offset: 0x00011374
		public DataSet GetAvg(string testId, string schoolid)
		{
			DataSet dataSet = new DataSet();
			DataSet list = new Site_Dictionary().GetList("DictTypeId='28'");
			DataSet avg = this.dal.GetAvg(testId, schoolid);
			if (avg.Tables.Count > 0)
			{
				avg.Tables[0].Columns.Add("总分", typeof(object));
				for (int i = 0; i < avg.Tables[0].Rows.Count; i++)
				{
					double num = 0.0;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						double num2 = 0.0;
						if (dataRow["DictText"].ToString() != "文综" && dataRow["DictText"].ToString() != "理综" && avg.Tables[0].Columns.Contains(dataRow["DictText"].ToString()) && !string.IsNullOrEmpty(avg.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString()) && double.TryParse(avg.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString(), out num2))
						{
							num += num2;
							avg.Tables[0].Rows[i][dataRow["DictText"].ToString()] = Math.Round(num2, 2);
						}
					}
					avg.Tables[0].Rows[i]["总分"] = Math.Round(num, 2);
				}
				avg.Tables[0].DefaultView.Sort = "总分 desc";
				dataSet.Tables.Add(avg.Tables[0].DefaultView.ToTable());
			}
			return dataSet;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00012648 File Offset: 0x00011648
		public DataSet GetAvg(Guid userId, string testId)
		{
			return this.dal.GetAvg(userId, testId);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00012668 File Offset: 0x00011668
		public DataSet GetYxl(Guid userId, string testId)
		{
			return this.dal.GetYxl(userId, testId);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00012688 File Offset: 0x00011688
		public DataSet GetScores(Guid gradeId, string classId, string testId, string classProp)
		{
			return this.dal.GetScores(gradeId, classId, testId, classProp);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000126AC File Offset: 0x000116AC
		public DataSet GetScores(string testId, string schoolid, string keyword)
		{
			return this.dal.GetScores(testId, schoolid, keyword);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000126CC File Offset: 0x000116CC
		public DataSet GetScoresSort(Guid gradeId, string classId, string testId, string classProp)
		{
			return this.dal.GetScoresSort(gradeId, classId, testId, classProp);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000126F0 File Offset: 0x000116F0
		public DataSet GetScoresSort(string testId, string schoolid, string keyword)
		{
			return this.dal.GetScoresSort(testId, schoolid, keyword);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00012710 File Offset: 0x00011710
		public DataSet GetAvg(Guid gradeId, string classId, string testId, string classProp)
		{
			DataSet dataSet = new DataSet();
			DataSet list = new Site_Dictionary().GetList("DictTypeId='28'");
			DataSet avg = this.dal.GetAvg(gradeId, classId, testId, classProp);
			if (avg.Tables.Count > 0)
			{
				avg.Tables[0].Columns.Add("总分", typeof(object));
				for (int i = 0; i < avg.Tables[0].Rows.Count; i++)
				{
					double num = 0.0;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						double num2 = 0.0;
						if (dataRow["DictText"].ToString() != "文综" && dataRow["DictText"].ToString() != "理综" && avg.Tables[0].Columns.Contains(dataRow["DictText"].ToString()) && !string.IsNullOrEmpty(avg.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString()) && double.TryParse(avg.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString(), out num2))
						{
							num += num2;
							avg.Tables[0].Rows[i][dataRow["DictText"].ToString()] = Math.Round(num2, 2);
						}
					}
					avg.Tables[0].Rows[i]["总分"] = Math.Round(num, 2);
				}
				avg.Tables[0].DefaultView.Sort = "总分 desc";
				dataSet.Tables.Add(avg.Tables[0].DefaultView.ToTable());
			}
			return dataSet;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000129E8 File Offset: 0x000119E8
		public DataSet GetYxl(Guid gradeId, string classId, string testId, string classProp)
		{
			return this.dal.GetYxl(gradeId, classId, testId, classProp);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00012A0C File Offset: 0x00011A0C
		public DataSet GetYxl(string testId, string schoolid)
		{
			return this.dal.GetYxl(testId, schoolid);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00012A2C File Offset: 0x00011A2C
		public DataSet GetUserRank(string userId, string classId, string gradeId, out Dictionary<string, StringBuilder> splineData)
		{
			return this.dal.GetUserRank(userId, classId, gradeId, out splineData);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00012A50 File Offset: 0x00011A50
		public DataSet GetScoreByClassIdAndTestId(Guid classId, Guid testId)
		{
			DataSet list = new Site_Dictionary().GetList("DictTypeId='28'");
			DataSet scoreByClassIdAndTestId = this.dal.GetScoreByClassIdAndTestId(classId, testId);
			if (scoreByClassIdAndTestId.Tables.Count > 0)
			{
				scoreByClassIdAndTestId.Tables[0].Columns.Add("总分", typeof(object));
				for (int i = 0; i < scoreByClassIdAndTestId.Tables[0].Rows.Count; i++)
				{
					double num = 0.0;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						double num2 = 0.0;
						if (dataRow["DictText"].ToString() != "文综" && dataRow["DictText"].ToString() != "理综" && scoreByClassIdAndTestId.Tables[0].Columns.Contains(dataRow["DictText"].ToString()) && !string.IsNullOrEmpty(scoreByClassIdAndTestId.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString()) && double.TryParse(scoreByClassIdAndTestId.Tables[0].Rows[i][dataRow["DictText"].ToString()].ToString(), out num2))
						{
							num += num2;
						}
					}
					scoreByClassIdAndTestId.Tables[0].Rows[i]["总分"] = num;
				}
			}
			return scoreByClassIdAndTestId;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00012C9C File Offset: 0x00011C9C
		public DataSet GetSubjects(string classId)
		{
			return this.dal.GetSubjects(classId);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00012CBC File Offset: 0x00011CBC
		public DataSet GetScoreRank(string classId, string gradeId, string testId, string subjectcode)
		{
			return this.dal.GetScoreRank(classId, gradeId, testId, subjectcode);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00012CE0 File Offset: 0x00011CE0
		public DataSet GetNumAvg(string testId, string gradeId, string classId)
		{
			return this.dal.GetNumAvg(testId, gradeId, classId);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00012D00 File Offset: 0x00011D00
		public DataSet GetSchoolNumAvg(string testId, string schoolid)
		{
			return this.dal.GetSchoolNumAvg(testId, schoolid);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00012D20 File Offset: 0x00011D20
		public DataSet GetTestsBySubject(string classId, string gradeId, string testId)
		{
			return this.dal.GetTestsBySubject(classId, gradeId, testId);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00012D40 File Offset: 0x00011D40
		public DataSet GetScoresRanklist(string testId, string classId, string classProCode)
		{
			return this.dal.GetScoresRanklist(testId, classId, classProCode);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00012D60 File Offset: 0x00011D60
		public DataSet GetMyScores(string testId, string userId)
		{
			return this.dal.GetMyScores(testId, userId);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00012D80 File Offset: 0x00011D80
		public int GetScoresRecordCount(string testId, string schoolid, string keyword)
		{
			return this.dal.GetScoresRecordCount(testId, schoolid, keyword);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00012DA0 File Offset: 0x00011DA0
		public DataSet GetScoresByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex)
		{
			return this.dal.GetScoresByPage(testId, schoolid, keyword, PageSize, PageIndex);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00012DC4 File Offset: 0x00011DC4
		public DataSet GetScoresSortByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex)
		{
			return this.dal.GetScoresSortByPage(testId, schoolid, keyword, PageSize, PageIndex);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00012DE8 File Offset: 0x00011DE8
		public DataSet GetStudyWarning(string userId, string TestList)
		{
			return this.dal.GetStudyWarning(userId, TestList);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00012E08 File Offset: 0x00011E08
		public DataSet GetStudyWarningTopTestlit(int schoolid, string userid, int top = 0, string testid = "")
		{
			return this.dal.GetStudyWarningTopTestlit(schoolid, userid, top, testid);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00012E2C File Offset: 0x00011E2C
		public Dictionary<string, StringBuilder> GetUserRank(string userId, string TestIdList, string subjectName)
		{
			return this.dal.GetUserRank(userId, TestIdList, subjectName);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00012E4C File Offset: 0x00011E4C
		public DataSet GetScoresTotalByTestidList(string testidList, string userid)
		{
			return this.dal.GetScoresTotalByTestidList(testidList, userid);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00012E6C File Offset: 0x00011E6C
		public DataSet GetTotleAvg(Guid TestId, List<Guid> lstClass = null)
		{
			return this.dal.GetTotleAvg(TestId, lstClass);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00012E8C File Offset: 0x00011E8C
		public DataSet GetSLB(Guid gradeId, string testId, List<Guid> classIds = null)
		{
			return this.dal.GetSLB(gradeId, testId, classIds);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00012EAC File Offset: 0x00011EAC
		public DataSet GetTotleSLB(string testId, string SubjectCode, List<Guid> lstClass)
		{
			return this.dal.GetTotleSLB(testId, SubjectCode, lstClass);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00012ECC File Offset: 0x00011ECC
		public DataSet GetStageStat(Guid testId, string classId, int startScore, int endScore, int stage)
		{
			return this.dal.GetStageStat(testId, classId, startScore, endScore, stage);
		}

		// Token: 0x0400004B RID: 75
		private readonly IJC_TestScores dal = DataAccess.CreateJC_TestScores();
	}
}
