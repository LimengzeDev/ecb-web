using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000028 RID: 40
	public class OA_Goods_GoodsInfo
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00026A34 File Offset: 0x00024C34
		public bool Exists(int GoodsID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_GoodsInfo");
			stringBuilder.Append(" where GoodsID=@GoodsID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GoodsID", SqlDbType.Int, 4)
			};
			array[0].Value = GoodsID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00026A94 File Offset: 0x00024C94
		public int Add(OA_Goods_GoodsInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_GoodsInfo(");
			stringBuilder.Append("GoodsNo,GoodsName,GoodPrice,Specification,Unit,GoodsCount,Summary,CreateUser,CreateTime,UpdateUser,UpdateTime,State,AreaID,AreaPath,DeptID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@GoodsNo,@GoodsName,@GoodPrice,@Specification,@Unit,@GoodsCount,@Summary,@CreateUser,@CreateTime,@UpdateUser,@UpdateTime,@State,@AreaID,@AreaPath,@DeptID)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GoodsNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsName", SqlDbType.NVarChar, 500),
				new SqlParameter("@GoodPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Specification", SqlDbType.VarChar, 50),
				new SqlParameter("@Unit", SqlDbType.VarChar, 10),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@Summary", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@State", SqlDbType.Int, 4),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@DeptID", SqlDbType.Int, 4)
			};
			array[0].Value = model.GoodsNo;
			array[1].Value = model.GoodsName;
			array[2].Value = model.GoodPrice;
			array[3].Value = model.Specification;
			array[4].Value = model.Unit;
			array[5].Value = model.GoodsCount;
			array[6].Value = model.Summary;
			array[7].Value = model.CreateUser;
			array[8].Value = model.CreateTime;
			array[9].Value = model.UpdateUser;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.State;
			array[12].Value = model.AreaID;
			array[13].Value = model.AreaPath;
			array[14].Value = model.DeptID;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00026D08 File Offset: 0x00024F08
		public bool Update(OA_Goods_GoodsInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_GoodsInfo set ");
			stringBuilder.Append("GoodsNo=@GoodsNo,");
			stringBuilder.Append("GoodsName=@GoodsName,");
			stringBuilder.Append("GoodPrice=@GoodPrice,");
			stringBuilder.Append("Specification=@Specification,");
			stringBuilder.Append("Unit=@Unit,");
			stringBuilder.Append("GoodsCount=@GoodsCount,");
			stringBuilder.Append("Summary=@Summary,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("UpdateUser=@UpdateUser,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("State=@State,");
			stringBuilder.Append("AreaID=@AreaID,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("DeptID=@DeptID");
			stringBuilder.Append(" where GoodsID=@GoodsID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GoodsNo", SqlDbType.VarChar, 50),
				new SqlParameter("@GoodsName", SqlDbType.NVarChar, 500),
				new SqlParameter("@GoodPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Specification", SqlDbType.VarChar, 50),
				new SqlParameter("@Unit", SqlDbType.VarChar, 10),
				new SqlParameter("@GoodsCount", SqlDbType.Int, 4),
				new SqlParameter("@Summary", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@State", SqlDbType.Int, 4),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@GoodsID", SqlDbType.Int, 4)
			};
			array[0].Value = model.GoodsNo;
			array[1].Value = model.GoodsName;
			array[2].Value = model.GoodPrice;
			array[3].Value = model.Specification;
			array[4].Value = model.Unit;
			array[5].Value = model.GoodsCount;
			array[6].Value = model.Summary;
			array[7].Value = model.CreateUser;
			array[8].Value = model.CreateTime;
			array[9].Value = model.UpdateUser;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.State;
			array[12].Value = model.AreaID;
			array[13].Value = model.AreaPath;
			array[14].Value = model.DeptID;
			array[15].Value = model.GoodsID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0002702C File Offset: 0x0002522C
		public bool Delete(int GoodsID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_GoodsInfo ");
			stringBuilder.Append(" where GoodsID=@GoodsID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GoodsID", SqlDbType.Int, 4)
			};
			array[0].Value = GoodsID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00027094 File Offset: 0x00025294
		public bool DeleteList(string GoodsIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_GoodsInfo ");
			stringBuilder.Append(" where GoodsID in (" + GoodsIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000270E0 File Offset: 0x000252E0
		public OA_Goods_GoodsInfo GetModel(int GoodsID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 GoodsID,GoodsNo,GoodsName,GoodPrice,Specification,Unit,GoodsCount,Summary,CreateUser,CreateTime,UpdateUser,UpdateTime,State,AreaID,AreaPath,DeptID from OA_Goods_GoodsInfo ");
			stringBuilder.Append(" where GoodsID=@GoodsID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GoodsID", SqlDbType.Int, 4)
			};
			array[0].Value = GoodsID;
			new OA_Goods_GoodsInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00027180 File Offset: 0x00025380
		public OA_Goods_GoodsInfo DataRowToModel(DataRow row)
		{
			OA_Goods_GoodsInfo oa_Goods_GoodsInfo = new OA_Goods_GoodsInfo();
			if (row != null)
			{
				if (row["GoodsID"] != null && row["GoodsID"].ToString() != "")
				{
					oa_Goods_GoodsInfo.GoodsID = int.Parse(row["GoodsID"].ToString());
				}
				if (row["GoodsNo"] != null)
				{
					oa_Goods_GoodsInfo.GoodsNo = row["GoodsNo"].ToString();
				}
				if (row["GoodsName"] != null)
				{
					oa_Goods_GoodsInfo.GoodsName = row["GoodsName"].ToString();
				}
				if (row["GoodPrice"] != null && row["GoodPrice"].ToString() != "")
				{
					oa_Goods_GoodsInfo.GoodPrice = new decimal?(decimal.Parse(row["GoodPrice"].ToString()));
				}
				if (row["Specification"] != null)
				{
					oa_Goods_GoodsInfo.Specification = row["Specification"].ToString();
				}
				if (row["Unit"] != null)
				{
					oa_Goods_GoodsInfo.Unit = row["Unit"].ToString();
				}
				if (row["GoodsCount"] != null && row["GoodsCount"].ToString() != "")
				{
					oa_Goods_GoodsInfo.GoodsCount = new int?(int.Parse(row["GoodsCount"].ToString()));
				}
				if (row["Summary"] != null)
				{
					oa_Goods_GoodsInfo.Summary = row["Summary"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_GoodsInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_GoodsInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["UpdateUser"] != null && row["UpdateUser"].ToString() != "")
				{
					oa_Goods_GoodsInfo.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oa_Goods_GoodsInfo.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["State"] != null && row["State"].ToString() != "")
				{
					oa_Goods_GoodsInfo.State = new int?(int.Parse(row["State"].ToString()));
				}
				if (row["AreaID"] != null && row["AreaID"].ToString() != "")
				{
					oa_Goods_GoodsInfo.AreaID = new int?(int.Parse(row["AreaID"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Goods_GoodsInfo.AreaPath = row["AreaPath"].ToString();
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Goods_GoodsInfo.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
			}
			return oa_Goods_GoodsInfo;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00027538 File Offset: 0x00025738
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select GoodsID,GoodsNo,GoodsName,GoodPrice,Specification,Unit,GoodsCount,Summary,CreateUser,CreateTime,UpdateUser,UpdateTime,State,AreaID,AreaPath,DeptID ");
			stringBuilder.Append(" FROM OA_Goods_GoodsInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00027594 File Offset: 0x00025794
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" GoodsID,GoodsNo,GoodsName,GoodPrice,Specification,Unit,GoodsCount,Summary,CreateUser,CreateTime,UpdateUser,UpdateTime,State,AreaID,AreaPath,DeptID ");
			stringBuilder.Append(" FROM OA_Goods_GoodsInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0002762C File Offset: 0x0002582C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_GoodsInfo ");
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

		// Token: 0x06000209 RID: 521 RVA: 0x00027688 File Offset: 0x00025888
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
				stringBuilder.Append("order by T.GoodsID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_GoodsInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0002773C File Offset: 0x0002593C
		public string GetGoodStatus(string p)
		{
			if (p != null)
			{
				if (p == "1")
				{
					return "<font color=green>使用中</font>";
				}
				if (p == "0")
				{
					return "<font color=red>未使用</font>";
				}
			}
			return "";
		}
	}
}
