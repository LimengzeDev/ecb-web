using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000017 RID: 23
	public class DA_ZD_EduRecords
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00010594 File Offset: 0x0000E794
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_ZD_EduRecords_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000105E0 File Offset: 0x0000E7E0
		public bool Add(DA_ZD_EduRecords model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Name;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreatorUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_ZD_EduRecords_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0001071C File Offset: 0x0000E91C
		public bool Update(DA_ZD_EduRecords model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.Name;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreatorUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			DbHelperSQL.RunProcedure("UP_DA_ZD_EduRecords_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0001085C File Offset: 0x0000EA5C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_ZD_EduRecords_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000108AC File Offset: 0x0000EAAC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_ZD_EduRecords ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000108F8 File Offset: 0x0000EAF8
		public DA_ZD_EduRecords GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_ZD_EduRecords();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_ZD_EduRecords_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00010980 File Offset: 0x0000EB80
		public DA_ZD_EduRecords DataRowToModel(DataRow row)
		{
			DA_ZD_EduRecords da_ZD_EduRecords = new DA_ZD_EduRecords();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_ZD_EduRecords.ID = new Guid(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					da_ZD_EduRecords.Name = row["Name"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_ZD_EduRecords.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_ZD_EduRecords.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_ZD_EduRecords.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_ZD_EduRecords.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_ZD_EduRecords.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_ZD_EduRecords.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_ZD_EduRecords;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00010BB0 File Offset: 0x0000EDB0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_ZD_EduRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00010C0C File Offset: 0x0000EE0C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_ZD_EduRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00010CA4 File Offset: 0x0000EEA4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_ZD_EduRecords ");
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

		// Token: 0x0600012A RID: 298 RVA: 0x00010D00 File Offset: 0x0000EF00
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
			stringBuilder.Append(")AS Row, T.*  from DA_ZD_EduRecords T ");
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
