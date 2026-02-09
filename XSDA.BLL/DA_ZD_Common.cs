using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000015 RID: 21
	public class DA_ZD_Common
	{
		// Token: 0x06000106 RID: 262 RVA: 0x0000F318 File Offset: 0x0000D518
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_ZD_Common_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000F364 File Offset: 0x0000D564
		public bool Add(DA_ZD_Common model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommonTypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemText", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CommonTypeId;
			array[2].Value = model.ItemText;
			array[3].Value = model.ItemValue;
			array[4].Value = model.SchoolColumnId;
			array[5].Value = model.OrderId;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.ModifyUserId;
			array[9].Value = model.ModifyTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_ZD_Common_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000F4E8 File Offset: 0x0000D6E8
		public bool Update(DA_ZD_Common model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommonTypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemText", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.CommonTypeId;
			array[2].Value = model.ItemText;
			array[3].Value = model.ItemValue;
			array[4].Value = model.SchoolColumnId;
			array[5].Value = model.OrderId;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.ModifyUserId;
			array[9].Value = model.ModifyTime;
			DbHelperSQL.RunProcedure("UP_DA_ZD_Common_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000F66C File Offset: 0x0000D86C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_ZD_Common_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000F6BC File Offset: 0x0000D8BC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_ZD_Common ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000F708 File Offset: 0x0000D908
		public DA_ZD_Common GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_ZD_Common();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_ZD_Common_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000F790 File Offset: 0x0000D990
		public DA_ZD_Common DataRowToModel(DataRow row)
		{
			DA_ZD_Common da_ZD_Common = new DA_ZD_Common();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_ZD_Common.ID = new Guid(row["ID"].ToString());
				}
				if (row["CommonTypeId"] != null && row["CommonTypeId"].ToString() != "")
				{
					da_ZD_Common.CommonTypeId = new Guid(row["CommonTypeId"].ToString());
				}
				if (row["ItemText"] != null)
				{
					da_ZD_Common.ItemText = row["ItemText"].ToString();
				}
				if (row["ItemValue"] != null)
				{
					da_ZD_Common.ItemValue = row["ItemValue"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_ZD_Common.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_ZD_Common.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_ZD_Common.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_ZD_Common.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_ZD_Common.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_ZD_Common.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_ZD_Common;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000FA24 File Offset: 0x0000DC24
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_ZD_Common ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000FA80 File Offset: 0x0000DC80
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_ZD_Common ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000FB18 File Offset: 0x0000DD18
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_ZD_Common ");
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

		// Token: 0x06000110 RID: 272 RVA: 0x0000FB74 File Offset: 0x0000DD74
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
			stringBuilder.Append(")AS Row, T.*  from DA_ZD_Common T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000FC28 File Offset: 0x0000DE28
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + field);
			stringBuilder.Append(" FROM DA_ZD_Common ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
