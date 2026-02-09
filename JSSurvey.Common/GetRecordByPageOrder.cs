using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using YunEdu.DBUtility;

namespace JSSurvey.Common
{
	// Token: 0x02000002 RID: 2
	public static class GetRecordByPageOrder
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x06000002 RID: 2 RVA: 0x00002154 File Offset: 0x00000354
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

		// Token: 0x06000003 RID: 3 RVA: 0x000021A0 File Offset: 0x000003A0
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

		// Token: 0x06000004 RID: 4 RVA: 0x00002284 File Offset: 0x00000484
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

		// Token: 0x06000005 RID: 5 RVA: 0x0000237C File Offset: 0x0000057C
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

		// Token: 0x06000006 RID: 6 RVA: 0x00002474 File Offset: 0x00000674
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

		// Token: 0x06000007 RID: 7 RVA: 0x0000256C File Offset: 0x0000076C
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

		// Token: 0x06000008 RID: 8 RVA: 0x0000260C File Offset: 0x0000080C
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

		// Token: 0x06000009 RID: 9 RVA: 0x000026D0 File Offset: 0x000008D0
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

		// Token: 0x0600000A RID: 10 RVA: 0x0000277C File Offset: 0x0000097C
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

		// Token: 0x0600000B RID: 11 RVA: 0x000027F0 File Offset: 0x000009F0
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002864 File Offset: 0x00000A64
		public static int GetCount(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder("select count(0) from ");
			stringBuilder.AppendFormat(" {0} {1} ", tbName, string.IsNullOrEmpty(strWhere) ? "" : ("where " + strWhere));
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), ConnStr).ToString());
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000028C0 File Offset: 0x00000AC0
		public static int GetCount(string tbName, string strWhere, string connStr)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, connStr).ToString());
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002910 File Offset: 0x00000B10
		public static int GetCountTimes(string tbName, string strWhere, int times, string[] ConnStr = null)
		{
			string text = "select count(0) from " + tbName;
			if (strWhere != "")
			{
				text = text + " where " + strWhere;
			}
			return int.Parse(DbHelperSQL.GetSingle(text, times, ConnStr).ToString());
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002964 File Offset: 0x00000B64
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

		// Token: 0x06000010 RID: 16 RVA: 0x000029D4 File Offset: 0x00000BD4
		public static void Update(string tbName, string fields, string strWhere, string[] ConnStr = null)
		{
			string text = " UPDATE " + tbName + " SET " + fields;
			if (strWhere != "")
			{
				text = text + " WHERE " + strWhere;
			}
			DbHelperSQL.ExecuteSql(text, ConnStr);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002A1D File Offset: 0x00000C1D
		public static void Update(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002A2C File Offset: 0x00000C2C
		public static int DeleteAll(string tbName, string strWhere, string[] ConnStr = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM " + tbName);
			stringBuilder.Append(" where " + strWhere);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), ConnStr);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002A74 File Offset: 0x00000C74
		public static void ExecuteProcedure(string ProcedureName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			DbHelperSQL.RunProcedure(ProcedureName, parameters, ConnStr);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002A80 File Offset: 0x00000C80
		public static int ExeSql(string sql, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, ConnStr);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002A9C File Offset: 0x00000C9C
		public static int ExeSql(string sql, SqlParameter[] parameters, string[] ConnStr = null)
		{
			return DbHelperSQL.ExecuteSql(sql, parameters, ConnStr);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public static string GetKeyWordsDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002AD8 File Offset: 0x00000CD8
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

		// Token: 0x06000018 RID: 24 RVA: 0x00002C34 File Offset: 0x00000E34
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002D48 File Offset: 0x00000F48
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
