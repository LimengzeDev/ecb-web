using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x0200000E RID: 14
	public class wpsl_goods_brand
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x0000B8CC File Offset: 0x00009ACC
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "wpsl_goods_brand");
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000B8E0 File Offset: 0x00009AE0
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

		// Token: 0x060000B6 RID: 182 RVA: 0x0000B940 File Offset: 0x00009B40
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
			DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000BA14 File Offset: 0x00009C14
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

		// Token: 0x060000B8 RID: 184 RVA: 0x0000BBC4 File Offset: 0x00009DC4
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

		// Token: 0x060000B9 RID: 185 RVA: 0x0000BC2C File Offset: 0x00009E2C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods_brand ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000BC78 File Offset: 0x00009E78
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
			new wpsl_goods_brand();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000BD18 File Offset: 0x00009F18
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

		// Token: 0x060000BC RID: 188 RVA: 0x0000BF04 File Offset: 0x0000A104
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

		// Token: 0x060000BD RID: 189 RVA: 0x0000BF60 File Offset: 0x0000A160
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

		// Token: 0x060000BE RID: 190 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods_brand ");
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

		// Token: 0x060000BF RID: 191 RVA: 0x0000C054 File Offset: 0x0000A254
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

		// Token: 0x060000C0 RID: 192 RVA: 0x0000C108 File Offset: 0x0000A308
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_moveup", parameters, null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000C140 File Offset: 0x0000A340
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_wpsl_goods_brand_movedown", parameters, null);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000C178 File Offset: 0x0000A378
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

		// Token: 0x060000C3 RID: 195 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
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

		// Token: 0x060000C4 RID: 196 RVA: 0x0000C280 File Offset: 0x0000A480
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
