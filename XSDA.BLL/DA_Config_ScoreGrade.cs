using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000005 RID: 5
	public class DA_Config_ScoreGrade
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000042E4 File Offset: 0x000024E4
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_Config_ScoreGrade_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004330 File Offset: 0x00002530
		public bool Add(DA_Config_ScoreGrade model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StartScore", SqlDbType.Int, 4),
				new SqlParameter("@EndScore", SqlDbType.Int, 4),
				new SqlParameter("@DisplayName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.StartScore;
			array[3].Value = model.EndScore;
			array[4].Value = model.DisplayName;
			array[5].Value = model.SchoolColumnPath;
			array[6].Value = model.ItemValue;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_Config_ScoreGrade_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004444 File Offset: 0x00002644
		public bool Update(DA_Config_ScoreGrade model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StartScore", SqlDbType.Int, 4),
				new SqlParameter("@EndScore", SqlDbType.Int, 4),
				new SqlParameter("@DisplayName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.StartScore;
			array[3].Value = model.EndScore;
			array[4].Value = model.DisplayName;
			array[5].Value = model.SchoolColumnPath;
			array[6].Value = model.ItemValue;
			DbHelperSQL.RunProcedure("UP_DA_Config_ScoreGrade_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004558 File Offset: 0x00002758
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_Config_ScoreGrade_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000045A8 File Offset: 0x000027A8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_Config_ScoreGrade ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000045F4 File Offset: 0x000027F4
		public DA_Config_ScoreGrade GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_Config_ScoreGrade();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_Config_ScoreGrade_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000467C File Offset: 0x0000287C
		public DA_Config_ScoreGrade DataRowToModel(DataRow row)
		{
			DA_Config_ScoreGrade da_Config_ScoreGrade = new DA_Config_ScoreGrade();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_Config_ScoreGrade.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_Config_ScoreGrade.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["StartScore"] != null && row["StartScore"].ToString() != "")
				{
					da_Config_ScoreGrade.StartScore = new int?(int.Parse(row["StartScore"].ToString()));
				}
				if (row["EndScore"] != null && row["EndScore"].ToString() != "")
				{
					da_Config_ScoreGrade.EndScore = new int?(int.Parse(row["EndScore"].ToString()));
				}
				if (row["DisplayName"] != null)
				{
					da_Config_ScoreGrade.DisplayName = row["DisplayName"].ToString();
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_Config_ScoreGrade.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["ItemValue"] != null)
				{
					da_Config_ScoreGrade.ItemValue = row["ItemValue"].ToString();
				}
			}
			return da_Config_ScoreGrade;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004820 File Offset: 0x00002A20
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,StartScore,EndScore,DisplayName,SchoolColumnPath,ItemValue ");
			stringBuilder.Append(" FROM DA_Config_ScoreGrade ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000487C File Offset: 0x00002A7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,StartScore,EndScore,DisplayName,SchoolColumnPath,ItemValue ");
			stringBuilder.Append(" FROM DA_Config_ScoreGrade ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004914 File Offset: 0x00002B14
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_Config_ScoreGrade ");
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

		// Token: 0x06000036 RID: 54 RVA: 0x00004970 File Offset: 0x00002B70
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
			stringBuilder.Append(")AS Row, T.*  from DA_Config_ScoreGrade T ");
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
