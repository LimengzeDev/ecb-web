using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000021 RID: 33
	public class JC_Salarys : IJC_Salarys
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0001C45C File Offset: 0x0001A65C
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Salarys_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0001C4C0 File Offset: 0x0001A6C0
		public bool Add(JC_Salarys model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SalaryYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@SalaryMonth", SqlDbType.NVarChar, 4),
				new SqlParameter("@SalaryTitle", SqlDbType.NVarChar, 100),
				new SqlParameter("@SalaryContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.DeptId;
			array[4].Value = model.DeptPath;
			array[5].Value = model.SalaryYear;
			array[6].Value = model.SalaryMonth;
			array[7].Value = model.SalaryTitle;
			array[8].Value = model.SalaryContent;
			array[9].Value = model.CreatDate;
			array[10].Value = model.CreatByUserId;
			array[11].Value = model.LastEditDate;
			array[12].Value = model.LastEditByUserId;
			array[13].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Salarys_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
		public bool Update(JC_Salarys model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SalaryYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@SalaryMonth", SqlDbType.NVarChar, 4),
				new SqlParameter("@SalaryTitle", SqlDbType.NVarChar, 100),
				new SqlParameter("@SalaryContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.DeptId;
			array[4].Value = model.DeptPath;
			array[5].Value = model.SalaryYear;
			array[6].Value = model.SalaryMonth;
			array[7].Value = model.SalaryTitle;
			array[8].Value = model.SalaryContent;
			array[9].Value = model.CreatDate;
			array[10].Value = model.CreatByUserId;
			array[11].Value = model.LastEditDate;
			array[12].Value = model.LastEditByUserId;
			array[13].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Salarys_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001C904 File Offset: 0x0001AB04
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_Salarys_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001C964 File Offset: 0x0001AB64
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Salarys ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
		public JC_Salarys GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_Salarys jc_Salarys = new JC_Salarys();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Salarys_GetModel", array, "ds", null);
			JC_Salarys result;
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

		// Token: 0x060001D0 RID: 464 RVA: 0x0001CA5C File Offset: 0x0001AC5C
		public JC_Salarys DataRowToModel(DataRow row)
		{
			JC_Salarys jc_Salarys = new JC_Salarys();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_Salarys.Id = new Guid(row["Id"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_Salarys.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Salarys.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					jc_Salarys.DeptId = new int?(int.Parse(row["DeptId"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					jc_Salarys.DeptPath = row["DeptPath"].ToString();
				}
				if (row["SalaryYear"] != null)
				{
					jc_Salarys.SalaryYear = row["SalaryYear"].ToString();
				}
				if (row["SalaryMonth"] != null)
				{
					jc_Salarys.SalaryMonth = row["SalaryMonth"].ToString();
				}
				if (row["SalaryTitle"] != null)
				{
					jc_Salarys.SalaryTitle = row["SalaryTitle"].ToString();
				}
				if (row["SalaryContent"] != null)
				{
					jc_Salarys.SalaryContent = row["SalaryContent"].ToString();
				}
				if (row["CreatDate"] != null && row["CreatDate"].ToString() != "")
				{
					jc_Salarys.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				if (row["CreatByUserId"] != null && row["CreatByUserId"].ToString() != "")
				{
					jc_Salarys.CreatByUserId = new Guid(row["CreatByUserId"].ToString());
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_Salarys.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditByUserId"] != null && row["LastEditByUserId"].ToString() != "")
				{
					jc_Salarys.LastEditByUserId = new Guid(row["LastEditByUserId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_Salarys.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Salarys;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0001CDF4 File Offset: 0x0001AFF4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,SchoolColumnID,SchoolColumnPath,DeptId,DeptPath,SalaryYear,SalaryMonth,SalaryTitle,SalaryContent,CreatDate,CreatByUserId,LastEditDate,LastEditByUserId,SchoolYear ");
			stringBuilder.Append(" FROM JC_Salarys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001CE5C File Offset: 0x0001B05C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,SchoolColumnID,SchoolColumnPath,DeptId,DeptPath,SalaryYear,SalaryMonth,SalaryTitle,SalaryContent,CreatDate,CreatByUserId,LastEditDate,LastEditByUserId,SchoolYear ");
			stringBuilder.Append(" FROM JC_Salarys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001CF08 File Offset: 0x0001B108
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Salarys ");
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

		// Token: 0x060001D4 RID: 468 RVA: 0x0001CF7C File Offset: 0x0001B17C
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
			stringBuilder.Append(")AS Row, T.*  from JC_Salarys T ");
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
