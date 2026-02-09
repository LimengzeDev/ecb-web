using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000025 RID: 37
	public class OA_Goods_ApplyInfos
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x000246B8 File Offset: 0x000228B8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("InfoID", "OA_Goods_ApplyInfos");
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000246CC File Offset: 0x000228CC
		public bool Exists(int InfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_ApplyInfos");
			stringBuilder.Append(" where InfoID=@InfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@InfoID", SqlDbType.Int, 4)
			};
			array[0].Value = InfoID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0002472C File Offset: 0x0002292C
		public int Add(OA_Goods_ApplyInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_ApplyInfos(");
			stringBuilder.Append("ApplyNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ApplyNo,@GoodsID,@GoodsCount,@GoodsPrice,@TotalPrice,@CreateUser,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ApplyNo;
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

		// Token: 0x060001DA RID: 474 RVA: 0x0002488C File Offset: 0x00022A8C
		public bool Update(OA_Goods_ApplyInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_ApplyInfos set ");
			stringBuilder.Append("ApplyNo=@ApplyNo,");
			stringBuilder.Append("GoodsID=@GoodsID,");
			stringBuilder.Append("GoodsCount=@GoodsCount,");
			stringBuilder.Append("GoodsPrice=@GoodsPrice,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where InfoID=@InfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@GoodsPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@InfoID", SqlDbType.Int, 4)
			};
			array[0].Value = model.ApplyNo;
			array[1].Value = model.GoodsID;
			array[2].Value = model.GoodsCount;
			array[3].Value = model.GoodsPrice;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.InfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00024A3C File Offset: 0x00022C3C
		public bool Delete(int InfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_ApplyInfos ");
			stringBuilder.Append(" where InfoID=@InfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@InfoID", SqlDbType.Int, 4)
			};
			array[0].Value = InfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00024AA4 File Offset: 0x00022CA4
		public bool DeleteList(string InfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_ApplyInfos ");
			stringBuilder.Append(" where InfoID in (" + InfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00024AF0 File Offset: 0x00022CF0
		public OA_Goods_ApplyInfos GetModel(int InfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 InfoID,ApplyNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime from OA_Goods_ApplyInfos ");
			stringBuilder.Append(" where InfoID=@InfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@InfoID", SqlDbType.Int, 4)
			};
			array[0].Value = InfoID;
			new OA_Goods_ApplyInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00024B90 File Offset: 0x00022D90
		public OA_Goods_ApplyInfos DataRowToModel(DataRow row)
		{
			OA_Goods_ApplyInfos oa_Goods_ApplyInfos = new OA_Goods_ApplyInfos();
			if (row != null)
			{
				if (row["InfoID"] != null && row["InfoID"].ToString() != "")
				{
					oa_Goods_ApplyInfos.InfoID = int.Parse(row["InfoID"].ToString());
				}
				if (row["ApplyNo"] != null)
				{
					oa_Goods_ApplyInfos.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_ApplyInfos.GoodsID = new int?(int.Parse(row["GoodsID"].ToString()));
				}
				if (row["GoodsCount"] != null && row["GoodsCount"].ToString() != "")
				{
					oa_Goods_ApplyInfos.GoodsCount = new int?(int.Parse(row["GoodsCount"].ToString()));
				}
				if (row["GoodsPrice"] != null && row["GoodsPrice"].ToString() != "")
				{
					oa_Goods_ApplyInfos.GoodsPrice = new decimal?(decimal.Parse(row["GoodsPrice"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_ApplyInfos.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_ApplyInfos.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_ApplyInfos.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_Goods_ApplyInfos;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00024DC4 File Offset: 0x00022FC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select InfoID,ApplyNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_ApplyInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00024E20 File Offset: 0x00023020
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" InfoID,ApplyNo,GoodsID,GoodsCount,GoodsPrice,TotalPrice,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Goods_ApplyInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00024EB8 File Offset: 0x000230B8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_ApplyInfos ");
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

		// Token: 0x060001E2 RID: 482 RVA: 0x00024F14 File Offset: 0x00023114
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
				stringBuilder.Append("order by T.InfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_ApplyInfos T ");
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
