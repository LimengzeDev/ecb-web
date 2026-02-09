using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008C RID: 140
	public class wpsl_purchase_records
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x00098C64 File Offset: 0x00096E64
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_purchase_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00098CCC File Offset: 0x00096ECC
		public bool Add(wpsl_purchase_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_purchase_records(");
			stringBuilder.Append("Id,PurchaseNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@PurchaseNo,@ColumnId,@ColumnPath,@FlowId,@FlowCode,@StatusCode,@Modifier,@ModifTime,@CheckId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Modifier", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifTime", SqlDbType.DateTime),
				new SqlParameter("@CheckId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.PurchaseNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			if (model.FlowId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.FlowId;
			}
			array[5].Value = model.FlowCode;
			array[6].Value = model.StatusCode;
			array[7].Value = model.Modifier;
			array[8].Value = model.ModifTime;
			array[9].Value = model.CheckId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00098ED8 File Offset: 0x000970D8
		public bool Update(wpsl_purchase_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_purchase_records set ");
			stringBuilder.Append("PurchaseNo=@PurchaseNo,");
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
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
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
			array[0].Value = model.PurchaseNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			if (model.FlowId == Guid.Empty)
			{
				array[3].Value = DBNull.Value;
			}
			else
			{
				array[3].Value = model.FlowId;
			}
			array[4].Value = model.FlowCode;
			array[5].Value = model.StatusCode;
			array[6].Value = model.Modifier;
			array[7].Value = model.ModifTime;
			array[8].Value = model.CheckId;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00099138 File Offset: 0x00097338
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x000991B8 File Offset: 0x000973B8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00099214 File Offset: 0x00097414
		public wpsl_purchase_records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,PurchaseNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId from wpsl_purchase_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			wpsl_purchase_records wpsl_purchase_records = new wpsl_purchase_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_purchase_records result;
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

		// Token: 0x0600091E RID: 2334 RVA: 0x000992CC File Offset: 0x000974CC
		public wpsl_purchase_records DataRowToModel(DataRow row)
		{
			wpsl_purchase_records wpsl_purchase_records = new wpsl_purchase_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_purchase_records.Id = new Guid(row["Id"].ToString());
				}
				if (row["PurchaseNo"] != null)
				{
					wpsl_purchase_records.PurchaseNo = row["PurchaseNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_purchase_records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_purchase_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_purchase_records.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_purchase_records.FlowCode = row["FlowCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					wpsl_purchase_records.StatusCode = row["StatusCode"].ToString();
				}
				if (row["Modifier"] != null && row["Modifier"].ToString() != "")
				{
					wpsl_purchase_records.Modifier = new Guid(row["Modifier"].ToString());
				}
				if (row["ModifTime"] != null && row["ModifTime"].ToString() != "")
				{
					wpsl_purchase_records.ModifTime = new DateTime?(DateTime.Parse(row["ModifTime"].ToString()));
				}
				if (row["CheckId"] != null && row["CheckId"].ToString() != "")
				{
					wpsl_purchase_records.CheckId = new Guid(row["CheckId"].ToString());
				}
			}
			return wpsl_purchase_records;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00099584 File Offset: 0x00097784
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,PurchaseNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId ");
			stringBuilder.Append(" FROM wpsl_purchase_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x000995EC File Offset: 0x000977EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,PurchaseNo,ColumnId,ColumnPath,FlowId,FlowCode,StatusCode,Modifier,ModifTime,CheckId ");
			stringBuilder.Append(" FROM wpsl_purchase_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00099698 File Offset: 0x00097898
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase_records ");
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

		// Token: 0x06000922 RID: 2338 RVA: 0x0009970C File Offset: 0x0009790C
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_purchase_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x000997D0 File Offset: 0x000979D0
		public DataSet GetRecordinfo(string PurchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from wpsl_purchase_records ");
			stringBuilder.Append("  where PurchaseNo= '" + PurchaseNo + "'");
			stringBuilder.Append(" order by ModifTime ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
