using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200006A RID: 106
	public class OA_Goods_RepairType
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x0006BA58 File Offset: 0x00069C58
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

		// Token: 0x0600071E RID: 1822 RVA: 0x0006BBF8 File Offset: 0x00069DF8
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

		// Token: 0x0600071F RID: 1823 RVA: 0x0006BDF4 File Offset: 0x00069FF4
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

		// Token: 0x06000720 RID: 1824 RVA: 0x0006BE70 File Offset: 0x0006A070
		public bool DeleteList(string TypeIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_RepairType ");
			stringBuilder.Append(" where TypeID in (" + TypeIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0006BECC File Offset: 0x0006A0CC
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
			OA_Goods_RepairType oa_Goods_RepairType = new OA_Goods_RepairType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_Goods_RepairType result;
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

		// Token: 0x06000722 RID: 1826 RVA: 0x0006BF84 File Offset: 0x0006A184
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

		// Token: 0x06000723 RID: 1827 RVA: 0x0006C220 File Offset: 0x0006A420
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

		// Token: 0x06000724 RID: 1828 RVA: 0x0006C288 File Offset: 0x0006A488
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

		// Token: 0x06000725 RID: 1829 RVA: 0x0006C334 File Offset: 0x0006A534
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_RepairType ");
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

		// Token: 0x06000726 RID: 1830 RVA: 0x0006C3A8 File Offset: 0x0006A5A8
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

		// Token: 0x06000727 RID: 1831 RVA: 0x0006C46C File Offset: 0x0006A66C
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
