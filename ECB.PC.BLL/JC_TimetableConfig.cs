using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004D RID: 77
	public class JC_TimetableConfig
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x0003B218 File Offset: 0x00039418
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

		// Token: 0x0600041F RID: 1055 RVA: 0x0003B27C File Offset: 0x0003947C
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

		// Token: 0x06000420 RID: 1056 RVA: 0x0003B424 File Offset: 0x00039624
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

		// Token: 0x06000421 RID: 1057 RVA: 0x0003B614 File Offset: 0x00039814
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

		// Token: 0x06000422 RID: 1058 RVA: 0x0003B68C File Offset: 0x0003988C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TimetableConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0003B6E4 File Offset: 0x000398E4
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_TimetableConfig result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0003B794 File Offset: 0x00039994
		public JC_TimetableConfig DataRowToModel(DataRow row)
		{
			JC_TimetableConfig jc_TimetableConfig = new JC_TimetableConfig();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_TimetableConfig.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "";
				if (flag3)
				{
					jc_TimetableConfig.SchoolColumnID = int.Parse(row["SchoolColumnID"].ToString());
				}
				bool flag4 = row["SchoolColumnPath"] != null;
				if (flag4)
				{
					jc_TimetableConfig.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				bool flag5 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag5)
				{
					jc_TimetableConfig.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag6 = row["Weekday"] != null;
				if (flag6)
				{
					jc_TimetableConfig.Weekday = row["Weekday"].ToString();
				}
				bool flag7 = row["Number"] != null && row["Number"].ToString() != "";
				if (flag7)
				{
					jc_TimetableConfig.Number = int.Parse(row["Number"].ToString());
				}
				bool flag8 = row["StartTime"] != null && row["StartTime"].ToString() != "";
				if (flag8)
				{
					jc_TimetableConfig.StartTime = DateTime.Parse(row["StartTime"].ToString());
				}
				bool flag9 = row["EndTime"] != null && row["EndTime"].ToString() != "";
				if (flag9)
				{
					jc_TimetableConfig.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				bool flag10 = row["LessonType"] != null && row["LessonType"].ToString() != "";
				if (flag10)
				{
					jc_TimetableConfig.LessonType = int.Parse(row["LessonType"].ToString());
				}
			}
			return jc_TimetableConfig;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0003BA34 File Offset: 0x00039C34
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0003BA98 File Offset: 0x00039C98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermID,Weekday,Number,StartTime,EndTime,LessonType ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0003BB3C File Offset: 0x00039D3C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TimetableConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0003BBAC File Offset: 0x00039DAC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_TimetableConfig T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0003BC78 File Offset: 0x00039E78
		public DataSet GetLessonType(Guid TermId, int ColumnId, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  LessonType,COUNT(1) Count FROM dbo.JC_TimetableConfig ");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[7];
			array[0] = " WHERE TermID='";
			int num = 1;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[2] = "' AND SchoolColumnID='";
			array[3] = ColumnId.ToString();
			array[4] = "' and  Weekday=(select top 1 Weekday from JC_TimetableConfig where TermID='";
			int num2 = 5;
			guid = TermId;
			array[num2] = guid.ToString();
			array[6] = "'  ORDER BY Number DESC)  GROUP BY LessonType ORDER BY LessonType";
			stringBuilder2.Append(string.Concat(array));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0003BD08 File Offset: 0x00039F08
		public bool DeleteByTermId(Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TimetableConfig ");
			stringBuilder.Append(" where TermID=@TermID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0003BD80 File Offset: 0x00039F80
		public int CopyConfig(Guid TermID, Guid ToTermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" insert JC_TimetableConfig ");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " select NEWID(), SchoolColumnID, SchoolColumnPath, '";
			Guid guid = ToTermId;
			stringBuilder2.Append(str + guid.ToString() + "', Weekday, Number, StartTime, EndTime,LessonType from JC_TimetableConfig");
			StringBuilder stringBuilder3 = stringBuilder;
			string str2 = " where TermID = '";
			guid = TermID;
			stringBuilder3.Append(str2 + guid.ToString() + "' ");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag = single == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}
	}
}
