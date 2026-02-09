using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000027 RID: 39
	public class OA_Goods_CollectInfos
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x00026130 File Offset: 0x00024330
		public bool Exists(int CollectInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_CollectInfos");
			stringBuilder.Append(" where CollectInfoID=@CollectInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectInfoID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00026190 File Offset: 0x00024390
		public int Add(OA_Goods_CollectInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_CollectInfos(");
			stringBuilder.Append("CollectNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@CollectNo,@GoodsID,@GoodsCount,@GoodsPrice,@TotalPrice,@CreateUser,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.CollectNo;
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

		// Token: 0x060001F5 RID: 501 RVA: 0x000262F0 File Offset: 0x000244F0
		public bool Update(OA_Goods_CollectInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_CollectInfos set ");
			stringBuilder.Append("CollectNo=@CollectNo,");
			stringBuilder.Append("GoodsID=@GoodsID,");
			stringBuilder.Append("GoodsCount=@GoodsCount,");
			stringBuilder.Append("GoodsPrice=@GoodsPrice,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where CollectInfoID=@CollectInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CollectInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = model.CollectNo;
			array[1].Value = model.GoodsID;
			array[2].Value = model.GoodsCount;
			array[3].Value = model.GoodsPrice;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CollectInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000264A0 File Offset: 0x000246A0
		public bool Delete(int CollectInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_CollectInfos ");
			stringBuilder.Append(" where CollectInfoID=@CollectInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00026508 File Offset: 0x00024708
		public bool DeleteList(string CollectInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_CollectInfos ");
			stringBuilder.Append(" where CollectInfoID in (" + CollectInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00026554 File Offset: 0x00024754
		public OA_Goods_CollectInfos GetModel(int CollectInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 CollectInfoID,CollectNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime from OA_Goods_CollectInfos ");
			stringBuilder.Append(" where CollectInfoID=@CollectInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectInfoID;
			new OA_Goods_CollectInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000265F4 File Offset: 0x000247F4
		public OA_Goods_CollectInfos DataRowToModel(DataRow row)
		{
			OA_Goods_CollectInfos oa_Goods_CollectInfos = new OA_Goods_CollectInfos();
			if (row != null)
			{
				if (row["CollectInfoID"] != null && row["CollectInfoID"].ToString() != "")
				{
					oa_Goods_CollectInfos.CollectInfoID = int.Parse(row["CollectInfoID"].ToString());
				}
				if (row["CollectNo"] != null)
				{
					oa_Goods_CollectInfos.CollectNo = row["CollectNo"].ToString();
				}
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_CollectInfos.GoodsID = new int?(int.Parse(row["GoodsID"].ToString()));
				}
				if (row["GoodsCount"] != null && row["GoodsCount"].ToString() != "")
				{
					oa_Goods_CollectInfos.GoodsCount = new int?(int.Parse(row["GoodsCount"].ToString()));
				}
				if (row["GoodsPrice"] != null && row["GoodsPrice"].ToString() != "")
				{
					oa_Goods_CollectInfos.GoodsPrice = new decimal?(decimal.Parse(row["GoodsPrice"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_CollectInfos.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_CollectInfos.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_CollectInfos.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_Goods_CollectInfos;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00026828 File Offset: 0x00024A28
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CollectInfoID,CollectNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_CollectInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00026884 File Offset: 0x00024A84
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CollectInfoID,CollectNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_CollectInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0002691C File Offset: 0x00024B1C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_CollectInfos ");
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

		// Token: 0x060001FD RID: 509 RVA: 0x00026978 File Offset: 0x00024B78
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
				stringBuilder.Append("order by T.CollectInfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_CollectInfos T ");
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
