using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200005B RID: 91
	public class JC_TermInfos
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x0005D190 File Offset: 0x0005B390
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

		// Token: 0x06000624 RID: 1572 RVA: 0x0005D1F4 File Offset: 0x0005B3F4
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

		// Token: 0x06000625 RID: 1573 RVA: 0x0005D388 File Offset: 0x0005B588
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

		// Token: 0x06000626 RID: 1574 RVA: 0x0005D520 File Offset: 0x0005B720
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

		// Token: 0x06000627 RID: 1575 RVA: 0x0005D580 File Offset: 0x0005B780
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TermInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0005D5DC File Offset: 0x0005B7DC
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

		// Token: 0x06000629 RID: 1577 RVA: 0x0005D678 File Offset: 0x0005B878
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

		// Token: 0x0600062A RID: 1578 RVA: 0x0005D948 File Offset: 0x0005BB48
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

		// Token: 0x0600062B RID: 1579 RVA: 0x0005D9B0 File Offset: 0x0005BBB0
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

		// Token: 0x0600062C RID: 1580 RVA: 0x0005DA5C File Offset: 0x0005BC5C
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

		// Token: 0x0600062D RID: 1581 RVA: 0x0005DAD0 File Offset: 0x0005BCD0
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

		// Token: 0x0600062E RID: 1582 RVA: 0x0005DB94 File Offset: 0x0005BD94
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

		// Token: 0x0600062F RID: 1583 RVA: 0x0005DBF4 File Offset: 0x0005BDF4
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

		// Token: 0x06000630 RID: 1584 RVA: 0x0005DC94 File Offset: 0x0005BE94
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

		// Token: 0x06000631 RID: 1585 RVA: 0x0005DCF8 File Offset: 0x0005BEF8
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

		// Token: 0x06000632 RID: 1586 RVA: 0x0005DD7C File Offset: 0x0005BF7C
		public JC_TermInfos GetCurTerm(int SchoolColumnId)
		{
			DataSet currentTerm = this.GetCurrentTerm(SchoolColumnId.ToString());
			JC_TermInfos result = null;
			if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(currentTerm.Tables[0].Rows[0]);
			}
			return result;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0005DDF4 File Offset: 0x0005BFF4
		public DataSet GetList(int columnId)
		{
			string sqlstring = "select * from JC_TermInfos where SchoolColumnId=@SchoolColumnId and SchoolYear=(select top 1 SchoolYear from JC_TermInfos where SchoolColumnId=@SchoolColumnId and IsCurrentTerm=1) order by TypeCode";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, null);
		}
	}
}
