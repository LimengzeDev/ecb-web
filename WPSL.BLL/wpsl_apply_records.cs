using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000004 RID: 4
	public class wpsl_apply_records
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000045E8 File Offset: 0x000027E8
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

		// Token: 0x06000025 RID: 37 RVA: 0x00004648 File Offset: 0x00002848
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

		// Token: 0x06000026 RID: 38 RVA: 0x000047FC File Offset: 0x000029FC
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

		// Token: 0x06000027 RID: 39 RVA: 0x00004A08 File Offset: 0x00002C08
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

		// Token: 0x06000028 RID: 40 RVA: 0x00004A70 File Offset: 0x00002C70
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004ABC File Offset: 0x00002CBC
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
			new wpsl_apply_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004B5C File Offset: 0x00002D5C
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

		// Token: 0x0600002B RID: 43 RVA: 0x00004DA0 File Offset: 0x00002FA0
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

		// Token: 0x0600002C RID: 44 RVA: 0x00004DFC File Offset: 0x00002FFC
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

		// Token: 0x0600002D RID: 45 RVA: 0x00004E94 File Offset: 0x00003094
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_apply_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004EF0 File Offset: 0x000030F0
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

		// Token: 0x0600002F RID: 47 RVA: 0x00004FA4 File Offset: 0x000031A4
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
