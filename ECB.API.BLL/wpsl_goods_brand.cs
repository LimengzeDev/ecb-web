using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000087 RID: 135
	public class wpsl_goods_brand
	{
		// Token: 0x060008BF RID: 2239 RVA: 0x000933BC File Offset: 0x000915BC
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "wpsl_goods_brand");
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000933E0 File Offset: 0x000915E0
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_brand");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00093444 File Offset: 0x00091644
		public bool Add(wpsl_goods_brand model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 150),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ParameterDirection.Output;
			array[1].Value = model.BrandName;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			object obj = DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0009353C File Offset: 0x0009173C
		public bool Update(wpsl_goods_brand model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_goods_brand set ");
			stringBuilder.Append("BrandName=@BrandName,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("BrandDepth=@BrandDepth,");
			stringBuilder.Append("BrandPath=@BrandPath,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 150),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@BrandDepth", SqlDbType.Int, 4),
				new SqlParameter("@BrandPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.BrandName;
			array[1].Value = model.ParentId;
			array[2].Value = model.BrandDepth;
			array[3].Value = model.BrandPath;
			array[4].Value = model.SortId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00093710 File Offset: 0x00091910
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_brand ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0009378C File Offset: 0x0009198C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_brand ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000937E8 File Offset: 0x000919E8
		public wpsl_goods_brand GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,BrandName,ParentId,BrandDepth,BrandPath,SortId,ColumnId,ColumnPath from wpsl_goods_brand ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			wpsl_goods_brand wpsl_goods_brand = new wpsl_goods_brand();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_goods_brand result;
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

		// Token: 0x060008C6 RID: 2246 RVA: 0x000938A0 File Offset: 0x00091AA0
		public wpsl_goods_brand DataRowToModel(DataRow row)
		{
			wpsl_goods_brand wpsl_goods_brand = new wpsl_goods_brand();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_goods_brand.Id = int.Parse(row["Id"].ToString());
				}
				if (row["BrandName"] != null)
				{
					wpsl_goods_brand.BrandName = row["BrandName"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					wpsl_goods_brand.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["BrandDepth"] != null && row["BrandDepth"].ToString() != "")
				{
					wpsl_goods_brand.BrandDepth = new int?(int.Parse(row["BrandDepth"].ToString()));
				}
				if (row["BrandPath"] != null)
				{
					wpsl_goods_brand.BrandPath = row["BrandPath"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					wpsl_goods_brand.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_goods_brand.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_goods_brand.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_goods_brand;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00093AEC File Offset: 0x00091CEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,BrandName,ParentId,BrandDepth,BrandPath,SortId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_goods_brand ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00093B54 File Offset: 0x00091D54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,BrandName,ParentId,BrandDepth,BrandPath,SortId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_goods_brand ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00093C00 File Offset: 0x00091E00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods_brand ");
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

		// Token: 0x060008CA RID: 2250 RVA: 0x00093C74 File Offset: 0x00091E74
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_goods_brand T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00093D38 File Offset: 0x00091F38
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_moveup", parameters, null);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00093D74 File Offset: 0x00091F74
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_movedown", parameters, null);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00093DB0 File Offset: 0x00091FB0
		public DataSet GetTypesByDepth(int columnId, int brandDepth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select BrandPath,BrandName FROM wpsl_goods_brand where ColumnId=@ColumnId and brandDepth=@brandDepth");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@brandDepth", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = brandDepth;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00093E28 File Offset: 0x00092028
		public bool ExistsbyBname(int columnId, string BrandName, int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_brand");
			stringBuilder.Append(" where ColumnId=@ColumnId and BrandName=@BrandName and Id!=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 150),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = BrandName;
			array[2].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00093EC8 File Offset: 0x000920C8
		public bool Exists(int columnId, string BrandName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_brand");
			stringBuilder.Append(" where ColumnId=@ColumnId and BrandName=@BrandName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 150)
			};
			array[0].Value = columnId;
			array[1].Value = BrandName;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
