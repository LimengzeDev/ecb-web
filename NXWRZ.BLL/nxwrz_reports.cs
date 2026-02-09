using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000011 RID: 17
	public class nxwrz_reports
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x0000DF30 File Offset: 0x0000C130
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_reports");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000DF98 File Offset: 0x0000C198
		public bool Add(nxwrz_reports model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_reports(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,DutyMonthId,BracketId,GradeId,AddTime,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@DutyMonthId,@BracketId,@GradeId,@AddTime,@UserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.DutyMonthId;
			array[4].Value = model.BracketId;
			array[5].Value = model.GradeId;
			array[6].Value = model.AddTime;
			array[7].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000E134 File Offset: 0x0000C334
		public bool Update(nxwrz_reports model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_reports set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DutyMonthId=@DutyMonthId,");
			stringBuilder.Append("BracketId=@BracketId,");
			stringBuilder.Append("AddTime=@AddTime,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("GradeId=@GradeId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DutyMonthId;
			array[3].Value = model.BracketId;
			array[4].Value = model.AddTime;
			array[5].Value = model.UserId;
			array[6].Value = model.GradeId;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000E30C File Offset: 0x0000C50C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_reports ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000E38C File Offset: 0x0000C58C
		public nxwrz_reports GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_reports ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_reports nxwrz_reports = new nxwrz_reports();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_reports result;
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

		// Token: 0x060000EE RID: 238 RVA: 0x0000E444 File Offset: 0x0000C644
		public nxwrz_reports DataRowToModel(DataRow row)
		{
			nxwrz_reports nxwrz_reports = new nxwrz_reports();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_reports.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_reports.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_reports.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DutyMonthId"] != null && row["DutyMonthId"].ToString() != "")
				{
					nxwrz_reports.DutyMonthId = new Guid(row["DutyMonthId"].ToString());
				}
				if (row["BracketId"] != null && row["BracketId"].ToString() != "")
				{
					nxwrz_reports.BracketId = new Guid(row["BracketId"].ToString());
				}
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					nxwrz_reports.AddTime = new DateTime?(DateTime.Parse(row["AddTime"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_reports.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_reports.GradeId = new Guid(row["GradeId"].ToString());
				}
			}
			return nxwrz_reports;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,DutyMonthId,BracketId,AddTime,UserId,GradeId ");
			stringBuilder.Append(" FROM nxwrz_reports ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E738 File Offset: 0x0000C938
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,DutyMonthId,BracketId,AddTime,UserId,GradeId ");
			stringBuilder.Append(" FROM nxwrz_reports ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E7E4 File Offset: 0x0000C9E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_reports ");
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

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E858 File Offset: 0x0000CA58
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_reports T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E91C File Offset: 0x0000CB1C
		public bool Exists(Guid DutyMonthId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_reports");
			stringBuilder.Append(" where DutyMonthId=@DutyMonthId  and GradeId=@GradeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyMonthId;
			array[1].Value = GradeId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
