using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002E RID: 46
	public class OA_Goods_StorageOrderInfos
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0002C17C File Offset: 0x0002A37C
		public bool Exists(int StorageInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_StorageOrderInfos");
			stringBuilder.Append(" where StorageInfoID=@StorageInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageInfoID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0002C1DC File Offset: 0x0002A3DC
		public int Add(OA_Goods_StorageOrderInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_StorageOrderInfos(");
			stringBuilder.Append("StorOrderNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@StorOrderNo,@GoodsID,@GoodsCount,@GoodsPrice,@TotalPrice,@CreateUser,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorOrderNo", SqlDbType.VarChar, 20),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.StorOrderNo;
			array[1].Value = model.GoodsID;
			array[2].Value = model.GoodsCount;
			array[3].Value = model.GoodsPrice;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002C33C File Offset: 0x0002A53C
		public bool Update(OA_Goods_StorageOrderInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_StorageOrderInfos set ");
			stringBuilder.Append("StorOrderNo=@StorOrderNo,");
			stringBuilder.Append("GoodsID=@GoodsID,");
			stringBuilder.Append("GoodsCount=@GoodsCount,");
			stringBuilder.Append("GoodsPrice=@GoodsPrice,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where StorageInfoID=@StorageInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorOrderNo", SqlDbType.VarChar, 20),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@StorageInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = model.StorOrderNo;
			array[1].Value = model.GoodsID;
			array[2].Value = model.GoodsCount;
			array[3].Value = model.GoodsPrice;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.StorageInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0002C4EC File Offset: 0x0002A6EC
		public bool Delete(int StorageInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageOrderInfos ");
			stringBuilder.Append(" where StorageInfoID=@StorageInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002C554 File Offset: 0x0002A754
		public bool DeleteList(string StorageInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageOrderInfos ");
			stringBuilder.Append(" where StorageInfoID in (" + StorageInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002C5A0 File Offset: 0x0002A7A0
		public OA_Goods_StorageOrderInfos GetModel(int StorageInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 StorageInfoID,StorOrderNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime from OA_Goods_StorageOrderInfos ");
			stringBuilder.Append(" where StorageInfoID=@StorageInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageInfoID;
			new OA_Goods_StorageOrderInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002C640 File Offset: 0x0002A840
		public OA_Goods_StorageOrderInfos DataRowToModel(DataRow row)
		{
			OA_Goods_StorageOrderInfos oa_Goods_StorageOrderInfos = new OA_Goods_StorageOrderInfos();
			if (row != null)
			{
				if (row["StorageInfoID"] != null && row["StorageInfoID"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.StorageInfoID = int.Parse(row["StorageInfoID"].ToString());
				}
				if (row["StorOrderNo"] != null)
				{
					oa_Goods_StorageOrderInfos.StorOrderNo = row["StorOrderNo"].ToString();
				}
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.GoodsID = new int?(int.Parse(row["GoodsID"].ToString()));
				}
				if (row["GoodsCount"] != null && row["GoodsCount"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.GoodsCount = new int?(int.Parse(row["GoodsCount"].ToString()));
				}
				if (row["GoodsPrice"] != null && row["GoodsPrice"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.GoodsPrice = new decimal?(decimal.Parse(row["GoodsPrice"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_StorageOrderInfos.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_Goods_StorageOrderInfos;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0002C874 File Offset: 0x0002AA74
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StorageInfoID,StorOrderNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_StorageOrderInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002C8D0 File Offset: 0x0002AAD0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" StorageInfoID,StorOrderNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_StorageOrderInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0002C968 File Offset: 0x0002AB68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_StorageOrderInfos ");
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

		// Token: 0x06000259 RID: 601 RVA: 0x0002C9C4 File Offset: 0x0002ABC4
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
				stringBuilder.Append("order by T.StorageInfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_StorageOrderInfos T ");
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
