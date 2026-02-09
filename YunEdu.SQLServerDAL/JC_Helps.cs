using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000018 RID: 24
	public class JC_Helps : IJC_Helps
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00014B20 File Offset: 0x00012D20
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Helps_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00014B84 File Offset: 0x00012D84
		public bool Add(JC_Helps model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ModuleId;
			array[2].Value = model.HelpContent;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.RoleId;
			array[6].Value = model.HelpImg;
			array[7].Value = model.HelpUrl;
			DbHelperSQL.RunProcedure("UP_JC_Helps_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00014CD8 File Offset: 0x00012ED8
		public bool Update(JC_Helps model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ModuleId;
			array[2].Value = model.HelpContent;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.RoleId;
			array[6].Value = model.HelpImg;
			array[7].Value = model.HelpUrl;
			DbHelperSQL.RunProcedure("UP_JC_Helps_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00014E2C File Offset: 0x0001302C
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_Helps_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00014E8C File Offset: 0x0001308C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Helps ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00014EE8 File Offset: 0x000130E8
		public JC_Helps GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_Helps jc_Helps = new JC_Helps();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Helps_GetModel", array, "ds", null);
			JC_Helps result;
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

		// Token: 0x06000150 RID: 336 RVA: 0x00014F84 File Offset: 0x00013184
		public JC_Helps DataRowToModel(DataRow row)
		{
			JC_Helps jc_Helps = new JC_Helps();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_Helps.Id = new Guid(row["Id"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					jc_Helps.ModuleId = row["ModuleId"].ToString();
				}
				if (row["HelpContent"] != null)
				{
					jc_Helps.HelpContent = row["HelpContent"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_Helps.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_Helps.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					jc_Helps.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["HelpImg"] != null)
				{
					jc_Helps.HelpImg = row["HelpImg"].ToString();
				}
				if (row["HelpUrl"] != null)
				{
					jc_Helps.HelpUrl = row["HelpUrl"].ToString();
				}
			}
			return jc_Helps;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001519C File Offset: 0x0001339C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ModuleId,HelpContent,LastEditDate,LastEditBy,RoleId,HelpImg,HelpUrl ");
			stringBuilder.Append(" FROM JC_Helps ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00015204 File Offset: 0x00013404
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ModuleId,HelpContent,LastEditDate,LastEditBy,RoleId,HelpImg,HelpUrl ");
			stringBuilder.Append(" FROM JC_Helps ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000152B0 File Offset: 0x000134B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Helps ");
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

		// Token: 0x06000154 RID: 340 RVA: 0x00015324 File Offset: 0x00013524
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Helps T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000153E8 File Offset: 0x000135E8
		public bool Exists(string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ModuleId;
			string strSql = "select count(0) FROM JC_Helps where ModuleId=@ModuleId";
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001542C File Offset: 0x0001362C
		public bool Exists(string ModuleId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = RoleId;
			string strSql = "select count(0) FROM JC_Helps where ModuleId=@ModuleId and RoleId=@RoleId";
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00015490 File Offset: 0x00013690
		public JC_Helps GetModel(string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ModuleId;
			JC_Helps jc_Helps = new JC_Helps();
			string sqlstring = "select * FROM JC_Helps where ModuleId=@ModuleId ";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Helps result;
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

		// Token: 0x06000158 RID: 344 RVA: 0x00015528 File Offset: 0x00013728
		public JC_Helps GetModel(string ModuleId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = RoleId;
			JC_Helps jc_Helps = new JC_Helps();
			string sqlstring = "select * FROM JC_Helps where ModuleId=@ModuleId and RoleId = @RoleId ";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Helps result;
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
	}
}
