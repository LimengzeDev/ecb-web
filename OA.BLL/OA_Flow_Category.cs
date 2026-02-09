using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000016 RID: 22
	public class OA_Flow_Category
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00010C17 File Offset: 0x0000EE17
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "OA_Flow_Category");
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00010C28 File Offset: 0x0000EE28
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_Category");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00010C88 File Offset: 0x0000EE88
		public int Add(OA_Flow_Category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_Category(");
			stringBuilder.Append("value,code)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@value,@code)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@value", SqlDbType.NVarChar, 20),
				new SqlParameter("@code", SqlDbType.NVarChar, 2)
			};
			array[0].Value = model.value;
			array[1].Value = model.code;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00010D38 File Offset: 0x0000EF38
		public bool Update(OA_Flow_Category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_Category set ");
			stringBuilder.Append("value=@value,");
			stringBuilder.Append("code=@code");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@value", SqlDbType.NVarChar, 20),
				new SqlParameter("@code", SqlDbType.NVarChar, 2),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.value;
			array[1].Value = model.code;
			array[2].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_Category ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00010E60 File Offset: 0x0000F060
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_Category ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00010EAC File Offset: 0x0000F0AC
		public OA_Flow_Category GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,value,code from OA_Flow_Category ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new OA_Flow_Category();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00010F4C File Offset: 0x0000F14C
		public OA_Flow_Category DataRowToModel(DataRow row)
		{
			OA_Flow_Category oa_Flow_Category = new OA_Flow_Category();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_Category.Id = int.Parse(row["Id"].ToString());
				}
				if (row["value"] != null)
				{
					oa_Flow_Category.value = row["value"].ToString();
				}
				if (row["code"] != null)
				{
					oa_Flow_Category.code = row["code"].ToString();
				}
			}
			return oa_Flow_Category;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,value,code ");
			stringBuilder.Append(" FROM OA_Flow_Category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0001104C File Offset: 0x0000F24C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,value,code ");
			stringBuilder.Append(" FROM OA_Flow_Category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_Category ");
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

		// Token: 0x06000101 RID: 257 RVA: 0x00011140 File Offset: 0x0000F340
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
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_Category T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000111F4 File Offset: 0x0000F3F4
		public OA_Flow_Category GetModelByCode(string code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,value,code from OA_Flow_Category ");
			stringBuilder.Append(" where code=@code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@code", SqlDbType.NVarChar, 2)
			};
			array[0].Value = code;
			new OA_Flow_Category();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
