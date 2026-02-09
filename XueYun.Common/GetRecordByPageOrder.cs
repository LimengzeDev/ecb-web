using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using XueYun.DBUtility;

namespace XueYun.Common
{
	// Token: 0x02000028 RID: 40
	public static class GetRecordByPageOrder
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x000087D8 File Offset: 0x000069D8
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

		// Token: 0x060000D6 RID: 214 RVA: 0x000088DC File Offset: 0x00006ADC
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

		// Token: 0x060000D7 RID: 215 RVA: 0x00008928 File Offset: 0x00006B28
		public static DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, tblName, 3600, ConnStr);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00008A04 File Offset: 0x00006C04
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

		// Token: 0x060000D9 RID: 217 RVA: 0x00008AFC File Offset: 0x00006CFC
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

		// Token: 0x060000DA RID: 218 RVA: 0x00008BF4 File Offset: 0x00006DF4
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

		// Token: 0x060000DB RID: 219 RVA: 0x00008CEC File Offset: 0x00006EEC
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

		// Token: 0x060000DC RID: 220 RVA: 0x00008D8C File Offset: 0x00006F8C
		public static void BindDropDownList(DropDownList ddl, DataTable dt, int dictTypeId, string defaultText = "请选择", string defaultValue = "")
		{
			ddl.Items.Clear();
			if (dt != null && dt.Rows.Count > 0)
			{
				string arg = dictTypeId.ToString();
				dt.DefaultView.RowFilter = string.Format("DictTypeId={0}", arg);
				DataTable dataTable = dt.DefaultView.ToTable();
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					ddl.DataSource = dataTable;
					ddl.DataTextField = "DictText";
					ddl.DataValueField = "DictValue";
					ddl.DataBind();
				}
			}
			if (string.IsNullOrEmpty(defaultText.Trim()))
			{
				defaultText = "请选择";
			}
			ddl.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00008E6C File Offset: 0x0000706C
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

		// Token: 0x060000DE RID: 222 RVA: 0x00008F18 File Offset: 0x00007118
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

		// Token: 0x060000DF RID: 223 RVA: 0x00008F8C File Offset: 0x0000718C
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

		// Token: 0x060000E0 RID: 224 RVA: 0x00009000 File Offset: 0x00007200
		public static int GetCount(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder("select count(0) from ");
			stringBuilder.AppendFormat(" {0} {1} ", tbName, string.IsNullOrEmpty(strWhere) ? "" : ("where " + strWhere));
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), ConnStr).ToString());
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000905C File Offset: 0x0000725C
		public static int GetCount(string tbName, string strWhere, string connStr)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, connStr).ToString());
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000090AC File Offset: 0x000072AC
		public static int GetCountTimes(string tbName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00009100 File Offset: 0x00007300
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

		// Token: 0x060000E4 RID: 228 RVA: 0x00009170 File Offset: 0x00007370
		public static void Update(string tbName, string fields, string strWhere, string[] ConnStr = null)
		{
			string text = " UPDATE " + tbName + " SET " + fields;
			if (strWhere != "")
			{
				text = text + " WHERE " + strWhere;
			}
			DbHelperSQL.ExecuteSql(text, ConnStr);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000091B9 File Offset: 0x000073B9
		public static void Update(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000091C8 File Offset: 0x000073C8
		public static int DeleteAll(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00009210 File Offset: 0x00007410
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000921C File Offset: 0x0000741C
		public static int ExeSql(string sql, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, ConnStr);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00009238 File Offset: 0x00007438
		public static int ExeSql(string sql, SqlParameter[] parameters, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, parameters, ConnStr);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00009254 File Offset: 0x00007454
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00009274 File Offset: 0x00007474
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

		// Token: 0x060000EC RID: 236 RVA: 0x000093D0 File Offset: 0x000075D0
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

		// Token: 0x060000ED RID: 237 RVA: 0x000094E4 File Offset: 0x000076E4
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
