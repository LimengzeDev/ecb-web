using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000042 RID: 66
	public class JK_Areas : IJK_Areas
	{
		// Token: 0x060003BB RID: 955 RVA: 0x00042FEC File Offset: 0x000411EC
		public bool Exists(Guid Area_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Area_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Area_ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JK_Areas_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00043050 File Offset: 0x00041250
		public bool Add(JK_Areas model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Area_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Area_Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Area_Comment", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Area_Name;
			array[2].Value = model.Area_Comment;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			int num;
			DbHelperSQL.RunProcedure("UP_JK_Areas_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00043138 File Offset: 0x00041338
		public bool Update(JK_Areas model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Area_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Area_Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Area_Comment", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.Area_ID;
			array[1].Value = model.Area_Name;
			array[2].Value = model.Area_Comment;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			DbHelperSQL.RunProcedure("UP_JK_Areas_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00043224 File Offset: 0x00041424
		public bool Delete(Guid Area_ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Area_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Area_ID;
			DbHelperSQL.RunProcedure("UP_JK_Areas_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00043284 File Offset: 0x00041484
		public bool DeleteList(string Area_IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JK_Areas ");
			stringBuilder.Append(" where Area_ID in (" + Area_IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000432E0 File Offset: 0x000414E0
		public JK_Areas GetModel(Guid Area_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Area_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Area_ID;
			JK_Areas jk_Areas = new JK_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JK_Areas_GetModel", array, "ds", null);
			JK_Areas result;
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

		// Token: 0x060003C1 RID: 961 RVA: 0x0004337C File Offset: 0x0004157C
		public JK_Areas DataRowToModel(DataRow row)
		{
			JK_Areas jk_Areas = new JK_Areas();
			if (row != null)
			{
				if (row["Area_ID"] != null && row["Area_ID"].ToString() != "")
				{
					jk_Areas.Area_ID = new Guid(row["Area_ID"].ToString());
				}
				if (row["Area_Name"] != null)
				{
					jk_Areas.Area_Name = row["Area_Name"].ToString();
				}
				if (row["Area_Comment"] != null)
				{
					jk_Areas.Area_Comment = row["Area_Comment"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jk_Areas.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jk_Areas.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return jk_Areas;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000434C8 File Offset: 0x000416C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Area_ID,Area_Name,Area_Comment,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM JK_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00043530 File Offset: 0x00041730
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Area_ID,Area_Name,Area_Comment,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM JK_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000435DC File Offset: 0x000417DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JK_Areas ");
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

		// Token: 0x060003C5 RID: 965 RVA: 0x00043650 File Offset: 0x00041850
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
				stringBuilder.Append("order by T.Area_ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JK_Areas T ");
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
