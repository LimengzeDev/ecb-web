using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;

namespace ECB.API.Common
{
	// Token: 0x02000020 RID: 32
	public static class GetRecordByPageOrder
	{
		// Token: 0x06000146 RID: 326 RVA: 0x0000A7E0 File Offset: 0x000089E0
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

		// Token: 0x06000147 RID: 327 RVA: 0x0000A8E0 File Offset: 0x00008AE0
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

		// Token: 0x06000148 RID: 328 RVA: 0x0000A92C File Offset: 0x00008B2C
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

		// Token: 0x06000149 RID: 329 RVA: 0x0000AA0C File Offset: 0x00008C0C
		public static DataSet GetListByVW(string vwName, int Top, string fldName, string strWhere, string orderConditon, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			bool flag2 = fldName.Trim() == "";
			if (flag2)
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			bool flag3 = strWhere.Trim() != "";
			if (flag3)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag4 = orderConditon.Trim() != "";
			if (flag4)
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000AAFC File Offset: 0x00008CFC
		public static DataSet GetListByVWTimes(string vwName, int Top, string fldName, string strWhere, string orderConditon, int times, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			bool flag2 = fldName.Trim() == "";
			if (flag2)
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			bool flag3 = strWhere.Trim() != "";
			if (flag3)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag4 = orderConditon.Trim() != "";
			if (flag4)
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), times, ConnStr);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000ABEC File Offset: 0x00008DEC
		public static DataSet GetListByVW(string vwName, int Top, string fldName, string strWhere, string orderConditon, string connStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString() + " ");
			}
			bool flag2 = fldName.Trim() == "";
			if (flag2)
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + vwName);
			bool flag3 = strWhere.Trim() != "";
			if (flag3)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag4 = orderConditon.Trim() != "";
			if (flag4)
			{
				stringBuilder.Append(" order by " + orderConditon);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), connStr);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public static DataSet GetModel(string tbName, string fldName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = fldName.Trim() == "";
			if (flag)
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + tbName);
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000AD74 File Offset: 0x00008F74
		public static void BindDropDownList(DropDownList ddl, DataTable dt, int dictTypeId, string defaultText = "请选择", string defaultValue = "")
		{
			ddl.Items.Clear();
			bool flag = dt != null && dt.Rows.Count > 0;
			if (flag)
			{
				string arg = dictTypeId.ToString();
				dt.DefaultView.RowFilter = string.Format("DictTypeId={0}", arg);
				DataTable dataSource = dt.DefaultView.ToTable();
				ddl.DataSource = dataSource;
				ddl.DataTextField = "DictText";
				ddl.DataValueField = "DictValue";
				ddl.DataBind();
			}
			bool flag2 = string.IsNullOrEmpty(defaultText.Trim());
			if (flag2)
			{
				defaultText = "请选择";
			}
			ddl.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000AE30 File Offset: 0x00009030
		public static void BindDropDownList(DropDownList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			bool flag = dt != null && dt.Rows.Count > 0;
			if (flag)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
			bool flag2 = string.IsNullOrEmpty(defaultText.Trim());
			if (flag2)
			{
				defaultText = "请选择";
			}
			obj.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000AED4 File Offset: 0x000090D4
		public static void BindCheckBoxList(CheckBoxList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			bool flag = dt != null && dt.Rows.Count > 0;
			if (flag)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000AF44 File Offset: 0x00009144
		public static void BindRadioButtonList(RadioButtonList obj, DataTable dt, string strWhere, string dataText, string dataValue, string defaultText = "请选择", string defaultValue = "")
		{
			obj.Items.Clear();
			bool flag = dt != null && dt.Rows.Count > 0;
			if (flag)
			{
				dt.DefaultView.RowFilter = strWhere;
				DataTable dataSource = dt.DefaultView.ToTable();
				obj.DataSource = dataSource;
				obj.DataTextField = dataText;
				obj.DataValueField = dataValue;
				obj.DataBind();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000AFB4 File Offset: 0x000091B4
		public static int GetCount(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder("select count(0) from ");
			stringBuilder.AppendFormat(" {0} {1} ", tbName, string.IsNullOrEmpty(strWhere) ? "" : ("where " + strWhere));
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), ConnStr).ToString());
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000B010 File Offset: 0x00009210
		public static int GetCount(string tbName, string strWhere, string connStr)
		{
			string text = "select count(0) from " + tbName;
			bool flag = strWhere != "";
			if (flag)
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, connStr).ToString());
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000B060 File Offset: 0x00009260
		public static int GetCountTimes(string tbName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select count(0) from " + tbName;
			bool flag = strWhere != "";
			if (flag)
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000B0B0 File Offset: 0x000092B0
		public static int GetSum(string tbName, string fileldName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select Sum(" + fileldName + ") from " + tbName;
			bool flag = strWhere != "";
			if (flag)
			{
				text = text + " where " + strWhere;
			}
			bool flag2 = DbHelperSQL.GetSingle(text, times, null) != null;
			int result;
			if (flag2)
			{
				result = int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000B11C File Offset: 0x0000931C
		public static void Update(string tbName, string fields, string strWhere, string[] ConnStr = null)
		{
			string text = " UPDATE " + tbName + " SET " + fields;
			bool flag = strWhere != "";
			if (flag)
			{
				text = text + " WHERE " + strWhere;
			}
			DbHelperSQL.ExecuteSql(text, ConnStr);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000B162 File Offset: 0x00009362
		public static void Update(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000B170 File Offset: 0x00009370
		public static int DeleteAll(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000B162 File Offset: 0x00009362
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000B1B8 File Offset: 0x000093B8
		public static int ExeSql(string sql, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, ConnStr);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000B1D4 File Offset: 0x000093D4
		public static int ExeSql(string sql, SqlParameter[] parameters, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, parameters, ConnStr);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000B1F0 File Offset: 0x000093F0
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000B210 File Offset: 0x00009410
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
			bool flag = !SelectedValue.Equals("");
			if (flag)
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000B364 File Offset: 0x00009564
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
			bool flag = !SelectedValue.Equals("");
			if (flag)
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000B46C File Offset: 0x0000966C
		public static string GetModelField(string tbName, string fldName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = fldName.Trim() == "";
			if (flag)
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM " + tbName);
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			bool flag3 = dataSet.Tables[0].Rows.Count > 0;
			string result;
			if (flag3)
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
