using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A5 RID: 165
	public class admin_roles_manager : AdminCommonJC
	{
		// Token: 0x06000360 RID: 864 RVA: 0x00040FCC File Offset: 0x0003F1CC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["roleid"]))
			{
				this.BindData(base.Request.QueryString["roleid"]);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00041018 File Offset: 0x0003F218
		private void BindData(string rid)
		{
			DataSet list = this.bllmenu.GetList(0, "MenuDepth=1", "MenuID asc");
			this.repPosition.DataSource = list;
			this.repPosition.DataBind();
			this.roleName = GetRecordByPageOrder.GetModelField("aspnet_Roles", "RoleName", "RoleID='" + rid + "'");
			this.Literal1.Text = this.roleName;
			if (this.roleName.Equals("administrator"))
			{
				this.isCanEdit = 1;
			}
			else
			{
				this.isCanEdit = 1;
			}
			MessageBox.ResponseScript(this, "var isCanEdit=" + this.isCanEdit + ";");
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000410CC File Offset: 0x0003F2CC
		protected void repPosition_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			HiddenField hiddenField = (HiddenField)e.Item.FindControl("HiddenField1");
			CheckBoxList checkBoxList = (CheckBoxList)e.Item.FindControl("CheckBoxList1");
			Literal literal = (Literal)e.Item.FindControl("ltParent");
			CheckBox checkBox = (CheckBox)e.Item.FindControl("chkParentID");
			string str = base.Request.QueryString["roleid"];
			this.roleName = GetRecordByPageOrder.GetModelField("aspnet_Roles", "RoleName", "RoleID='" + str + "'");
			if (hiddenField != null)
			{
				string value = hiddenField.Value;
				this.modelmenu = this.bllmenu.GetModel(int.Parse(value));
				OA.Model.OA_Menu model = this.bllmenu.GetModel(this.modelmenu.ParentID.Value);
				literal.Text = model.MenuName;
				checkBox.InputAttributes["value"] = model.MenuID.ToString();
				DataSet list = this.bllmenu.GetList(0, "IsVisible=1 and ParentID=" + value, "OrderID asc");
				checkBoxList.DataSource = list;
				checkBoxList.DataTextField = "MenuName";
				checkBoxList.DataValueField = "MenuID";
				checkBoxList.DataBind();
				foreach (object obj in this.bllmenu.GetNavListByRoleName(this.roleName).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modelmenu = this.bllmenu.GetModel(int.Parse(dataRow["MenuID"].ToString()));
					for (int i = 0; i < checkBoxList.Items.Count; i++)
					{
						if (checkBoxList.Items[i].Value == this.modelmenu.MenuID.ToString())
						{
							checkBoxList.Items[i].Selected = true;
						}
					}
				}
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00041314 File Offset: 0x0003F514
		protected void repPosition_PreRender(object sender, EventArgs e)
		{
			for (int i = this.repPosition.Items.Count - 1; i > 0; i--)
			{
				HtmlTableCell htmlTableCell = this.repPosition.Items[i - 1].FindControl("maintd") as HtmlTableCell;
				HtmlTableCell htmlTableCell2 = this.repPosition.Items[i].FindControl("maintd") as HtmlTableCell;
				if (htmlTableCell != null && htmlTableCell2 != null)
				{
					htmlTableCell2.RowSpan = ((htmlTableCell2.RowSpan == -1) ? 1 : htmlTableCell2.RowSpan);
					htmlTableCell.RowSpan = ((htmlTableCell.RowSpan == -1) ? 1 : htmlTableCell.RowSpan);
					Literal literal = htmlTableCell2.FindControl("ltParent") as Literal;
					Literal literal2 = htmlTableCell.FindControl("ltParent") as Literal;
					if (literal.Text.Equals(literal2.Text))
					{
						htmlTableCell2.Visible = false;
						htmlTableCell.RowSpan += htmlTableCell2.RowSpan;
					}
				}
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00041418 File Offset: 0x0003F618
		protected void Button1_Click(object sender, EventArgs e)
		{
			try
			{
				string str = base.Request.QueryString["roleid"];
				this.roleName = GetRecordByPageOrder.GetModelField("aspnet_Roles", "RoleName", "RoleID='" + str + "'");
				string text = "";
				string text2 = base.Request.QueryString["roleid"];
				foreach (object obj in this.repPosition.Items)
				{
					RepeaterItem repeaterItem = (RepeaterItem)obj;
					CheckBox checkBox = (CheckBox)repeaterItem.FindControl("chkParentID");
					CheckBox checkBox2 = (CheckBox)repeaterItem.FindControl("CheckBox1");
					HiddenField hiddenField = (HiddenField)repeaterItem.FindControl("HiddenField1");
					if (checkBox.Checked)
					{
						text = text + checkBox.InputAttributes["value"] + ",";
					}
					if (checkBox2.Checked)
					{
						text = text + hiddenField.Value + ",";
					}
					CheckBoxList checkBoxList = (CheckBoxList)repeaterItem.FindControl("CheckBoxList1");
					for (int i = 0; i < checkBoxList.Items.Count; i++)
					{
						if (checkBoxList.Items[i].Selected)
						{
							text = text + checkBoxList.Items[i].Value + ",";
						}
					}
				}
				this.bllmenu.UpdateByRoleName(this.roleName, text);
				LogApp.addLogs(base.UserId, LogApp.LogType.System, base.UserName + " 修改了角色权限： " + this.roleName, DateTime.Now.ToString(), DateTime.Now.ToString());
				MessageBox.ShowAndRedirect(this, "操作成功", "/oa/Admin/sysadmin/admin_roles.aspx");
			}
			catch (Exception ex)
			{
				LogApp.addLogs(base.UserId, LogApp.LogType.System, base.UserName + " 出现了错误： " + ex.Message, DateTime.Now.ToString(), DateTime.Now.ToString());
			}
		}

		// Token: 0x04000800 RID: 2048
		private OA.BLL.OA_Menu bllmenu = new OA.BLL.OA_Menu();

		// Token: 0x04000801 RID: 2049
		private OA.Model.OA_Menu modelmenu = new OA.Model.OA_Menu();

		// Token: 0x04000802 RID: 2050
		private string roleName = "";

		// Token: 0x04000803 RID: 2051
		private int isCanEdit;

		// Token: 0x04000804 RID: 2052
		protected HtmlForm form1;

		// Token: 0x04000805 RID: 2053
		protected Literal Literal2;

		// Token: 0x04000806 RID: 2054
		protected Literal Literal1;

		// Token: 0x04000807 RID: 2055
		protected Repeater repPosition;

		// Token: 0x04000808 RID: 2056
		protected Button Button1;
	}
}
