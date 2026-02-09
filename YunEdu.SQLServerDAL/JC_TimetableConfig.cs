using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000040 RID: 64
	public class JC_TimetableConfig : IJC_TimetableConfig
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x000412B0 File Offset: 0x0003F4B0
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

		// Token: 0x060003A2 RID: 930 RVA: 0x00041318 File Offset: 0x0003F518
		public bool Add(JC_TimetableConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_TimetableConfig(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,GradeId,TermID,Weekday,Number,StartTime,EndTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@GradeId,@TermID,@Weekday,@Number,@StartTime,@EndTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.TermID;
			array[5].Value = model.Weekday;
			array[6].Value = model.Number;
			array[7].Value = model.StartTime;
			array[8].Value = model.EndTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000414D0 File Offset: 0x0003F6D0
		public bool Update(JC_TimetableConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_TimetableConfig set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.TermID;
			array[4].Value = model.Weekday;
			array[5].Value = model.Number;
			array[6].Value = model.StartTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000416D0 File Offset: 0x0003F8D0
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

		// Token: 0x060003A5 RID: 933 RVA: 0x00041750 File Offset: 0x0003F950
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TimetableConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000417AC File Offset: 0x0003F9AC
		public JC_TimetableConfig GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,GradeId,TermID,Weekday,Number,StartTime,EndTime from JC_TimetableConfig ");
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

		// Token: 0x060003A7 RID: 935 RVA: 0x00041864 File Offset: 0x0003FA64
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
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_TimetableConfig.GradeId = new Guid(row["GradeId"].ToString());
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
			}
			return jc_TimetableConfig;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00041B10 File Offset: 0x0003FD10
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeId,TermID,Weekday,Number,StartTime,EndTime ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00041B78 File Offset: 0x0003FD78
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeId,TermID,Weekday,Number,StartTime,EndTime ");
			stringBuilder.Append(" FROM JC_TimetableConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00041C24 File Offset: 0x0003FE24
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

		// Token: 0x060003AB RID: 939 RVA: 0x00041C98 File Offset: 0x0003FE98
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

		// Token: 0x060003AC RID: 940 RVA: 0x00041D5C File Offset: 0x0003FF5C
		public DataTable GetGradeAttendceTime(Guid GradeId, int Week)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select min(StartTime)     StartTime,\r\n                   max(endtime)       Endtime,\r\n                   LessonType\r\n            from   (\r\n                       select case LessonType\r\n                                   when 0 then 1\r\n                                   else LessonType\r\n                              end LessonType,\r\n                              StartTime,\r\n                              endtime\r\n                       from   [JC_TimetableConfig]\r\n                       where  GradeId = @GradeId\r\n                              and Weekday = @Week\r\n                   )                  a\r\n            group by\r\n                   LessonType ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Week", SqlDbType.Int)
			};
			array[0].Value = GradeId;
			array[1].Value = Week;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			return dataSet.Tables[0];
		}
	}
}
