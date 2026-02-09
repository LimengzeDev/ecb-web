using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000089 RID: 137
	public class wpsl_goods_type
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x000953A8 File Offset: 0x000935A8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "wpsl_goods_type");
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x000953CC File Offset: 0x000935CC
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_type");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00095430 File Offset: 0x00093630
		public int Add(wpsl_goods_type model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 150),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.TypeName;
			array[1].Value = model.ParentId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Direction = ParameterDirection.Output;
			DbHelperSQL.RunProcedure("UP_wpsl_goods_type_ADD", array, null);
			return (int)((array[4].Value.ToString() == "") ? 0 : array[4].Value);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0009552C File Offset: 0x0009372C
		public bool Update(wpsl_goods_type model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_goods_type set ");
			stringBuilder.Append("TypeName=@TypeName,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("TypeDepth=@TypeDepth,");
			stringBuilder.Append("TypePath=@TypePath,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 150),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@TypeDepth", SqlDbType.Int, 4),
				new SqlParameter("@TypePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.TypeName;
			array[1].Value = model.ParentId;
			array[2].Value = model.TypeDepth;
			array[3].Value = model.TypePath;
			array[4].Value = model.SortId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00095700 File Offset: 0x00093900
		public bool Delete(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = 0;
			DbHelperSQL.RunProcedure("UP_wpsl_goods_type_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00095750 File Offset: 0x00093950
		public wpsl_goods_type GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,TypeName,ParentId,TypeDepth,TypePath,SortId,ColumnId,ColumnPath from wpsl_goods_type ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			wpsl_goods_type wpsl_goods_type = new wpsl_goods_type();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_goods_type result;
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

		// Token: 0x060008E9 RID: 2281 RVA: 0x00095808 File Offset: 0x00093A08
		public wpsl_goods_type DataRowToModel(DataRow row)
		{
			wpsl_goods_type wpsl_goods_type = new wpsl_goods_type();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_goods_type.Id = int.Parse(row["Id"].ToString());
				}
				if (row["TypeName"] != null)
				{
					wpsl_goods_type.TypeName = row["TypeName"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					wpsl_goods_type.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["TypeDepth"] != null && row["TypeDepth"].ToString() != "")
				{
					wpsl_goods_type.TypeDepth = new int?(int.Parse(row["TypeDepth"].ToString()));
				}
				if (row["TypePath"] != null)
				{
					wpsl_goods_type.TypePath = row["TypePath"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					wpsl_goods_type.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_goods_type.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_goods_type.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_goods_type;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00095A54 File Offset: 0x00093C54
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,TypeName,ParentId,TypeDepth,TypePath,SortId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_goods_type ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00095ABC File Offset: 0x00093CBC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,TypeName,ParentId,TypeDepth,TypePath,SortId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_goods_type ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00095B68 File Offset: 0x00093D68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods_type ");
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

		// Token: 0x060008ED RID: 2285 RVA: 0x00095BDC File Offset: 0x00093DDC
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_goods_type T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00095CA0 File Offset: 0x00093EA0
		public void MoveUp(int id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = id;
			int num = 0;
			DbHelperSQL.RunProcedure("UP_wpsl_goods_type_moveup", array, out num, null);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00095CE8 File Offset: 0x00093EE8
		public void Movedown(int id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = id;
			int num = 0;
			DbHelperSQL.RunProcedure("UP_wpsl_goods_type_movedown", array, out num, null);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00095D30 File Offset: 0x00093F30
		public bool ExistChild(int id)
		{
			string sqlstring = "SELECT COUNT(Id) FROM dbo.wpsl_goods_type WHERE ParentId=@ParentId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentId", SqlDbType.Int, 4)
			};
			array[0].Value = id;
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			return single != null && Convert.ToInt32(single) > 0;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00095D98 File Offset: 0x00093F98
		public bool ExistGoods(int columnId, int typId)
		{
			string sqlstring = "SELECT COUNT(1) FROM dbo.wpsl_goods WHERE ColumnId=@ColumnId and TypeId=@TypeId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = typId;
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			return single != null && Convert.ToInt32(single) > 0;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00095E20 File Offset: 0x00094020
		public DataSet GetTypesByDepth(int columnId, int typeDepth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TypePath,TypeName FROM wpsl_goods_type where ColumnId=@ColumnId and TypeDepth=@TypeDepth");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeDepth", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = typeDepth;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00095E98 File Offset: 0x00094098
		public bool Exists(int columnId, string typeName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods_type");
			stringBuilder.Append(" where ColumnId=@ColumnId and TypeName=@TypeName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 150)
			};
			array[0].Value = columnId;
			array[1].Value = typeName;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
