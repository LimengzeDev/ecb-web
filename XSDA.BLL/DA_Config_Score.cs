using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000004 RID: 4
	public class DA_Config_Score
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00003BCC File Offset: 0x00001DCC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_Config_Score_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003C18 File Offset: 0x00001E18
		public bool Add(DA_Config_Score model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UsualScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@MidtermScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@FinalScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.UsualScorePercent;
			array[3].Value = model.MidtermScorePercent;
			array[4].Value = model.FinalScorePercent;
			array[5].Value = model.SchoolColumnPath;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_Config_Score_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003D10 File Offset: 0x00001F10
		public bool Update(DA_Config_Score model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UsualScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@MidtermScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@FinalScorePercent", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.UsualScorePercent;
			array[3].Value = model.MidtermScorePercent;
			array[4].Value = model.FinalScorePercent;
			array[5].Value = model.SchoolColumnPath;
			DbHelperSQL.RunProcedure("UP_DA_Config_Score_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003E0C File Offset: 0x0000200C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_Config_Score_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003E5C File Offset: 0x0000205C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_Config_Score ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003EA8 File Offset: 0x000020A8
		public DA_Config_Score GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_Config_Score();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_Config_Score_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003F30 File Offset: 0x00002130
		public DA_Config_Score DataRowToModel(DataRow row)
		{
			DA_Config_Score da_Config_Score = new DA_Config_Score();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_Config_Score.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_Config_Score.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["UsualScorePercent"] != null && row["UsualScorePercent"].ToString() != "")
				{
					da_Config_Score.UsualScorePercent = new int?(int.Parse(row["UsualScorePercent"].ToString()));
				}
				if (row["MidtermScorePercent"] != null && row["MidtermScorePercent"].ToString() != "")
				{
					da_Config_Score.MidtermScorePercent = new int?(int.Parse(row["MidtermScorePercent"].ToString()));
				}
				if (row["FinalScorePercent"] != null && row["FinalScorePercent"].ToString() != "")
				{
					da_Config_Score.FinalScorePercent = new int?(int.Parse(row["FinalScorePercent"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_Config_Score.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
			}
			return da_Config_Score;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000040D8 File Offset: 0x000022D8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,UsualScorePercent,MidtermScorePercent,FinalScorePercent,SchoolColumnPath ");
			stringBuilder.Append(" FROM DA_Config_Score ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004134 File Offset: 0x00002334
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,UsualScorePercent,MidtermScorePercent,FinalScorePercent,SchoolColumnPath ");
			stringBuilder.Append(" FROM DA_Config_Score ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000041CC File Offset: 0x000023CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_Config_Score ");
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

		// Token: 0x0600002A RID: 42 RVA: 0x00004228 File Offset: 0x00002428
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
			stringBuilder.Append(")AS Row, T.*  from DA_Config_Score T ");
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
