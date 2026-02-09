using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Admin.KYKT
{
	// Token: 0x0200006F RID: 111
	public class KYKT_ChoseUser_list : Page
	{
		// Token: 0x06000285 RID: 645 RVA: 0x00032E74 File Offset: 0x00031074
		protected void Page_Load(object sender, EventArgs e)
		{
			this.BindArea();
			if (!string.IsNullOrEmpty(base.Request.QueryString["NAME"]) && !string.IsNullOrEmpty(base.Request.QueryString["VALUE"]))
			{
				this.strName = base.Request.QueryString["NAME"].ToString();
				this.strValue = base.Request.QueryString["VALUE"].ToString();
			}
			else
			{
				MessageBox.Show(this, "参数错误");
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["IsCheck"]))
			{
				if (base.Request.QueryString["IsCheck"].ToString() == "false")
				{
					this.strIsCheck = "0";
				}
				else
				{
					this.strIsCheck = "1";
				}
			}
			this.Bind();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00032F6C File Offset: 0x0003116C
		private void Bind()
		{
			this.GetWhere();
			DataSet model = GetRecordByPageOrder.GetModel("UserInfos", "UserID,TName,Sex,TeachingSubject,GraduateSchool", this.strWhere, null);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{Rows:[");
			foreach (object obj in model.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"No\":\"",
					dataRow["UserID"],
					"\",\"Name\":\"",
					dataRow["TName"],
					"\","
				}));
				stringBuilder.Append("\"Sex\":\"" + dataRow["Sex"] + "\",");
				stringBuilder.Append("\"Subject\":\"" + dataRow["TeachingSubject"] + "\",");
				stringBuilder.Append("\"SchoolName\":\"" + dataRow["GraduateSchool"] + "\"");
				stringBuilder.Append("},");
			}
			if (model.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("],Total:" + model.Tables[0].Rows.Count + "}");
			this.strData = stringBuilder.ToString();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0003313C File Offset: 0x0003133C
		private void GetWhere()
		{
			this.strWhere = "IsDelete=0 ";
			if (this.ddlSchool.SelectedValue == "0" || this.ddlSchool.SelectedValue == "")
			{
				this.strWhere = this.strWhere + " and ColumnPath like '%" + this.ac.modelAreaUser.ColumnPath + "|%'";
			}
			else
			{
				this.strWhere = this.strWhere + " and ColumnId ='" + this.hidSchoolId.Value + "'";
			}
			if (this.txtKey.Value.Trim() != string.Empty)
			{
				this.strWhere = this.strWhere + " and TName like '%" + this.txtKey.Value.Trim() + "%'";
			}
			if (this.txtSubject.Value.Trim() != string.Empty)
			{
				this.strWhere = this.strWhere + " and TeachingSubject like '%" + this.txtSubject.Value.Trim() + "%'";
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00033263 File Offset: 0x00031463
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0003326C File Offset: 0x0003146C
		private void BindArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = this.ac.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = this.ac.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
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
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.ddlCity, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.ddlCity, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlCounty, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.ddlCity, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlCounty, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.ddlSchool, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.ddlCity, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlCounty, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.ddlSchool, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.ddlSchool.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
						return;
					}
				}
				else if (!base.IsPostBack)
				{
					this.PnlSchool.Visible = false;
					return;
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.ddlCity, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlCounty, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.ddlSchool, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.ddlSchool.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.PnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0400056A RID: 1386
		private string id = string.Empty;

		// Token: 0x0400056B RID: 1387
		private string strWhere = string.Empty;

		// Token: 0x0400056C RID: 1388
		public string strName = string.Empty;

		// Token: 0x0400056D RID: 1389
		public string strValue = string.Empty;

		// Token: 0x0400056E RID: 1390
		public string strIsCheck = "0";

		// Token: 0x0400056F RID: 1391
		public string strData = string.Empty;

		// Token: 0x04000570 RID: 1392
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000571 RID: 1393
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000572 RID: 1394
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000573 RID: 1395
		protected HtmlForm form1;

		// Token: 0x04000574 RID: 1396
		protected Panel PnlSchool;

		// Token: 0x04000575 RID: 1397
		protected DropDownList ddlCity;

		// Token: 0x04000576 RID: 1398
		protected DropDownList ddlCounty;

		// Token: 0x04000577 RID: 1399
		protected DropDownList ddlSchool;

		// Token: 0x04000578 RID: 1400
		protected DropDownList ddlChildSchool;

		// Token: 0x04000579 RID: 1401
		protected HiddenField hidSchoolId;

		// Token: 0x0400057A RID: 1402
		protected HtmlInputText txtKey;

		// Token: 0x0400057B RID: 1403
		protected HtmlInputText txtSubject;

		// Token: 0x0400057C RID: 1404
		protected Button btnSearch;
	}
}
