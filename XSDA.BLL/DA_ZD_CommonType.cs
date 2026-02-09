using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000016 RID: 22
	public class DA_ZD_CommonType
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0000FC94 File Offset: 0x0000DE94
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_ZD_CommonType_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000FCE0 File Offset: 0x0000DEE0
		public bool Add(DA_ZD_CommonType model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeText", SqlDbType.NVarChar, 20),
				new SqlParameter("@TypeValue", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TypeText;
			array[2].Value = model.TypeValue;
			array[3].Value = model.SchoolColumnId;
			array[4].Value = model.OrderId;
			array[5].Value = model.CreatorUserId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.ModifyUserId;
			array[8].Value = model.ModifyTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommonType_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000FE3C File Offset: 0x0000E03C
		public bool Update(DA_ZD_CommonType model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeText", SqlDbType.NVarChar, 20),
				new SqlParameter("@TypeValue", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TypeText;
			array[2].Value = model.TypeValue;
			array[3].Value = model.SchoolColumnId;
			array[4].Value = model.OrderId;
			array[5].Value = model.CreatorUserId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.ModifyUserId;
			array[8].Value = model.ModifyTime;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommonType_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000FF9C File Offset: 0x0000E19C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommonType_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_ZD_CommonType ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00010038 File Offset: 0x0000E238
		public DA_ZD_CommonType GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_ZD_CommonType();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_ZD_CommonType_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000100C0 File Offset: 0x0000E2C0
		public DA_ZD_CommonType DataRowToModel(DataRow row)
		{
			DA_ZD_CommonType da_ZD_CommonType = new DA_ZD_CommonType();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_ZD_CommonType.ID = new Guid(row["ID"].ToString());
				}
				if (row["TypeText"] != null)
				{
					da_ZD_CommonType.TypeText = row["TypeText"].ToString();
				}
				if (row["TypeValue"] != null)
				{
					da_ZD_CommonType.TypeValue = row["TypeValue"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_ZD_CommonType.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_ZD_CommonType.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_ZD_CommonType.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_ZD_CommonType.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_ZD_CommonType.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_ZD_CommonType.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_ZD_CommonType;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00010310 File Offset: 0x0000E510
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TypeText,TypeValue,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_CommonType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0001036C File Offset: 0x0000E56C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TypeText,TypeValue,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_CommonType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00010404 File Offset: 0x0000E604
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_ZD_CommonType ");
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

		// Token: 0x0600011D RID: 285 RVA: 0x00010460 File Offset: 0x0000E660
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from DA_ZD_CommonType T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00010514 File Offset: 0x0000E714
		public DA_ZD_CommonType GetModel(string TypeValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM DA_ZD_CommonType WHERE TypeValue='" + TypeValue + "'");
			new DA_ZD_CommonType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
