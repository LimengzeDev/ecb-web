using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000062 RID: 98
	public class nxwrz_dutys
	{
		// Token: 0x06000688 RID: 1672 RVA: 0x00062D78 File Offset: 0x00060F78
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

		// Token: 0x06000689 RID: 1673 RVA: 0x00062DE0 File Offset: 0x00060FE0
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

		// Token: 0x0600068A RID: 1674 RVA: 0x00062F78 File Offset: 0x00061178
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

		// Token: 0x0600068B RID: 1675 RVA: 0x0006314C File Offset: 0x0006134C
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

		// Token: 0x0600068C RID: 1676 RVA: 0x000631CC File Offset: 0x000613CC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_dutys ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00063228 File Offset: 0x00061428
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

		// Token: 0x0600068E RID: 1678 RVA: 0x000632E0 File Offset: 0x000614E0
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

		// Token: 0x0600068F RID: 1679 RVA: 0x00063578 File Offset: 0x00061778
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

		// Token: 0x06000690 RID: 1680 RVA: 0x000635E0 File Offset: 0x000617E0
		public DataSet GetdutytimeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select WeekNum ,StartTime,EndTime");
			stringBuilder.Append(" FROM nxwrz_dutys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  WeekNum");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00063654 File Offset: 0x00061854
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

		// Token: 0x06000692 RID: 1682 RVA: 0x00063700 File Offset: 0x00061900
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

		// Token: 0x06000693 RID: 1683 RVA: 0x00063774 File Offset: 0x00061974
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

		// Token: 0x06000694 RID: 1684 RVA: 0x00063838 File Offset: 0x00061A38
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

		// Token: 0x06000695 RID: 1685 RVA: 0x00063918 File Offset: 0x00061B18
		public DataTable GetWeekSpan(Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT TermId,StartTime,EndTime, WeekNum ");
			stringBuilder.Append(" FROM nxwrz_dutys where TermId='" + TermId + "' order by WeekNum");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00063970 File Offset: 0x00061B70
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

		// Token: 0x06000697 RID: 1687 RVA: 0x00063A48 File Offset: 0x00061C48
		public DataSet Getduty(Guid GradeId, int weekNum, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,GradeId,StartTime,EndTime,WeekNum from nxwrz_dutys ");
			stringBuilder.Append(" where  GradeId=@GradeId and weekNum =@weekNum and TermId=@TermId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@weekNum", SqlDbType.Int, 4)
			};
			array[0].Value = GradeId;
			array[1].Value = termId;
			array[2].Value = weekNum;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00063AEC File Offset: 0x00061CEC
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

		// Token: 0x06000699 RID: 1689 RVA: 0x00063B74 File Offset: 0x00061D74
		public DataSet GetdutysWeek(int columnId, Guid gradeId, string date = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT Id,'第'+CONVERT(varchar(100),WeekNum)+'周' + '['+CONVERT(varchar(100),StartTime,23)+' 至 '+CONVERT(varchar(100),EndTime,23)+']' dutyWeek");
			stringBuilder.Append(" FROM dbo.nxwrz_dutys WHERE ColumnId=" + columnId);
			stringBuilder.Append(string.Concat(new object[]
			{
				"AND TermID=(select ID from JC_TermInfos where SchoolColumnId=",
				columnId,
				" and IsCurrentTerm=1) AND GradeId='",
				gradeId,
				"' AND StartTime<=GETDATE() "
			}));
			if (!string.IsNullOrEmpty(date))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and StartTime<='",
					date,
					"' AND EndTime>='",
					date,
					"'"
				}));
			}
			stringBuilder.Append("ORDER BY WeekNum desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00063C4C File Offset: 0x00061E4C
		public DataSet GetdutysMonth(int columnId, string date = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT Id,CONVERT(varchar(100),StartTime,23)+' 至 '+CONVERT(varchar(100),EndTime,23) dutyMonth");
			stringBuilder.Append(" FROM dbo.nxwrz_months WHERE ColumnId=" + columnId);
			stringBuilder.Append(" AND TermID=(select ID from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1) AND StartTime<=GETDATE()");
			if (!string.IsNullOrEmpty(date))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and StartTime<='",
					date,
					"' AND EndTime>='",
					date,
					"'"
				}));
			}
			stringBuilder.Append(" ORDER BY StartTime desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
