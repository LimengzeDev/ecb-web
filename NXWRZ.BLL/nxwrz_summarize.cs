using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000014 RID: 20
	public class nxwrz_summarize
	{
		// Token: 0x06000111 RID: 273 RVA: 0x0001009C File Offset: 0x0000E29C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_summarize");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00010104 File Offset: 0x0000E304
		public bool Add(nxwrz_summarize model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_summarize(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,DutyId,Content,UserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@DutyId,@Content,@UserId,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.DutyId;
			array[4].Value = model.Content;
			array[5].Value = model.UserId;
			array[6].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00010274 File Offset: 0x0000E474
		public bool Update(nxwrz_summarize model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_summarize set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DutyId=@DutyId,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DutyId;
			array[3].Value = model.Content;
			array[4].Value = model.UserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00010414 File Offset: 0x0000E614
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_summarize ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00010494 File Offset: 0x0000E694
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_summarize ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000104F0 File Offset: 0x0000E6F0
		public nxwrz_summarize GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,DutyId,Content,UserId,CreateTime from nxwrz_summarize ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_summarize nxwrz_summarize = new nxwrz_summarize();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_summarize result;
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

		// Token: 0x06000117 RID: 279 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public nxwrz_summarize DataRowToModel(DataRow row)
		{
			nxwrz_summarize nxwrz_summarize = new nxwrz_summarize();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_summarize.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_summarize.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_summarize.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					nxwrz_summarize.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["Content"] != null)
				{
					nxwrz_summarize.Content = row["Content"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_summarize.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_summarize.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return nxwrz_summarize;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000107C0 File Offset: 0x0000E9C0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,DutyId,Content,UserId,CreateTime ");
			stringBuilder.Append(" FROM nxwrz_summarize ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00010828 File Offset: 0x0000EA28
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,DutyId,Content,UserId,CreateTime ");
			stringBuilder.Append(" FROM nxwrz_summarize ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000108D4 File Offset: 0x0000EAD4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_summarize ");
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

		// Token: 0x0600011B RID: 283 RVA: 0x00010948 File Offset: 0x0000EB48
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_summarize T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00010A0C File Offset: 0x0000EC0C
		public bool ExitDutyId(Guid DutyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_summarize");
			stringBuilder.Append(" where DutyId=@DutyId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
