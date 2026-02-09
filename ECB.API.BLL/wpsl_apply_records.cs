using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000081 RID: 129
	public class wpsl_apply_records
	{
		// Token: 0x06000869 RID: 2153 RVA: 0x0008E8B0 File Offset: 0x0008CAB0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_apply_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0008E918 File Offset: 0x0008CB18
		public bool Add(wpsl_apply_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_apply_records(");
			stringBuilder.Append("Id,ApplyNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ApplyNo,@ColumnId,@ColumnPath,@FlowId,@FlowCode,@StatusCode,@Modifier,@ModifTime,@CheckId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Modifier", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifTime", SqlDbType.DateTime),
				new SqlParameter("@CheckId", SqlDbType.UniqueIdentifier, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ApplyNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.FlowId;
			array[5].Value = model.FlowCode;
			array[6].Value = model.StatusCode;
			array[7].Value = model.Modifier;
			array[8].Value = model.ModifTime;
			array[9].Value = model.CheckId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0008EAF4 File Offset: 0x0008CCF4
		public bool Update(wpsl_apply_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_apply_records set ");
			stringBuilder.Append("ApplyNo=@ApplyNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("StatusCode=@StatusCode,");
			stringBuilder.Append("Modifier=@Modifier,");
			stringBuilder.Append("ModifTime=@ModifTime,");
			stringBuilder.Append("CheckId=@CheckId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Modifier", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifTime", SqlDbType.DateTime),
				new SqlParameter("@CheckId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ApplyNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FlowId;
			array[4].Value = model.FlowCode;
			array[5].Value = model.StatusCode;
			array[6].Value = model.Modifier;
			array[7].Value = model.ModifTime;
			array[8].Value = model.CheckId;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0008ED28 File Offset: 0x0008CF28
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0008EDA8 File Offset: 0x0008CFA8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0008EE04 File Offset: 0x0008D004
		public wpsl_apply_records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ApplyNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId from wpsl_apply_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			wpsl_apply_records wpsl_apply_records = new wpsl_apply_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_apply_records result;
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

		// Token: 0x0600086F RID: 2159 RVA: 0x0008EEBC File Offset: 0x0008D0BC
		public wpsl_apply_records DataRowToModel(DataRow row)
		{
			wpsl_apply_records wpsl_apply_records = new wpsl_apply_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_apply_records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ApplyNo"] != null)
				{
					wpsl_apply_records.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_apply_records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_apply_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_apply_records.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_apply_records.FlowCode = row["FlowCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					wpsl_apply_records.StatusCode = row["StatusCode"].ToString();
				}
				if (row["Modifier"] != null && row["Modifier"].ToString() != "")
				{
					wpsl_apply_records.Modifier = new Guid(row["Modifier"].ToString());
				}
				if (row["ModifTime"] != null && row["ModifTime"].ToString() != "")
				{
					wpsl_apply_records.ModifTime = new DateTime?(DateTime.Parse(row["ModifTime"].ToString()));
				}
				if (row["CheckId"] != null && row["CheckId"].ToString() != "")
				{
					wpsl_apply_records.CheckId = new Guid(row["CheckId"].ToString());
				}
			}
			return wpsl_apply_records;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0008F174 File Offset: 0x0008D374
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ApplyNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId ");
			stringBuilder.Append(" FROM wpsl_apply_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0008F1DC File Offset: 0x0008D3DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ApplyNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId ");
			stringBuilder.Append(" FROM wpsl_apply_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0008F288 File Offset: 0x0008D488
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_apply_records ");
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

		// Token: 0x06000873 RID: 2163 RVA: 0x0008F2FC File Offset: 0x0008D4FC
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_apply_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0008F3C0 File Offset: 0x0008D5C0
		public DataSet GetRecordinfo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from wpsl_apply_records ");
			stringBuilder.Append("  where ApplyNo= '" + ApplyNo + "'");
			stringBuilder.Append(" order by ModifTime ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
