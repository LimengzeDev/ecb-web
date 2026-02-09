using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.Entities.Menu;

namespace WeiXin.Web.weixin.menu
{
	// Token: 0x0200001E RID: 30
	public class WeiXin_MenuList : AdminCommonJC
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000899C File Offset: 0x00006B9C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			this.lblMessage.Text = "";
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000089C9 File Offset: 0x00006BC9
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000089D4 File Offset: 0x00006BD4
		private void BindData()
		{
			if (!string.IsNullOrEmpty(this.hidConfigId.Value))
			{
				DataSet list = this.bll_menuConfig.GetList(new Guid(this.hidConfigId.Value), this.hidAgentId.Value);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["MenuName"] = this.GetPlaceChar(int.Parse(dataRow["Depth"].ToString())) + dataRow["MenuName"];
					}
				}
				this.gvData.DataSource = list;
				this.gvData.DataBind();
				return;
			}
			MessageBox.Show(this, "请选择企业号进行查询！");
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00008AF8 File Offset: 0x00006CF8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008B00 File Offset: 0x00006D00
		private string GetPlaceChar(int num)
		{
			string text = "";
			for (int i = 1; i < num; i++)
			{
				text += HttpUtility.HtmlDecode("&nbsp;&nbsp;&nbsp;");
			}
			return text;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008B34 File Offset: 0x00006D34
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "MoveUp")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string value = this.gvData.DataKeys[index][0].ToString();
				this.bll_menuConfig.MoveUp(Convert.ToInt32(value));
				this.BindData();
				return;
			}
			if (e.CommandName == "MoveDown")
			{
				int index2 = Convert.ToInt32(e.CommandArgument);
				string value2 = this.gvData.DataKeys[index2][0].ToString();
				this.bll_menuConfig.MoveDown(Convert.ToInt32(value2));
				this.BindData();
				return;
			}
			if (e.CommandName == "btnDelete")
			{
				int index3 = Convert.ToInt32(e.CommandArgument);
				string value3 = this.gvData.DataKeys[index3][0].ToString();
				WeiXin.Model.WeiXin_MenuConfig model = this.bll_menuConfig.GetModel(Convert.ToInt32(value3));
				if (model != null)
				{
					if (model.ChildNum > 0)
					{
						MessageBox.Show(this, "当前节点含有子节点，不能删除！");
						return;
					}
					this.bll_menuConfig.Delete(model.Id);
					this.BindData();
					MessageBox.Show(this, "删除成功！");
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008C7C File Offset: 0x00006E7C
		protected void gvData_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				HyperLink hyperLink = e.Row.FindControl("hlAddChild") as HyperLink;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("lbDelete");
				Label label = (Label)e.Row.FindControl("lblMenuType");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (dataRowView != null)
				{
					if (dataRowView["Depth"] != null && int.Parse(dataRowView["Depth"].ToString()) >= 2)
					{
						hyperLink.Visible = false;
					}
					label.Text = EnumDescription.GetFieldText(Enum.Parse(typeof(MenuButtonType), dataRowView["MenuType"].ToString()));
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008DC8 File Offset: 0x00006FC8
		protected void btnSyncMenu_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidConfigId.Value))
			{
				YunEdu.Model.wx_config model = this.bll_wx_config.GetModel(new Guid(this.hidConfigId.Value));
				DataSet list = this.bll_menuConfig.GetList(model.ConfigId, this.hidAgentId.Value);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					DataTable dataTable = list.Tables[0].DefaultView.ToTable(true, new string[]
					{
						"AgentId"
					});
					using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							DataRow dataRow = (DataRow)obj;
							QyMenuJson qyMenuJson = new QyMenuJson();
							string agentId = dataRow["AgentId"].ToString();
							foreach (DataRow dataRow2 in list.Tables[0].Select("AgentId=" + dataRow["AgentId"].ToString() + " and ParentId=0"))
							{
								QyMenuInfo item = null;
								if (dataRow2["ChildNum"] != null && int.Parse(dataRow2["ChildNum"].ToString()) > 0)
								{
									DataRow[] array2 = list.Tables[0].Select("AgentId=" + dataRow["AgentId"].ToString() + " and ParentId=" + dataRow2["Id"].ToString());
									if (array2.Length > 0)
									{
										List<QyMenuInfo> list2 = new List<QyMenuInfo>();
										foreach (DataRow menuData in array2)
										{
											list2.Add(this.CreateMenu(agentId, menuData, model));
										}
										item = new QyMenuInfo(dataRow2["MenuName"].ToString(), list2);
									}
								}
								else
								{
									item = this.CreateMenu(agentId, dataRow2, model);
								}
								qyMenuJson.button.Add(item);
							}
							QyMenuApi qyMenuApi = new QyMenuApi(model.ConfigId.ToString());
							qyMenuApi.DeleteMenu(dataRow["AgentId"].ToString());
							QyJsonResult qyJsonResult = qyMenuApi.CreateMenu(qyMenuJson, dataRow["AgentId"].ToString());
							if (qyJsonResult.errcode != ReturnCode_QY.请求成功)
							{
								Label label = this.lblMessage;
								string text = label.Text;
								label.Text = string.Concat(new string[]
								{
									text,
									"<li>应用id为：",
									dataRow["AgentId"].ToString(),
									",菜单同步失败！，错误信息：",
									qyJsonResult.errmsg,
									"</li>"
								});
								break;
							}
							Label label2 = this.lblMessage;
							label2.Text = label2.Text + "<li>应用id为：" + dataRow["AgentId"].ToString() + ",菜单同步成功！</li>";
						}
						return;
					}
				}
				MessageBox.Show(this, "未选择要同步的菜单，请确认是否已经配置好菜单？");
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000912C File Offset: 0x0000732C
		private QyMenuInfo CreateMenu(string agentId, DataRow menuData, YunEdu.Model.wx_config config)
		{
			string text = menuData["MenuName"].ToString();
			MenuButtonType buttonType = (MenuButtonType)Enum.Parse(typeof(MenuButtonType), menuData["MenuType"].ToString());
			string value = string.Empty;
			try
			{
				switch (buttonType)
				{
				case MenuButtonType.view:
					if (menuData["IsRelateModule"].ToString().ToLower().Equals("true"))
					{
						string text2 = "yun";
						string text3 = this.bll_modules_m.GetModel(menuData["RelateModuleId"].ToString()).ModuleUrl;
						if (text3.IndexOf("?") > 0)
						{
							text3 += "&";
						}
						else
						{
							text3 += "?";
						}
						value = string.Concat(new string[]
						{
							DESEncrypt.Decrypt(config.DomainName, "Xue@Yun%66"),
							text3,
							"MenuId=",
							DESEncrypt.Encrypt(menuData["RelateModuleId"].ToString()),
							"&Category=",
							text2,
							"&agentId=",
							agentId
						});
					}
					else
					{
						value = menuData["CustomUrl"].ToString();
					}
					break;
				case MenuButtonType.click:
					value = menuData["EventKey"].ToString();
					break;
				case MenuButtonType.scancode_push:
					value = menuData["EventKey"].ToString();
					break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, string.Concat(new string[]
				{
					"应用id：",
					agentId,
					"，菜单名称：",
					text,
					"同步出现错误:",
					ex.StackTrace
				}));
			}
			return new QyMenuInfo(text, buttonType, value);
		}

		// Token: 0x04000113 RID: 275
		private WeiXin.BLL.WeiXin_MenuConfig bll_menuConfig = new WeiXin.BLL.WeiXin_MenuConfig();

		// Token: 0x04000114 RID: 276
		private WeiXin.BLL.aspnet_Modules_m bll_modules_m = new WeiXin.BLL.aspnet_Modules_m();

		// Token: 0x04000115 RID: 277
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000116 RID: 278
		private YunEdu.BLL.wx_config bll_wx_config = new YunEdu.BLL.wx_config();

		// Token: 0x04000117 RID: 279
		public string _purl = string.Empty;

		// Token: 0x04000118 RID: 280
		protected HtmlForm form1;

		// Token: 0x04000119 RID: 281
		protected Panel PnlAdminTop;

		// Token: 0x0400011A RID: 282
		protected TextBox txtKeyWords;

		// Token: 0x0400011B RID: 283
		protected Button btnSearch;

		// Token: 0x0400011C RID: 284
		protected GridView gvData;

		// Token: 0x0400011D RID: 285
		protected CheckBox chkAll1;

		// Token: 0x0400011E RID: 286
		protected Button btnSyncMenu;

		// Token: 0x0400011F RID: 287
		protected Label lblMessage;

		// Token: 0x04000120 RID: 288
		protected HiddenField hidConfigId;

		// Token: 0x04000121 RID: 289
		protected HiddenField hidAgentId;
	}
}
