using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000024 RID: 36
	public class admin_teacher_view : Page
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00011430 File Offset: 0x0000F630
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["IsCheck"] != null)
			{
				this.strIsCheck = base.Request.QueryString["IsCheck"].ToString();
			}
			this.Bind();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00011484 File Offset: 0x0000F684
		private void Bind()
		{
			this.GetWhere();
			if (this.ac.modelAreaUser.ColumnDepth > 3)
			{
				DataSet model = GetRecordByPageOrder.GetModel("UserInfos", "UserNo,TName,Sex,UserId", this.strWhere, null);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{Rows:[");
				foreach (object obj in model.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"No\":\"",
						dataRow["UserNo"],
						"\",\"Name\":\"",
						dataRow["TName"],
						"\","
					}));
					stringBuilder.Append("\"Sex\":\"" + dataRow["Sex"] + "\",");
					stringBuilder.Append("\"UserId\":\"" + dataRow["UserId"] + "\"");
					stringBuilder.Append("},");
				}
				if (model.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("],Total:" + model.Tables[0].Rows.Count + "}");
				this.strData = stringBuilder.ToString();
			}
			else
			{
				DataSet model = GetRecordByPageOrder.GetModel("BM_Areas", "UserName,AreaName,UserId", this.strWhere + " and IsSub=1", null);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{Rows:[");
				foreach (object obj2 in model.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"No\":\"",
						dataRow["UserName"],
						"\",\"Name\":\"",
						dataRow["AreaName"],
						"\","
					}));
					stringBuilder.Append("\"Sex\":\"\",");
					stringBuilder.Append("\"UserId\":\"" + dataRow["UserId"] + "\"");
					stringBuilder.Append("},");
				}
				if (model.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("],Total:" + model.Tables[0].Rows.Count + "}");
				this.strData = stringBuilder.ToString();
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00011810 File Offset: 0x0000FA10
		private void GetWhere()
		{
			this.strWhere = "IsDelete=0 ";
			if (this.ac.modelAreaUser.ColumnDepth > 3)
			{
				this.strWhere = this.strWhere + " and ColumnId =" + this.ac.modelAreaUser.ColumnID;
				if (this.txtKey.Value.Trim() != string.Empty)
				{
					if (this.ddlKey.SelectedValue == "1")
					{
						this.strWhere = this.strWhere + " and TName like '%" + this.txtKey.Value.Trim() + "%'";
					}
					else if (this.ddlKey.SelectedValue == "2")
					{
						this.strWhere = this.strWhere + " and UserNo = '" + this.txtKey.Value.Trim() + "'";
					}
					else
					{
						this.strWhere = "1=2";
					}
				}
			}
			else
			{
				this.strWhere = this.strWhere + " and ParentId =" + this.ac.modelAreaUser.ColumnID;
				if (this.txtKey.Value.Trim() != string.Empty)
				{
					if (this.ddlKey.SelectedValue == "1")
					{
						this.strWhere = this.strWhere + " and AreaName like '%" + this.txtKey.Value.Trim() + "%'";
					}
					else if (this.ddlKey.SelectedValue == "2")
					{
						this.strWhere = this.strWhere + " and UserName = '" + this.txtKey.Value.Trim() + "'";
					}
					else
					{
						this.strWhere = "1=2";
					}
				}
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00011A37 File Offset: 0x0000FC37
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00011A44 File Offset: 0x0000FC44
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.hidTeacher.Value != "" && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				foreach (string input in this.hidTeacher.Value.Split(new char[]
				{
					','
				}))
				{
					Guid userId;
					if (Guid.TryParse(input, out userId))
					{
						this.modelDivisionUser.Id = Guid.NewGuid();
						this.modelDivisionUser.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
						this.modelDivisionUser.ColumnPath = this.ac.modelAreaUser.ColumnPath;
						this.modelDivisionUser.UserId = userId;
						this.modelDivisionUser.GroupId = new Guid(base.Request.QueryString["id"]);
						this.modelDivisionUser.CreateDate = new DateTime?(DateTime.Now);
						this.modelDivisionUser.CreatorId = new Guid(this.ac.UserId);
						this.modelDivisionUser.Name = this.bllUser.GetCName(userId);
						this.modelDivisionUser.UserName = this.bllUser.GetModel(userId).UserName;
						if (this.bllDivisionUser.GetRecordCount(string.Format("GroupId='{0}' and UserName='{1}'", this.modelDivisionUser.GroupId, this.modelDivisionUser.UserName)) == 0)
						{
							this.bllDivisionUser.Add(this.modelDivisionUser);
						}
					}
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('参数有误'); ColseWindow();</script>");
			}
		}

		// Token: 0x040001EE RID: 494
		private string id = string.Empty;

		// Token: 0x040001EF RID: 495
		private string strWhere = string.Empty;

		// Token: 0x040001F0 RID: 496
		public string strIsCheck = "0";

		// Token: 0x040001F1 RID: 497
		public string strData = string.Empty;

		// Token: 0x040001F2 RID: 498
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040001F3 RID: 499
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001F4 RID: 500
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040001F5 RID: 501
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040001F6 RID: 502
		private WXZB.BLL.ZB_DivisionUser bllDivisionUser = new WXZB.BLL.ZB_DivisionUser();

		// Token: 0x040001F7 RID: 503
		private WXZB.Model.ZB_DivisionUser modelDivisionUser = new WXZB.Model.ZB_DivisionUser();

		// Token: 0x040001F8 RID: 504
		protected HtmlForm form1;

		// Token: 0x040001F9 RID: 505
		protected DropDownList ddlKey;

		// Token: 0x040001FA RID: 506
		protected HtmlInputText txtKey;

		// Token: 0x040001FB RID: 507
		protected Button btnSearch;

		// Token: 0x040001FC RID: 508
		protected Button btnSave;

		// Token: 0x040001FD RID: 509
		protected HiddenField hidTeacher;
	}
}
