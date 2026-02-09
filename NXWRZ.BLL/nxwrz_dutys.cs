using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000006 RID: 6
	public class nxwrz_dutys
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00004FE0 File Offset: 0x000031E0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_dutys");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005048 File Offset: 0x00003248
		public bool Add(nxwrz_dutys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_dutys(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@GradeId,@StartTime,@EndTime,@WeekNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@WeekNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.WeekNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000051E0 File Offset: 0x000033E0
		public bool Update(nxwrz_dutys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_dutys set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("WeekNum=@WeekNum");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@WeekNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.GradeId;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.WeekNum;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000053B4 File Offset: 0x000035B4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_dutys ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00005434 File Offset: 0x00003634
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_dutys ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005490 File Offset: 0x00003690
		public nxwrz_dutys GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum from nxwrz_dutys ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_dutys nxwrz_dutys = new nxwrz_dutys();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_dutys result;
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

		// Token: 0x06000044 RID: 68 RVA: 0x00005548 File Offset: 0x00003748
		public nxwrz_dutys DataRowToModel(DataRow row)
		{
			nxwrz_dutys nxwrz_dutys = new nxwrz_dutys();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_dutys.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_dutys.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_dutys.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					nxwrz_dutys.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_dutys.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					nxwrz_dutys.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					nxwrz_dutys.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["WeekNum"] != null && row["WeekNum"].ToString() != "")
				{
					nxwrz_dutys.WeekNum = new int?(int.Parse(row["WeekNum"].ToString()));
				}
			}
			return nxwrz_dutys;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000057E0 File Offset: 0x000039E0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum ");
			stringBuilder.Append(" FROM nxwrz_dutys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005848 File Offset: 0x00003A48
		public DataSet GetdutytimeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select WeekNum ,StartTime,EndTime");
			stringBuilder.Append(" FROM nxwrz_duty ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000058B0 File Offset: 0x00003AB0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum ");
			stringBuilder.Append(" FROM nxwrz_dutys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000595C File Offset: 0x00003B5C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_dutys ");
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

		// Token: 0x06000049 RID: 73 RVA: 0x000059D0 File Offset: 0x00003BD0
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from nxwrz_dutys T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005A94 File Offset: 0x00003C94
		public bool DeleteAll(Guid TermId, int ColumnId)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("delete from nxwrz_duty_users where dutyId in (select id from nxwrz_dutys where TermId='{0}' AND ColumnId='{1}')", TermId, ColumnId),
				string.Format("DELETE FROM nxwrz_records WHERE DutyId IN (select id from nxwrz_dutys where TermId='{0}' AND ColumnId='{1}')", TermId, ColumnId),
				string.Format("DELETE FROM nxwrz_summarize WHERE DutyId IN (select id from nxwrz_dutys where TermId='{0}' AND ColumnId='{1}')", TermId, ColumnId),
				string.Format(" DELETE FROM nxwrz_attendance_config WHERE DutyId in (select id from nxwrz_dutys where TermId='{0}' AND ColumnId='{1}')", TermId, ColumnId),
				string.Format("delete from [nxwrz_months] where TermId='{0}' AND ColumnId='{1}'", TermId, ColumnId),
				string.Format("delete from nxwrz_dutys where TermId='{0}' AND ColumnId='{1}'", TermId, ColumnId)
			}, null);
			return num > 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005B74 File Offset: 0x00003D74
		public DataTable GetWeekSpan(Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT TermId,StartTime,EndTime, WeekNum ");
			stringBuilder.Append(" FROM nxwrz_dutys where TermId='" + TermId + "' order by WeekNum");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005BCC File Offset: 0x00003DCC
		public nxwrz_dutys GetModel(Guid GradeId, DateTime dtTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum from nxwrz_dutys ");
			stringBuilder.Append(" where  GradeId=@GradeId and StartTime<=@dtTime and EndTime>=@dtTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@dtTime", SqlDbType.DateTime)
			};
			array[0].Value = GradeId;
			array[1].Value = dtTime;
			nxwrz_dutys nxwrz_dutys = new nxwrz_dutys();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_dutys result;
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

		// Token: 0x0600004D RID: 77 RVA: 0x00005CA4 File Offset: 0x00003EA4
		public DataSet GetList(int columnId, Guid termId, Guid gradeId)
		{
			string sqlstring = "SELECT * FROM dbo.nxwrz_dutys WHERE ColumnId=@ColumnId AND TermId=@TermId AND GradeId=@GradeId ORDER BY WeekNum";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = termId;
			array[2].Value = gradeId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}
	}
}
