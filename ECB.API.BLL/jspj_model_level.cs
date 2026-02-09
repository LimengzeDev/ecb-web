using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200005E RID: 94
	public class jspj_model_level
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x0005FE6C File Offset: 0x0005E06C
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

		// Token: 0x06000653 RID: 1619 RVA: 0x0005FED0 File Offset: 0x0005E0D0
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

		// Token: 0x06000654 RID: 1620 RVA: 0x0005FFE0 File Offset: 0x0005E1E0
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

		// Token: 0x06000655 RID: 1621 RVA: 0x000600F4 File Offset: 0x0005E2F4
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

		// Token: 0x06000656 RID: 1622 RVA: 0x00060154 File Offset: 0x0005E354
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_model_level ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000601B0 File Offset: 0x0005E3B0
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

		// Token: 0x06000658 RID: 1624 RVA: 0x0006024C File Offset: 0x0005E44C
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

		// Token: 0x06000659 RID: 1625 RVA: 0x00060408 File Offset: 0x0005E608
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

		// Token: 0x0600065A RID: 1626 RVA: 0x00060470 File Offset: 0x0005E670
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

		// Token: 0x0600065B RID: 1627 RVA: 0x0006051C File Offset: 0x0005E71C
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

		// Token: 0x0600065C RID: 1628 RVA: 0x00060590 File Offset: 0x0005E790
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
