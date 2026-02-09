using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;

namespace ECB.API.Common
{
	// Token: 0x02000023 RID: 35
	public static class GetRecordByPageOrder
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00006C5C File Offset: 0x00004E5C
		public static DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon, string[] ConnStr = null)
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
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, tblName, 3600, ConnStr);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00006D60 File Offset: 0x00004F60
		public static DataSet GetList(string tbName, string fldName, string OrderfldName, string StatfldName, int PageSize, int PageIndex, bool IsReCount, bool OrderType, string strWhere, string[] ConnStr = null)
		{
			if (OrderType)
			{
				OrderfldName += " desc";
			}
			else
			{
				OrderfldName += " asc";
			}
			return GetRecordByPageOrder.GetList(tbName, StatfldName, PageSize, PageIndex, fldName, strWhere, OrderfldName, ConnStr);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006DAC File Offset: 0x00004FAC
		public static DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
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
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, tblName, 3600, ConnStr);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006E90 File Offset: 0x00005090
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00006F88 File Offset: 0x00005188
		public static DataSet GetListByVWTimes(string vwName, int Top, string fldName, string strWhere, string orderConditon, int times, string[] ConnStr = null)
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
			return DbHelperSQL.Query(stringBuilder.ToString(), times, ConnStr);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007080 File Offset: 0x00005280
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

		// Token: 0x060000B6 RID: 182 RVA: 0x00007178 File Offset: 0x00005378
		public static DataSet GetModel(string tbName, string fldName, string strWhere, string[] ConnStr = null)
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
			return DbHelperSQL.Query(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00007218 File Offset: 0x00005418
		public static void BindDropDownList(DropDownList ddl, DataTable dt, int dictTypeId, string defaultText = "请选择", string defaultValue = "")
		{
			ddl.Items.Clear();
			if (dt != null && dt.Rows.Count > 0)
			{
				string arg = dictTypeId.ToString();
				dt.DefaultView.RowFilter = string.Format("DictTypeId={0}", arg);
				DataTable dataSource = dt.DefaultView.ToTable();
				ddl.DataSource = dataSource;
				ddl.DataTextField = "DictText";
				ddl.DataValueField = "DictValue";
				ddl.DataBind();
			}
			if (string.IsNullOrEmpty(defaultText.Trim()))
			{
				defaultText = "请选择";
			}
			ddl.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000072DC File Offset: 0x000054DC
		public static void BindDropDownList(DropDownList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			if (dt != null && dt.Rows.Count > 0)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
			if (string.IsNullOrEmpty(defaultText.Trim()))
			{
				defaultText = "请选择";
			}
			obj.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007388 File Offset: 0x00005588
		public static void BindCheckBoxList(CheckBoxList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			if (dt != null && dt.Rows.Count > 0)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000073FC File Offset: 0x000055FC
		public static void BindRadioButtonList(RadioButtonList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			if (dt != null && dt.Rows.Count > 0)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007470 File Offset: 0x00005670
		public static int GetCount(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder("select count(0) from ");
			stringBuilder.AppendFormat(" {0} {1} ", tbName, string.IsNullOrEmpty(strWhere) ? "" : ("where " + strWhere));
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), ConnStr).ToString());
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000074CC File Offset: 0x000056CC
		public static int GetCount(string tbName, string strWhere, string connStr)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, connStr).ToString());
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000751C File Offset: 0x0000571C
		public static int GetCountTimes(string tbName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00007570 File Offset: 0x00005770
		public static int GetSum(string tbName, string fileldName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select Sum(" + fileldName + ") from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			int result;
			if (DbHelperSQL.GetSingle(text, times, null) != null)
			{
				result = int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000075E0 File Offset: 0x000057E0
		public static void Update(string tbName, string fields, string strWhere, string[] ConnStr = null)
		{
			string text = " UPDATE " + tbName + " SET " + fields;
			if (strWhere != "")
			{
				text = text + " WHERE " + strWhere;
			}
			DbHelperSQL.ExecuteSql(text, ConnStr);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00007629 File Offset: 0x00005829
		public static void Update(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00007638 File Offset: 0x00005838
		public static int DeleteAll(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007680 File Offset: 0x00005880
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000768C File Offset: 0x0000588C
		public static int ExeSql(string sql, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, ConnStr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000076A8 File Offset: 0x000058A8
		public static int ExeSql(string sql, SqlParameter[] parameters, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, parameters, ConnStr);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000076C4 File Offset: 0x000058C4
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000076E4 File Offset: 0x000058E4
		public static void BindColumnList(string tableName, string fieldName, string fieldText, string fieldValue, int parentDepth, string fieldDepth, string strWhere, string strOrder, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW(tableName, 0, fieldName, strWhere, strOrder, null).Tables[0].Rows)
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

		// Token: 0x060000C7 RID: 199 RVA: 0x00007840 File Offset: 0x00005A40
		public static void BindColumnList(string tableName, string fieldName, string fieldText, string fieldValue, string strWhere, string strOrder, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW(tableName, 0, fieldName, strWhere, strOrder, null).Tables[0].Rows)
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

		// Token: 0x060000C8 RID: 200 RVA: 0x00007954 File Offset: 0x00005B54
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
			string result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}
	}
}
