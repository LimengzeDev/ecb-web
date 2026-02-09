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
	// Token: 0x0200003F RID: 63
	public class JC_TestScores : IJC_TestScores
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0003C304 File Offset: 0x0003A504
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TestScores_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0003C368 File Offset: 0x0003A568
		public bool Add(JC_TestScores model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Score1", SqlDbType.Float, 8),
				new SqlParameter("@Score2", SqlDbType.Float, 8),
				new SqlParameter("@ScoreTotal", SqlDbType.Float, 8),
				new SqlParameter("@IsCheat", SqlDbType.Bit, 1),
				new SqlParameter("@IsAbsent", SqlDbType.Bit, 1),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Score3", SqlDbType.NVarChar, 10),
				new SqlParameter("@ScoreType", SqlDbType.NVarChar, 10),
				new SqlParameter("@Evaluate", SqlDbType.NVarChar, 255),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TestID;
			array[2].Value = model.UserID;
			array[3].Value = model.ClassID;
			array[4].Value = model.StuInClassNo;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Score1;
			array[7].Value = model.Score2;
			array[8].Value = model.ScoreTotal;
			array[9].Value = model.IsCheat;
			array[10].Value = model.IsAbsent;
			array[11].Value = model.Remark;
			array[12].Value = model.CreateDate;
			array[13].Value = model.Score3;
			array[14].Value = model.ScoreType;
			array[15].Value = model.Evaluate;
			array[16].Value = model.StudentCode;
			array[17].Value = model.SchoolColumnID;
			array[18].Value = model.SchoolColumnPath;
			array[19].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TestScores_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0003C66C File Offset: 0x0003A86C
		public bool Update(JC_TestScores model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StuInClassNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Score1", SqlDbType.Float, 8),
				new SqlParameter("@Score2", SqlDbType.Float, 8),
				new SqlParameter("@ScoreTotal", SqlDbType.Float, 8),
				new SqlParameter("@IsCheat", SqlDbType.Bit, 1),
				new SqlParameter("@IsAbsent", SqlDbType.Bit, 1),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Score3", SqlDbType.NVarChar, 10),
				new SqlParameter("@ScoreType", SqlDbType.NVarChar, 10),
				new SqlParameter("@Evaluate", SqlDbType.NVarChar, 255),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TestID;
			array[2].Value = model.UserID;
			array[3].Value = model.ClassID;
			array[4].Value = model.StuInClassNo;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Score1;
			array[7].Value = model.Score2;
			array[8].Value = model.ScoreTotal;
			array[9].Value = model.IsCheat;
			array[10].Value = model.IsAbsent;
			array[11].Value = model.Remark;
			array[12].Value = model.Score3;
			array[13].Value = model.ScoreType;
			array[14].Value = model.Evaluate;
			array[15].Value = model.StudentCode;
			array[16].Value = model.SchoolColumnID;
			array[17].Value = model.SchoolColumnPath;
			array[18].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_TestScores_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0003C950 File Offset: 0x0003AB50
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TestScores_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0003C9B0 File Offset: 0x0003ABB0
		public bool Update(string strSet, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Update JC_TestScores ");
			if (!string.IsNullOrEmpty(strSet))
			{
				stringBuilder.Append(" set " + strSet);
			}
			if (!string.IsNullOrEmpty(strWhere) && !string.IsNullOrEmpty(strSet))
			{
				stringBuilder.Append(" where " + strWhere);
			}
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0003CA3C File Offset: 0x0003AC3C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TestScores ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0003CA98 File Offset: 0x0003AC98
		public JC_TestScores GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TestScores jc_TestScores = new JC_TestScores();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TestScores_GetModel", array, "ds", null);
			JC_TestScores result;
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

		// Token: 0x06000378 RID: 888 RVA: 0x0003CB34 File Offset: 0x0003AD34
		public JC_TestScores DataRowToModel(DataRow row)
		{
			JC_TestScores jc_TestScores = new JC_TestScores();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TestScores.ID = new Guid(row["ID"].ToString());
				}
				if (row["TestID"] != null && row["TestID"].ToString() != "")
				{
					jc_TestScores.TestID = new Guid(row["TestID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_TestScores.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_TestScores.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["StuInClassNo"] != null)
				{
					jc_TestScores.StuInClassNo = row["StuInClassNo"].ToString();
				}
				if (row["SubjectCode"] != null)
				{
					jc_TestScores.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Score1"] != null && row["Score1"].ToString() != "")
				{
					jc_TestScores.Score1 = new decimal?(decimal.Parse(row["Score1"].ToString()));
				}
				if (row["Score2"] != null && row["Score2"].ToString() != "")
				{
					jc_TestScores.Score2 = new decimal?(decimal.Parse(row["Score2"].ToString()));
				}
				if (row["ScoreTotal"] != null && row["ScoreTotal"].ToString() != "")
				{
					jc_TestScores.ScoreTotal = new decimal?(decimal.Parse(row["ScoreTotal"].ToString()));
				}
				if (row["IsCheat"] != null && row["IsCheat"].ToString() != "")
				{
					if (row["IsCheat"].ToString() == "1" || row["IsCheat"].ToString().ToLower() == "true")
					{
						jc_TestScores.IsCheat = true;
					}
					else
					{
						jc_TestScores.IsCheat = false;
					}
				}
				if (row["IsAbsent"] != null && row["IsAbsent"].ToString() != "")
				{
					if (row["IsAbsent"].ToString() == "1" || row["IsAbsent"].ToString().ToLower() == "true")
					{
						jc_TestScores.IsAbsent = true;
					}
					else
					{
						jc_TestScores.IsAbsent = false;
					}
				}
				if (row["Remark"] != null)
				{
					jc_TestScores.Remark = row["Remark"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_TestScores.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["Score3"] != null)
				{
					jc_TestScores.Score3 = row["Score3"].ToString();
				}
				if (row["ScoreType"] != null)
				{
					jc_TestScores.ScoreType = row["ScoreType"].ToString();
				}
				if (row["Evaluate"] != null)
				{
					jc_TestScores.Evaluate = row["Evaluate"].ToString();
				}
				if (row["StudentCode"] != null)
				{
					jc_TestScores.StudentCode = row["StudentCode"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_TestScores.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_TestScores;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0003D068 File Offset: 0x0003B268
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TestScores ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0003D0D0 File Offset: 0x0003B2D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TestScores ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0003D17C File Offset: 0x0003B37C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TestScores ");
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

		// Token: 0x0600037C RID: 892 RVA: 0x0003D1F0 File Offset: 0x0003B3F0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_TestScores T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0003D2B4 File Offset: 0x0003B4B4
		public bool DeleteByTestId(Guid testId)
		{
			string sqlstring = string.Format("delete JC_TestScores where TestID='{0}'", testId.ToString());
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return true;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0003D2EC File Offset: 0x0003B4EC
		public bool DeleteByTestIdAndUserId(Guid testId, Guid UserId)
		{
			string sqlstring = string.Format("delete JC_TestScores where TestID='{0}' and UserId='{1}'", testId.ToString(), UserId.ToString());
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return true;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0003D330 File Offset: 0x0003B530
		public bool DeleteByTestIdOrClassId(Guid testId, Guid classId)
		{
			string sqlstring = string.Format("delete JC_TestScores where TestID='{0}' and ClassID='{1}'", testId.ToString(), classId.ToString());
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return true;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0003D374 File Offset: 0x0003B574
		public bool DeleteByStudentId(Guid studentId)
		{
			string sqlstring = string.Format("delete JC_TestScores where UserID='{0}'", studentId.ToString());
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return true;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0003D3AC File Offset: 0x0003B5AC
		public DataSet GetScoreByClassIdAndTestId(Guid ClassId, Guid TestId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			array[1].Value = TestId;
			string sqlstring = "IF object_id(N'#tempTests12',N'U') is NOT NULL \r\n                DROP TABLE #tempTests12 \r\n                DECLARE @sql NVARCHAR(4000)\r\n                SET @sql=''\r\n                select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary a\r\n                inner JOIN JC_TestSubject b ON a.DictValue= b.SubjectCode AND a.DictTypeId=28 AND TestID = @TestID AND ClassID = @ClassID\r\n                group by DictText,DictTextOrder ORDER BY DictTextOrder\r\n\r\n                set @sql = stuff(@sql,1,1,'')\r\n                SET @sql ='select * into #tempTests12 FROM(SELECT DictText,\r\n                (CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,\r\n                UserID,Evaluate,JC_StudentInfos.StudentName,JC_TestScores.CreateDate FROM JC_TestScores \r\n                JOIN JC_StudentInfos ON JC_StudentInfos.ID=JC_TestScores.UserID \r\n                JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND Site_Dictionary.DictValue= JC_TestScores.SubjectCode\r\n                and JC_TestScores.TestID = '''+cast(@TestID as nvarchar(100))+''' and JC_TestScores.ClassID = '''+cast(@ClassID as nvarchar(100))+'''\r\n                GROUP BY UserID,Evaluate,DictText,ScoreType,Score3,ScoreTotal,StudentName,JC_TestScores.CreateDate) a\r\n                PIVOT(MAX(Score) FOR DictText in ('+@sql+')) b \r\n                SELECT StudentName as 学生姓名,'+@sql+',Evaluate,UserID from #tempTests12 a drop table #tempTests12 '\r\n                exec sp_executesql @sql,N'@ClassID NVARCHAR(100),@TestID NVARCHAR(100)',@ClassID,@TestID";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0003D41C File Offset: 0x0003B61C
		public DataSet GetScores(Guid userId, string testId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = userId;
			array[1].Value = testId;
			string str = string.Empty;
			if (!string.IsNullOrEmpty(testId))
			{
				str = " and TestID='" + testId + "' ";
			}
			string text = "if object_id(N'#temp',N'U') is not null\r\n             drop table #temp\r\n             declare @sql nvarchar(4000)\r\n             declare @class uniqueidentifier\r\n             declare @grade uniqueidentifier \r\n             declare @ClassProp nvarchar(10)\r\n             declare @columnId int\r\n             select @class=ClassID,@grade=GradeID,@columnId=ColumnId from JC_StudentInfos where ID=@UserId\r\n             select @ClassProp=ClassPropertyCode from JC_ClassInfos where ID=@class\r\n             set @sql=''\r\n             select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n             inner JOIN JC_TestScores ON DictValue= JC_TestScores.SubjectCode AND DictTypeId=28\r\n             inner join JC_Tests on JC_Tests.ID = JC_TestScores.TestID and JC_TestScores.ClassID = JC_Tests.ClassID and JC_TestScores.UserID=@UserId " + str + " group by DictText,DictTextOrder ORDER BY DictTextOrder ";
			text += " set @sql=stuff(@sql,1,1,'')\r\n             set @sql='select * into #temp from ( select TestName as ''考试名称'',b.DictText as SubjectCode,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,c.CreateDate from \r\n             JC_TestScores a inner join Site_Dictionary b on b.DictTypeId=28 and b.DictValue=a.SubjectCode \r\n             inner join JC_Tests c on a.TestId=c.ID and a.ClassID=c.ClassID where UserID=@UserId and c.ID like ''%'+@TestId+'%'') a\r\n             pivot(\r\n              max(Score) for SubjectCode in ('+@sql+')\r\n              ) b order by CreateDate asc\r\n              select a.考试名称,@UserId as StudentId,'+@sql+' from #temp a\r\n              drop table #temp'\r\n             exec sp_executesql @sql,N'@UserId uniqueidentifier',@UserId";
			return DbHelperSQL.Query(text, array, null);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0003D4C4 File Offset: 0x0003B6C4
		public DataSet GetScores(Guid gradeId, string classId, string testId, string classProp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DECLARE @sql NVARCHAR(4000) SET @sql=''");
			stringBuilder.AppendLine("SELECT @sql+=','+'['+DictText+'],['+SUBSTRING(DictText,1,1)+'档]' FROM JC_TestSubject ");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND SubjectCode=DictValue ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"WHERE TestID='",
				testId,
				"'AND ClassID LIKE'%",
				classId,
				"%'"
			}));
			stringBuilder.AppendLine("AND(SELECT COUNT(0)FROM JC_ClassInfos WHERE ClassPropertyCode='" + classProp + "'AND JC_ClassInfos.ID=ClassID)>0 ");
			stringBuilder.AppendLine("GROUP BY DictText,DictValue,DictTextOrder ORDER BY DictValue ");
			stringBuilder.AppendLine("SET @sql=stuff(@sql,1,1,'') SELECT @sql");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			DataSet result;
			if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("DECLARE @ClassPropertyCode NVARCHAR(20),@TestID UNIQUEIDENTIFIER,@ClassID NVARCHAR(1998)");
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"SET @TestID='",
					testId,
					"' SET @ClassPropertyCode='",
					classProp,
					"' SET @ClassID='",
					classId,
					"'"
				}));
				string text = "#tempTestScores" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("SELECT * INTO " + text + " FROM(");
				stringBuilder.Append("SELECT DictText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END)Score,");
				stringBuilder.AppendLine("UserID StudentId,TestID,a.ClassID,ClassName,StudentName FROM JC_TestScores a ");
				stringBuilder.AppendLine("INNER JOIN dbo.Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode ");
				stringBuilder.AppendLine("INNER JOIN dbo.JC_ClassInfos ON dbo.JC_ClassInfos.ID=ClassID AND ClassPropertyCode=@ClassPropertyCode ");
				stringBuilder.AppendLine("INNER JOIN dbo.JC_StudentInfos ON dbo.JC_StudentInfos.ID=UserID ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND a.ClassID LIKE'%'+@ClassID+'%'");
				stringBuilder.AppendLine(")a PIVOT(MAX(Score)FOR DictText IN(" + dataTable.Rows[0][0] + "))b ");
				string text2 = "#tempClassRank" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("CREATE TABLE " + text2 + "(TestID UNIQUEIDENTIFIER,UserID UNIQUEIDENTIFIER,班排 INT)");
				stringBuilder.AppendLine("IF(@ClassID='')");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("SELECT @ClassID+=','+CAST(ClassID AS nvarchar(50)) FROM JC_Tests");
				stringBuilder.AppendLine("WHERE ID=@TestID AND(SELECT COUNT(0)FROM dbo.JC_ClassInfos WHERE ClassPropertyCode=@ClassPropertyCode AND JC_ClassInfos.ID=ClassID)>0 ");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,1,'')");
				stringBuilder.AppendLine("WHILE(charindex(',',@ClassID)<>0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=substring(@ClassID,1,charindex(',',@ClassID)-1)GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,charindex(',',@ClassID),'')");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("IF(charindex(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=@ClassID GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID IS NULL)BEGIN SET @ClassID='00000000-0000-0000-0000-000000000000'END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID!=''AND CHARINDEX(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=@ClassID GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("END ");
				string text3 = "#tempGradeRank" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("SELECT TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)DESC))年排 INTO " + text3 + " FROM JC_TestScores ");
				stringBuilder.AppendLine("INNER JOIN dbo.Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND(SELECT COUNT(0)FROM JC_ClassInfos WHERE ClassPropertyCode=@ClassPropertyCode AND JC_ClassInfos.ID=ClassID)>0 ");
				stringBuilder.AppendLine("GROUP BY TestID,UserID ");
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"SELECT ClassName 班级,StudentId,StudentName 学生姓名,",
					dataTable.Rows[0][0],
					",总分,''档次,班排,年排 FROM ",
					text
				}));
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"INNER JOIN ",
					text3,
					" ON ",
					text,
					".TestID=",
					text3,
					".TestID AND ",
					text3,
					".UserID=StudentId "
				}));
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"INNER JOIN ",
					text2,
					" ON ",
					text,
					".TestID=",
					text2,
					".TestID AND ",
					text2,
					".UserID=StudentId "
				}));
				stringBuilder.AppendFormat("DROP TABLE {0} DROP TABLE {1} DROP TABLE {2}", text2, text3, text);
				result = DbHelperSQL.Query(stringBuilder.ToString(), null);
			}
			else
			{
				result = new DataTable().DataSet;
			}
			return result;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0003D9A4 File Offset: 0x0003BBA4
		public DataSet GetYxl(Guid userId, string testId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = userId;
			array[1].Value = testId;
			string sqlstring = "if object_id(N'#temp',N'U') is not null\r\n            drop table #temp\r\n            declare @sql nvarchar(4000)\r\n            declare @class uniqueidentifier\r\n            declare @grade uniqueidentifier \r\n            declare @ClassProp nvarchar(10)\r\n            declare @columnId int\r\n            declare @yx int --优秀分数线\r\n            declare @lhBegin int--良好最低分数\r\n            declare @lhEnd int --良好最高分数\r\n            declare @jgBegin int --及格最低分数\r\n            declare @jgEnd int--及格最高分数\r\n            select @class=ClassID,@grade=GradeID,@columnId=ColumnId from JC_StudentInfos where ID=@UserId\r\n                begin\r\n                set @sql='\r\n                select TestName,b.TestID,b.SubjectCode,c.DictText as ''SubjectName'',a.CreateDate,b.ClassID,\r\n                ROUND(Convert(float,SUM(case when b.ScoreTotal>=(MaxScore*(ExcellentRate/100)) then 1 else 0 end)*100)/COUNT(1),0)优秀,\r\n                ROUND(Convert(float,SUM(case when b.ScoreTotal>=(MaxScore*(QualifiedRate/100)) and b.ScoreTotal<(MaxScore*(ExcellentRate/100)) then 1 else 0 end)*100)/COUNT(1),0)及格,\r\n                ROUND(Convert(float,SUM(case when b.ScoreTotal<(MaxScore*(QualifiedRate/100)) then 1 else 0 end)*100)/COUNT(1),0)不及格,\r\n                ROUND(Convert(float,SUM(case when b.ScoreTotal<40 then 1 else 0 end)*100)/COUNT(1),0)低分 \r\n                into #temp from JC_Tests a \r\n                inner join JC_TestScores b on a.ID=b.TestID and a.ClassID=b.ClassID \r\n                inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode and c.DictText not in (''文综'',''理综'')\r\n                inner join JC_TestSubject on JC_TestSubject.TestID=b.TestID and b.ClassID = JC_TestSubject.ClassID and b.SubjectCode = JC_TestSubject.SubjectCode\r\n                where a.ClassID=@class and a.ID like ''%'+@TestId+'%'' and b.ScoreType=1  group by b.SubjectCode,DictText,b.TestID,TestName,a.CreateDate,b.ClassID\r\n                select TestName,a.ClassID,b.ClassName as ''班级'',TestID,SubjectName,SUM([优秀]) [优秀],SUM([及格]) [及格],SUM([不及格]) [不及格] from #temp a \r\n                inner join JC_ClassInfos b on a.ClassId=b.ID \r\n                group by SubjectCode,SubjectName,TestID,TestName,CreateDate,ClassID,b.ClassName,a.ClassID order by CreateDate\r\n                drop table #temp'\r\n                --print @sql\r\n                exec sp_executesql @sql,N'@yx int,@jgBegin int,@jgEnd int,@class uniqueidentifier',@yx,@jgBegin,@jgEnd,@class\r\n                end";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0003DA10 File Offset: 0x0003BC10
		public DataSet GetYxl(Guid gradeId, string classId, string testId, string classProp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DECLARE @sql NVARCHAR(1000)SET @sql=''");
			stringBuilder.AppendLine("SELECT @sql += ','+DictValue FROM Site_Dictionary ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"WHERE DictTypeId=28 AND DictValue IN(SELECT SubjectCode FROM JC_TestSubject WHERE TestID='",
				testId,
				"'AND ClassID like'",
				classId,
				"%')"
			}));
			stringBuilder.AppendLine("SET @sql=stuff(@sql,1,1,'')SELECT @sql");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			DataSet result;
			if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
			{
				string str = "#tempYxl" + DateTime.Now.ToString("mmssfff");
				stringBuilder.Clear();
				stringBuilder.AppendLine("select TestName,b.TestID,b.SubjectCode,c.DictText SubjectName,a.ClassID,d.ClassName 班级,");
				stringBuilder.AppendLine("SUM(case when b.ScoreTotal>=(MaxScore*(ExcellentRate/100)) then 1 else 0 end)优秀,");
				stringBuilder.AppendLine("SUM(case when b.ScoreTotal>=(MaxScore*(QualifiedRate/100)) and b.ScoreTotal<(MaxScore*(ExcellentRate/100)) then 1 else 0 end)及格,");
				stringBuilder.AppendLine("SUM(case when b.ScoreTotal<(MaxScore*(QualifiedRate/100)) then 1 else 0 end)不及格,");
				stringBuilder.AppendLine("COUNT(0)总人数 ");
				stringBuilder.AppendLine("into " + str + " from JC_Tests a ");
				stringBuilder.AppendLine("left join JC_TestScores b on a.ID=b.TestID and a.ClassID=b.ClassID ");
				stringBuilder.AppendLine("inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode ");
				stringBuilder.AppendLine("inner join JC_ClassInfos d on a.ClassID=d.ID ");
				stringBuilder.AppendLine("inner join JC_TestSubject on JC_TestSubject.TestID=b.TestID and a.ClassID= JC_TestSubject.ClassID and b.SubjectCode=JC_TestSubject.SubjectCode ");
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"where a.ClassID like'",
					classId,
					"%' and a.ID='",
					testId,
					"'and b.ScoreType=1 and a.GradeID='",
					gradeId,
					"' and c.DictValue in(",
					dataTable.Rows[0][0],
					")"
				}));
				stringBuilder.AppendLine("group by b.SubjectCode,DictText,b.TestID,TestName,d.ClassName,a.ClassID order by 优秀 desc,及格 desc ");
				stringBuilder.AppendLine("select TestName,TestID,ClassID,[班级],SubjectName,SUM([优秀]) [优秀],SUM([及格]) [及格],SUM([不及格]) [不及格],[总人数] from " + str);
				stringBuilder.AppendLine("group by SubjectCode,SubjectName,TestID,TestName,[班级],ClassID,[总人数] order by ClassID desc ");
				stringBuilder.AppendLine("drop table " + str);
				result = DbHelperSQL.Query(stringBuilder.ToString(), null);
			}
			else
			{
				result = new DataTable().DataSet;
			}
			return result;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0003DC44 File Offset: 0x0003BE44
		public DataSet GetAvg(Guid userId, string testId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = userId;
			array[1].Value = testId;
			string str = string.Empty;
			if (!string.IsNullOrEmpty(testId))
			{
				str = " and TestID='" + testId + "' ";
			}
			string text = "if object_id(N'#temp',N'U') is not null\r\n              drop table #temp\r\n            declare @sql nvarchar(4000)\r\n            declare @GradeCode nvarchar(18)\r\n            declare @class uniqueidentifier\r\n            declare @grade uniqueidentifier \r\n            declare @ClassProp nvarchar(10)\r\n            declare @columnId int\r\n            select @class=ClassID,@grade=GradeID,@columnId=ColumnId from JC_StudentInfos where ID=@UserId\r\n            select @GradeCode=GradeCode from JC_GradeInfos where ID=@grade\r\n            select @ClassProp=ClassPropertyCode from JC_ClassInfos where ID=@class\r\n            set @sql=''\r\n            select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n            inner JOIN JC_TestScores ON DictValue= JC_TestScores.SubjectCode AND DictTypeId=28 and ScoreType=1\r\n            inner join JC_Tests on JC_Tests.ID = JC_TestScores.TestID and JC_TestScores.ClassID = JC_Tests.ClassID and JC_TestScores.UserID=@UserId " + str + " group by DictText,DictTextOrder ORDER BY DictTextOrder ";
			text += " set @sql=stuff(@sql,1,1,'')\r\n            set @sql='select * into #temp from (select  Convert(decimal(18,2),AVG(ScoreTotal)) AvgScore,DictText as ''SubjectName'',TestName as ''考试名称'',a.CreateDate  from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID and a.ClassID=b.ClassID\r\n            inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode\r\n            where a.ClassID=@class and a.ID like ''%'+@TestId+'%'' and b.ScoreType=1 group by TestName,TestID,SubjectCode,DictText,a.CreateDate) a\r\n            pivot(\r\n             max(AvgScore) for SubjectName in ('+@sql+')\r\n             ) b order by CreateDate\r\n             select [考试名称],'+@sql+' from #temp a\r\n            drop table #temp'\r\n            exec sp_executesql @sql,N'@class uniqueidentifier',@class";
			return DbHelperSQL.Query(text, array, null);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0003DCEC File Offset: 0x0003BEEC
		public DataSet GetAvg(Guid gradeId, string classId, string testId, string classProp)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.NVarChar, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = gradeId;
			array[1].Value = classId;
			array[2].Value = testId;
			string text = string.Empty;
			if (!string.IsNullOrEmpty(testId))
			{
				text = " and TestID='" + testId + "' ";
			}
			if (!string.IsNullOrEmpty(classId))
			{
				text = text + " and JC_TestScores.ClassId='" + classId + "' ";
			}
			else
			{
				text += " and JC_TestScores.ClassId in(select ID from JC_ClassInfos WHERE GradeId=@GradeId)";
			}
			string text2 = "if object_id(N'#temp',N'U') is not null\r\n              drop table #temp\r\n            declare @sql nvarchar(4000)\r\n            declare @GradeCode nvarchar(18)\r\n            declare @columnId int\r\n            select @GradeCode=GradeCode,@columnId=SchoolColumnId from JC_GradeInfos where ID=@GradeId\r\n            set @sql=''\r\n            select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n            inner JOIN JC_TestScores ON DictValue= JC_TestScores.SubjectCode AND DictTypeId=28 and ScoreType=1\r\n            inner join JC_Tests on JC_Tests.ID = JC_TestScores.TestID and JC_TestScores.ClassID = JC_Tests.ClassID " + text + " group by DictText,DictTextOrder ORDER BY DictTextOrder ";
			text2 += " set @sql=stuff(@sql,1,1,'')\r\n            set @sql='select * into #temp from (select  Convert(decimal(18,2),AVG(ScoreTotal)) AvgScore,DictText as ''SubjectName'',TestName as ''考试名称'',d.ClassName as ''班级'',(case when 1=1 then Convert(varchar,(COUNT(distinct(UserID)))) + ''人'' end)人数 from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID and a.ClassID=b.ClassID \r\n            inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode\r\n            inner join JC_ClassInfos d on a.ClassID=d.ID\r\n            where a.ClassID like ''%'+@ClassId+'%'' and a.ID like ''%'+@TestId+'%'' and b.ScoreType=1 and a.GradeID=@GradeId group by TestName,TestID,SubjectCode,DictText,d.ClassName) a\r\n            pivot(\r\n             max(AvgScore) for SubjectName in ('+@sql+')\r\n             ) b\r\n             select [考试名称],[班级],'+@sql+',[人数] from #temp a\r\n            drop table #temp'\r\n            exec sp_executesql @sql,N'@GradeId uniqueidentifier',@GradeId";
			return DbHelperSQL.Query(text2, array, null);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0003DDE0 File Offset: 0x0003BFE0
		public DataSet GetSubjects(string classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			stringBuilder.Append("select ID,TestName,TestSubjectCode from JC_Tests where ClassID='" + classId + "' order by CreateDate");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["TestSubjectCode"] != null)
					{
						if (string.IsNullOrEmpty(text))
						{
							text += dataRow["TestSubjectCode"].ToString();
						}
						else
						{
							text = text + "," + dataRow["TestSubjectCode"].ToString();
						}
					}
				}
			}
			DataSet result;
			if (string.IsNullOrEmpty(text))
			{
				result = null;
			}
			else
			{
				string[] array = text.Split(new char[]
				{
					','
				}).Distinct<string>().ToArray<string>();
				if (array.Length > 0)
				{
					foreach (string str in array)
					{
						text = text + "," + str + ",";
					}
					stringBuilder.Clear();
					stringBuilder.Append("select DictValue,DictText as 'SubjectName' from Site_Dictionary where DictTypeId=28 and CHARINDEX(','+DictValue+',','" + text + "')>0 ORDER BY DictTextOrder ");
					DataSet dataSet2 = DbHelperSQL.Query(stringBuilder.ToString(), null);
					result = dataSet2;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0003DFE4 File Offset: 0x0003C1E4
		public DataSet GetUserRank(string userId, string classId, string gradeId, out Dictionary<string, StringBuilder> splineData)
		{
			JC_ClassInfos jc_ClassInfos = new JC_ClassInfos().GetModel(new Guid(classId));
			if (jc_ClassInfos == null)
			{
				jc_ClassInfos = new JC_ClassInfos();
				jc_ClassInfos.ClassPropertyCode = "3";
			}
			string text = "";
			string format = "select RANK() over (order by a.ScoreTotal desc) ran, a.ScoreTotal,a.UserID from JC_TestScores a\r\n                inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID \r\n                where b.ID='{0}' \r\n                and b.ClassID='{1}'\r\n                and a.SubjectCode='{2}' and a.ScoreType=1 order by a.ScoreTotal desc";
			string format2 = "select RANK() over (order by a.ScoreTotal desc) ran, a.ScoreTotal,a.UserID from JC_TestScores a\r\n                                inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID \r\n                                INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=a.ClassID AND ClassPropertyCode='" + jc_ClassInfos.ClassPropertyCode + "'where b.ID='{0}' and  b.GradeID='{1}'and a.SubjectCode='{2}' and a.ScoreType=1 order by a.ScoreTotal desc";
			string format3 = " if OBJECT_ID(N'#temp',N'U') is not null\r\n                drop table #temp\r\n                select TestID,UserID,SUM(ScoreTotal) total into #temp\r\n                from JC_TestScores a \r\n                inner join Site_Dictionary on DictTypeId=28 and DictValue = a.SubjectCode and DictText not in ('文综','理综')\r\n                inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID where ScoreType=1 and b.ClassID='{0}' and TestID='{1}' \r\n                and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0\r\n                group by TestID,UserID order by total desc\r\n                select RANK() over (order by total desc) as ran,* from #temp\r\n                drop table #temp";
			string format4 = " if OBJECT_ID(N'#temp',N'U') is not null\r\n                drop table #temp\r\n                select TestID,UserID,SUM(ScoreTotal) total into #temp\r\n                from JC_TestScores a \r\n                inner join Site_Dictionary on DictTypeId=28 and DictValue = a.SubjectCode and DictText not in ('文综','理综')\r\n                INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=a.ClassID AND ClassPropertyCode='" + jc_ClassInfos.ClassPropertyCode + "'inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID where ScoreType=1 and b.GradeID='{0}' and TestID='{1}'and charindex(','+a.SubjectCode+',',','+b.TestSubjectCode+',')>0 group by TestID,UserID order by total desc select RANK() over (order by total desc) as ran,* from #temp drop table #temp";
			Dictionary<string, StringBuilder> dictionary = new Dictionary<string, StringBuilder>();
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			StringBuilder value = new StringBuilder();
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			StringBuilder value2 = new StringBuilder();
			Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
			StringBuilder value3 = new StringBuilder();
			dictionary.Add("SubjectClassRank", value);
			dictionary.Add("SubjectGradeRank", value2);
			dictionary.Add("dicTotalRank", value3);
			dictionary.Add("Tests", stringBuilder);
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Clear();
			stringBuilder2.Append("select ID,TestName,TestSubjectCode from JC_Tests where ClassID='" + classId + "' order by EndDate desc");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder2.ToString(), null);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["TestSubjectCode"] != null)
					{
						if (string.IsNullOrEmpty(text))
						{
							text += dataRow["TestSubjectCode"].ToString();
						}
						else
						{
							text = text + "," + dataRow["TestSubjectCode"].ToString();
						}
					}
				}
			}
			DataSet result;
			if (string.IsNullOrEmpty(text))
			{
				splineData = null;
				result = null;
			}
			else
			{
				string[] array = text.Split(new char[]
				{
					','
				}).Distinct<string>().ToArray<string>();
				if (array.Length > 0)
				{
					foreach (string str in array)
					{
						text = text + "," + str + ",";
					}
					stringBuilder2.Clear();
					stringBuilder2.Append("select DictValue,DictText as 'SubjectName' from Site_Dictionary where DictTypeId=28 and CHARINDEX(','+DictValue+',','" + text + "')>0 ORDER BY DictTextOrder ");
					DataSet dataSet2 = DbHelperSQL.Query(stringBuilder2.ToString(), null);
					DataTable dataTable = new DataTable();
					dataTable.Columns.Add("考试名称");
					dataTable.Columns.Add("学生姓名");
					if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj2 in dataSet2.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							if (dataTable.Columns.IndexOf(dataRow2["SubjectName"].ToString()) <= 0)
							{
								dictionary2.Add(dataRow2["SubjectName"].ToString(), "{name:'" + dataRow2["SubjectName"].ToString() + "',data:[");
								dictionary3.Add(dataRow2["SubjectName"].ToString(), "{name:'" + dataRow2["SubjectName"].ToString() + "',data:[");
								dataTable.Columns.Add(dataRow2["SubjectName"].ToString() + "分数");
								dataTable.Columns.Add(dataRow2["SubjectName"].ToString() + "班排");
								dataTable.Columns.Add(dataRow2["SubjectName"].ToString() + "年排");
							}
						}
						dataTable.Columns.Add("总分");
						dataTable.Columns.Add("班级排名");
						dataTable.Columns.Add("年级排名");
						if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
						{
							splineData = dictionary;
							return null;
						}
						stringBuilder2.Clear();
						stringBuilder2.Append(string.Concat(new string[]
						{
							"select a.TestID,b.ClassID,b.GradeID,b.TestName,c.StudentName,a.UserID,a.SubjectCode,d.DictText as 'SubjectName',a.ScoreTotal from JC_TestScores a  \r\n                             inner join JC_Tests b on a.TestID=b.ID and a.ClassID=b.ClassID \r\n                             inner join JC_StudentInfos c on a.UserID=c.ID\r\n                             inner join Site_Dictionary d on d.DictTypeId=28 and a.SubjectCode=d.DictValue\r\n                             where UserID='",
							userId,
							"' and a.ClassID='",
							classId,
							"' and a.ScoreType=1 order by b.CreateDate,d.DictTextOrder"
						}));
						DataSet dataSet3 = DbHelperSQL.Query(stringBuilder2.ToString(), null);
						if (dataSet3 != null && dataSet3.Tables.Count > 0 && dataSet3.Tables[0].Rows.Count > 0)
						{
							int num = 0;
							int num2 = 0;
							object single = DbHelperSQL.GetSingle("select count(1) from JC_StudentInfos where ClassID='" + classId + "'", null);
							if (single != null)
							{
								num = int.Parse(single.ToString());
							}
							single = DbHelperSQL.GetSingle("select count(1) from JC_StudentInfos where GradeID='" + gradeId + "'", null);
							if (single != null)
							{
								num2 = int.Parse(single.ToString());
							}
							stringBuilder.Append("[");
							dictionary4.Add("总分班级排名", "{name:'班级排名',yAxis: 0,data:[");
							dictionary4.Add("总分年级排名", "{name:'年级排名',yAxis: 1,data:[");
							foreach (object obj3 in dataSet.Tables[0].Rows)
							{
								DataRow dataRow3 = (DataRow)obj3;
								dataSet3.Tables[0].DefaultView.RowFilter = "TestID='" + dataRow3["ID"] + "'";
								if (dataSet3.Tables[0].DefaultView.Count > 0)
								{
									DataRow dataRow4 = dataTable.NewRow();
									dataRow4["考试名称"] = dataRow3["TestName"];
									stringBuilder.Append("'" + dataRow3["TestName"].ToString() + "',");
									string sqlstring;
									string sqlstring2;
									foreach (object obj4 in dataSet3.Tables[0].DefaultView.ToTable().Rows)
									{
										DataRow dataRow5 = (DataRow)obj4;
										dataRow4["学生姓名"] = dataRow5["StudentName"];
										if (dataTable.Columns.IndexOf(dataRow5["SubjectName"].ToString() + "分数") >= 0)
										{
											dataRow4[dataRow5["SubjectName"].ToString() + "分数"] = dataRow5["ScoreTotal"].ToString();
											sqlstring = string.Format(format, dataRow3["ID"].ToString(), classId, dataRow5["SubjectCode"].ToString());
											DataSet dataSet4 = DbHelperSQL.Query(sqlstring, null);
											if (dataSet4 != null && dataSet4.Tables.Count > 0 && dataSet4.Tables[0].Rows.Count > 0)
											{
												dataSet4.Tables[0].DefaultView.RowFilter = "UserID='" + userId + "'";
												if (dataSet4.Tables[0].DefaultView.Count > 0)
												{
													string text2 = dataSet4.Tables[0].DefaultView.ToTable().Rows[0]["ran"].ToString();
													int num3 = int.Parse(text2);
													dictionary2[dataRow5["SubjectName"].ToString()] = string.Concat(new object[]
													{
														dictionary2[dataRow5["SubjectName"].ToString()],
														"{y:",
														num - num3,
														",num:",
														num,
														"},"
													});
													dataRow4[dataRow5["SubjectName"].ToString() + "班排"] = text2;
												}
											}
											sqlstring2 = string.Format(format2, dataRow3["ID"].ToString(), gradeId, dataRow5["SubjectCode"].ToString());
											DataSet dataSet5 = DbHelperSQL.Query(sqlstring2, null);
											if (dataSet5 != null && dataSet5.Tables.Count > 0 && dataSet5.Tables[0].Rows.Count > 0)
											{
												dataSet5.Tables[0].DefaultView.RowFilter = "UserID='" + userId + "'";
												if (dataSet5.Tables[0].DefaultView.Count > 0)
												{
													string text3 = dataSet5.Tables[0].DefaultView.ToTable().Rows[0]["ran"].ToString();
													int num3 = int.Parse(text3);
													dictionary3[dataRow5["SubjectName"].ToString()] = string.Concat(new object[]
													{
														dictionary3[dataRow5["SubjectName"].ToString()],
														"{y:",
														(num2 - num3).ToString(),
														",num:",
														num2,
														"},"
													});
													dataRow4[dataRow5["SubjectName"].ToString() + "年排"] = text3;
												}
											}
										}
									}
									sqlstring = string.Format(format3, classId, dataRow3["ID"]);
									DataSet dataSet6 = DbHelperSQL.Query(sqlstring, null);
									if (dataSet6 != null && dataSet6.Tables.Count > 0 && dataSet6.Tables[0].Rows.Count > 0)
									{
										dataSet6.Tables[0].DefaultView.RowFilter = "UserID='" + userId + "'";
										if (dataSet6.Tables[0].DefaultView.Count > 0)
										{
											dataRow4["总分"] = dataSet6.Tables[0].DefaultView.ToTable().Rows[0]["total"].ToString();
											dataRow4["班级排名"] = dataSet6.Tables[0].DefaultView.ToTable().Rows[0]["ran"].ToString();
											int num3 = int.Parse(dataRow4["班级排名"].ToString());
											dictionary4["总分班级排名"] = string.Concat(new object[]
											{
												dictionary4["总分班级排名"],
												"{y:",
												(num - num3).ToString(),
												",num:",
												num,
												"},"
											});
										}
									}
									sqlstring2 = string.Format(format4, gradeId, dataRow3["ID"].ToString());
									DataSet dataSet7 = DbHelperSQL.Query(sqlstring2, null);
									if (dataSet7 != null && dataSet7.Tables.Count > 0 && dataSet7.Tables[0].Rows.Count > 0)
									{
										dataSet7.Tables[0].DefaultView.RowFilter = "UserID='" + userId + "'";
										if (dataSet7.Tables[0].DefaultView.Count > 0)
										{
											dataRow4["年级排名"] = dataSet7.Tables[0].DefaultView.ToTable().Rows[0]["ran"].ToString();
											int num3 = int.Parse(dataRow4["年级排名"].ToString());
											dictionary4["总分年级排名"] = string.Concat(new object[]
											{
												dictionary4["总分年级排名"],
												"{y:",
												(num2 - num3).ToString(),
												",num:",
												num2,
												"},"
											});
										}
									}
									dataTable.Rows.Add(dataRow4);
								}
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
							dictionary["SubjectClassRank"].Append("[");
							if (dictionary2.Count > 0)
							{
								for (int j = 0; j < dictionary2.Count; j++)
								{
									int num4 = dictionary2.ElementAt(j).Value.LastIndexOf(",");
									int num5 = dictionary2.ElementAt(j).Value.LastIndexOf("[");
									if (num4 >= num5)
									{
										dictionary["SubjectClassRank"].Append(dictionary2.ElementAt(j).Value.Substring(0, dictionary2.ElementAt(j).Value.LastIndexOf(",")) + "]},");
									}
								}
								dictionary["SubjectClassRank"].Remove(dictionary["SubjectClassRank"].Length - 1, 1);
							}
							dictionary["SubjectGradeRank"].Append("[");
							if (dictionary3.Count > 0)
							{
								for (int j = 0; j < dictionary3.Count; j++)
								{
									int num4 = dictionary3.ElementAt(j).Value.LastIndexOf(",");
									int num5 = dictionary3.ElementAt(j).Value.LastIndexOf("[");
									if (num4 >= num5)
									{
										dictionary["SubjectGradeRank"].Append(dictionary3.ElementAt(j).Value.Substring(0, dictionary3.ElementAt(j).Value.LastIndexOf(",")) + "]},");
									}
								}
								dictionary["SubjectGradeRank"].Remove(dictionary["SubjectGradeRank"].Length - 1, 1);
							}
							dictionary["dicTotalRank"].Append("[");
							if (dictionary4.Count > 0)
							{
								for (int j = 0; j < dictionary4.Count; j++)
								{
									int num4 = dictionary4.ElementAt(j).Value.LastIndexOf(",");
									int num5 = dictionary4.ElementAt(j).Value.LastIndexOf("[");
									if (num4 >= num5)
									{
										dictionary["dicTotalRank"].Append(dictionary4.ElementAt(j).Value.Substring(0, dictionary4.ElementAt(j).Value.LastIndexOf(",")) + "]},");
									}
								}
								dictionary["dicTotalRank"].Remove(dictionary["dicTotalRank"].Length - 1, 1);
							}
							stringBuilder.Append("]");
							dictionary["SubjectClassRank"].Append("]");
							dictionary["SubjectGradeRank"].Append("]");
							dictionary["dicTotalRank"].Append("]");
						}
					}
					DataSet dataSet8 = new DataSet();
					splineData = dictionary;
					dataSet8.Tables.Add(dataTable);
					result = dataSet8;
				}
				else
				{
					splineData = null;
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0003F2EC File Offset: 0x0003D4EC
		public DataSet GetTotleAvg(Guid TestId, List<Guid> lstClass = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("");
			string text = "";
			if (lstClass != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (Guid guid in lstClass)
				{
					stringBuilder2.Append("''" + guid.ToString() + "'',");
				}
				if (stringBuilder2.Length > 0)
				{
					text = " AND ClassID in(" + stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1) + ")";
				}
				else
				{
					text = " AND 1=2";
				}
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				"SELECT a.ClassId,d.HeadTeacherName,d.ClassName,d.OrderId,c.DictText ClassPro,ClassPropertyCode,\r\n                   CONVERT(DECIMAL(18, 2), AVG(Total)) TotalAvg,\r\n                   count(UserID) StuNum\r\n            FROM   (\r\n                       SELECT a.ClassID,\r\n                              UserID,\r\n                              SUM(ScoreTotal) Total\r\n                       FROM   (\r\n                                  SELECT id,\r\n                                         ClassID\r\n                                  FROM   JC_Tests\r\n                                  WHERE  ID = '",
				TestId,
				"'",
				text,
				" \r\n                              )a\r\n                              INNER JOIN JC_TestScores b\r\n                                   ON  a.ID = b.TestID\r\n                                   AND a.ClassID = b.ClassID\r\n                       GROUP BY\r\n                              a.ClassID,\r\n                              b.UserID\r\n                   ) a LEFT JOIN JC_ClassInfos d on a.ClassID=d.ID LEFT JOIN Site_Dictionary c ON d.ClassPropertyCode=c.DictValue AND c.DictTypeId=48\r\n            GROUP BY\r\n                   a.ClassID ,d.HeadTeacherName,d.ClassName,d.ClassPropertyCode,d.OrderId,c.DictText ORDER BY d.ClassPropertyCode,d.OrderId,d.ClassName"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0003F424 File Offset: 0x0003D624
		public DataSet GetSLB(Guid gradeId, string testId, List<Guid> classIds = null)
		{
			DataSet dataSet = new DataSet();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = gradeId;
			array[1].Value = testId;
			string text = string.Empty;
			if (classIds != null && classIds.Count > 0)
			{
				foreach (Guid guid in classIds)
				{
					text = string.Concat(new object[]
					{
						text,
						"''",
						guid,
						"'',"
					});
				}
				text = text.Substring(0, text.Length - 1);
			}
			string sqlstring = "if object_id(N'#temp',N'U') is not null\r\n            drop table #temp\r\n            declare @sql nvarchar(4000)\r\n            declare @GradeCode nvarchar(18)\r\n            declare @columnId int\r\n            select @GradeCode=GradeCode,@columnId=SchoolColumnId from JC_GradeInfos where ID=@GradeId\r\n            set @sql=''\r\n            select @sql=@sql+','+''+b.DictValue+'' from JC_GradeSubjectConfig a \r\n            inner join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue \r\n            where a.GradeCode=@GradeCode and a.ColumnId=@columnId\r\n            set @sql=stuff(@sql,1,1,'')\r\n            begin\r\n            set @sql='\r\n            select TestName,b.TestID,b.SubjectCode,c.DictText SubjectName,a.ClassID,d.ClassName,\r\n            SUM(b.ScoreTotal) ScoreTotal,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(ExcellentRate/100)) then 1 else 0 end)优秀,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(QualifiedRate/100)) then 1 else 0 end)及格,\r\n            SUM(case when b.ScoreTotal<(MaxScore*(QualifiedRate/100)) then 1 else 0 end)不及格,\r\n            COUNT(0)总人数\r\n            into #temp from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID and a.ClassID=b.ClassID \r\n            inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode\r\n            inner join JC_ClassInfos d on a.ClassID=d.ID\r\n            inner join JC_TestSubject on JC_TestSubject.TestID=b.TestID and b.ClassID = JC_TestSubject.ClassID and b.SubjectCode = JC_TestSubject.SubjectCode\r\n            where a.ID like ''%'+@TestId+'%'' and b.ScoreType=1 and a.GradeID=@GradeId and c.DictValue in ('+@sql+') " + ((!string.IsNullOrEmpty(text)) ? (" and a.ClassID in (" + text + ")") : "") + "\r\n            group by b.SubjectCode,DictText,b.TestID,TestName,d.ClassName,a.ClassID order by 优秀 desc,及格 desc\r\n            SELECT TestName,TestID,a.ClassID,ClassName,SubjectName,b.TName,a.SubjectCode,\r\n            CAST(CONVERT(decimal(10,2),100*CAST([优秀] as float)/CAST(总人数 as float)) AS NVARCHAR) [优秀],\r\n            CAST(CONVERT(decimal(10,2),100*CAST([及格] as float)/CAST(总人数 as float)) AS NVARCHAR) [及格],\r\n            CAST(CONVERT(decimal(10,2),100*CAST([不及格] as float)/CAST(总人数 as float)) AS NVARCHAR) [不及格],\r\n            CAST(CONVERT(decimal(10,2),CAST(ScoreTotal as float)/CAST(总人数 as float)) AS NVARCHAR) [平均分],\r\n            [总人数] from #temp a LEFT JOIN dbo.JC_Subjects b ON a.SubjectCode=b.SubjectCode AND a.ClassID=b.ClassID \r\n            order by ClassID DESC\r\n            drop table #temp'\r\n            --print @sql\r\n            exec sp_executesql @sql,N'@GradeId uniqueidentifier',@GradeId\r\n            end";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0003F568 File Offset: 0x0003D768
		public DataSet GetTotleSLB(string testId, string SubjectCode, List<Guid> lstClass)
		{
			DataSet dataSet = new DataSet();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 16),
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = SubjectCode;
			array[1].Value = testId;
			string text = string.Empty;
			if (lstClass != null && lstClass.Count > 0)
			{
				foreach (Guid guid in lstClass)
				{
					text = string.Concat(new object[]
					{
						text,
						"''",
						guid,
						"'',"
					});
				}
				text = text.Substring(0, text.Length - 1);
			}
			string sqlstring = "if object_id(N'#temp',N'U') is not null\r\n            drop table #temp\r\n            declare @sql nvarchar(max)\r\n            begin\r\n            set @sql='\r\n            select TestName,b.TestID,b.SubjectCode,\r\n            SUM(b.ScoreTotal) ScoreTotal,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(ExcellentRate/100)) then 1 else 0 end)优秀,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(QualifiedRate/100)) then 1 else 0 end)及格,\r\n            SUM(case when b.ScoreTotal<(MaxScore*(QualifiedRate/100)) then 1 else 0 end)不及格,\r\n            COUNT(0)总人数\r\n            into #temp from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID  AND a.ClassID=b.ClassID\r\n            inner join JC_TestSubject on JC_TestSubject.TestID=b.TestID and b.ClassID = JC_TestSubject.ClassID and b.SubjectCode = JC_TestSubject.SubjectCode\r\n            where a.ID like ''%'+@TestId+'%'' and b.ScoreType=1 " + ((!string.IsNullOrEmpty(text)) ? (" and a.ClassID in (" + text + ")") : "") + " and b.SubjectCode='+@SubjectCode+'\r\n            group by b.SubjectCode,a.TestName,b.TestID order by 优秀 desc,及格 desc\r\n            SELECT TestName,TestID,a.SubjectCode,\r\n            CAST(CONVERT(decimal(10,2),100*CAST([优秀] as float)/CAST(总人数 as float)) AS NVARCHAR) [优秀],\r\n            CAST(CONVERT(decimal(10,2),100*CAST([及格] as float)/CAST(总人数 as float)) AS NVARCHAR) [及格],\r\n            CAST(CONVERT(decimal(10,2),100*CAST([不及格] as float)/CAST(总人数 as float)) AS NVARCHAR) [不及格],\r\n            CAST(CONVERT(decimal(10,2),CAST(ScoreTotal as float)/CAST(总人数 as float)) AS NVARCHAR) [平均分],\r\n            [总人数] from #temp a \r\n            drop table #temp'\r\n            --print @sql\r\n            exec sp_executesql @sql\r\n            end";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0003F6A8 File Offset: 0x0003D8A8
		public DataSet GetStageStat(Guid testId, string classId, int startScore, int endScore, int stage)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Begin", SqlDbType.Int, 8),
				new SqlParameter("@End", SqlDbType.Int, 8),
				new SqlParameter("@Stage", SqlDbType.Int, 8),
				new SqlParameter("@ClassId", SqlDbType.NVarChar, 32)
			};
			array[0].Value = testId;
			array[1].Value = startScore;
			array[2].Value = endScore;
			array[3].Value = stage;
			array[4].Value = classId;
			return DbHelperSQL.RunProcedure("UP_JC_TestScore_StageStat", array, "ds", null);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0003F76C File Offset: 0x0003D96C
		public DataSet GetScoreRank(string classId, string gradeId, string testsId, string subjectcode)
		{
			DataSet dataSet = new DataSet();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" if object_id(N'#tempRank',N'U') is not null drop table #tempRank");
			stringBuilder.Append(" select SUM(ScoreTotal)total,TestID,UserID into #tempRank from JC_TestScores");
			stringBuilder.Append(" inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and JC_TestScores.ClassID=JC_Tests.ClassID");
			stringBuilder.Append(" where ScoreType=1 and charindex(','+JC_TestScores.SubjectCode+',',','+JC_Tests.TestSubjectCode+',')>0");
			if (!string.IsNullOrEmpty(testsId))
			{
				stringBuilder.Append(" and JC_Tests.ID='" + testsId + "'");
			}
			if (!string.IsNullOrEmpty(classId))
			{
				stringBuilder.Append(" and JC_Tests.ClassID='" + classId + "'");
			}
			if (!string.IsNullOrEmpty(subjectcode))
			{
				stringBuilder.Append(" and JC_TestScores.SubjectCode='" + subjectcode + "'");
			}
			else
			{
				stringBuilder.Append(" and JC_TestScores.SubjectCode not in (select dictValue from Site_Dictionary where DictTypeId=28 and DictText in ('文综','理综'))");
			}
			if (!string.IsNullOrEmpty(gradeId))
			{
				stringBuilder.Append(" and JC_Tests.GradeID='" + gradeId + "'");
			}
			stringBuilder.Append(" group by UserID,TestID,StudentCode order by total desc,StudentCode");
			stringBuilder.Append("  select distinct total from #tempRank order by total desc");
			stringBuilder.Append(" drop table #tempRank");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0003F88C File Offset: 0x0003DA8C
		public DataSet GetNumAvg(string testId, string gradeId, string classId)
		{
			DataSet dataSet = new DataSet();
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(testId))
			{
				stringBuilder.Append(" and JC_Tests.ID='" + testId + "'");
			}
			if (!string.IsNullOrEmpty(classId))
			{
				stringBuilder.Append(" and JC_Tests.ClassID='" + classId + "'");
			}
			if (!string.IsNullOrEmpty(gradeId))
			{
				stringBuilder.Append(" and JC_Tests.GradeID='" + gradeId + "'");
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempNumAvg1',N'U') is not null drop table #tempNumAvg1 ");
			stringBuilder2.Append(" select TestName,ClassName,SubjectCode,");
			stringBuilder2.Append("COUNT(distinct JC_TestScores.UserID)Population,");
			stringBuilder2.Append("cast(cast(SUM(ScoreTotal)as float) / COUNT(distinct JC_TestScores.UserID) as numeric(12,2)) ClassAvg,");
			stringBuilder2.Append("SUM(ScoreTotal)total,JC_TestScores.ClassID ");
			stringBuilder2.Append(" into #tempNumAvg1 FROM JC_TestScores ");
			stringBuilder2.Append(" inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and JC_TestScores.ClassID=JC_Tests.ClassID ");
			stringBuilder2.Append(" inner join JC_ClassInfos on JC_ClassInfos.ID = JC_Tests.ClassID ");
			stringBuilder2.Append(" where ScoreType=1 " + stringBuilder.ToString());
			stringBuilder2.Append(" group by JC_TestScores.ClassID,TestName,ClassName,SubjectCode ");
			stringBuilder2.Append(" insert #tempNumAvg1 select TestName,ClassName,''SubjectCode,COUNT(distinct JC_TestScores.UserID)Population,");
			stringBuilder2.Append("cast(cast(SUM(ScoreTotal)as float) / COUNT(distinct JC_TestScores.UserID) as numeric(12,2)) ClassAvg,");
			stringBuilder2.Append("SUM(ScoreTotal)total,JC_TestScores.ClassID ");
			stringBuilder2.Append("  from JC_TestScores ");
			stringBuilder2.Append(" inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID and JC_TestScores.ClassID=JC_Tests.ClassID ");
			stringBuilder2.Append(" inner join JC_ClassInfos on JC_ClassInfos.ID=JC_Tests.ClassID ");
			stringBuilder2.Append(" where ScoreType=1 " + stringBuilder.ToString());
			stringBuilder2.Append(" group by JC_TestScores.ClassID,TestName,ClassName ");
			stringBuilder2.Append(" select * from #tempNumAvg1 drop table #tempNumAvg1");
			return DbHelperSQL.Query(stringBuilder2.ToString(), null);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0003FA28 File Offset: 0x0003DC28
		public DataSet GetTestsBySubject(string classId, string gradeId, string testId)
		{
			DataSet dataSet = new DataSet();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictValue,DictText from Site_Dictionary");
			stringBuilder.Append(" inner join JC_TestSubject on Site_Dictionary.DictValue=SubjectCode ");
			stringBuilder.Append(" inner join JC_Tests on JC_Tests.ID=JC_TestSubject.TestID and JC_TestSubject.ClassID=JC_Tests.ClassID ");
			stringBuilder.Append(" where Site_Dictionary.DictTypeId=28 ");
			if (!string.IsNullOrEmpty(testId))
			{
				stringBuilder.Append(" and TestID='" + testId + "'");
			}
			if (!string.IsNullOrEmpty(gradeId))
			{
				stringBuilder.Append(" and GradeID='" + gradeId + "'");
			}
			if (!string.IsNullOrEmpty(classId))
			{
				stringBuilder.Append(" and JC_Tests.ClassID='" + classId + "'");
			}
			stringBuilder.Append(" GROUP BY Site_Dictionary.DictText,DictValue,DictTextOrder ORDER BY DictTextOrder ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0003FAFC File Offset: 0x0003DCFC
		public DataSet GetScoresSort(Guid gradeId, string classId, string testId, string classProp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DECLARE @sql NVARCHAR(4000) SET @sql=''");
			stringBuilder.AppendLine("SELECT @sql+=','+'['+DictText+']'FROM JC_TestSubject ");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND SubjectCode=DictValue ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"WHERE TestID='",
				testId,
				"'AND ClassID LIKE'%",
				classId,
				"%'"
			}));
			stringBuilder.AppendLine("AND(SELECT COUNT(0)FROM JC_ClassInfos WHERE ClassPropertyCode='" + classProp + "'AND JC_ClassInfos.ID=ClassID)>0 ");
			stringBuilder.AppendLine("GROUP BY DictText,DictValue,DictTextOrder ORDER BY DictValue ");
			stringBuilder.AppendLine("SET @sql=stuff(@sql,1,1,'') SELECT @sql");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			DataSet result;
			if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("DECLARE @ClassPropertyCode NVARCHAR(20),@TestID UNIQUEIDENTIFIER,@ClassID NVARCHAR(1998)");
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"SET @TestID='",
					testId,
					"' SET @ClassPropertyCode='",
					classProp,
					"' SET @ClassID='",
					classId,
					"'"
				}));
				string text = "#tempTestScores" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("SELECT * INTO " + text + " FROM(");
				stringBuilder.Append("SELECT DictText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END)Score,");
				stringBuilder.AppendLine("UserID StudentId,TestID,a.ClassID,ClassName,StudentName FROM JC_TestScores a ");
				stringBuilder.AppendLine("INNER JOIN dbo.Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode ");
				stringBuilder.AppendLine("INNER JOIN dbo.JC_ClassInfos ON dbo.JC_ClassInfos.ID=ClassID AND ClassPropertyCode=@ClassPropertyCode ");
				stringBuilder.AppendLine("INNER JOIN dbo.JC_StudentInfos ON dbo.JC_StudentInfos.ID=UserID ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND a.ClassID LIKE'%'+@ClassID+'%'");
				stringBuilder.AppendLine(")a PIVOT(MAX(Score)FOR DictText IN(" + dataTable.Rows[0][0] + "))b ");
				string text2 = "#tempClassRank" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("CREATE TABLE " + text2 + "(TestID UNIQUEIDENTIFIER,UserID UNIQUEIDENTIFIER,班排 INT)");
				stringBuilder.AppendLine("IF(@ClassID='')");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("SELECT @ClassID+=','+CAST(ClassID AS nvarchar(50)) FROM JC_Tests");
				stringBuilder.AppendLine("WHERE ID=@TestID AND(SELECT COUNT(0)FROM dbo.JC_ClassInfos WHERE ClassPropertyCode=@ClassPropertyCode AND JC_ClassInfos.ID=ClassID)>0 ");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,1,'')");
				stringBuilder.AppendLine("WHILE(charindex(',',@ClassID)<>0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ClassID=substring(@ClassID,1,charindex(',',@ClassID)-1)GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,charindex(',',@ClassID),'')");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("IF(charindex(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ClassID=@ClassID GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID IS NULL)BEGIN SET @ClassID='00000000-0000-0000-0000-000000000000'END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID!=''AND CHARINDEX(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT TestID,UserID,(RANK()over(order by SUM(ScoreTotal)DESC))班排 FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ClassID=@ClassID GROUP BY TestID,UserID ");
				stringBuilder.AppendLine("END ");
				string text3 = "#tempGradeRank" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("SELECT TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)DESC))年排 INTO " + text3 + " FROM JC_TestScores ");
				stringBuilder.AppendLine("INNER JOIN dbo.Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND(SELECT COUNT(0)FROM dbo.JC_ClassInfos WHERE ClassPropertyCode=@ClassPropertyCode AND JC_ClassInfos.ID=ClassID)>0 ");
				stringBuilder.AppendLine("GROUP BY TestID,UserID ");
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"SELECT ClassName 班级,StudentName 学生姓名,",
					dataTable.Rows[0][0],
					",总分,''档次,班排,年排 FROM ",
					text
				}));
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"INNER JOIN ",
					text3,
					" ON ",
					text,
					".TestID=",
					text3,
					".TestID AND ",
					text3,
					".UserID=StudentId "
				}));
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"INNER JOIN ",
					text2,
					" ON ",
					text,
					".TestID=",
					text2,
					".TestID AND ",
					text2,
					".UserID=StudentId "
				}));
				stringBuilder.AppendLine("ORDER BY 年排,班排 ");
				stringBuilder.AppendFormat("DROP TABLE {0} DROP TABLE {1} DROP TABLE {2}", text2, text3, text);
				result = DbHelperSQL.Query(stringBuilder.ToString(), null);
			}
			else
			{
				result = new DataTable().DataSet;
			}
			return result;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
		public DataSet GetScoresRanklist(string testId, string classId, string classProCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(testId))
			{
				string text = "#tempTableClassRank" + DateTime.Now.ToString("mmssfff");
				string text2 = "#tempTableGradeRank" + DateTime.Now.ToString("mmssfff");
				stringBuilder.AppendLine("DECLARE @ClassID NVARCHAR(1998),@TestID UNIQUEIDENTIFIER ");
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"SET @ClassID='",
					classId,
					"' SET @TestID='",
					testId,
					"'"
				}));
				stringBuilder.AppendLine("CREATE TABLE " + text + "(UserID UNIQUEIDENTIFIER,classrank INT,score FLOAT)");
				stringBuilder.AppendLine("IF(@ClassID='')");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("SELECT @ClassID+=','+CAST(ClassID AS nvarchar(50)) FROM JC_Tests ");
				stringBuilder.AppendLine("WHERE ID=@TestID AND ClassID IN(SELECT ID FROM JC_ClassInfos WHERE JC_ClassInfos.ID=ClassID AND ClassPropertyCode=" + classProCode + ")");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,1,'')");
				stringBuilder.AppendLine("WHILE(charindex(',',@ClassID)<>0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text + " SELECT UserID,(RANK()over(order by SUM(ScoreTotal)DESC))classrank,SUM(ScoreTotal)score FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=substring(@ClassID,1,charindex(',',@ClassID)-1)GROUP BY UserID ");
				stringBuilder.AppendLine("SET @ClassID=stuff(@ClassID,1,charindex(',',@ClassID),'')");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("IF(charindex(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text + " SELECT UserID,(RANK()over(order by SUM(ScoreTotal)DESC))classrank,SUM(ScoreTotal)score FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=@ClassID GROUP BY UserID ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID IS NULL)BEGIN SET @ClassID='00000000-0000-0000-0000-000000000000'END ");
				stringBuilder.AppendLine("ELSE IF(@ClassID != '' AND CHARINDEX(',',@ClassID)=0)");
				stringBuilder.AppendLine("BEGIN ");
				stringBuilder.AppendLine("INSERT INTO " + text + " SELECT UserID,(RANK()over(order by SUM(ScoreTotal)DESC))classrank,SUM(ScoreTotal)score FROM JC_TestScores ");
				stringBuilder.AppendLine("WHERE TestID=@TestID AND ScoreType='1'AND ClassID=@ClassID GROUP BY UserID ");
				stringBuilder.AppendLine("END ");
				stringBuilder.AppendLine("CREATE TABLE " + text2 + "(ClassName NVARCHAR(20),UserID UNIQUEIDENTIFIER,graderank INT)");
				stringBuilder.AppendLine("INSERT INTO " + text2 + " SELECT ClassName,JC_TestScores.UserID,(RANK()over(order by SUM(ScoreTotal)DESC))graderank FROM JC_TestScores ");
				stringBuilder.AppendLine("INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID AND ClassPropertyCode='" + classProCode + "'AND ScoreType='1'AND TestID=@TestID");
				stringBuilder.AppendLine("GROUP BY ClassName,UserID ");
				stringBuilder.AppendLine("SELECT StudentName,ClassName,score,classrank,graderank,a.UserID FROM " + text2 + " a ");
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"INNER JOIN ",
					text,
					" ON ",
					text,
					".UserID =a.UserID "
				}));
				stringBuilder.AppendLine("INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=a.UserID ");
				stringBuilder.AppendLine("ORDER BY graderank,classrank ");
				stringBuilder.AppendFormat("DROP TABLE {0} DROP TABLE {1}", text, text2);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000402C4 File Offset: 0x0003E4C4
		public DataSet GetMyScores(string testId, string userId)
		{
			DataSet result;
			if (!string.IsNullOrEmpty(testId) && !string.IsNullOrEmpty(userId))
			{
				string text = "#tempMyScore" + DateTime.Now.ToString("mmssfff");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("DECLARE @TestID UNIQUEIDENTIFIER,@UserID UNIQUEIDENTIFIER ");
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"SET @TestID='",
					testId,
					"' SET @UserID='",
					userId,
					"'"
				}));
				stringBuilder.AppendLine("SELECT DictText SubjectName,");
				stringBuilder.AppendLine("(CASE WHEN ScoreType='2'THEN Score3 WHEN ScoreType='1'THEN Convert(NVARCHAR,ScoreTotal)END)Score,");
				stringBuilder.AppendLine("(SELECT Rank FROM JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='1')classrank,");
				stringBuilder.AppendLine("(SELECT Rank FROM JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='2')graderank ");
				stringBuilder.AppendLine("INTO " + text + " FROM JC_TestScores a ");
				stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode AND DictText NOT IN('文综','理综')");
				stringBuilder.AppendLine("LEFT JOIN JC_TestSubject ON a.SubjectCode=JC_TestSubject.SubjectCode AND a.TestID=JC_TestSubject.TestID AND a.ClassID=JC_TestSubject.ClassID ");
				stringBuilder.AppendLine("WHERE a.TestID=@TestID and UserID=@UserID ");
				stringBuilder.AppendLine("INSERT INTO " + text + " SELECT '总分'SubjectName,SUM(ScoreTotal)Score,");
				stringBuilder.AppendLine("(SELECT classrank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)classrank FROM JC_TestScores WHERE TestID=a.TestID and ClassID=a.ClassID GROUP BY UserID)class WHERE class.UserID=a.UserID)classrank,");
				stringBuilder.AppendLine("(SELECT graderank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)graderank FROM JC_TestScores INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID AND ClassPropertyCode=(SELECT ClassPropertyCode FROM JC_ClassInfos WHERE ID=a.ClassID)INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')WHERE TestID=a.TestID GROUP BY UserID)grade WHERE grade.UserID=a.UserID)graderank ");
				stringBuilder.AppendLine("FROM JC_TestScores a ");
				stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode AND DictText NOT IN('文综','理综')");
				stringBuilder.AppendLine("WHERE a.TestID=@TestID and a.UserID=@UserID GROUP BY a.TestID,a.ClassID,a.UserID ");
				stringBuilder.AppendFormat("SELECT * FROM {0} DROP TABLE {0}", text);
				result = DbHelperSQL.Query(stringBuilder.ToString(), null);
			}
			else
			{
				result = new DataTable().DataSet;
			}
			return result;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00040440 File Offset: 0x0003E640
		public DataSet GetScoresTotalByTestidList(string testidList, string userid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select SUM(ScoreTotal)Score,TestID  FROM JC_TestScores");
			stringBuilder.AppendLine("INNER JOIN JC_Tests on JC_Tests.ID = TestID and JC_TestScores.ClassID = JC_Tests.ClassID and ScoreType=1 and charindex(','+SubjectCode+',',','+TestSubjectCode+',')>0 ");
			stringBuilder.AppendLine("inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in ('文综','理综')");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"where UserID = '",
				userid,
				"' AND TestID IN (",
				testidList,
				")"
			}));
			stringBuilder.AppendLine("group by TestID");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000404C8 File Offset: 0x0003E6C8
		public DataSet GetStudyWarningTopTestlit(int schoolid, string userid, int top, string testid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(testid))
			{
				top--;
			}
			stringBuilder.AppendLine("if object_id(N'#tempTestTop',N'U') is not null drop table #tempTestTop");
			stringBuilder.AppendLine("SELECT DISTINCT TOP " + top + " TestID,TestName,EndDate,JC_Tests.CreateDate INTO #tempTestTop FROM JC_Tests");
			stringBuilder.AppendLine("INNER JOIN JC_TestScores ON JC_Tests.ID=JC_TestScores.TestID");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"WHERE JC_TestScores.UserID = '",
				userid,
				"'AND JC_Tests.SchoolColumnId=",
				schoolid
			}));
			if (!string.IsNullOrEmpty(testid))
			{
				stringBuilder.AppendFormat(" and testid != '{0}'", testid);
			}
			stringBuilder.AppendLine("ORDER BY JC_Tests.CreateDate DESC");
			if (!string.IsNullOrEmpty(testid))
			{
				stringBuilder.AppendLine("insert #tempTestTop select id TestID,TestName,EndDate,CreateDate FROM JC_Tests where id = '" + testid + "'");
			}
			stringBuilder.AppendLine("SELECT ROW_NUMBER() OVER(ORDER BY EndDate DESC)rowid,TestID,TestName FROM #tempTestTop");
			stringBuilder.AppendLine("DROP TABLE #tempTestTop");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000405C4 File Offset: 0x0003E7C4
		public DataSet GetStudyWarning(string userId, string TestList)
		{
			if (string.IsNullOrEmpty(TestList))
			{
				TestList = "NULL";
			}
			string text = "#tempMyScore" + DateTime.Now.ToString("mmssfff");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DECLARE @UserID UNIQUEIDENTIFIER SET @UserID='" + userId + "'");
			stringBuilder.AppendLine("SELECT a.TestID,DictText SubjectName,");
			stringBuilder.AppendLine("(CASE WHEN ScoreType='2'THEN Score3 WHEN ScoreType='1'THEN Convert(NVARCHAR,ScoreTotal)END)Score,");
			stringBuilder.AppendLine("(SELECT Rank FROM JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='1')classrank,");
			stringBuilder.AppendLine("(SELECT Rank FROM dbo.JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='2')graderank ");
			stringBuilder.AppendLine("INTO " + text + " FROM JC_TestScores a ");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode AND DictText NOT IN('文综','理综')");
			stringBuilder.AppendLine("LEFT JOIN JC_TestSubject ON a.SubjectCode=JC_TestSubject.SubjectCode AND a.TestID=JC_TestSubject.TestID AND a.ClassID=JC_TestSubject.ClassID ");
			stringBuilder.AppendLine("WHERE a.TestID IN(" + TestList + ")AND UserID=@UserID ");
			stringBuilder.AppendLine("INSERT INTO " + text + " SELECT TestID,'总分'SubjectName,SUM(ScoreTotal)Score,");
			stringBuilder.AppendLine("(SELECT classrank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)classrank FROM JC_TestScores WHERE TestID=a.TestID and ClassID=a.ClassID GROUP BY UserID)class WHERE class.UserID=a.UserID)classrank,");
			stringBuilder.AppendLine("(SELECT graderank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)graderank FROM JC_TestScores INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID AND ClassPropertyCode=(SELECT ClassPropertyCode FROM JC_ClassInfos WHERE ID=a.ClassID)INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')WHERE TestID=a.TestID GROUP BY UserID)grade WHERE grade.UserID=a.UserID)graderank ");
			stringBuilder.AppendLine("FROM JC_TestScores a ");
			stringBuilder.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=a.SubjectCode AND DictText NOT IN('文综','理综')");
			stringBuilder.AppendLine("WHERE a.TestID IN(" + TestList + ")AND a.UserID=@UserID GROUP BY a.TestID,a.ClassID,a.UserID ");
			stringBuilder.AppendFormat("SELECT * FROM {0} DROP TABLE {0}", text);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00040714 File Offset: 0x0003E914
		public Dictionary<string, StringBuilder> GetUserRank(string userId, string TestIdList, string subjectName)
		{
			Dictionary<string, StringBuilder> dictionary = new Dictionary<string, StringBuilder>();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			dictionary.Add("SubjectRank", stringBuilder);
			dictionary.Add("Test", stringBuilder2);
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.AppendLine("SELECT DictValue FROM Site_Dictionary WHERE DictTypeId=28 AND DictText = '" + subjectName + "' ORDER BY DictTextOrder ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder3.ToString(), null);
			stringBuilder3.Clear();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				stringBuilder3.AppendLine("select TestID,TestName,");
				stringBuilder3.AppendLine("(SELECT Rank FROM JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='1')classrank,");
				stringBuilder3.AppendLine("(SELECT Rank FROM JC_TestRank WHERE TestId=a.TestID AND UserId=a.UserID AND SubjectCode=a.SubjectCode AND RankStyleCode='2')graderank,");
				stringBuilder3.AppendLine("(SELECT COUNT(0) FROM JC_StudentInfos inner JOIN JC_StudentInfos stu ON stu.ID=a.UserID AND JC_StudentInfos.ClassID=stu.ClassID)classnum,");
				stringBuilder3.AppendLine("(SELECT COUNT(0) FROM JC_StudentInfos inner JOIN JC_StudentInfos stu ON stu.ID=a.UserID AND JC_StudentInfos.GradeID=stu.GradeID)gradenum ");
				stringBuilder3.AppendLine("from JC_TestScores a ");
				stringBuilder3.AppendLine("inner join JC_Tests c on a.TestId=c.ID and a.ClassID=c.ClassID and charindex(','+a.SubjectCode+',',','+c.TestSubjectCode+',')>0 ");
				stringBuilder3.AppendLine(string.Concat(new object[]
				{
					"WHERE TestID in(",
					TestIdList,
					") and UserID='",
					userId,
					"' AND a.SubjectCode = ",
					dataSet.Tables[0].Rows[0]["DictValue"],
					" ORDER BY c.EndDate"
				}));
			}
			else if (subjectName == "总分")
			{
				stringBuilder3.AppendLine("select TestID,TestName,SUM(ScoreTotal)Score,");
				stringBuilder3.AppendLine("(SELECT classrank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)classrank FROM JC_TestScores WHERE TestID=a.TestID and ClassID=a.ClassID GROUP BY UserID)class WHERE class.UserID=a.UserID)classrank,");
				stringBuilder3.AppendLine("(SELECT graderank FROM (SELECT UserID,RANK()over(order by SUM(ScoreTotal)desc)graderank FROM JC_TestScores INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID AND ClassPropertyCode=(SELECT ClassPropertyCode FROM JC_ClassInfos WHERE ID=a.ClassID)INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')WHERE TestID=a.TestID GROUP BY UserID)grade WHERE grade.UserID=a.UserID)graderank,");
				stringBuilder3.AppendLine("(SELECT COUNT(0) FROM JC_StudentInfos inner JOIN JC_StudentInfos stu ON stu.ID=a.UserID AND JC_StudentInfos.ClassID=stu.ClassID)classnum,");
				stringBuilder3.AppendLine("(SELECT COUNT(0) FROM JC_StudentInfos SELECT JC_ClassInfos.ID FROM JC_ClassInfos INNER JOIN JC_ClassInfos stuClass ON stuClass.ID=(SELECT JC_StudentInfos.ClassID FROM JC_StudentInfos WHERE ID=a.UserID)AND JC_ClassInfos.ClassPropertyCode=stuClass.ClassPropertyCode AND JC_ClassInfos.GradeId=stuClass.GradeId)gradenum ");
				stringBuilder3.AppendLine("from JC_TestScores a ");
				stringBuilder3.AppendLine("INNER JOIN JC_Tests on JC_Tests.ID=a.TestID and a.ClassID=JC_Tests.ClassID and ScoreType=1 and charindex(','+SubjectCode+',',','+TestSubjectCode+',')>0 ");
				stringBuilder3.AppendLine("inner join Site_Dictionary on DictTypeId=28 and DictValue = a.SubjectCode and DictText not in ('文综','理综')");
				stringBuilder3.AppendLine(string.Concat(new string[]
				{
					"WHERE TestID in(",
					TestIdList,
					") and UserID='",
					userId,
					"'"
				}));
				stringBuilder3.AppendLine("group by TestName,a.TestID,a.UserID,a.ClassID ORDER BY EndDate");
			}
			DataSet dataSet2 = DbHelperSQL.Query(stringBuilder3.ToString(), null);
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = new StringBuilder();
			stringBuilder2.Append("[");
			foreach (object obj in dataSet2.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder4.Append(string.Concat(new object[]
				{
					"{y:",
					int.Parse(dataRow["classnum"].ToString()) - int.Parse(dataRow["classrank"].ToString()),
					",num:",
					dataRow["classnum"],
					"},"
				}));
				stringBuilder5.Append(string.Concat(new object[]
				{
					"{y:",
					int.Parse(dataRow["gradenum"].ToString()) - int.Parse(dataRow["graderank"].ToString()),
					",num:",
					dataRow["gradenum"],
					"},"
				}));
				stringBuilder2.Append("'" + dataRow["TestName"] + "',");
			}
			if (stringBuilder4.Length > 0)
			{
				stringBuilder4.Remove(stringBuilder4.Length - 1, 1);
			}
			if (stringBuilder5.Length > 0)
			{
				stringBuilder5.Remove(stringBuilder5.Length - 1, 1);
			}
			if (stringBuilder2.ToString().IndexOf(",") > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				"[{name:'班级排名',yAxis:0,data:[",
				stringBuilder4.ToString(),
				"]},{name:'年级排名',yAxis:1,data:[",
				stringBuilder5.ToString(),
				"]}]"
			}));
			stringBuilder2.Append("]");
			dictionary["SubjectRank"] = stringBuilder;
			dictionary["Test"] = stringBuilder2;
			return dictionary;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00040BCC File Offset: 0x0003EDCC
		public int GetScoresRecordCount(string testId, string schoolid, string keyword)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select COUNT(distinct JC_TestScores.UserID) from JC_TestScores ");
			stringBuilder.AppendLine("inner join JC_StudentInfos stu on stu.ID=JC_TestScores.UserID");
			stringBuilder.AppendLine("inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnId");
			stringBuilder.AppendFormat("where TestID ='{0}'", testId);
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and stu.ColumnId={0}", schoolid);
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.AppendFormat("  and(stu.StudentCode like '%{0}%' or stu.StudentName like '%{0}%')", keyword);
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

		// Token: 0x06000399 RID: 921 RVA: 0x00040C6C File Offset: 0x0003EE6C
		public DataSet GetScoresByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and d.ColumnID={0}", schoolid);
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.AppendFormat(" and (a.StudentCode like ''%{0}%'' or d.StudentName like ''%{0}%'')", keyword);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempScores1',N'U') is not null\r\n                drop table #tempScores1\r\n                declare @sql nvarchar(4000)\r\n                set @sql=''\r\n                select @sql= @sql + ','+ '['+DictText+']' + ',' + '[' + SUBSTRING(DictText,1,1)  + '档]' FROM Site_Dictionary \r\n                inner JOIN JC_TestSubject ON DictValue= SubjectCode AND DictTypeId=28 \r\n                inner join JC_Tests on JC_Tests.ID=TestID and TestID like '%'+@TestId+'%' ORDER BY DictTextOrder ");
			stringBuilder2.Append(" set @sql=stuff(@sql,1,1,'')\r\n                set @sql='select * into #tempScores1 from ( select TestName as 考试名称,\r\n                b.DictText as SubjectText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,d.ID as StudentId,d.StudentName as 学生姓名,AreaName 学校,d.StudentCode 学籍号,TestID,a.UserID from \r\n                JC_TestScores a \r\n                inner join Site_Dictionary b on b.DictTypeId=28 and b.DictValue=a.SubjectCode\r\n                inner join JC_Tests c on a.TestId=c.ID and charindex('',''+a.SubjectCode+'','','',''+c.TestSubjectCode+'','')>0\r\n                inner join JC_StudentInfos d on a.UserID=d.ID \r\n                inner join BM_Areas on BM_Areas.ColumnID=d.ColumnID\r\n                where TestID like ''%'+@TestId+'%'' " + stringBuilder.ToString() + ") a ");
			stringBuilder2.Append(string.Concat(new object[]
			{
				"pivot(  \r\n                 max(Score) for SubjectText in ('+@sql+')\r\n                 ) b\r\n               select TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)desc,StudentCode))排名 INTO #TEMPTEST from  JC_Tests\r\n               inner join JC_TestScores on JC_TestScores.TestID = JC_Tests.ID\r\n               and JC_TestScores.ScoreType=1 and charindex('',''+JC_TestScores.SubjectCode+'','','',''+JC_Tests.TestSubjectCode+'','')>0\r\n               AND JC_Tests.ID like ''%'+@TestId+'%'' \r\n               inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in (''文综'',''理综'') \r\n               group by TestID,UserID,StudentCode\r\n\r\n               exec UP_GetListByPage ''#tempScores1 a INNER JOIN #TEMPTEST ON #TEMPTEST.TestID=a.TestID and #TEMPTEST.UserID=a.UserID'',''[考试名称],[学校],[学籍号],a.StudentId,[学生姓名],'+@sql+',总分,''''''''档次,排名'',''学籍号'',",
				PageSize,
				",",
				PageIndex,
				",''''"
			}));
			stringBuilder2.Append(" drop table #tempScores1  drop table #TEMPTEST' exec sp_executesql @sql");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00040D74 File Offset: 0x0003EF74
		public DataSet GetScores(string testId, string schoolid, string keyword)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and d.ColumnID={0}", schoolid);
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.AppendFormat(" and (a.StudentCode like ''%{0}%'' or d.StudentName like ''%{0}%'')", keyword);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempScores1',N'U') is not null\r\n                drop table #tempScores1\r\n                declare @sql nvarchar(4000)\r\n                set @sql=''\r\n                select @sql= @sql + ','+ '['+DictText+']' + ',' + '[' + SUBSTRING(DictText,1,1)  + '档]' FROM Site_Dictionary \r\n                inner JOIN JC_TestSubject ON DictValue= SubjectCode AND DictTypeId=28 \r\n                inner join JC_Tests on JC_Tests.ID=TestID and TestID like '%'+@TestId+'%' ORDER BY DictTextOrder ");
			stringBuilder2.Append(" set @sql=stuff(@sql,1,1,'')\r\n                set @sql='select * into #tempScores1 from ( select TestName as 考试名称,\r\n                b.DictText as SubjectText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,d.ID as StudentId,d.StudentName as 学生姓名,AreaName 学校,d.StudentCode 学籍号,TestID,a.UserID from \r\n                JC_TestScores a \r\n                inner join Site_Dictionary b on b.DictTypeId=28 and b.DictValue=a.SubjectCode\r\n                inner join JC_Tests c on a.TestId=c.ID and charindex('',''+a.SubjectCode+'','','',''+c.TestSubjectCode+'','')>0\r\n                inner join JC_StudentInfos d on a.UserID=d.ID \r\n                inner join BM_Areas on BM_Areas.ColumnID=d.ColumnID\r\n                where TestID like ''%'+@TestId+'%'' " + stringBuilder.ToString() + ") a ");
			stringBuilder2.Append("pivot(  \r\n                 max(Score) for SubjectText in ('+@sql+')\r\n                 ) b\r\n               select TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)desc,StudentCode))排名 INTO #TEMPTEST from JC_Tests\r\n               inner join JC_TestScores on JC_TestScores.TestID = JC_Tests.ID\r\n               and JC_TestScores.ScoreType=1 and charindex('',''+JC_TestScores.SubjectCode+'','','',''+JC_Tests.TestSubjectCode+'','')>0\r\n               AND JC_Tests.ID like ''%'+@TestId+'%'' \r\n               inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in (''文综'',''理综'')\r\n               group by TestID,UserID,StudentCode\r\n               select [考试名称],[学校],[学籍号],a.StudentId,[学生姓名],'+@sql+',[总分],''''[档次],[排名] from #tempScores1 a \r\n               INNER JOIN #TEMPTEST ON #TEMPTEST.TestID=a.TestID and #TEMPTEST.UserID=a.UserID\r\n                 drop table #tempScores1 \r\n                 drop table #TEMPTEST'\r\n                 exec sp_executesql @sql");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00040E34 File Offset: 0x0003F034
		public DataSet GetAvg(string testId, string schoolid)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and stu.ColumnID={0}", schoolid);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempAvg1',N'U') is not null\r\n              drop table #tempAvg1\r\n            declare @sql nvarchar(4000)\r\n            set @sql=''\r\n            select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n            inner JOIN JC_TestScores ON DictValue= SubjectCode AND DictTypeId=28 and ScoreType=1\r\n            inner join JC_Tests on JC_Tests.ID=TestID and TestID like '%'+@TestId+'%' group by DictText,DictTextOrder ORDER BY DictTextOrder ");
			stringBuilder2.Append(" set @sql=stuff(@sql,1,1,'') \r\n            set @sql='select * into #tempAvg1 from (select AVG(ScoreTotal)AvgScore,DictText as SubjectName,TestName as 考试名称,AreaName 学校,(case when 1=1 then Convert(varchar,(COUNT(distinct(b.UserID)))) + ''人'' end)人数,TestID from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID and b.ScoreType=1\r\n            inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode\r\n            inner join JC_StudentInfos stu on b.UserID=stu.ID \r\n            inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnID\r\n            where a.ID like ''%'+@TestId+'%'' " + stringBuilder.ToString());
			stringBuilder2.Append("group by TestName,TestID,SubjectCode,DictText,AreaName) a\r\n            pivot(\r\n             max(AvgScore) for SubjectName in ('+@sql+')\r\n             ) b \r\n            select [考试名称],[学校],'+@sql+',[人数] from #tempAvg1 a\r\n            drop table #tempAvg1'\r\n            exec sp_executesql @sql");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00040ED4 File Offset: 0x0003F0D4
		public DataSet GetYxl(string testId, string schoolid)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and stu.ColumnID={0}", schoolid);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempXyl',N'U') is not null\r\n            drop table #tempXyl\r\n            declare @sql nvarchar(4000)\r\n            set @sql=''\r\n            select @sql=@sql+','+''+SubjectCode+'' from JC_TestSubject \r\n            where TestID like '%'+@TestId+'%'\r\n            set @sql=stuff(@sql,1,1,'')\r\n            set @sql='\r\n            select TestName,b.TestID,b.SubjectCode,c.DictText SubjectName,stu.ColumnID,AreaName 学校,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(ExcellentRate/100)) then 1 else 0 end)优秀,\r\n            SUM(case when b.ScoreTotal>=(MaxScore*(QualifiedRate/100)) and b.ScoreTotal<(MaxScore*(ExcellentRate/100)) then 1 else 0 end)及格,\r\n            SUM(case when b.ScoreTotal<(MaxScore*(QualifiedRate/100)) then 1 else 0 end)不及格,\r\n            COUNT(0)总人数\r\n            into #tempXyl from JC_Tests a \r\n            inner join JC_TestScores b on a.ID=b.TestID \r\n            inner join Site_Dictionary c on c.DictTypeId=28 and c.DictValue=b.SubjectCode\r\n            inner join JC_TestSubject on JC_TestSubject.TestID=b.TestID and b.SubjectCode = JC_TestSubject.SubjectCode\r\n            inner join JC_StudentInfos stu on b.UserID=stu.ID \r\n            inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnID " + stringBuilder.ToString() + " ORDER BY DictTextOrder ");
			stringBuilder2.Append(" where a.ID like ''%'+@TestId+'%'' and b.ScoreType=1 and c.DictValue in ('+@sql+') \r\n            group by b.SubjectCode,DictText,b.TestID,TestName,AreaName,stu.ColumnID ORDER BY 优秀 desc,及格 desc\r\n            select TestName,TestID,ColumnID,[学校],SubjectName,SUM([优秀]) [优秀],SUM([及格]) [及格],SUM([不及格]) [不及格],[总人数] from #tempXyl \r\n            group by ColumnID,[学校],SubjectCode,SubjectName,TestID,TestName,[总人数]\r\n            drop table #tempXyl'\r\n            exec sp_executesql @sql");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00040F70 File Offset: 0x0003F170
		public DataSet GetSchoolNumAvg(string testId, string schoolid)
		{
			DataSet dataSet = new DataSet();
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(testId))
			{
				stringBuilder.Append(" and JC_Tests.ID='" + testId + "'");
			}
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and stu.ColumnID={0}", schoolid);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempNumAvg1',N'U') is not null drop table #tempNumAvg1 ");
			stringBuilder2.Append(" select TestName,AreaName SchoolName,SubjectCode,");
			stringBuilder2.Append("COUNT(distinct JC_TestScores.UserID)Population,");
			stringBuilder2.Append("cast(cast(SUM(ScoreTotal)as float) / COUNT(distinct JC_TestScores.UserID) as numeric(12,2)) SchoolAvg,");
			stringBuilder2.Append("SUM(ScoreTotal)total,stu.ColumnId ");
			stringBuilder2.Append(" into #tempNumAvg1 FROM JC_TestScores ");
			stringBuilder2.Append(" inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID ");
			stringBuilder2.Append(" inner join JC_StudentInfos stu on stu.ID=JC_TestScores.UserID");
			stringBuilder2.Append(" inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnId");
			stringBuilder2.Append(" where ScoreType=1 " + stringBuilder.ToString());
			stringBuilder2.Append(" group by stu.ColumnId,TestName,AreaName,SubjectCode ");
			stringBuilder2.Append(" insert #tempNumAvg1 select TestName,AreaName SchoolName,''SubjectCode,COUNT(distinct JC_TestScores.UserID)Population,");
			stringBuilder2.Append("cast(cast(SUM(ScoreTotal)as float) / COUNT(distinct JC_TestScores.UserID) as numeric(12,2)) SchoolAvg,");
			stringBuilder2.Append("SUM(ScoreTotal)total,stu.ColumnId ");
			stringBuilder2.Append(" from JC_TestScores ");
			stringBuilder2.Append(" inner join JC_Tests on JC_TestScores.TestID=JC_Tests.ID ");
			stringBuilder2.Append(" inner join JC_StudentInfos stu on stu.ID=JC_TestScores.UserID");
			stringBuilder2.Append(" inner join BM_Areas on BM_Areas.ColumnID=stu.ColumnId");
			stringBuilder2.Append(" inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in ('文综','理综')");
			stringBuilder2.Append(" where ScoreType=1 " + stringBuilder.ToString());
			stringBuilder2.Append(" group by stu.ColumnId,TestName,AreaName ");
			stringBuilder2.Append(" select * from #tempNumAvg1 drop table #tempNumAvg1");
			return DbHelperSQL.Query(stringBuilder2.ToString(), null);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00041100 File Offset: 0x0003F300
		public DataSet GetScoresSort(string testId, string schoolid, string keyword)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and d.ColumnID={0}", schoolid);
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.AppendFormat(" and (a.StudentCode like ''%{0}%'' or d.StudentName like ''%{0}%'')", keyword);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempSort1',N'U') is not null\r\n                drop table #tempSort1\r\n                declare @sql nvarchar(4000)\r\n                set @sql=''\r\n                select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n                inner JOIN JC_TestSubject ON DictValue= SubjectCode AND DictTypeId=28 \r\n                inner join JC_Tests on JC_Tests.ID=TestID and TestID like '%'+@TestId+'%' ORDER BY DictTextOrder\r\n                set @sql=stuff(@sql,1,1,'')\r\n                set @sql='select * into #tempSort1 from ( select TestName as 考试名称,\r\n                b.DictText as SubjectText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,\r\n                d.ID as StudentId,d.StudentName as 学生姓名,AreaName 学校,d.StudentCode 学籍号,TestID,a.UserID,c.ClassID from \r\n                JC_TestScores a \r\n                inner join Site_Dictionary b on b.DictTypeId=28 and b.DictValue=a.SubjectCode\r\n                inner join JC_Tests c on a.TestId=c.ID and charindex('',''+a.SubjectCode+'','','',''+c.TestSubjectCode+'','')>0\r\n                inner join JC_StudentInfos d on a.UserID=d.ID\r\n                inner join BM_Areas on BM_Areas.ColumnID=d.ColumnID " + stringBuilder.ToString());
			stringBuilder2.Append(" where TestID like ''%'+@TestId+'%'') a\r\n                pivot(\r\n                 max(Score) for SubjectText in ('+@sql+')\r\n                 ) b\r\n\r\n               select TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)desc,StudentCode))排名 INTO #TEMPTEST from  JC_Tests\r\n               inner join JC_TestScores on TestID = JC_Tests.ID\r\n               and JC_TestScores.ScoreType=1 and charindex('',''+JC_TestScores.SubjectCode+'','','',''+JC_Tests.TestSubjectCode+'','')>0\r\n               AND JC_Tests.ID like ''%'+@TestId+'%'' \r\n               inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in (''文综'',''理综'')\r\n               group by TestID,UserID,StudentCode\r\n               select [考试名称],[学校],[学籍号],[学生姓名],'+@sql+',总分,''''档次,排名 from #tempSort1 a \r\n               INNER JOIN #TEMPTEST ON #TEMPTEST.TestID=a.TestID and #TEMPTEST.UserID=a.UserID order by 排名\r\n                 drop table #tempSort1 \r\n                 drop table #TEMPTEST'\r\n                exec sp_executesql @sql");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000411B0 File Offset: 0x0003F3B0
		public DataSet GetScoresSortByPage(string testId, string schoolid, string keyword, int PageSize, int PageIndex)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.NVarChar, 16)
			};
			array[0].Value = testId;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(schoolid))
			{
				stringBuilder.AppendFormat(" and d.ColumnID={0}", schoolid);
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.AppendFormat(" and (a.StudentCode like ''%{0}%'' or d.StudentName like ''%{0}%'')", keyword);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("if object_id(N'#tempSort1',N'U') is not null\r\n                drop table #tempSort1\r\n                declare @sql nvarchar(4000)\r\n                set @sql=''\r\n                select @sql= @sql + ','+ '['+DictText+']' FROM Site_Dictionary \r\n                inner JOIN JC_TestSubject ON DictValue= SubjectCode AND DictTypeId=28 \r\n                inner join JC_Tests on JC_Tests.ID=TestID and TestID like '%'+@TestId+'%' ORDER BY DictTextOrder\r\n                set @sql=stuff(@sql,1,1,'')\r\n                set @sql='select * into #tempSort1 from ( select TestName as 考试名称,\r\n                b.DictText as SubjectText,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) Score,\r\n                d.ID as StudentId,d.StudentName as 学生姓名,AreaName 学校,d.StudentCode 学籍号,TestID,a.UserID,c.ClassID from \r\n                JC_TestScores a \r\n                inner join Site_Dictionary b on b.DictTypeId=28 and b.DictValue=a.SubjectCode\r\n                inner join JC_Tests c on a.TestId=c.ID and charindex('',''+a.SubjectCode+'','','',''+c.TestSubjectCode+'','')>0\r\n                inner join JC_StudentInfos d on a.UserID=d.ID\r\n                inner join BM_Areas on BM_Areas.ColumnID=d.ColumnID " + stringBuilder.ToString());
			stringBuilder2.Append(string.Concat(new object[]
			{
				" where TestID like ''%'+@TestId+'%'') a\r\n                pivot(\r\n                 max(Score) for SubjectText in ('+@sql+')\r\n                 ) b\r\n\r\n               select TestID,UserID,SUM(ScoreTotal)总分,(RANK()over(order by SUM(ScoreTotal)desc,StudentCode))排名 INTO #TEMPTEST from  JC_Tests\r\n               inner join JC_TestScores on TestID = JC_Tests.ID\r\n               and JC_TestScores.ScoreType=1 and charindex('',''+JC_TestScores.SubjectCode+'','','',''+JC_Tests.TestSubjectCode+'','')>0\r\n               AND JC_Tests.ID like ''%'+@TestId+'%'' \r\n               inner join Site_Dictionary on DictTypeId=28 and DictValue = SubjectCode and DictText not in (''文综'',''理综'')\r\n               group by TestID,UserID,StudentCode\r\n\r\n               exec UP_GetListByPage ''#tempSort1 a INNER JOIN #TEMPTEST ON #TEMPTEST.TestID=a.TestID and #TEMPTEST.UserID=a.UserID'',''[考试名称],[学校],[学籍号],[学生姓名],'+@sql+',总分,''''''''档次,排名'',''排名'',",
				PageSize,
				",",
				PageIndex,
				",''''"
			}));
			stringBuilder2.Append(" drop table #tempSort1  drop table #TEMPTEST' exec sp_executesql @sql ");
			return DbHelperSQL.Query(stringBuilder2.ToString(), array, null);
		}
	}
}
