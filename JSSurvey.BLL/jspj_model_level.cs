using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using JSSurvey.Model;
using YunEdu.DBUtility;

namespace JSSurvey.BLL
{
	// Token: 0x02000003 RID: 3
	public class jspj_model_level
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002650 File Offset: 0x00000850
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_jspj_model_level_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000026B4 File Offset: 0x000008B4
		public bool Add(jspj_model_level model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Icon", SqlDbType.NVarChar, 255),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ModelId;
			array[2].Value = model.Name;
			array[3].Value = model.Score;
			array[4].Value = model.Icon;
			array[5].Value = model.SortId;
			int num;
			DbHelperSQL.RunProcedure("UP_jspj_model_level_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000027C4 File Offset: 0x000009C4
		public bool Update(jspj_model_level model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModelId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Icon", SqlDbType.NVarChar, 255),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ModelId;
			array[2].Value = model.Name;
			array[3].Value = model.Score;
			array[4].Value = model.Icon;
			array[5].Value = model.SortId;
			DbHelperSQL.RunProcedure("UP_jspj_model_level_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000028D8 File Offset: 0x00000AD8
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_jspj_model_level_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002938 File Offset: 0x00000B38
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_model_level ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002994 File Offset: 0x00000B94
		public jspj_model_level GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			jspj_model_level jspj_model_level = new jspj_model_level();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_jspj_model_level_GetModel", array, "ds", null);
			jspj_model_level result;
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

		// Token: 0x06000015 RID: 21 RVA: 0x00002A30 File Offset: 0x00000C30
		public jspj_model_level DataRowToModel(DataRow row)
		{
			jspj_model_level jspj_model_level = new jspj_model_level();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jspj_model_level.Id = new Guid(row["Id"].ToString());
				}
				if (row["ModelId"] != null && row["ModelId"].ToString() != "")
				{
					jspj_model_level.ModelId = new Guid(row["ModelId"].ToString());
				}
				if (row["Name"] != null)
				{
					jspj_model_level.Name = row["Name"].ToString();
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					jspj_model_level.Score = int.Parse(row["Score"].ToString());
				}
				if (row["Icon"] != null)
				{
					jspj_model_level.Icon = row["Icon"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					jspj_model_level.SortId = int.Parse(row["SortId"].ToString());
				}
			}
			return jspj_model_level;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002BEC File Offset: 0x00000DEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ModelId,Name,Score,Icon,SortId ");
			stringBuilder.Append(" FROM jspj_model_level ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002C54 File Offset: 0x00000E54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ModelId,Name,Score,Icon,SortId ");
			stringBuilder.Append(" FROM jspj_model_level ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002D00 File Offset: 0x00000F00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM jspj_model_level ");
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002D74 File Offset: 0x00000F74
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
			stringBuilder.Append(")AS Row, T.*  from jspj_model_level T ");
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
