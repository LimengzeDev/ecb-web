using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001C RID: 28
	public class JC_HomeworkUser : IJC_HomeworkUser
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00018478 File Offset: 0x00016678
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_HomeworkUser_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000184DC File Offset: 0x000166DC
		public bool Add(JC_HomeworkUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_HomeworkUser]");
			stringBuilder.AppendLine("([ID],[HomeworkID],[UserID],[Status],[Remark],[FinishDate],[SchoolColumnID],[SchoolColumnPath],[SchoolYear])");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"VALUES(NEWID(),'",
				model.HomeworkID,
				"','",
				model.UserID,
				"','",
				model.Status,
				"','",
				model.Remark,
				"','",
				model.FinishDate,
				"',",
				model.SchoolColumnID,
				",'",
				model.SchoolColumnPath,
				"','",
				model.SchoolYear,
				"')"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000185F0 File Offset: 0x000167F0
		public bool Update(JC_HomeworkUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_HomeworkUser]");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"SET [HomeworkID] = '",
				model.HomeworkID,
				"',[UserID] = '",
				model.UserID,
				"',[Status] = '",
				model.Status,
				"',[Remark] = '",
				model.Remark,
				"',[FinishDate] = '",
				model.FinishDate,
				"',[SchoolColumnID] = ",
				model.SchoolColumnID,
				",[SchoolColumnPath] = '",
				model.SchoolColumnPath,
				"',[SchoolYear] = '",
				model.SchoolYear,
				"'"
			}));
			stringBuilder.AppendLine("WHERE ID='" + model.ID + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00018718 File Offset: 0x00016918
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_HomeworkUser_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00018778 File Offset: 0x00016978
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_HomeworkUser ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000187D4 File Offset: 0x000169D4
		public JC_HomeworkUser GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_HomeworkUser jc_HomeworkUser = new JC_HomeworkUser();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_HomeworkUser_GetModel", array, "ds", null);
			JC_HomeworkUser result;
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

		// Token: 0x06000189 RID: 393 RVA: 0x00018870 File Offset: 0x00016A70
		public JC_HomeworkUser DataRowToModel(DataRow row)
		{
			JC_HomeworkUser jc_HomeworkUser = new JC_HomeworkUser();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_HomeworkUser.ID = new Guid(row["ID"].ToString());
				}
				if (row["HomeworkID"] != null && row["HomeworkID"].ToString() != "")
				{
					jc_HomeworkUser.HomeworkID = new Guid(row["HomeworkID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_HomeworkUser.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["Status"] != null)
				{
					jc_HomeworkUser.Status = row["Status"].ToString();
				}
				if (row["Remark"] != null)
				{
					jc_HomeworkUser.Remark = row["Remark"].ToString();
				}
				if (row["FinishDate"] != null && row["FinishDate"].ToString() != "")
				{
					jc_HomeworkUser.FinishDate = new DateTime?(DateTime.Parse(row["FinishDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_HomeworkUser.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_HomeworkUser;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00018A5C File Offset: 0x00016C5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_HomeworkUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00018AC4 File Offset: 0x00016CC4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_HomeworkUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00018B70 File Offset: 0x00016D70
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_HomeworkUser ");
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

		// Token: 0x0600018D RID: 397 RVA: 0x00018BE4 File Offset: 0x00016DE4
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
			stringBuilder.Append(")AS Row, T.*  from JC_HomeworkUser T ");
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
