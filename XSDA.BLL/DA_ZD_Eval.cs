using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000018 RID: 24
	public class DA_ZD_Eval
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00010DBC File Offset: 0x0000EFBC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_ZD_Eval_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00010E08 File Offset: 0x0000F008
		public bool Add(DA_ZD_Eval model)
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
			DbHelperSQL.RunProcedure("UP_DA_ZD_Eval_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00010F44 File Offset: 0x0000F144
		public bool Update(DA_ZD_Eval model)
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
			DbHelperSQL.RunProcedure("UP_DA_ZD_Eval_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00011084 File Offset: 0x0000F284
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_ZD_Eval_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000110D4 File Offset: 0x0000F2D4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_ZD_Eval ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00011120 File Offset: 0x0000F320
		public DA_ZD_Eval GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_ZD_Eval();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_ZD_Eval_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000111A8 File Offset: 0x0000F3A8
		public DA_ZD_Eval DataRowToModel(DataRow row)
		{
			DA_ZD_Eval da_ZD_Eval = new DA_ZD_Eval();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_ZD_Eval.ID = new Guid(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					da_ZD_Eval.Name = row["Name"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_ZD_Eval.SchoolColumnId = int.Parse(row["SchoolColumnId"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_ZD_Eval.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_ZD_Eval.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_ZD_Eval.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_ZD_Eval.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_ZD_Eval.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_ZD_Eval;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000113D0 File Offset: 0x0000F5D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_Eval ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0001142C File Offset: 0x0000F62C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_Eval ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000114C4 File Offset: 0x0000F6C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_ZD_Eval ");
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

		// Token: 0x06000136 RID: 310 RVA: 0x00011520 File Offset: 0x0000F720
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
			stringBuilder.Append(")AS Row, T.*  from DA_ZD_Eval T ");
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
