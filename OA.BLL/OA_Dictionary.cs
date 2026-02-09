using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000052 RID: 82
	public class OA_Dictionary
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x00048180 File Offset: 0x00046380
		public bool Add(OA_Dictionary model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Dictionary(");
			stringBuilder.Append("DictionaryId,DictTypeId,DictText,DictValue,DictTextOrder,DictParentValue,DictDepth)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@DictionaryId,@DictTypeId,@DictText,@DictValue,@DictTextOrder,@DictParentValue,@DictDepth)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 100),
				new SqlParameter("@DictValue", SqlDbType.Int, 4),
				new SqlParameter("@DictTextOrder", SqlDbType.Int, 4),
				new SqlParameter("@DictParentValue", SqlDbType.Int, 4),
				new SqlParameter("@DictDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.DictionaryId;
			array[1].Value = model.DictTypeId;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			array[4].Value = model.DictTextOrder;
			array[5].Value = model.DictParentValue;
			array[6].Value = model.DictDepth;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x000482CC File Offset: 0x000464CC
		public bool Update(OA_Dictionary model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Dictionary set ");
			stringBuilder.Append("DictionaryId=@DictionaryId,");
			stringBuilder.Append("DictTypeId=@DictTypeId,");
			stringBuilder.Append("DictText=@DictText,");
			stringBuilder.Append("DictValue=@DictValue,");
			stringBuilder.Append("DictTextOrder=@DictTextOrder,");
			stringBuilder.Append("DictParentValue=@DictParentValue,");
			stringBuilder.Append("DictDepth=@DictDepth");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 100),
				new SqlParameter("@DictValue", SqlDbType.Int, 4),
				new SqlParameter("@DictTextOrder", SqlDbType.Int, 4),
				new SqlParameter("@DictParentValue", SqlDbType.Int, 4),
				new SqlParameter("@DictDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.DictionaryId;
			array[1].Value = model.DictTypeId;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			array[4].Value = model.DictTextOrder;
			array[5].Value = model.DictParentValue;
			array[6].Value = model.DictDepth;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00048454 File Offset: 0x00046654
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Dictionary ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0004849C File Offset: 0x0004669C
		public OA_Dictionary GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DictionaryId,DictTypeId,DictText,DictValue,DictTextOrder,DictParentValue,DictDepth from OA_Dictionary ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			new OA_Dictionary();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0004851C File Offset: 0x0004671C
		public OA_Dictionary DataRowToModel(DataRow row)
		{
			OA_Dictionary oa_Dictionary = new OA_Dictionary();
			if (row != null)
			{
				if (row["DictionaryId"] != null && row["DictionaryId"].ToString() != "")
				{
					oa_Dictionary.DictionaryId = int.Parse(row["DictionaryId"].ToString());
				}
				if (row["DictTypeId"] != null && row["DictTypeId"].ToString() != "")
				{
					oa_Dictionary.DictTypeId = int.Parse(row["DictTypeId"].ToString());
				}
				if (row["DictText"] != null)
				{
					oa_Dictionary.DictText = row["DictText"].ToString();
				}
				if (row["DictValue"] != null && row["DictValue"].ToString() != "")
				{
					oa_Dictionary.DictValue = int.Parse(row["DictValue"].ToString());
				}
				if (row["DictTextOrder"] != null && row["DictTextOrder"].ToString() != "")
				{
					oa_Dictionary.DictTextOrder = new int?(int.Parse(row["DictTextOrder"].ToString()));
				}
				if (row["DictParentValue"] != null && row["DictParentValue"].ToString() != "")
				{
					oa_Dictionary.DictParentValue = new int?(int.Parse(row["DictParentValue"].ToString()));
				}
				if (row["DictDepth"] != null && row["DictDepth"].ToString() != "")
				{
					oa_Dictionary.DictDepth = new int?(int.Parse(row["DictDepth"].ToString()));
				}
			}
			return oa_Dictionary;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00048700 File Offset: 0x00046900
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictionaryId,DictTypeId,DictText,DictValue,DictTextOrder,DictParentValue,DictDepth ");
			stringBuilder.Append(" FROM OA_Dictionary ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0004875C File Offset: 0x0004695C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" DictionaryId,DictTypeId,DictText,DictValue,DictTextOrder,DictParentValue,DictDepth ");
			stringBuilder.Append(" FROM OA_Dictionary ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000487F4 File Offset: 0x000469F4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Dictionary ");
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

		// Token: 0x06000462 RID: 1122 RVA: 0x00048850 File Offset: 0x00046A50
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
				stringBuilder.Append("order by T.DeptID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Dictionary T ");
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
