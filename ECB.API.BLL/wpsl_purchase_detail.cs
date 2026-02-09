using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008B RID: 139
	public class wpsl_purchase_detail
	{
		// Token: 0x06000903 RID: 2307 RVA: 0x00097BC8 File Offset: 0x00095DC8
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

		// Token: 0x06000904 RID: 2308 RVA: 0x00097C30 File Offset: 0x00095E30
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

		// Token: 0x06000905 RID: 2309 RVA: 0x00097E10 File Offset: 0x00096010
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

		// Token: 0x06000906 RID: 2310 RVA: 0x00098074 File Offset: 0x00096274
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

		// Token: 0x06000907 RID: 2311 RVA: 0x000980F4 File Offset: 0x000962F4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00098150 File Offset: 0x00096350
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
			wpsl_purchase_detail wpsl_purchase_detail = new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_purchase_detail result;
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

		// Token: 0x06000909 RID: 2313 RVA: 0x00098208 File Offset: 0x00096408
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

		// Token: 0x0600090A RID: 2314 RVA: 0x00098554 File Offset: 0x00096754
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

		// Token: 0x0600090B RID: 2315 RVA: 0x000985BC File Offset: 0x000967BC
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

		// Token: 0x0600090C RID: 2316 RVA: 0x00098624 File Offset: 0x00096824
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

		// Token: 0x0600090D RID: 2317 RVA: 0x00098698 File Offset: 0x00096898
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

		// Token: 0x0600090E RID: 2318 RVA: 0x00098700 File Offset: 0x00096900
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

		// Token: 0x0600090F RID: 2319 RVA: 0x000987AC File Offset: 0x000969AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase_detail ");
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

		// Token: 0x06000910 RID: 2320 RVA: 0x00098820 File Offset: 0x00096A20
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

		// Token: 0x06000911 RID: 2321 RVA: 0x000988E4 File Offset: 0x00096AE4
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

		// Token: 0x06000912 RID: 2322 RVA: 0x0009898C File Offset: 0x00096B8C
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

		// Token: 0x06000913 RID: 2323 RVA: 0x00098A0C File Offset: 0x00096C0C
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

		// Token: 0x06000914 RID: 2324 RVA: 0x00098A70 File Offset: 0x00096C70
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

		// Token: 0x06000915 RID: 2325 RVA: 0x00098AD4 File Offset: 0x00096CD4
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
			wpsl_purchase_detail wpsl_purchase_detail = new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_purchase_detail result;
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

		// Token: 0x06000916 RID: 2326 RVA: 0x00098B88 File Offset: 0x00096D88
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
			wpsl_purchase_detail wpsl_purchase_detail = new wpsl_purchase_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_purchase_detail result;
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
	}
}
