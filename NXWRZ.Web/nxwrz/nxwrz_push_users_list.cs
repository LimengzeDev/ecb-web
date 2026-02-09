using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000017 RID: 23
	public class nxwrz_push_users_list : AdminCommonJC
	{
		// Token: 0x0600008F RID: 143 RVA: 0x0000F770 File Offset: 0x0000D970
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlCategory, typeof(CommonEnum.Category), false);
				this.ddlCategory.Items.Insert(0, new ListItem("==类别==", ""));
				CommonEnum.DropDownList(this.ddlPushType, typeof(CommonEnum.PushType), false);
				this.ddlPushType.Items.Insert(0, new ListItem("==类型==", ""));
				this.Bind();
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000F7F8 File Offset: 0x0000D9F8
		private void Bind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("nxwrz_push_users left join nxwrz_push_config on nxwrz_push_config.Id=ConfigId", strWhere, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("nxwrz_push_users left join nxwrz_push_config on nxwrz_push_config.Id=ConfigId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "nxwrz_push_users.*,Category,PushType", strWhere, "nxwrz_push_config.ColumnPath", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000F86C File Offset: 0x0000DA6C
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("nxwrz_push_users.ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.ddlCategory.SelectedValue))
			{
				stringBuilder.Append(" AND Category='" + this.ddlCategory.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlPushType.SelectedValue))
			{
				stringBuilder.Append(" AND PushType='" + this.ddlPushType.SelectedValue + "'");
			}
			return stringBuilder;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000F907 File Offset: 0x0000DB07
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000F910 File Offset: 0x0000DB10
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					this.bllPush_Users.Delete(id);
				}
			}
			MessageBox.Show(this, "删除成功");
			this.Bind();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvInfo.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000F9FA File Offset: 0x0000DBFA
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000FA04 File Offset: 0x0000DC04
		public string GetCategoryName(string _category)
		{
			string result = "";
			if (Enum.IsDefined(typeof(CommonEnum.Category), int.Parse(_category)))
			{
				result = EnumDescription.GetDescription((CommonEnum.Category)Enum.Parse(typeof(CommonEnum.Category), _category));
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000FA54 File Offset: 0x0000DC54
		public string GetPusthTypeName(string _pushType)
		{
			string result = "";
			if (Enum.IsDefined(typeof(CommonEnum.PushType), int.Parse(_pushType)))
			{
				result = EnumDescription.GetDescription((CommonEnum.PushType)Enum.Parse(typeof(CommonEnum.PushType), _pushType));
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000FAA4 File Offset: 0x0000DCA4
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidUsers.Value))
			{
				DataTable dataTable = new NXWRZ.BLL.nxwrz_push_config().GetList(string.Concat(new object[]
				{
					"Category='",
					this.ddlCategory.SelectedValue,
					"'AND PushType='",
					this.ddlPushType.SelectedValue,
					"'AND ColumnId=",
					base.modelAreaUser.ColumnID
				})).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					NXWRZ.Model.nxwrz_push_config nxwrz_push_config = new NXWRZ.Model.nxwrz_push_config();
					nxwrz_push_config.Id = (this.modelPush_Users.ConfigId = Guid.NewGuid());
					nxwrz_push_config.ColumnId = new int?(base.modelAreaUser.ColumnID);
					nxwrz_push_config.ColumnPath = base.modelAreaUser.ColumnPath;
					nxwrz_push_config.Category = this.ddlCategory.SelectedValue;
					nxwrz_push_config.PushType = this.ddlPushType.SelectedValue;
					new NXWRZ.BLL.nxwrz_push_config().Add(nxwrz_push_config);
				}
				else
				{
					this.modelPush_Users.ConfigId = Guid.Parse(dataTable.Rows[0]["Id"].ToString());
				}
				string[] array = this.hidUsers.Value.Split(new string[]
				{
					","
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					if (dataTable.Rows.Count == 0 || this.bllPush_Users.GetRecordCount(string.Concat(new object[]
					{
						"ConfigId='",
						this.modelPush_Users.ConfigId,
						"'AND UserId='",
						text,
						"'AND ColumnId=",
						base.modelAreaUser.ColumnID
					})) == 0)
					{
						this.modelPush_Users.ColumnId = new int?(base.modelAreaUser.ColumnID);
						this.modelPush_Users.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelPush_Users.UserId = new Guid(text);
						this.modelPush_Users.UserName = new aspnet_Users().GetUserName(new Guid(text));
						this.bllPush_Users.Add(this.modelPush_Users);
					}
				}
				MessageBox.Show(this, "添加成功");
				this.Bind();
				this.hidUsers.Value = "";
			}
		}

		// Token: 0x040000F6 RID: 246
		private NXWRZ.Model.nxwrz_push_users modelPush_Users = new NXWRZ.Model.nxwrz_push_users();

		// Token: 0x040000F7 RID: 247
		private NXWRZ.BLL.nxwrz_push_users bllPush_Users = new NXWRZ.BLL.nxwrz_push_users();

		// Token: 0x040000F8 RID: 248
		protected HtmlForm form1;

		// Token: 0x040000F9 RID: 249
		protected Panel pnlButtons;

		// Token: 0x040000FA RID: 250
		protected DropDownList ddlCategory;

		// Token: 0x040000FB RID: 251
		protected DropDownList ddlPushType;

		// Token: 0x040000FC RID: 252
		protected Button btnSearch;

		// Token: 0x040000FD RID: 253
		protected Button btnDel;

		// Token: 0x040000FE RID: 254
		protected Button btnAdd;

		// Token: 0x040000FF RID: 255
		protected HiddenField hidUsers;

		// Token: 0x04000100 RID: 256
		protected GridView gvInfo;

		// Token: 0x04000101 RID: 257
		protected AspNetPager AspNetPager1;
	}
}
