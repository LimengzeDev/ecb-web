using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000003 RID: 3
	public class DA_Config_Module
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00003398 File Offset: 0x00001598
		public bool Exists(Guid id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_Config_Module_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000033E4 File Offset: 0x000015E4
		public bool Add(DA_Config_Module model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemText", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ItemText;
			array[2].Value = model.ItemValue;
			array[3].Value = model.SchoolColumnId;
			array[4].Value = model.SchoolColumnPath;
			array[5].Value = model.OrderId;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_Config_Module_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003518 File Offset: 0x00001718
		public bool Update(DA_Config_Module model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemText", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ItemText;
			array[2].Value = model.ItemValue;
			array[3].Value = model.SchoolColumnId;
			array[4].Value = model.SchoolColumnPath;
			array[5].Value = model.OrderId;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			DbHelperSQL.RunProcedure("UP_DA_Config_Module_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003650 File Offset: 0x00001850
		public bool Delete(Guid id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			DbHelperSQL.RunProcedure("UP_DA_Config_Module_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000036A0 File Offset: 0x000018A0
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_Config_Module ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000036EC File Offset: 0x000018EC
		public DA_Config_Module GetModel(Guid id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			new DA_Config_Module();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_Config_Module_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003774 File Offset: 0x00001974
		public DA_Config_Module DataRowToModel(DataRow row)
		{
			DA_Config_Module da_Config_Module = new DA_Config_Module();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_Config_Module.ID = new Guid(row["ID"].ToString());
				}
				if (row["ItemText"] != null)
				{
					da_Config_Module.ItemText = row["ItemText"].ToString();
				}
				if (row["ItemValue"] != null)
				{
					da_Config_Module.ItemValue = row["ItemValue"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_Config_Module.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_Config_Module.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_Config_Module.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_Config_Module.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_Config_Module;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003938 File Offset: 0x00001B38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ItemText,ItemValue,SchoolColumnId,OrderId,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_Config_Module ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003994 File Offset: 0x00001B94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ItemText,ItemValue,SchoolColumnId,OrderId,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_Config_Module ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003A2C File Offset: 0x00001C2C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_Config_Module ");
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

		// Token: 0x0600001C RID: 28 RVA: 0x00003A88 File Offset: 0x00001C88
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from DA_Config_Module T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003B3C File Offset: 0x00001D3C
		public bool DeleteListBySchoolColumnId(string SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_Config_Module ");
			stringBuilder.Append(" where SchoolColumnId = '" + SchoolColumnId + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003B88 File Offset: 0x00001D88
		public DataSet GetListByColumnId(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select from DA_Config_Module where SchoolColumnId = '" + columnId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
