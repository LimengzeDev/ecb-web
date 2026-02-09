using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002A RID: 42
	public class OA_Goods_RepairInfos
	{
		// Token: 0x0600021C RID: 540 RVA: 0x00029060 File Offset: 0x00027260
		public bool Exists(int RepairInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_RepairInfos");
			stringBuilder.Append(" where RepairInfoID=@RepairInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairInfoID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000290C0 File Offset: 0x000272C0
		public int Add(OA_Goods_RepairInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_RepairInfos(");
			stringBuilder.Append("RepairNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@RepairNo,@GoodsID,@GoodsCount,@GoodsPrice,@TotalPrice,@CreateUser,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.RepairNo;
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

		// Token: 0x0600021E RID: 542 RVA: 0x00029220 File Offset: 0x00027420
		public bool Update(OA_Goods_RepairInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_RepairInfos set ");
			stringBuilder.Append("RepairNo=@RepairNo,");
			stringBuilder.Append("GoodsID=@GoodsID,");
			stringBuilder.Append("GoodsCount=@GoodsCount,");
			stringBuilder.Append("GoodsPrice=@GoodsPrice,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where RepairInfoID=@RepairInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@RepairInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = model.RepairNo;
			array[1].Value = model.GoodsID;
			array[2].Value = model.GoodsCount;
			array[3].Value = model.GoodsPrice;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.RepairInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000293D0 File Offset: 0x000275D0
		public bool Delete(int RepairInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_RepairInfos ");
			stringBuilder.Append(" where RepairInfoID=@RepairInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00029438 File Offset: 0x00027638
		public bool DeleteList(string RepairInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_RepairInfos ");
			stringBuilder.Append(" where RepairInfoID in (" + RepairInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00029484 File Offset: 0x00027684
		public OA_Goods_RepairInfos GetModel(int RepairInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 RepairInfoID,RepairNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime from OA_Goods_RepairInfos ");
			stringBuilder.Append(" where RepairInfoID=@RepairInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairInfoID;
			new OA_Goods_RepairInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00029524 File Offset: 0x00027724
		public OA_Goods_RepairInfos DataRowToModel(DataRow row)
		{
			OA_Goods_RepairInfos oa_Goods_RepairInfos = new OA_Goods_RepairInfos();
			if (row != null)
			{
				if (row["RepairInfoID"] != null && row["RepairInfoID"].ToString() != "")
				{
					oa_Goods_RepairInfos.RepairInfoID = int.Parse(row["RepairInfoID"].ToString());
				}
				if (row["RepairNo"] != null)
				{
					oa_Goods_RepairInfos.RepairNo = row["RepairNo"].ToString();
				}
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_RepairInfos.GoodsID = new int?(int.Parse(row["GoodsID"].ToString()));
				}
				if (row["GoodsCount"] != null && row["GoodsCount"].ToString() != "")
				{
					oa_Goods_RepairInfos.GoodsCount = new int?(int.Parse(row["GoodsCount"].ToString()));
				}
				if (row["GoodsPrice"] != null && row["GoodsPrice"].ToString() != "")
				{
					oa_Goods_RepairInfos.GoodsPrice = new decimal?(decimal.Parse(row["GoodsPrice"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_RepairInfos.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_RepairInfos.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_RepairInfos.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_Goods_RepairInfos;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00029758 File Offset: 0x00027958
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select RepairInfoID,RepairNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_RepairInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000297B4 File Offset: 0x000279B4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" RepairInfoID,RepairNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_RepairInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0002984C File Offset: 0x00027A4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_RepairInfos ");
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

		// Token: 0x06000226 RID: 550 RVA: 0x000298A8 File Offset: 0x00027AA8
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
				stringBuilder.Append("order by T.RepairInfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_RepairInfos T ");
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
