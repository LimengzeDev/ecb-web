using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020000D6 RID: 214
	public class KQ_RemoteConfigs_edit : AdminCommonJC
	{
		// Token: 0x060005DB RID: 1499 RVA: 0x00080FBC File Offset: 0x0007F1BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._act = base.Request.QueryString["act"];
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this._id = new Guid(base.Request.QueryString["id"]);
				}
				else
				{
					this.GetArea();
				}
				if (!base.IsPostBack)
				{
					this.InitConnectType();
					this.ClearBind();
					if (this._id != Guid.Empty)
					{
						this.ShowInfo(this._id);
						return;
					}
				}
				return;
			}
			throw new Exception("你没有权限！");
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00081080 File Offset: 0x0007F280
		private void InitConnectType()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataSet list = site_Dictionary.GetList("DictTypeId=79");
			if (list != null && list.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlConnectionType, list.Tables[0], "", "DictText", "DictValue", "请选择", "");
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000810E0 File Offset: 0x0007F2E0
		private void ShowInfo(Guid id)
		{
			this.modelRemoteConfig = this.bllRemoteConfig.GetModel(id);
			this.pnlArea.Visible = false;
			this.lblArea.Visible = true;
			this.txtConfigName.Text = this.modelRemoteConfig.ConfigName;
			this.ddlConnectionType.SelectedValue = this.modelRemoteConfig.ConnectionType.ToString();
			this.txtConnectionStrings.Text = this.modelRemoteConfig.ConnectionStrings;
			this.txtTryTimes.Text = this.modelRemoteConfig.TryTimes.ToString();
			this.ddlMatchTableName.SelectedValue = this.modelRemoteConfig.MatchTableName;
			this.ddlMatchTime.SelectedValue = this.modelRemoteConfig.MatchStartTime;
			this.ddlMatchUserName.SelectedValue = this.modelRemoteConfig.MatchUserName;
			this.modelArea = this.bllArea.GetModel(this.modelRemoteConfig.ColumnId.Value);
			this.hidSchoolId.Value = this.modelRemoteConfig.ColumnId.ToString();
			if (this.modelArea != null)
			{
				this.lblArea.Text = this.modelArea.AreaName;
			}
			string empty = string.Empty;
			this.ClearBind();
			bool flag = this.TestConnection(ref empty);
			if (flag)
			{
				this.GetTableList(this.ddlConnectionType.SelectedValue, empty);
				this.GetColumnList(this.ddlConnectionType.SelectedValue, this.ddlMatchTableName.SelectedValue, empty);
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00081280 File Offset: 0x0007F480
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00081734 File Offset: 0x0007F934
		private bool TestConnection(ref string connectStrings)
		{
			bool flag = false;
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.txtConnectionStrings.Text.Trim()) && !string.IsNullOrEmpty(this.ddlConnectionType.SelectedValue))
			{
				string text2 = this.txtConnectionStrings.Text.Trim();
				string selectedValue;
				if ((selectedValue = this.ddlConnectionType.SelectedValue) != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								string empty = string.Empty;
								flag = this.TestDownloadFile(text2, ref empty);
								text = string.Format(this._accessConnectionString, empty);
							}
						}
						else
						{
							flag = this.TestConnectSqlServer(text2);
							text = text2;
						}
					}
					else
					{
						flag = this.TestConnectAccess(text2);
						text = text2;
					}
				}
			}
			if (flag)
			{
				connectStrings = text;
			}
			return flag;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00081804 File Offset: 0x0007FA04
		private bool TestConnectSqlServer(string connectStrings)
		{
			bool result = false;
			SqlConnection sqlConnection = new SqlConnection();
			SqlCommand sqlCommand = new SqlCommand();
			try
			{
				sqlConnection.ConnectionString = connectStrings;
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandTimeout = 1;
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			finally
			{
				sqlConnection.Close();
				sqlConnection.Dispose();
				sqlCommand.Dispose();
			}
			return result;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00081878 File Offset: 0x0007FA78
		private bool TestConnectAccess(string connectStrings)
		{
			bool result = false;
			OleDbConnection oleDbConnection = new OleDbConnection();
			OleDbCommand oleDbCommand = new OleDbCommand();
			try
			{
				oleDbConnection.ConnectionString = connectStrings;
				oleDbCommand.Connection = oleDbConnection;
				oleDbCommand.CommandTimeout = 1;
				oleDbConnection.Open();
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			finally
			{
				oleDbConnection.Close();
				oleDbConnection.Dispose();
				oleDbCommand.Dispose();
			}
			return result;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000818EC File Offset: 0x0007FAEC
		private bool TestDownloadFile(string uri, ref string filePath)
		{
			bool flag = false;
			WebClient webClient = new WebClient();
			string fileName = Path.GetFileName(uri);
			string text = base.Server.MapPath("/") + "\\temp\\";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			try
			{
				if (File.Exists(text + fileName))
				{
					File.Delete(text + fileName);
				}
				webClient.DownloadFile(uri, text + fileName);
				if (File.Exists(text + fileName))
				{
					flag = true;
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			finally
			{
				webClient.Dispose();
			}
			if (flag)
			{
				filePath = text + fileName;
			}
			return flag;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x000819A4 File Offset: 0x0007FBA4
		private void DeleteDownloadFile(string uri)
		{
			string fileName = Path.GetFileName(uri);
			string str = base.Server.MapPath("/") + "\\temp\\";
			if (File.Exists(str + fileName))
			{
				File.Delete(str + fileName);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x000819F0 File Offset: 0x0007FBF0
		private DataSet GetTableListByAccess(string connectStrings)
		{
			DataSet dataSet = new DataSet();
			DataTable dataTable = null;
			try
			{
				using (OleDbConnection oleDbConnection = new OleDbConnection(connectStrings))
				{
					oleDbConnection.Open();
					dataTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[]
					{
						null,
						null,
						null,
						"TABLE"
					});
					oleDbConnection.Close();
				}
			}
			catch (Exception)
			{
			}
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("NAME");
			dataTable2.Columns.Add("ID");
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable2.NewRow();
					dataRow["NAME"] = dataTable.Rows[i]["TABLE_NAME"];
					dataRow["ID"] = dataTable.Rows[i]["TABLE_NAME"];
					dataTable2.Rows.Add(dataRow);
				}
			}
			dataSet.Tables.Add(dataTable2);
			return dataSet;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00081B24 File Offset: 0x0007FD24
		private DataSet GetColumnListByAccess(string tableName, string connectStrings)
		{
			DataSet dataSet = new DataSet();
			DataTable dataTable = null;
			try
			{
				using (OleDbConnection oleDbConnection = new OleDbConnection(connectStrings))
				{
					oleDbConnection.Open();
					OleDbConnection oleDbConnection2 = oleDbConnection;
					Guid columns = OleDbSchemaGuid.Columns;
					object[] array = new object[4];
					array[2] = tableName;
					dataTable = oleDbConnection2.GetOleDbSchemaTable(columns, array);
					oleDbConnection.Close();
				}
			}
			catch (Exception)
			{
			}
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("NAME");
			dataTable2.Columns.Add("ID");
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["NAME"] = dataRow["COLUMN_NAME"];
					dataRow2["ID"] = dataRow["COLUMN_NAME"];
					dataTable2.Rows.Add(dataRow2);
				}
			}
			dataSet.Tables.Add(dataTable2);
			return dataSet;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00081C70 File Offset: 0x0007FE70
		private void GetTableList(string type, string connectString)
		{
			DataSet dataSet = null;
			string sqlstring = string.Empty;
			if (type != null)
			{
				if (!(type == "1") && !(type == "3"))
				{
					if (type == "2")
					{
						sqlstring = "SELECT NAME,NAME AS ID FROM SysObjects Where XType='U' ORDER BY Name";
						dataSet = DbHelperSQL.Query(sqlstring, new string[]
						{
							connectString
						});
					}
				}
				else
				{
					dataSet = this.GetTableListByAccess(connectString);
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlMatchTableName, dataSet.Tables[0], "", "NAME", "ID", "请选择", "");
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00081D18 File Offset: 0x0007FF18
		private void GetColumnList(string type, string tableName, string connectString)
		{
			DataSet dataSet = null;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TableName", SqlDbType.NVarChar, 50)
			};
			string sqlstring = string.Empty;
			if (type != null)
			{
				if (!(type == "1") && !(type == "3"))
				{
					if (type == "2")
					{
						sqlstring = "SELECT a.name ID,a.name FROM  syscolumns a inner join sysobjects d on a.id=d.id and d.xtype='U' and d.name<>'dtproperties' where d.name=@TableName";
						array[0].Value = tableName;
						dataSet = DbHelperSQL.Query(sqlstring, array, new string[]
						{
							connectString
						});
					}
				}
				else
				{
					dataSet = this.GetColumnListByAccess(tableName, connectString);
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlMatchTime, dataSet.Tables[0], "", "NAME", "ID", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlMatchUserName, dataSet.Tables[0], "", "NAME", "ID", "请选择", "");
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00081E1B File Offset: 0x0008001B
		private void ClearBind()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlMatchTableName, null, "", "NAME", "ID", "请选择", "");
			this.ClearColumnsBind();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00081E48 File Offset: 0x00080048
		private void ClearColumnsBind()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlMatchTime, null, "", "NAME", "ID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlMatchUserName, null, "", "NAME", "ID", "请选择", "");
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00081EA0 File Offset: 0x000800A0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.ddlConnectionType.SelectedValue.Equals("3"))
			{
				this.DeleteDownloadFile(this.txtConnectionStrings.Text.Trim());
			}
			string s = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				s = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				s = this.hidSchoolId.Value;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			YunEdu.Model.KQ_RemoteConfigs kq_RemoteConfigs = new YunEdu.Model.KQ_RemoteConfigs();
			kq_RemoteConfigs.ConfigName = this.txtConfigName.Text.Trim();
			kq_RemoteConfigs.TryTimes = new int?(int.Parse(this.txtTryTimes.Text.Trim()));
			kq_RemoteConfigs.ColumnId = new int?(this.modelArea.ColumnID);
			kq_RemoteConfigs.ColumnPath = this.modelArea.ColumnPath;
			kq_RemoteConfigs.CreateTime = new DateTime?(DateTime.Now);
			kq_RemoteConfigs.CreateUserId = new Guid(base.UserId);
			kq_RemoteConfigs.ConnectionType = new int?(int.Parse(this.ddlConnectionType.SelectedValue));
			kq_RemoteConfigs.ConnectionStrings = this.txtConnectionStrings.Text.Trim();
			kq_RemoteConfigs.MatchTableName = this.ddlMatchTableName.SelectedValue;
			kq_RemoteConfigs.MatchStartTime = this.ddlMatchTime.SelectedValue;
			kq_RemoteConfigs.MatchEndTime = this.ddlMatchTime.SelectedValue;
			kq_RemoteConfigs.MatchUserName = this.ddlMatchUserName.SelectedValue;
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				if (this.bllRemoteConfig.Add(kq_RemoteConfigs))
				{
					MessageBox.Show(this, "添加成功！");
				}
			}
			else
			{
				kq_RemoteConfigs.ConfigID = this._id;
				if (this.bllRemoteConfig.Update(kq_RemoteConfigs))
				{
					MessageBox.Show(this, "编辑成功！");
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>closeEdit();</script>");
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000820A4 File Offset: 0x000802A4
		protected void btnTest_Click(object sender, EventArgs e)
		{
			string empty = string.Empty;
			this.ClearBind();
			bool flag = this.TestConnection(ref empty);
			if (flag)
			{
				this.lblTestResult.Text = "连接成功！";
				this.GetTableList(this.ddlConnectionType.SelectedValue, empty);
				return;
			}
			this.lblTestResult.Text = "连接失败，请检查连接字符串！";
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00082100 File Offset: 0x00080300
		protected void ddlMatchTableName_SelectedIndexChanged(object sender, EventArgs e)
		{
			string empty = string.Empty;
			this.ClearColumnsBind();
			bool flag = this.TestConnection(ref empty);
			if (flag)
			{
				this.GetColumnList(this.ddlConnectionType.SelectedValue, this.ddlMatchTableName.SelectedValue, empty);
			}
		}

		// Token: 0x04000BCD RID: 3021
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000BCE RID: 3022
		private Guid _id;

		// Token: 0x04000BCF RID: 3023
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000BD0 RID: 3024
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000BD1 RID: 3025
		private YunEdu.BLL.KQ_RemoteConfigs bllRemoteConfig = new YunEdu.BLL.KQ_RemoteConfigs();

		// Token: 0x04000BD2 RID: 3026
		private YunEdu.Model.KQ_RemoteConfigs modelRemoteConfig = new YunEdu.Model.KQ_RemoteConfigs();

		// Token: 0x04000BD3 RID: 3027
		private string _accessConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source={0};";

		// Token: 0x04000BD4 RID: 3028
		protected HtmlForm form1;

		// Token: 0x04000BD5 RID: 3029
		protected Panel pnlArea;

		// Token: 0x04000BD6 RID: 3030
		protected Panel pnlSchool;

		// Token: 0x04000BD7 RID: 3031
		protected DropDownList S1;

		// Token: 0x04000BD8 RID: 3032
		protected DropDownList S2;

		// Token: 0x04000BD9 RID: 3033
		protected DropDownList S3;

		// Token: 0x04000BDA RID: 3034
		protected DropDownList ddlChildSchool;

		// Token: 0x04000BDB RID: 3035
		protected Label lblArea;

		// Token: 0x04000BDC RID: 3036
		protected TextBox txtConfigName;

		// Token: 0x04000BDD RID: 3037
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000BDE RID: 3038
		protected DropDownList ddlConnectionType;

		// Token: 0x04000BDF RID: 3039
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000BE0 RID: 3040
		protected TextBox txtConnectionStrings;

		// Token: 0x04000BE1 RID: 3041
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04000BE2 RID: 3042
		protected Button btnTest;

		// Token: 0x04000BE3 RID: 3043
		protected Label lblTestResult;

		// Token: 0x04000BE4 RID: 3044
		protected TextBox txtTryTimes;

		// Token: 0x04000BE5 RID: 3045
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000BE6 RID: 3046
		protected DropDownList ddlMatchTableName;

		// Token: 0x04000BE7 RID: 3047
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x04000BE8 RID: 3048
		protected DropDownList ddlMatchTime;

		// Token: 0x04000BE9 RID: 3049
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x04000BEA RID: 3050
		protected DropDownList ddlMatchUserName;

		// Token: 0x04000BEB RID: 3051
		protected RequiredFieldValidator RequiredFieldValidator10;

		// Token: 0x04000BEC RID: 3052
		protected HtmlTableCell td_Buttons;

		// Token: 0x04000BED RID: 3053
		protected Button btnSave;

		// Token: 0x04000BEE RID: 3054
		protected HiddenField hidSchoolId;

		// Token: 0x04000BEF RID: 3055
		protected HiddenField hidChildSchool;
	}
}
