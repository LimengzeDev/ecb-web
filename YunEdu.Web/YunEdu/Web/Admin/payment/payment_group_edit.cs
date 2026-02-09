using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000086 RID: 134
	public class payment_group_edit : AdminCommonJC
	{
		// Token: 0x06000326 RID: 806 RVA: 0x00038C58 File Offset: 0x00036E58
		protected void Page_Load(object sender, EventArgs e)
		{
			this._action = base.Request.QueryString["action"];
			this.id = base.Request.QueryString["id"];
			this.type = base.Request.Form["type"];
			if (!string.IsNullOrEmpty(this.type))
			{
				this.Save();
			}
			if (string.IsNullOrEmpty(this._action))
			{
				MessageBox.Show(this, "参数错误！请重试。");
				return;
			}
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00038CF0 File Offset: 0x00036EF0
		private void InitData()
		{
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.modelGroupModule = this.bllGroupModule.GetModel(new Guid(this.id));
				if (this.modelGroupModule != null)
				{
					this.txtDescription.Text = this.modelGroupModule.Description;
					this.txtStartTime.Text = ((this.modelGroupModule.StartTime == null) ? "" : this.modelGroupModule.StartTime.Value.ToString("yyyy-MM-dd HH:mm"));
					this.txtEndTime.Text = ((this.modelGroupModule.EndTime == null) ? "" : this.modelGroupModule.EndTime.Value.ToString("yyyy-MM-dd HH:mm"));
					this.txtGroupName.Text = this.modelGroupModule.GroupName;
					this.txtPrice.Text = this.modelGroupModule.Price.ToString();
					this.pics.InnerHtml = this.GetAlbumHtml(this.modelGroupModule.Img);
					this.hidPicPath.Value = this.modelGroupModule.Img;
					if (!string.IsNullOrEmpty(this.modelGroupModule.ModuleCodes))
					{
						foreach (string value in this.modelGroupModule.ModuleCodes.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							stringBuilder.Append("'");
							stringBuilder.Append(value);
							stringBuilder.Append("',");
						}
						string text = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
						this.BindToGroup(text);
						this.BindFromModule(text);
						return;
					}
				}
			}
			else
			{
				this.BindToGroup("");
				this.BindFromModule("");
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00038F0C File Offset: 0x0003710C
		private string GetAlbumHtml(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    <li class=\"myli\" id=\"" + path + "\">");
			stringBuilder.Append("    <img style=\"border:3px solid rgba(221, 221, 221, 1);height: 64px;width: 64px;\" src=\"" + path + "\" class=\"myimg\"/>");
			stringBuilder.Append("    <div style=\" display: inline-block;\">");
			stringBuilder.Append("        <img title=\"点击删除\" src=\"../images/delete.png\" onclick=\"delImage('" + path + "');\" />");
			stringBuilder.Append("    </div>");
			stringBuilder.Append("    </li>");
			return stringBuilder.ToString();
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00038F9C File Offset: 0x0003719C
		private void Save()
		{
			if (!string.IsNullOrEmpty(this.id) && this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelGroupModule = this.bllGroupModule.GetModel(new Guid(this.id));
				if (!string.IsNullOrEmpty(this.modelGroupModule.Img) && this.modelGroupModule.Img != base.Request.Form["PicPath"])
				{
					File.Delete(base.Server.MapPath(this.modelGroupModule.Img));
				}
			}
			else
			{
				this.modelGroupModule = new YunEdu.Model.Payment_GroupModule();
				this.modelGroupModule.Id = default(Guid);
				this.modelGroupModule.IsEnable = true;
				this.modelGroupModule.Sortid = 0;
			}
			string text = base.Request.Form["ModuleList"];
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 1);
				this.modelGroupModule.ModuleCodes = text.Replace(',', '|');
			}
			string text2 = base.Request.Form["Price"];
			if (!string.IsNullOrEmpty(text2))
			{
				this.modelGroupModule.Price = new decimal?(decimal.Parse(text2));
			}
			this.modelGroupModule.GroupName = base.Request.Form["GroupName"];
			this.modelGroupModule.Description = base.Request.Form["Description"];
			string text3 = base.Request.Form["StartTime"];
			if (!string.IsNullOrEmpty(text3))
			{
				this.modelGroupModule.StartTime = new DateTime?(DateTime.Parse(text3));
			}
			string text4 = base.Request.Form["EndTime"];
			if (!string.IsNullOrEmpty(text4))
			{
				this.modelGroupModule.EndTime = new DateTime?(DateTime.Parse(text4));
			}
			this.modelGroupModule.Img = base.Request.Form["PicPath"];
			string s;
			if (!string.IsNullOrEmpty(this.id) && this._action == CodeTable.ActionType.Edit.ToString())
			{
				if (this.bllGroupModule.Update(this.modelGroupModule))
				{
					s = "{\"msg\":\"编辑成功！\",\"code\":\"1\"}";
				}
				else
				{
					s = "{\"msg\":\"编辑失败！\",\"code\":\"0\"}";
				}
			}
			else if (this.bllGroupModule.Add(this.modelGroupModule))
			{
				s = "{\"msg\":\"添加成功！\",\"code\":\"1\"}";
			}
			else
			{
				s = "{\"msg\":\"添加失败！\",\"code\":\"0\"}";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00039250 File Offset: 0x00037450
		private void BindToGroup(string module = "")
		{
			if (!string.IsNullOrEmpty(module))
			{
				this.gvToGroup.DataSource = this.bllModule.GetList(string.Format("ModuleCode in ({0})", module)).Tables[0];
			}
			else
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("ID");
				dataTable.Columns.Add("ModuleCode");
				dataTable.Columns.Add("ModuleName");
				dataTable.Columns.Add("Price");
				dataTable.Rows.Add(dataTable.NewRow());
				this.bEmpty = true;
				this.gvToGroup.DataSource = dataTable;
			}
			this.gvToGroup.DataBind();
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0003930C File Offset: 0x0003750C
		private void BindFromModule(string Existmodule = "")
		{
			string text = "IsEnable=1 and IsFree=0";
			if (!string.IsNullOrEmpty(Existmodule))
			{
				text += string.Format("and ModuleCode not in ({0})", Existmodule);
			}
			this.gvFromModule.DataSource = this.bllModule.GetList(text).Tables[0];
			this.gvFromModule.DataBind();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00039366 File Offset: 0x00037566
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("payment_group_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04000664 RID: 1636
		private YunEdu.BLL.Payment_GroupModule bllGroupModule = new YunEdu.BLL.Payment_GroupModule();

		// Token: 0x04000665 RID: 1637
		private YunEdu.Model.Payment_GroupModule modelGroupModule;

		// Token: 0x04000666 RID: 1638
		private YunEdu.BLL.Payment_Module bllModule = new YunEdu.BLL.Payment_Module();

		// Token: 0x04000667 RID: 1639
		private string _action;

		// Token: 0x04000668 RID: 1640
		private string id;

		// Token: 0x04000669 RID: 1641
		public bool bEmpty;

		// Token: 0x0400066A RID: 1642
		private string type;

		// Token: 0x0400066B RID: 1643
		protected HtmlForm form1;

		// Token: 0x0400066C RID: 1644
		protected HiddenField hidPicPath;

		// Token: 0x0400066D RID: 1645
		protected TextBox txtGroupName;

		// Token: 0x0400066E RID: 1646
		protected CustomValidator cvGroupName;

		// Token: 0x0400066F RID: 1647
		protected HtmlGenericControl pics;

		// Token: 0x04000670 RID: 1648
		protected TextBox txtStartTime;

		// Token: 0x04000671 RID: 1649
		protected TextBox txtEndTime;

		// Token: 0x04000672 RID: 1650
		protected TextBox txtPrice;

		// Token: 0x04000673 RID: 1651
		protected CustomValidator CustomValidator1;

		// Token: 0x04000674 RID: 1652
		protected CustomValidator CustomValidator2;

		// Token: 0x04000675 RID: 1653
		protected CustomValidator CustomValidator3;

		// Token: 0x04000676 RID: 1654
		protected TextBox txtDescription;

		// Token: 0x04000677 RID: 1655
		protected GridView gvFromModule;

		// Token: 0x04000678 RID: 1656
		protected GridView gvToGroup;

		// Token: 0x04000679 RID: 1657
		protected HtmlInputButton btnSave;

		// Token: 0x0400067A RID: 1658
		protected Button btnBack;
	}
}
