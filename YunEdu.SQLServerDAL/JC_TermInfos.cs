using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200003A RID: 58
	public class JC_TermInfos : IJC_TermInfos
	{
		// Token: 0x06000324 RID: 804 RVA: 0x000365A0 File Offset: 0x000347A0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TermInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00036604 File Offset: 0x00034804
		public bool Add(JC_TermInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@TermName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@IsCurrentTerm", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.TermCode;
			array[3].Value = model.TermName;
			array[4].Value = model.BeginDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.IsCurrentTerm;
			array[7].Value = model.SchoolColumnPath;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.TypeCode;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TermInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00036798 File Offset: 0x00034998
		public bool Update(JC_TermInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@TermName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@IsCurrentTerm", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.TermCode;
			array[3].Value = model.TermName;
			array[4].Value = model.BeginDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.IsCurrentTerm;
			array[7].Value = model.SchoolColumnPath;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.TypeCode;
			DbHelperSQL.RunProcedure("UP_JC_TermInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00036930 File Offset: 0x00034B30
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TermInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00036990 File Offset: 0x00034B90
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TermInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000369EC File Offset: 0x00034BEC
		public JC_TermInfos GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TermInfos jc_TermInfos = new JC_TermInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TermInfos_GetModel", array, "ds", null);
			JC_TermInfos result;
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

		// Token: 0x0600032A RID: 810 RVA: 0x00036A88 File Offset: 0x00034C88
		public JC_TermInfos DataRowToModel(DataRow row)
		{
			JC_TermInfos jc_TermInfos = new JC_TermInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TermInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					jc_TermInfos.SchoolColumnId = int.Parse(row["SchoolColumnId"].ToString());
				}
				if (row["TermCode"] != null)
				{
					jc_TermInfos.TermCode = row["TermCode"].ToString();
				}
				if (row["TermName"] != null)
				{
					jc_TermInfos.TermName = row["TermName"].ToString();
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					jc_TermInfos.BeginDate = DateTime.Parse(row["BeginDate"].ToString());
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					jc_TermInfos.EndDate = DateTime.Parse(row["EndDate"].ToString());
				}
				if (row["IsCurrentTerm"] != null && row["IsCurrentTerm"].ToString() != "")
				{
					if (row["IsCurrentTerm"].ToString() == "1" || row["IsCurrentTerm"].ToString().ToLower() == "true")
					{
						jc_TermInfos.IsCurrentTerm = true;
					}
					else
					{
						jc_TermInfos.IsCurrentTerm = false;
					}
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_TermInfos.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_TermInfos.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					jc_TermInfos.TypeCode = row["TypeCode"].ToString();
				}
			}
			return jc_TermInfos;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00036D58 File Offset: 0x00034F58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,TermCode,'['+SchoolYear+']'+TermName FullTermName,TermName,BeginDate,EndDate,IsCurrentTerm,SchoolColumnPath,SchoolYear,TypeCode ");
			stringBuilder.Append(" FROM JC_TermInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00036DC0 File Offset: 0x00034FC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,TermCode,'['+SchoolYear+']'+TermName FullTermName,TermName,BeginDate,EndDate,IsCurrentTerm,SchoolColumnPath,SchoolYear,TypeCode ");
			stringBuilder.Append(" FROM JC_TermInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00036E6C File Offset: 0x0003506C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TermInfos ");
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

		// Token: 0x0600032E RID: 814 RVA: 0x00036EE0 File Offset: 0x000350E0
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
			stringBuilder.Append(")AS Row, T.*  from JC_TermInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00036FA4 File Offset: 0x000351A4
		public DataSet GetCurrentTerm(string SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT *,'['+SchoolYear+']'+TermName FullTermName FROM JC_TermInfos ");
			stringBuilder.Append(" WHERE IsCurrentTerm = 1 ");
			if (!string.IsNullOrEmpty(SchoolColumnId.Trim()))
			{
				stringBuilder.Append(" AND SchoolColumnId = " + SchoolColumnId);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00037004 File Offset: 0x00035204
		public bool Exists(int schoolColumnId, string schoolYear, string TypeCode, Guid termId)
		{
			string strSql = "select count(0) from JC_TermInfos where SchoolColumnId=@SchoolColumnId and SchoolYear=@SchoolYear and TypeCode=@TypeCode and ID<>@TermId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = schoolColumnId;
			array[1].Value = schoolYear;
			array[2].Value = TypeCode;
			array[3].Value = termId;
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000370A4 File Offset: 0x000352A4
		public DataSet GetHistoryList(int schoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT *,'['+SchoolYear+']'+TermName FullTermName FROM JC_TermInfos ");
			stringBuilder.Append(" WHERE SchoolColumnId=@SchoolColumnId ORDER BY SchoolYear DESC,TypeCode desc ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = schoolColumnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.OldConnection);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0003710C File Offset: 0x0003530C
		public DataSet GetTermList(int schoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT *,'['+SchoolYear+']'+TermName FullTermName FROM JC_TermInfos ");
			stringBuilder.Append(" WHERE SchoolColumnId=@SchoolColumnId ORDER BY SchoolYear DESC,TypeCode desc ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = schoolColumnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00037170 File Offset: 0x00035370
		public string GetTermName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TermName from JC_TermInfos where ID='" + id + "'");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.Rows[0][0].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}
	}
}
