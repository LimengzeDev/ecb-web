using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200005C RID: 92
	public class JC_TimetableConfig
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x0005DE48 File Offset: 0x0005C048
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_TimetableConfig");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0005DEB0 File Offset: 0x0005C0B0
		public bool Add(JC_TimetableConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_TimetableConfig(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@TermID,@Weekday,@Number,@StartTime,@EndTime,@LessonType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@LessonType", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.Weekday;
			array[5].Value = model.Number;
			array[6].Value = model.StartTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.LessonType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0005E068 File Offset: 0x0005C268
		public bool Update(JC_TimetableConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_TimetableConfig set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("LessonType=@LessonType");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@LessonType", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.TermID;
			array[3].Value = model.Weekday;
			array[4].Value = model.Number;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.LessonType;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0005E268 File Offset: 0x0005C468
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TimetableConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0005E2E8 File Offset: 0x0005C4E8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TimetableConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0005E344 File Offset: 0x0005C544
		public JC_TimetableConfig GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType from JC_TimetableConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TimetableConfig jc_TimetableConfig = new JC_TimetableConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TimetableConfig result;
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

		// Token: 0x0600063B RID: 1595 RVA: 0x0005E3FC File Offset: 0x0005C5FC
		public JC_TimetableConfig DataRowToModel(DataRow row)
		{
			JC_TimetableConfig jc_TimetableConfig = new JC_TimetableConfig();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TimetableConfig.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_TimetableConfig.SchoolColumnID = int.Parse(row["SchoolColumnID"].ToString());
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_TimetableConfig.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_TimetableConfig.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Weekday"] != null)
				{
					jc_TimetableConfig.Weekday = row["Weekday"].ToString();
				}
				if (row["Number"] != null && row["Number"].ToString() != "")
				{
					jc_TimetableConfig.Number = int.Parse(row["Number"].ToString());
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					jc_TimetableConfig.StartTime = DateTime.Parse(row["StartTime"].ToString());
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					jc_TimetableConfig.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				if (row["LessonType"] != null && row["LessonType"].ToString() != "")
				{
					jc_TimetableConfig.LessonType = int.Parse(row["LessonType"].ToString());
				}
			}
			return jc_TimetableConfig;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0005E6A8 File Offset: 0x0005C8A8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0005E710 File Offset: 0x0005C910
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0005E7BC File Offset: 0x0005C9BC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TimetableConfig ");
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

		// Token: 0x0600063F RID: 1599 RVA: 0x0005E830 File Offset: 0x0005CA30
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
			stringBuilder.Append(")AS Row, T.*  from JC_TimetableConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0005E8F4 File Offset: 0x0005CAF4
		public JC_TimetableConfig GetModel(Guid termId, int weekday, int number)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType from JC_TimetableConfig ");
			stringBuilder.Append(" where TermID=@TermID AND Weekday=@Weekday and Number=@Number");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@number", SqlDbType.Int, 4)
			};
			array[0].Value = termId;
			array[1].Value = weekday;
			array[2].Value = number;
			JC_TimetableConfig jc_TimetableConfig = new JC_TimetableConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TimetableConfig result;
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

		// Token: 0x06000641 RID: 1601 RVA: 0x0005E9EC File Offset: 0x0005CBEC
		public int GetRecordCount(Guid termId, int weekDay, int number, int startPoint, string time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TimetableConfig where TermID=@TermID and Weekday=@Weekday and Number=@Number and CAST(DATEADD(MI,@StartPoint,StartTime) as time)<CAST(@time as time) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@time", SqlDbType.NVarChar, 10),
				new SqlParameter("@StartPoint", SqlDbType.Int, 4)
			};
			array[0].Value = termId;
			array[1].Value = weekDay;
			array[2].Value = number;
			array[3].Value = time;
			array[4].Value = -startPoint;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000642 RID: 1602 RVA: 0x0005EAE0 File Offset: 0x0005CCE0
		public DataSet GetTimeConfigList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CAST(Weekday as int) Weekday,Number,StartTime,EndTime from JC_TimetableConfig where SchoolColumnID=" + columnId + " ");
			stringBuilder.Append(" and TermID=(select ID from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1)");
			stringBuilder.Append(" group by Weekday,Number,StartTime,EndTime order by Weekday,Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0005EB48 File Offset: 0x0005CD48
		public DataSet GetTimeConfigList(int weekday, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" select ISNULL( MIN(StartTime),'') as ClassTime from JC_TimetableConfig where Weekday='",
				weekday,
				"' and TermID='",
				TermId,
				"' and (LessonType=0 or LessonType=1) "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" select ISNULL(MAX(EndTime),'') as ClassTime from JC_TimetableConfig where Weekday='",
				weekday,
				"' and TermID='",
				TermId,
				"' and (LessonType=0 or LessonType=1) "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" select ISNULL(MIN(StartTime),'') as ClassTime from JC_TimetableConfig where Weekday='",
				weekday,
				"' and TermID='",
				TermId,
				"' and LessonType=2 "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" select ISNULL(MAX(EndTime),'') as ClassTime from JC_TimetableConfig where Weekday='",
				weekday,
				"' and TermID='",
				TermId,
				"' and LessonType=2 "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
