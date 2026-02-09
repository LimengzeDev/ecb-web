using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using YunEdu.DBUtility;

namespace OA.Common
{
	// Token: 0x02000024 RID: 36
	public static class GetRecordByPageOrder
	{
		// Token: 0x060000AB RID: 171 RVA: 0x000050EC File Offset: 0x000032EC
		public static DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.NVarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Where", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = tblName;
			array[1].Value = pkFieldName;
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = FieldShow;
			array[5].Value = orderConditon;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, tblName, 3600, null);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000051E0 File Offset: 0x000033E0
		public static DataSet GetListByPage(string tblName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Table", SqlDbType.NVarChar, 255),
				new SqlParameter("@Fields", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@CurrentPage", SqlDbType.Int),
				new SqlParameter("@Sort", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Filter", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = tblName;
			array[1].Value = FieldShow;
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = orderConditon;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("p_DataPagination", array, tblName, 3600, null);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000052B6 File Offset: 0x000034B6
		public static DataSet GetList(string tbName, string fldName, string OrderfldName, string StatfldName, int PageSize, int PageIndex, bool IsReCount, bool OrderType, string strWhere)
		{
			if (OrderType)
			{
				OrderfldName += " desc";
			}
			else
			{
				OrderfldName += " asc";
			}
			return GetRecordByPageOrder.GetList(tbName, StatfldName, PageSize, PageIndex, fldName, strWhere, OrderfldName);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000052E8 File Offset: 0x000034E8
		public static DataSet GetListOfCommon(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, tblName, 3600, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000053C4 File Offset: 0x000035C4
		public static DataSet GetListByVW(string vwName, int Top, string fldName, string strWhere, string orderConditon)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (orderConditon.Trim() != "")
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005494 File Offset: 0x00003694
		public static DataSet GetListByVWOfCommon(string vwName, int Top, string fldName, string strWhere, string orderConditon)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (orderConditon.Trim() != "")
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005568 File Offset: 0x00003768
		public static DataSet GetListByVW(string vwName, int Top, string fldName, string strWhere, string orderConditon, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (orderConditon.Trim() != "")
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000563C File Offset: 0x0000383C
		public static DataSet GetListByVW(string vwName, int Top, string fldName, string strWhere, string orderConditon, string connStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (orderConditon.Trim() != "")
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), connStr);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005710 File Offset: 0x00003910
		public static DataSet GetModel(string tbName, string fldName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + tbName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000579C File Offset: 0x0000399C
		public static string GetModelField(string tbName, string fldName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + tbName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0][0].ToString();
			}
			return "";
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005868 File Offset: 0x00003A68
		public static int GetCount(string tbName, string strWhere)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, null).ToString());
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000058AC File Offset: 0x00003AAC
		public static int GetCount(string tbName, string strWhere, string connStr)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, connStr).ToString());
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000058F0 File Offset: 0x00003AF0
		public static int GetCountTimes(string tbName, string strWhere, int times)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, times, null).ToString());
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005938 File Offset: 0x00003B38
		public static int GetSum(string tbName, string fileldName, string strWhere, int times)
		{
			string text = "select Sum(" + fileldName + ") from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			if (DbHelperSQL.GetSingle(text, times, null) != null)
			{
				return int.Parse(DbHelperSQL.GetSingle(text, times, null).ToString());
			}
			return 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005990 File Offset: 0x00003B90
		public static decimal GetMax(string tbName, string filedName, string strWhere)
		{
			string text = "select Max(" + filedName + ") from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			object single = DbHelperSQL.GetSingle(text, null);
			if (single == null)
			{
				return 0.0m;
			}
			return decimal.Parse(single.ToString());
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000059EC File Offset: 0x00003BEC
		public static decimal GetAvg(string tbName, string filedName, string strWhere)
		{
			string text = "select avg(" + filedName + ") from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			object single = DbHelperSQL.GetSingle(text, null);
			if (single == null)
			{
				return 0.0m;
			}
			return decimal.Parse(single.ToString());
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005A48 File Offset: 0x00003C48
		public static void Update(string tbName, string fields, string strWhere)
		{
			string text = " UPDATE " + tbName + " SET " + fields;
			if (strWhere != "")
			{
				text = text + " WHERE " + strWhere;
			}
			DbHelperSQL.ExecuteSql(text, null);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005A89 File Offset: 0x00003C89
		public static void Update(string ProcedureName, IDataParameter[] parameters)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, null);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005A94 File Offset: 0x00003C94
		public static int DeleteAll(string tbName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005AD7 File Offset: 0x00003CD7
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005AE2 File Offset: 0x00003CE2
		public static int ExeSql(string sql)
		{
			return DbHelperSQL.ExecuteSql(sql, null);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005AEC File Offset: 0x00003CEC
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005B08 File Offset: 0x00003D08
		public static void BindColumnList(string tableName, string fieldName, string fieldText, string fieldValue, int parentDepth, string fieldDepth, string strWhere, string strOrder, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW(tableName, 0, fieldName, strWhere, strOrder).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow[fieldText].ToString();
				string str = "";
				for (int i = parentDepth + 1; i <= Convert.ToInt32(dataRow[fieldDepth]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow[fieldValue].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("=" + showAllText + "=", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005C34 File Offset: 0x00003E34
		public static void BindColumnList(string tableName, string fieldName, string fieldText, string fieldValue, string strWhere, string strOrder, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW(tableName, 0, fieldName, strWhere, strOrder).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow[fieldText].ToString();
				ListItem item = new ListItem(text, dataRow[fieldValue].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("=" + showAllText + "=", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005D24 File Offset: 0x00003F24
		public static string GetAutoNumber(string initalKey, string tableName, string fieldName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@InitalKey", SqlDbType.VarChar, 10),
				new SqlParameter("@TableName", SqlDbType.VarChar, 30),
				new SqlParameter("@FieldName", SqlDbType.VarChar, 20)
			};
			array[0].Value = initalKey;
			array[1].Value = tableName;
			array[2].Value = fieldName;
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_AutoTableNumbers", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0][0].ToString();
			}
			return "";
		}
	}
}
