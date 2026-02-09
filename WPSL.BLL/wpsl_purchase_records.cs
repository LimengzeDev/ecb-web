using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000015 RID: 21
	public class wpsl_purchase_records
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00011144 File Offset: 0x0000F344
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

		// Token: 0x06000121 RID: 289 RVA: 0x000111A4 File Offset: 0x0000F3A4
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

		// Token: 0x06000122 RID: 290 RVA: 0x0001137C File Offset: 0x0000F57C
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

		// Token: 0x06000123 RID: 291 RVA: 0x000115A8 File Offset: 0x0000F7A8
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

		// Token: 0x06000124 RID: 292 RVA: 0x00011610 File Offset: 0x0000F810
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001165C File Offset: 0x0000F85C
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
			new wpsl_purchase_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000116FC File Offset: 0x0000F8FC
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

		// Token: 0x06000127 RID: 295 RVA: 0x00011940 File Offset: 0x0000FB40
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

		// Token: 0x06000128 RID: 296 RVA: 0x0001199C File Offset: 0x0000FB9C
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

		// Token: 0x06000129 RID: 297 RVA: 0x00011A34 File Offset: 0x0000FC34
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase_records ");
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

		// Token: 0x0600012A RID: 298 RVA: 0x00011A90 File Offset: 0x0000FC90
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

		// Token: 0x0600012B RID: 299 RVA: 0x00011B44 File Offset: 0x0000FD44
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
