using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000023 RID: 35
	public class JC_SchoolConfig : IJC_SchoolConfig
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x0001D844 File Offset: 0x0001BA44
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolConfig_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001D8A8 File Offset: 0x0001BAA8
		public bool Add(JC_SchoolConfig model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.NVarChar, 20),
				new SqlParameter("@DisplayField", SqlDbType.NVarChar, -1),
				new SqlParameter("@EnterSchoolYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@MaxStudentNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.DisplayField;
			array[3].Value = model.EnterSchoolYear;
			array[4].Value = model.MaxStudentNum;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolConfig_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001D98C File Offset: 0x0001BB8C
		public bool Update(JC_SchoolConfig model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.NVarChar, 20),
				new SqlParameter("@DisplayField", SqlDbType.NVarChar, -1),
				new SqlParameter("@EnterSchoolYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@MaxStudentNum", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.DisplayField;
			array[3].Value = model.EnterSchoolYear;
			array[4].Value = model.MaxStudentNum;
			DbHelperSQL.RunProcedure("UP_JC_SchoolConfig_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001DA74 File Offset: 0x0001BC74
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolConfig_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0001DAD4 File Offset: 0x0001BCD4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001DB30 File Offset: 0x0001BD30
		public JC_SchoolConfig GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolConfig jc_SchoolConfig = new JC_SchoolConfig();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolConfig_GetModel", array, "ds", null);
			JC_SchoolConfig result;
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

		// Token: 0x060001E8 RID: 488 RVA: 0x0001DBCC File Offset: 0x0001BDCC
		public JC_SchoolConfig DataRowToModel(DataRow row)
		{
			JC_SchoolConfig jc_SchoolConfig = new JC_SchoolConfig();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SchoolConfig.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null)
				{
					jc_SchoolConfig.ColumnID = row["ColumnID"].ToString();
				}
				if (row["DisplayField"] != null)
				{
					jc_SchoolConfig.DisplayField = row["DisplayField"].ToString();
				}
				if (row["EnterSchoolYear"] != null)
				{
					jc_SchoolConfig.EnterSchoolYear = row["EnterSchoolYear"].ToString();
				}
				if (row["MaxStudentNum"] != null && row["MaxStudentNum"].ToString() != "")
				{
					jc_SchoolConfig.MaxStudentNum = new int?(int.Parse(row["MaxStudentNum"].ToString()));
				}
			}
			return jc_SchoolConfig;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001DD18 File Offset: 0x0001BF18
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,DisplayField,EnterSchoolYear,MaxStudentNum ");
			stringBuilder.Append(" FROM JC_SchoolConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001DD80 File Offset: 0x0001BF80
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,DisplayField,EnterSchoolYear,MaxStudentNum ");
			stringBuilder.Append(" FROM JC_SchoolConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001DE2C File Offset: 0x0001C02C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolConfig ");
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

		// Token: 0x060001EC RID: 492 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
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
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0001DF64 File Offset: 0x0001C164
		public JC_SchoolConfig GetModel(string columnId, string enterSchoolYear)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EnterSchoolYear", SqlDbType.NVarChar, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = enterSchoolYear;
			array[1].Value = columnId;
			string sqlstring = "SELECT * FROM JC_SchoolConfig a WHERE a.ColumnID=@ColumnId AND a.EnterSchoolYear=@EnterSchoolYear";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_SchoolConfig result;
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
