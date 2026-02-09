using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002C RID: 44
	public class OA_Goods_Storage
	{
		// Token: 0x06000234 RID: 564 RVA: 0x0002A27A File Offset: 0x0002847A
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("StorageID", "OA_Goods_Storage");
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0002A28C File Offset: 0x0002848C
		public bool Exists(int StorageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_Storage");
			stringBuilder.Append(" where StorageID=@StorageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0002A2EC File Offset: 0x000284EC
		public int Add(OA_Goods_Storage model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_Storage(");
			stringBuilder.Append("StorageType,GoodsID,StorageCount,BeforeCount,AfterCount,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@StorageType,@GoodsID,@StorageCount,@BeforeCount,@AfterCount,@CreateUser,@CreateTime,@IsChecked,@CheckUser,@CheckTime,@IsOver)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageType", SqlDbType.Int, 4),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@StorageCount", SqlDbType.Int, 4),
				new SqlParameter("@BeforeCount", SqlDbType.Int, 4),
				new SqlParameter("@AfterCount", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1)
			};
			array[0].Value = model.StorageType;
			array[1].Value = model.GoodsID;
			array[2].Value = model.StorageCount;
			array[3].Value = model.BeforeCount;
			array[4].Value = model.AfterCount;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.IsChecked;
			array[8].Value = model.CheckUser;
			array[9].Value = model.CheckTime;
			array[10].Value = model.IsOver;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0002A4DC File Offset: 0x000286DC
		public bool Update(OA_Goods_Storage model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_Storage set ");
			stringBuilder.Append("StorageType=@StorageType,");
			stringBuilder.Append("GoodsID=@GoodsID,");
			stringBuilder.Append("StorageCount=@StorageCount,");
			stringBuilder.Append("BeforeCount=@BeforeCount,");
			stringBuilder.Append("AfterCount=@AfterCount,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("IsOver=@IsOver");
			stringBuilder.Append(" where StorageID=@StorageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageType", SqlDbType.Int, 4),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4),
				new SqlParameter("@StorageCount", SqlDbType.Int, 4),
				new SqlParameter("@BeforeCount", SqlDbType.Int, 4),
				new SqlParameter("@AfterCount", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@StorageID", SqlDbType.Int, 4)
			};
			array[0].Value = model.StorageType;
			array[1].Value = model.GoodsID;
			array[2].Value = model.StorageCount;
			array[3].Value = model.BeforeCount;
			array[4].Value = model.AfterCount;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.IsChecked;
			array[8].Value = model.CheckUser;
			array[9].Value = model.CheckTime;
			array[10].Value = model.IsOver;
			array[11].Value = model.StorageID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002A74C File Offset: 0x0002894C
		public bool Delete(int StorageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Storage ");
			stringBuilder.Append(" where StorageID=@StorageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0002A7B4 File Offset: 0x000289B4
		public bool DeleteList(string StorageIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Storage ");
			stringBuilder.Append(" where StorageID in (" + StorageIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002A800 File Offset: 0x00028A00
		public OA_Goods_Storage GetModel(int StorageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 StorageID,StorageType,GoodsID,StorageCount,BeforeCount,AfterCount,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver from OA_Goods_Storage ");
			stringBuilder.Append(" where StorageID=@StorageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageID;
			new OA_Goods_Storage();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0002A8A0 File Offset: 0x00028AA0
		public OA_Goods_Storage DataRowToModel(DataRow row)
		{
			OA_Goods_Storage oa_Goods_Storage = new OA_Goods_Storage();
			if (row != null)
			{
				if (row["StorageID"] != null && row["StorageID"].ToString() != "")
				{
					oa_Goods_Storage.StorageID = int.Parse(row["StorageID"].ToString());
				}
				if (row["StorageType"] != null && row["StorageType"].ToString() != "")
				{
					oa_Goods_Storage.StorageType = new int?(int.Parse(row["StorageType"].ToString()));
				}
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_Storage.GoodsID = new int?(int.Parse(row["GoodsID"].ToString()));
				}
				if (row["StorageCount"] != null && row["StorageCount"].ToString() != "")
				{
					oa_Goods_Storage.StorageCount = new int?(int.Parse(row["StorageCount"].ToString()));
				}
				if (row["BeforeCount"] != null && row["BeforeCount"].ToString() != "")
				{
					oa_Goods_Storage.BeforeCount = new int?(int.Parse(row["BeforeCount"].ToString()));
				}
				if (row["AfterCount"] != null && row["AfterCount"].ToString() != "")
				{
					oa_Goods_Storage.AfterCount = new int?(int.Parse(row["AfterCount"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_Storage.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_Storage.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_Goods_Storage.IsChecked = true;
					}
					else
					{
						oa_Goods_Storage.IsChecked = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Goods_Storage.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Goods_Storage.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Goods_Storage.IsOver = true;
					}
					else
					{
						oa_Goods_Storage.IsOver = false;
					}
				}
			}
			return oa_Goods_Storage;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0002AC74 File Offset: 0x00028E74
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StorageID,StorageType,GoodsID,StorageCount,BeforeCount,AfterCount,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver ");
			stringBuilder.Append(" FROM OA_Goods_Storage ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" StorageID,StorageType,GoodsID,StorageCount,BeforeCount,AfterCount,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver ");
			stringBuilder.Append(" FROM OA_Goods_Storage ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002AD68 File Offset: 0x00028F68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_Storage ");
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

		// Token: 0x0600023F RID: 575 RVA: 0x0002ADC4 File Offset: 0x00028FC4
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
				stringBuilder.Append("order by T.StorageID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_Storage T ");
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
