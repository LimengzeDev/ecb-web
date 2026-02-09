using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using YunEdu.DBUtility;

namespace YunEdu.Common
{
	// Token: 0x02000026 RID: 38
	public static class GetRecordByPageOrder
	{
		// Token: 0x06000132 RID: 306 RVA: 0x0000E5FC File Offset: 0x0000D5FC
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
			string storedProcName = "UP_GetRecordByPageOrder";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, tblName, 3600, ConnStr);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000E700 File Offset: 0x0000D700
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

		// Token: 0x06000134 RID: 308 RVA: 0x0000E74C File Offset: 0x0000D74C
		public static DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			string storedProcName = "UP_GetListByPage";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, tblName, 3600, ConnStr);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000E824 File Offset: 0x0000D824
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

		// Token: 0x06000136 RID: 310 RVA: 0x0000E914 File Offset: 0x0000D914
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

		// Token: 0x06000137 RID: 311 RVA: 0x0000EA04 File Offset: 0x0000DA04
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

		// Token: 0x06000138 RID: 312 RVA: 0x0000EAF4 File Offset: 0x0000DAF4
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

		// Token: 0x06000139 RID: 313 RVA: 0x0000EB8C File Offset: 0x0000DB8C
		public static void BindDropDownList(DropDownList ddl, DataTable dt, int dictTypeId, string defaultText = "请选择", string defaultValue = "")
		{
			ddl.Items.Clear();
			bool flag = dt != null && dt.Rows.Count > 0;
			if (flag)
			{
				string arg = dictTypeId.ToString();
				dt.DefaultView.RowFilter = string.Format("DictTypeId={0}", arg);
				DataTable dataTable = dt.DefaultView.ToTable();
				bool flag2 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag2)
				{
					ddl.DataSource = dataTable;
					ddl.DataTextField = "DictText";
					ddl.DataValueField = "DictValue";
					ddl.DataBind();
				}
			}
			bool flag3 = string.IsNullOrEmpty(defaultText.Trim());
			if (flag3)
			{
				defaultText = "请选择";
			}
			ddl.Items.Insert(0, new ListItem(string.Format("=={0}==", defaultText), defaultValue));
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000EC64 File Offset: 0x0000DC64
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

		// Token: 0x0600013B RID: 315 RVA: 0x0000ED08 File Offset: 0x0000DD08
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

		// Token: 0x0600013C RID: 316 RVA: 0x0000ED78 File Offset: 0x0000DD78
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

		// Token: 0x0600013D RID: 317 RVA: 0x0000EDE8 File Offset: 0x0000DDE8
		public static int GetCount(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder("select count(0) from ");
			stringBuilder.AppendFormat(" {0} {1} ", tbName, string.IsNullOrEmpty(strWhere) ? "" : ("where " + strWhere));
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), ConnStr).ToString());
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000EE44 File Offset: 0x0000DE44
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

		// Token: 0x0600013F RID: 319 RVA: 0x0000EE94 File Offset: 0x0000DE94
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

		// Token: 0x06000140 RID: 320 RVA: 0x0000EEE4 File Offset: 0x0000DEE4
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

		// Token: 0x06000141 RID: 321 RVA: 0x0000EF50 File Offset: 0x0000DF50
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

		// Token: 0x06000142 RID: 322 RVA: 0x0000EF96 File Offset: 0x0000DF96
		public static void Update(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000EFA4 File Offset: 0x0000DFA4
		public static int DeleteAll(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000EF96 File Offset: 0x0000DF96
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000EFEC File Offset: 0x0000DFEC
		public static int ExeSql(string sql, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, ConnStr);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000F008 File Offset: 0x0000E008
		public static int ExeSql(string sql, SqlParameter[] parameters, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, parameters, ConnStr);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000F024 File Offset: 0x0000E024
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000F044 File Offset: 0x0000E044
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

		// Token: 0x06000149 RID: 329 RVA: 0x0000F198 File Offset: 0x0000E198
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

		// Token: 0x0600014A RID: 330 RVA: 0x0000F2A0 File Offset: 0x0000E2A0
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
