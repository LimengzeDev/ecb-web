using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000013 RID: 19
	public class wpsl_purchase_detail
	{
		// Token: 0x06000103 RID: 259 RVA: 0x0000FE7C File Offset: 0x0000E07C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_purchase_detail");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		public bool Add(wpsl_purchase_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_purchase_detail(");
			stringBuilder.Append("Id,PurchaseNo,ColumnId,ColumnPath,SerialNo,Num,Price,TotalPrice,EstimatePrice,EstimateTotalPrice)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@PurchaseNo,@ColumnId,@ColumnPath,@SerialNo,@Num,,@Price,@TotalPrice,@EstimatePrice,@EstimateTotalPrice)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@EstimatePrice", SqlDbType.Decimal, 5),
				new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.PurchaseNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SerialNo;
			array[5].Value = model.Num;
			array[6].Value = model.Price;
			array[7].Value = model.TotalPrice;
			array[8].Value = model.EstimatePrice;
			array[9].Value = model.EstimateTotalPrice;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00010094 File Offset: 0x0000E294
		public bool Update(wpsl_purchase_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_purchase_detail set ");
			stringBuilder.Append("PurchaseNo=@PurchaseNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("PurchaseNum=@PurchaseNum,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("EstimatePrice=@EstimatePrice,");
			stringBuilder.Append("EstimateTotalPrice=@EstimateTotalPrice");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@PurchaseNum", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@EstimatePrice", SqlDbType.Decimal, 5),
				new SqlParameter("@EstimateTotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.PurchaseNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SerialNo;
			array[4].Value = model.Num;
			array[5].Value = model.PurchaseNum;
			array[6].Value = model.Price;
			array[7].Value = model.TotalPrice;
			array[8].Value = model.EstimatePrice;
			array[9].Value = model.EstimateTotalPrice;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000102D0 File Offset: 0x0000E4D0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00010338 File Offset: 0x0000E538
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00010384 File Offset: 0x0000E584
		public wpsl_purchase_detail GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from wpsl_purchase_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00010424 File Offset: 0x0000E624
		public wpsl_purchase_detail DataRowToModel(DataRow row)
		{
			wpsl_purchase_detail wpsl_purchase_detail = new wpsl_purchase_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_purchase_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["PurchaseNo"] != null)
				{
					wpsl_purchase_detail.PurchaseNo = row["PurchaseNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_purchase_detail.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_purchase_detail.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SerialNo"] != null)
				{
					wpsl_purchase_detail.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Num"] != null && row["Num"].ToString() != "")
				{
					wpsl_purchase_detail.Num = new int?(int.Parse(row["Num"].ToString()));
				}
				if (row["PurchaseNum"] != null && row["PurchaseNum"].ToString() != "")
				{
					wpsl_purchase_detail.PurchaseNum = new int?(int.Parse(row["PurchaseNum"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					wpsl_purchase_detail.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					wpsl_purchase_detail.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["EstimatePrice"] != null && row["EstimatePrice"].ToString() != "")
				{
					wpsl_purchase_detail.EstimatePrice = new decimal?(decimal.Parse(row["EstimatePrice"].ToString()));
				}
				if (row["EstimateTotalPrice"] != null && row["EstimateTotalPrice"].ToString() != "")
				{
					wpsl_purchase_detail.EstimateTotalPrice = new decimal?(decimal.Parse(row["EstimateTotalPrice"].ToString()));
				}
			}
			return wpsl_purchase_detail;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000106EC File Offset: 0x0000E8EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM wpsl_purchase_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00010748 File Offset: 0x0000E948
		public DataSet GetMobleshow(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.Name AS Gname,a.SerialNo,Num,Unit,TotalPrice,Price,EstimatePrice,EstimateTotalPrice ");
			stringBuilder.Append(" FROM dbo.wpsl_purchase_detail a LEFT JOIN dbo.wpsl_goods b ON a.SerialNo=b.SerialNo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000107A4 File Offset: 0x0000E9A4
		public DataSet GetImaList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Image ");
			stringBuilder.Append(" FROM dbo.wpsl_good_images ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("ORDER BY Image DESC");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0001080C File Offset: 0x0000EA0C
		public DataSet GetTopImaList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TOP 1 Image ");
			stringBuilder.Append(" FROM dbo.wpsl_good_images ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00010868 File Offset: 0x0000EA68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM wpsl_purchase_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00010900 File Offset: 0x0000EB00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase_detail ");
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

		// Token: 0x06000110 RID: 272 RVA: 0x0001095C File Offset: 0x0000EB5C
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_purchase_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00010A10 File Offset: 0x0000EC10
		public DataSet GetGoogsList(int Top, string strWhere, string filedOrder, string filed = "wpsl_purchase_detail.*,wpsl_goods.Name,wpsl_goods.TypeId,wpsl_goods.BrandId,wpsl_goods.Unit,wpsl_goods.Description")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(filed);
			stringBuilder.Append(" FROM wpsl_purchase_detail LEFT JOIN wpsl_goods ON wpsl_goods.SerialNo=wpsl_purchase_detail.SerialNo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00010AA4 File Offset: 0x0000ECA4
		public DataSet GetList(int columnId, string purchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER(ORDER BY PurchaseNo  ) as No, a.*,ISNULL(b.Name,'') Name,ISNULL(b.Unit,'') Unit from wpsl_purchase_detail a LEFT JOIN dbo.wpsl_goods b ON a.SerialNo=b.SerialNo");
			stringBuilder.Append(" where a.ColumnId=@ColumnId and a.PurchaseNo=@PurchaseNo order by a.SerialNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = purchaseNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00010B1C File Offset: 0x0000ED1C
		public bool Exists(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_purchase_detail");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00010B78 File Offset: 0x0000ED78
		public DataSet GetPurchaseDetail(string purchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER(ORDER BY a.SerialNo) as [No],b.Name GoodName,b.Unit,a.Num AS PreNum,a.PurchaseNum as Num,a.Price,a.EstimatePrice ");
			stringBuilder.Append(" FROM dbo.wpsl_purchase_detail a LEFT JOIN dbo.wpsl_goods b ON a.SerialNo=b.SerialNo AND a.ColumnId=b.ColumnId where PurchaseNo=@PurchaseNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = purchaseNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00010BD4 File Offset: 0x0000EDD4
		public wpsl_purchase_detail GetModel(string purchaseNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from wpsl_purchase_detail ");
			stringBuilder.Append(" where PurchaseNo=@purchaseNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@purchaseNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = purchaseNo;
			new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00010C70 File Offset: 0x0000EE70
		public wpsl_purchase_detail GetModel(string purchaseNo, string seriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from wpsl_purchase_detail ");
			stringBuilder.Append(" where PurchaseNo=@purchaseNo and SerialNo=@seriaNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@purchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@seriaNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = purchaseNo;
			array[1].Value = seriaNo;
			new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
