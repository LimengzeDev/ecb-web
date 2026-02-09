using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200003B RID: 59
	public class JC_TestRank : IJC_TestRank
	{
		// Token: 0x06000335 RID: 821 RVA: 0x000371FC File Offset: 0x000353FC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TestRank_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00037260 File Offset: 0x00035460
		public bool Add(JC_TestRank model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_TestRank]");
			stringBuilder.AppendLine("([ID],[UserId],[TestId],[SubjectCode],[Rank],[RankStyleCode],[SchoolColumnID],[SchoolColumnPath],[SchoolYear],[ClassID])");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"VALUES(NEWID(),'",
				model.UserId,
				"','",
				model.TestId,
				"','",
				model.SubjectCode,
				"',",
				model.Rank,
				",'",
				model.RankStyleCode,
				"',",
				model.SchoolColumnID,
				",'",
				model.SchoolColumnPath,
				"','",
				model.SchoolYear,
				"','",
				model.ClassID,
				"')"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0003738C File Offset: 0x0003558C
		public bool Update(JC_TestRank model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_TestRank]");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"SET [UserId] = '",
				model.UserId,
				"',[TestId] = '",
				model.TestId,
				"',[SubjectCode] = '",
				model.SubjectCode,
				"',[Rank] = ",
				model.Rank,
				",[RankStyleCode] = '",
				model.RankStyleCode,
				"',[SchoolColumnID] = ",
				model.SchoolColumnID,
				",[SchoolColumnPath] = '",
				model.SchoolColumnPath,
				"'"
			}));
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"WHERE ID='",
				model.ID,
				"',[SchoolYear] = '",
				model.SchoolYear,
				"',[ClassID] = '",
				model.ClassID,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000374D8 File Offset: 0x000356D8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TestRank_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00037538 File Offset: 0x00035738
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TestRank ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00037594 File Offset: 0x00035794
		public JC_TestRank GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TestRank jc_TestRank = new JC_TestRank();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TestRank_GetModel", array, "ds", null);
			JC_TestRank result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00037630 File Offset: 0x00035830
		public JC_TestRank DataRowToModel(DataRow row)
		{
			JC_TestRank jc_TestRank = new JC_TestRank();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TestRank.ID = new Guid(row["ID"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_TestRank.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					jc_TestRank.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_TestRank.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Rank"] != null && row["Rank"].ToString() != "")
				{
					jc_TestRank.Rank = new int?(int.Parse(row["Rank"].ToString()));
				}
				if (row["RankStyleCode"] != null)
				{
					jc_TestRank.RankStyleCode = row["RankStyleCode"].ToString();
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_TestRank.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_TestRank.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_TestRank.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_TestRank.ClassID = new Guid(row["ClassID"].ToString());
				}
			}
			return jc_TestRank;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000378EC File Offset: 0x00035AEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TestRank ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00037954 File Offset: 0x00035B54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TestRank ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00037A00 File Offset: 0x00035C00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TestRank ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00037A74 File Offset: 0x00035C74
		public bool DeleteByTestId(Guid testId)
		{
			bool result;
			if (testId == Guid.Empty)
			{
				result = false;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("DELETE FROM JC_TestRank WHERE TestId='" + testId + "'");
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
				result = (num > 0);
			}
			return result;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00037AE0 File Offset: 0x00035CE0
		public bool SetRank(Guid testId)
		{
			string format = "select RANK()over(order by a.ScoreTotal desc) ran, a.ScoreTotal,a.UserID,a.SchoolColumnID,a.SchoolColumnPath from JC_TestScores a\r\n                                inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID \r\n                                where b.ID='{0}' and  b.GradeID='{1}'\r\n                                and a.SubjectCode='{2}' and a.ScoreType='1' order by a.ScoreTotal desc";
			string format2 = "select RANK() over (order by a.ScoreTotal desc) ran, a.ScoreTotal,a.UserID,a.SchoolColumnID,a.SchoolColumnPath from JC_TestScores a\r\n                inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID \r\n                where b.ID='{0}' \r\n                and b.ClassID='{1}'\r\n                and a.SubjectCode='{2}' and a.ScoreType='1' order by a.ScoreTotal desc";
			this.DeleteByTestId(testId);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT id,a.GradeID,a.ClassID FROM JC_Tests a WHERE a.ID='" + testId + "' GROUP BY id,a.GradeID,a.ClassID");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			bool result;
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				result = false;
			}
			else
			{
				string arg = dataSet.Tables[0].Rows[0]["GradeID"].ToString();
				stringBuilder.Clear();
				stringBuilder.Append("select DictValue'SubjectCode',DictText'SubjectName' from Site_Dictionary WHERE DictTypeId=28 AND DictValue IN(SELECT SubjectCode FROM JC_TestSubject WHERE TestID='" + testId + "')");
				DataSet dataSet2 = DbHelperSQL.Query(stringBuilder.ToString(), null);
				if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet2.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string sqlstring = string.Format(format, testId, arg, dataRow["SubjectCode"].ToString());
						DataSet dataSet3 = DbHelperSQL.Query(sqlstring, null);
						if (dataSet3 != null && dataSet3.Tables.Count > 0 && dataSet3.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in dataSet3.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								JC_TestRank jc_TestRank = new JC_TestRank();
								jc_TestRank.Rank = new int?(int.Parse(dataRow2["ran"].ToString()));
								jc_TestRank.RankStyleCode = "2";
								jc_TestRank.SubjectCode = dataRow["SubjectCode"].ToString();
								jc_TestRank.TestId = testId;
								jc_TestRank.UserId = new Guid(dataRow2["UserID"].ToString());
								jc_TestRank.SchoolColumnID = new int?((int)dataRow2["SchoolColumnID"]);
								jc_TestRank.SchoolColumnPath = dataRow2["SchoolColumnPath"].ToString();
								JC_StudentInfos model = new JC_StudentInfos().GetModel(jc_TestRank.UserId);
								if (model != null)
								{
									jc_TestRank.ClassID = model.ClassID;
								}
								DataSet currentTerm = new JC_TermInfos().GetCurrentTerm(jc_TestRank.SchoolColumnID.ToString());
								if (currentTerm.Tables[0].Rows.Count > 0)
								{
									jc_TestRank.SchoolYear = currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString();
								}
								if (currentTerm.Tables[0].Rows.Count > 0)
								{
									jc_TestRank.SchoolYear = currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString();
								}
								this.Add(jc_TestRank);
							}
						}
						foreach (object obj3 in dataSet.Tables[0].Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							sqlstring = string.Format(format2, testId, dataRow3["ClassID"], dataRow["SubjectCode"]);
							DataSet dataSet4 = DbHelperSQL.Query(sqlstring, null);
							if (dataSet4 != null && dataSet4.Tables.Count > 0 && dataSet4.Tables[0].Rows.Count > 0)
							{
								foreach (object obj4 in dataSet4.Tables[0].Rows)
								{
									DataRow dataRow4 = (DataRow)obj4;
									JC_TestRank jc_TestRank = new JC_TestRank();
									jc_TestRank.Rank = new int?(int.Parse(dataRow4["ran"].ToString()));
									jc_TestRank.RankStyleCode = "1";
									jc_TestRank.SubjectCode = dataRow["SubjectCode"].ToString();
									jc_TestRank.TestId = testId;
									jc_TestRank.UserId = new Guid(dataRow4["UserID"].ToString());
									jc_TestRank.SchoolColumnID = new int?((int)dataRow4["SchoolColumnID"]);
									jc_TestRank.SchoolColumnPath = dataRow4["SchoolColumnPath"].ToString();
									JC_StudentInfos model = new JC_StudentInfos().GetModel(jc_TestRank.UserId);
									if (model != null)
									{
										jc_TestRank.ClassID = model.ClassID;
									}
									DataSet currentTerm = new JC_TermInfos().GetCurrentTerm(jc_TestRank.SchoolColumnID.ToString());
									if (currentTerm.Tables[0].Rows.Count > 0)
									{
										jc_TestRank.SchoolYear = currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString();
									}
									this.Add(jc_TestRank);
								}
							}
						}
					}
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000381D4 File Offset: 0x000363D4
		public DataTable GetRank(int top, string gradeId, string classId, string testList, out Dictionary<string, string> value)
		{
			value = new Dictionary<string, string>();
			string str = string.Empty;
			if (top > 0)
			{
				str = " top " + top.ToString();
			}
			string format = " if OBJECT_ID(N'#temp',N'U') is not null\r\n                            drop table #temp\r\n                            select TestID,UserID,SUM(ScoreTotal) total into #temp\r\n                            from JC_TestScores a \r\n                            inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID where ScoreType='1'and b.ClassID='{0}' and TestID='{1}' \r\n                            and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 \r\n                            group by TestID,UserID order by total desc\r\n                            select " + str + " RANK() over (order by total desc) as ran,* from #temp\r\n                            drop table #temp";
			string text = "#temTotalscoreRankGrade" + DateTime.Now.ToString("mmssfff");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select RANK() over (order by SUM(a.ScoreTotal) desc)ran, a.TestID,a.UserID,SUM(a.ScoreTotal)total INTO " + text + " from JC_TestScores a ");
			stringBuilder.AppendLine("inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID ");
			stringBuilder.AppendLine("INNER JOIN JC_ClassInfos ON dbo.JC_ClassInfos.ID=a.ClassID AND ClassPropertyCode='1'");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary on DictTypeId=28 and DictValue=a.SubjectCode and DictText NOT IN('文综','理综')");
			stringBuilder.AppendLine("where ScoreType='1'and b.GradeID='{0}' and TestID='{1}'and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 group by TestID,UserID ");
			stringBuilder.AppendLine("INSERT INTO " + text + " select RANK() over (order by SUM(a.ScoreTotal) desc)ran, a.TestID,a.UserID,SUM(a.ScoreTotal)total from JC_TestScores a ");
			stringBuilder.AppendLine("inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID ");
			stringBuilder.AppendLine("INNER JOIN JC_ClassInfos ON dbo.JC_ClassInfos.ID=a.ClassID AND ClassPropertyCode='2'");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary on DictTypeId=28 and DictValue=a.SubjectCode and DictText NOT IN('文综','理综')");
			stringBuilder.AppendLine("where ScoreType='1'and b.GradeID='{0}' and TestID='{1}'and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 group by TestID,UserID ");
			stringBuilder.AppendLine("INSERT INTO " + text + " select RANK() over (order by SUM(a.ScoreTotal) desc)ran, a.TestID,a.UserID,SUM(a.ScoreTotal)total from JC_TestScores a ");
			stringBuilder.AppendLine("inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID ");
			stringBuilder.AppendLine("INNER JOIN JC_ClassInfos ON dbo.JC_ClassInfos.ID=a.ClassID AND ClassPropertyCode='3'");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary on DictTypeId=28 and DictValue=a.SubjectCode and DictText NOT IN('文综','理综')");
			stringBuilder.AppendLine("where ScoreType='1'and b.GradeID='{0}' and TestID='{1}' and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 group by TestID,UserID ");
			stringBuilder.AppendLine("SELECT * FROM " + text + " order by total desc DROP TABLE " + text);
			StringBuilder stringBuilder2 = new StringBuilder();
			DataSet dataSet = null;
			if (!string.IsNullOrEmpty(testList))
			{
				string text2;
				if (!string.IsNullOrEmpty(classId))
				{
					text2 = " a.ClassID='" + classId + "'";
				}
				else
				{
					text2 = " a.GradeID='" + gradeId + "'";
				}
				stringBuilder2.Append(string.Concat(new string[]
				{
					"select a.ID,a.GradeID,a.CreateDate,a.TestName FROM JC_Tests a WHERE a.ID in (",
					testList,
					")AND ",
					text2,
					"  GROUP BY a.ID,a.GradeID,a.CreateDate,a.TestName ORDER BY a.CreateDate DESC"
				}));
				dataSet = DbHelperSQL.Query(stringBuilder2.ToString(), null);
				stringBuilder2.Clear();
			}
			else
			{
				if (!string.IsNullOrEmpty(classId))
				{
					stringBuilder2.Append("SELECT TOP 3 a.ID,a.GradeID,a.CreateDate,a.TestName FROM JC_Tests a WHERE a.ClassID='" + classId + "' ORDER BY a.CreateDate DESC");
				}
				else
				{
					stringBuilder2.Append("SELECT TOP 3 a.ID,a.GradeID,a.CreateDate,a.TestName FROM JC_Tests a WHERE a.GradeID='" + gradeId + "'  GROUP BY a.ID,a.GradeID,a.CreateDate,a.TestName ORDER BY a.CreateDate DESC");
				}
				dataSet = DbHelperSQL.Query(stringBuilder2.ToString(), null);
				stringBuilder2.Clear();
			}
			DataTable result;
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				result = null;
			}
			else
			{
				Dictionary<string, DataTable> dictionary = new Dictionary<string, DataTable>();
				string text3 = string.Empty;
				string text4 = string.Empty;
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (string.IsNullOrEmpty(text3))
					{
						text3 = dataRow["TestName"].ToString();
					}
					else
					{
						text3 = dataRow["TestName"].ToString() + "," + text3;
					}
					DataSet dataSet2 = this.GetList("TestID='" + dataRow["ID"] + "'");
					if (!dictionary.ContainsKey(dataRow["ID"].ToString()))
					{
						dictionary.Add(dataRow["ID"].ToString(), dataSet2.Tables[0]);
					}
					stringBuilder2.Clear();
					stringBuilder2.Append(string.Concat(new object[]
					{
						"select count(1) from  (SELECT COUNT(1) 'num' FROM JC_TestScores a INNER JOIN JC_Tests b ON a.TestID=b.ID AND a.ClassID=b.ClassID\r\n                WHERE a.ScoreType=1 AND b.GradeID='",
						gradeId,
						"' AND a.TestID='",
						dataRow["ID"],
						"' and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0\r\n                GROUP BY TestID,UserID) a"
					}));
					if (string.IsNullOrEmpty(text4))
					{
						text4 = DbHelperSQL.GetSingle(stringBuilder2.ToString(), null).ToString();
					}
					else
					{
						text4 = DbHelperSQL.GetSingle(stringBuilder2.ToString(), null).ToString() + "/" + text4;
					}
				}
				value.Add("totalTestNum", text4);
				string text5 = dataSet.Tables[0].Rows[0]["ID"].ToString();
				value.Add("curTestName", dataSet.Tables[0].Rows[0]["TestName"].ToString());
				value.Add("testListName", text3);
				stringBuilder2.Clear();
				stringBuilder2.Append(string.Concat(new string[]
				{
					"SELECT DictValue as'SubjectCode',DictText as'SubjectName' FROM Site_Dictionary WHERE DictTypeId=28 AND DictValue IN(SELECT SubjectCode FROM JC_TestSubject WHERE TestID='",
					text5,
					"'AND ClassID LIKE'",
					classId,
					"%')"
				}));
				DataSet dataSet3 = DbHelperSQL.Query(stringBuilder2.ToString(), null);
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("年级排名");
				dataTable.Columns.Add("班级");
				dataTable.Columns.Add("学生");
				if (dataSet3 != null && dataSet3.Tables.Count > 0 && dataSet3.Tables[0].Rows.Count > 0)
				{
					foreach (object obj2 in dataSet3.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						dataTable.Columns.Add(dataRow2["SubjectName"].ToString());
						dataTable.Columns.Add(dataRow2["SubjectName"].ToString() + "班排");
						dataTable.Columns.Add(dataRow2["SubjectName"].ToString() + "年排");
					}
					dataTable.Columns.Add("总分");
					dataTable.Columns.Add("班级排名");
					stringBuilder2.Clear();
					if (!string.IsNullOrEmpty(classId))
					{
						stringBuilder2.Append(string.Concat(new string[]
						{
							"SELECT a.*,c.StudentName,d.ClassName,e.DictText AS 'SubjectName' FROM JC_TestScores a \r\n                INNER JOIN JC_Tests b ON a.TestID=b.ID AND b.ClassID=a.ClassID INNER JOIN JC_StudentInfos c ON a.UserID=c.ID INNER JOIN JC_ClassInfos d ON a.ClassID=d.ID INNER JOIN Site_Dictionary e ON e.DictTypeId=28 AND a.SubjectCode=e.DictValue \r\n                WHERE a.TestID='",
							text5,
							"' AND a.ScoreType=1 and b.ClassID='",
							classId,
							"'\r\n                AND charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 "
						}));
					}
					else
					{
						stringBuilder2.Append(string.Concat(new string[]
						{
							"SELECT a.*,c.StudentName,d.ClassName,e.DictText AS 'SubjectName' FROM JC_TestScores a \r\n                INNER JOIN JC_Tests b ON a.TestID=b.ID AND b.ClassID=a.ClassID INNER JOIN JC_StudentInfos c ON a.UserID=c.ID INNER JOIN JC_ClassInfos d ON a.ClassID=d.ID INNER JOIN Site_Dictionary e ON e.DictTypeId=28 AND a.SubjectCode=e.DictValue \r\n                WHERE a.TestID='",
							text5,
							"' AND a.ScoreType=1 and b.GradeID='",
							gradeId,
							"'\r\n                AND charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 "
						}));
					}
					DataSet dataSet4 = DbHelperSQL.Query(stringBuilder2.ToString(), null);
					if (dataSet4 == null || dataSet4.Tables.Count == 0 || dataSet4.Tables[0].Rows.Count == 0)
					{
						result = null;
					}
					else
					{
						DataTable dataTable2 = dataSet4.Tables[0];
						string sqlstring = string.Empty;
						DataSet dataSet5 = null;
						DataSet dataSet6 = null;
						if (!string.IsNullOrEmpty(classId))
						{
							sqlstring = string.Format(format, classId, text5);
						}
						else
						{
							sqlstring = string.Format(stringBuilder.ToString(), gradeId, text5);
						}
						dataSet5 = DbHelperSQL.Query(sqlstring, null);
						if (!string.IsNullOrEmpty(classId))
						{
							sqlstring = string.Format(stringBuilder.ToString(), gradeId, text5);
							dataSet6 = DbHelperSQL.Query(sqlstring, null);
						}
						else
						{
							dataSet6 = dataSet5;
						}
						DataSet dataSet7 = new DataSet();
						Dictionary<string, DataTable> dictionary2 = new Dictionary<string, DataTable>();
						if (!string.IsNullOrEmpty(classId))
						{
							dictionary2.Add(classId, dataSet5.Tables[0]);
						}
						else
						{
							stringBuilder2.Clear();
							stringBuilder2.Append("SELECT id,a.GradeID,a.ClassID FROM JC_Tests a WHERE a.ID='" + text5 + "' GROUP BY id,a.GradeID,a.ClassID");
							DataSet dataSet8 = DbHelperSQL.Query(stringBuilder2.ToString(), null);
							foreach (object obj3 in dataSet8.Tables[0].Rows)
							{
								DataRow dataRow3 = (DataRow)obj3;
								sqlstring = string.Format(format, dataRow3["ClassID"], text5);
								DataSet dataSet2 = DbHelperSQL.Query(sqlstring, null);
								dictionary2.Add(dataRow3["ClassID"].ToString(), dataSet2.Tables[0]);
							}
						}
						if (dataSet5 != null && dataSet5.Tables.Count > 0 && dataSet5.Tables[0].Rows.Count > 0)
						{
							value.Add("curNum", dataSet5.Tables[0].Rows.Count.ToString());
							foreach (object obj4 in dataSet5.Tables[0].Rows)
							{
								DataRow dataRow4 = (DataRow)obj4;
								DataRow[] array = dataTable2.Select("UserID='" + dataRow4["UserID"] + "'");
								if (array != null && array.Length > 0)
								{
									DataRow dataRow5 = dataTable.NewRow();
									dataRow5["班级"] = array[0]["ClassName"];
									dataRow5["学生"] = array[0]["StudentName"];
									dataRow5["总分"] = dataRow4["total"];
									if (!string.IsNullOrEmpty(classId))
									{
										dataRow5["班级排名"] = dataRow4["ran"];
										DataRow[] array2 = dataSet6.Tables[0].Select(string.Concat(new string[]
										{
											"UserID='",
											dataRow4["UserID"].ToString(),
											"' and TestID='",
											text5,
											"'"
										}));
										if (array2.Length > 0)
										{
											dataRow5["年级排名"] = array2[0]["ran"];
										}
									}
									else
									{
										dataRow5["年级排名"] = dataRow4["ran"];
										DataTable dataTable3 = dictionary2[array[0]["ClassID"].ToString()];
										DataRow[] array3 = dataTable3.Select(string.Concat(new string[]
										{
											"UserID='",
											dataRow4["UserID"].ToString(),
											"' and TestID='",
											text5,
											"'"
										}));
										if (array3.Length > 0)
										{
											dataRow5["班级排名"] = array3[0]["ran"];
										}
									}
									foreach (DataRow dataRow6 in array)
									{
										dataRow5[dataRow6["SubjectName"].ToString()] = dataRow6["ScoreTotal"];
										string text6 = string.Empty;
										string text7 = string.Empty;
										foreach (KeyValuePair<string, DataTable> keyValuePair in dictionary.Reverse<KeyValuePair<string, DataTable>>())
										{
											DataTable value2 = keyValuePair.Value;
											if (value2 != null && value2.Rows.Count != 0)
											{
												DataRow[] array5 = value2.Select(string.Concat(new object[]
												{
													"SubjectCode='",
													dataRow6["SubjectCode"],
													"' AND UserId='",
													dataRow6["UserID"],
													"'"
												}), "RankStyleCode asc");
												if (array5.Length > 0)
												{
													text6 = text6 + array5[0]["Rank"].ToString() + "/";
												}
												if (array5.Length > 1)
												{
													text7 = text7 + array5[1]["Rank"].ToString() + "/";
												}
											}
										}
										if (text6.Length > 0 && text6.LastIndexOf('/') > 0)
										{
											text6 = text6.Substring(0, text6.LastIndexOf('/'));
										}
										if (text7.Length > 0 && text7.LastIndexOf('/') > 0)
										{
											text7 = text7.Substring(0, text7.LastIndexOf('/'));
										}
										dataRow5[dataRow6["SubjectName"].ToString() + "班排"] = text6;
										dataRow5[dataRow6["SubjectName"].ToString() + "年排"] = text7;
									}
									dataTable.Rows.Add(dataRow5);
								}
							}
						}
						result = dataTable;
					}
				}
				else
				{
					result = null;
				}
			}
			return result;
		}
	}
}
