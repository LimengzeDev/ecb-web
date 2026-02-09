using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x0200000B RID: 11
	public class nxwrz_months
	{
		// Token: 0x06000095 RID: 149 RVA: 0x00009C9C File Offset: 0x00007E9C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_months");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00009D04 File Offset: 0x00007F04
		public bool Add(nxwrz_months model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_months(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,DutyIds,StartTime,EndTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@DutyIds,@StartTime,@EndTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyIds", SqlDbType.NVarChar, 200),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.DutyIds;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00009E74 File Offset: 0x00008074
		public bool Update(nxwrz_months model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_months set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("DutyIds=@DutyIds,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyIds", SqlDbType.NVarChar, 200),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.DutyIds;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A014 File Offset: 0x00008214
		public bool Delete(Guid Id)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE FROM nxwrz_reports WHERE DutyMonthId ='{0}'", Id),
				string.Format("DELETE FROM nxwrz_left_config WHERE DutyMonthId ='{0}'", Id),
				string.Format("delete from nxwrz_months where Id='{0}'", Id)
			}, null);
			return num > 0;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A08C File Offset: 0x0000828C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_months ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000A0E8 File Offset: 0x000082E8
		public nxwrz_months GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,DutyIds,StartTime,EndTime from nxwrz_months ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_months nxwrz_months = new nxwrz_months();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_months result;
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

		// Token: 0x0600009B RID: 155 RVA: 0x0000A1A0 File Offset: 0x000083A0
		public nxwrz_months GetModel(int ColumnId, DateTime dtTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_months ");
			stringBuilder.Append(" where  ColumnId=@ColumnId and StartTime<=@dtTime and EndTime>=@dtTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@dtTime", SqlDbType.DateTime)
			};
			array[0].Value = ColumnId;
			array[1].Value = dtTime;
			nxwrz_months nxwrz_months = new nxwrz_months();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_months result;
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

		// Token: 0x0600009C RID: 156 RVA: 0x0000A274 File Offset: 0x00008474
		public nxwrz_months DataRowToModel(DataRow row)
		{
			nxwrz_months nxwrz_months = new nxwrz_months();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_months.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_months.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_months.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					nxwrz_months.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["DutyIds"] != null)
				{
					nxwrz_months.DutyIds = row["DutyIds"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					nxwrz_months.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					nxwrz_months.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
			}
			return nxwrz_months;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A490 File Offset: 0x00008690
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,DutyIds,StartTime,EndTime ");
			stringBuilder.Append(" FROM nxwrz_months ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A4F8 File Offset: 0x000086F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,DutyIds,StartTime,EndTime ");
			stringBuilder.Append(" FROM nxwrz_months ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000A5A4 File Offset: 0x000087A4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_months ");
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

		// Token: 0x060000A0 RID: 160 RVA: 0x0000A618 File Offset: 0x00008818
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_months T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
