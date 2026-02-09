using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002B RID: 43
	public class OA_Goods_RepairType
	{
		// Token: 0x06000228 RID: 552 RVA: 0x00029964 File Offset: 0x00027B64
		public int Add(OA_Goods_RepairType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_RepairType(");
			stringBuilder.Append("TypeNo,TypeName,StyleID,CreateUser,CreateTime,ColumnID,ColumnPath,SortID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TypeNo,@TypeName,@StyleID,@CreateUser,@CreateTime,@ColumnID,@ColumnPath,@SortID)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeNo", SqlDbType.VarChar, 50),
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StyleID", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SortID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TypeNo;
			array[1].Value = model.TypeName;
			array[2].Value = model.StyleID;
			array[3].Value = model.CreateUser;
			array[4].Value = model.CreateTime;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SortID;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00029AE0 File Offset: 0x00027CE0
		public bool Update(OA_Goods_RepairType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_RepairType set ");
			stringBuilder.Append("TypeNo=@TypeNo,");
			stringBuilder.Append("TypeName=@TypeName,");
			stringBuilder.Append("StyleID=@StyleID,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SortID=@SortID");
			stringBuilder.Append(" where TypeID=@TypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeNo", SqlDbType.VarChar, 50),
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StyleID", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SortID", SqlDbType.Int, 4),
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TypeNo;
			array[1].Value = model.TypeName;
			array[2].Value = model.StyleID;
			array[3].Value = model.CreateUser;
			array[4].Value = model.CreateTime;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SortID;
			array[8].Value = model.TypeID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00029CB4 File Offset: 0x00027EB4
		public bool Delete(int TypeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_RepairType ");
			stringBuilder.Append(" where TypeID=@TypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = TypeID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00029D1C File Offset: 0x00027F1C
		public bool DeleteList(string TypeIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_RepairType ");
			stringBuilder.Append(" where TypeID in (" + TypeIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00029D68 File Offset: 0x00027F68
		public OA_Goods_RepairType GetModel(int TypeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TypeID,TypeNo,TypeName,StyleID,CreateUser,CreateTime,ColumnID,ColumnPath,SortID from OA_Goods_RepairType ");
			stringBuilder.Append(" where TypeID=@TypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = TypeID;
			new OA_Goods_RepairType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00029E08 File Offset: 0x00028008
		public OA_Goods_RepairType DataRowToModel(DataRow row)
		{
			OA_Goods_RepairType oa_Goods_RepairType = new OA_Goods_RepairType();
			if (row != null)
			{
				if (row["TypeID"] != null && row["TypeID"].ToString() != "")
				{
					oa_Goods_RepairType.TypeID = int.Parse(row["TypeID"].ToString());
				}
				if (row["TypeNo"] != null)
				{
					oa_Goods_RepairType.TypeNo = row["TypeNo"].ToString();
				}
				if (row["TypeName"] != null)
				{
					oa_Goods_RepairType.TypeName = row["TypeName"].ToString();
				}
				if (row["StyleID"] != null && row["StyleID"].ToString() != "")
				{
					oa_Goods_RepairType.StyleID = new int?(int.Parse(row["StyleID"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_RepairType.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_RepairType.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_Goods_RepairType.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_Goods_RepairType.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SortID"] != null && row["SortID"].ToString() != "")
				{
					oa_Goods_RepairType.SortID = new int?(int.Parse(row["SortID"].ToString()));
				}
			}
			return oa_Goods_RepairType;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0002A038 File Offset: 0x00028238
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TypeID,TypeNo,TypeName,StyleID,CreateUser,CreateTime,ColumnID,ColumnPath,SortID ");
			stringBuilder.Append(" FROM OA_Goods_RepairType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002A094 File Offset: 0x00028294
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TypeID,TypeNo,TypeName,StyleID,CreateUser,CreateTime,ColumnID,ColumnPath,SortID ");
			stringBuilder.Append(" FROM OA_Goods_RepairType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0002A12C File Offset: 0x0002832C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_RepairType ");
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

		// Token: 0x06000231 RID: 561 RVA: 0x0002A188 File Offset: 0x00028388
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
				stringBuilder.Append("order by T.TypeID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_RepairType T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002A23C File Offset: 0x0002843C
		public static string GetRepairStyle(int styleId)
		{
			string result = "";
			switch (styleId)
			{
			case 1:
				result = "总务设备";
				break;
			case 2:
				result = "电教装备";
				break;
			}
			return result;
		}
	}
}
