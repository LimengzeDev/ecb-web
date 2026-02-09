using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000022 RID: 34
	public class JC_SchoolCalendar : IJC_SchoolCalendar
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x0001D04C File Offset: 0x0001B24C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolCalendar_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
		public bool Add(JC_SchoolCalendar model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.Contents;
			array[4].Value = model.LastEditDate;
			array[5].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolCalendar_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0001D1BC File Offset: 0x0001B3BC
		public bool Update(JC_SchoolCalendar model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.Contents;
			array[4].Value = model.LastEditDate;
			array[5].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_JC_SchoolCalendar_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001D2CC File Offset: 0x0001B4CC
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolCalendar_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001D32C File Offset: 0x0001B52C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolCalendar ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0001D388 File Offset: 0x0001B588
		public JC_SchoolCalendar GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolCalendar jc_SchoolCalendar = new JC_SchoolCalendar();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolCalendar_GetModel", array, "ds", null);
			JC_SchoolCalendar result;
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

		// Token: 0x060001DC RID: 476 RVA: 0x0001D424 File Offset: 0x0001B624
		public JC_SchoolCalendar DataRowToModel(DataRow row)
		{
			JC_SchoolCalendar jc_SchoolCalendar = new JC_SchoolCalendar();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SchoolCalendar.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_SchoolCalendar.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_SchoolCalendar.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["Contents"] != null)
				{
					jc_SchoolCalendar.Contents = row["Contents"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_SchoolCalendar.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_SchoolCalendar.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return jc_SchoolCalendar;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,Contents,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_SchoolCalendar ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001D654 File Offset: 0x0001B854
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,Contents,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_SchoolCalendar ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0001D700 File Offset: 0x0001B900
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolCalendar ");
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

		// Token: 0x060001E0 RID: 480 RVA: 0x0001D774 File Offset: 0x0001B974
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
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolCalendar T ");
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
