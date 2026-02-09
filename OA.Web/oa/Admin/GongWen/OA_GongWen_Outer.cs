using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200003A RID: 58
	public class OA_GongWen_Outer : AdminCommonJC
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00021B7D File Offset: 0x0001FD7D
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.OuterNode));
				this.BindData();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00021BA4 File Offset: 0x0001FDA4
		private void BindData()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_Outer a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00021C30 File Offset: 0x0001FE30
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.ColumnId=",
				base.modelAreaUser.ColumnID,
				" and a.Creator='",
				base.UserId,
				"'"
			}));
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and a.Node=" + this.ddlStatus.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and a.CreateTime>=cast('" + minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and a.CreateTime<=cast('" + minValue2.ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00021DC0 File Offset: 0x0001FFC0
		private void Exprot(string filePath, OA.Model.OA_GongWen_Outer model, bool download = false)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			OA.BLL.OA_GongWen_Outer_View oa_GongWen_Outer_View = new OA.BLL.OA_GongWen_Outer_View();
			string xmlPath = base.Server.MapPath("/oa/Admin/template/GongWenOut.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			aspnet_Users.GetCName(model.Creator);
			dictionary.Add("ReciveUnit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
			dictionary.Add("ReciveNo", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
			dictionary.Add("Title", YunEdu.Common.StringHelper.ToHtml(model.Title));
			dictionary.Add("DateTime", DateTime.Now.ToString("yyyy-MM-dd"));
			List<OA.Model.OA_GongWen_Outer_View> viewers = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
			if (viewers.Count > 0)
			{
				dictionary.Add("NiBan", YunEdu.Common.StringHelper.ToHtml(viewers[0].Mark));
				dictionary.Add("NiBanTime", (viewers[0].UpdateTime != null) ? ("时间：" + viewers[0].UpdateTime.Value.ToString("yyyy年MM月dd日")) : "");
			}
			else
			{
				dictionary.Add("NiBan", "");
				dictionary.Add("NiBanTime", "");
			}
			List<OA.Model.OA_GongWen_Outer_View> viewers2 = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.YueShi);
			if (viewers2.Count > 0)
			{
				dictionary.Add("YueShi", YunEdu.Common.StringHelper.ToHtml(viewers2[0].JZMark));
				dictionary.Add("YueShiTime", (viewers2[0].UpdateTime != null) ? ("时间：" + viewers2[0].UpdateTime.Value.ToString("yyyy年MM月dd日")) : "");
				List<OA.Model.OA_GongWen_Outer_View> viewers3 = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
				if (viewers3.Count > 0)
				{
					dictionary.Add("PiBan", YunEdu.Common.StringHelper.ToHtml(viewers3[0].FJZMark));
					dictionary.Add("PiBanTime", (viewers3[0].UpdateTime != null) ? ("时间：" + viewers3[0].UpdateTime.Value.ToString("yyyy年MM月dd日")) : "");
				}
				else
				{
					dictionary.Add("PiBan", "");
					dictionary.Add("PiBanTime", "");
				}
			}
			else
			{
				List<OA.Model.OA_GongWen_Outer_View> viewers4 = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
				if (viewers4.Count > 0)
				{
					dictionary.Add("YueShi", YunEdu.Common.StringHelper.ToHtml(viewers4[0].JZMark));
					dictionary.Add("YueShiTime", (viewers4[0].UpdateTime != null) ? ("时间：" + viewers4[0].UpdateTime.Value.ToString("yyyy年MM月dd日")) : "");
					dictionary.Add("PiBan", YunEdu.Common.StringHelper.ToHtml(viewers4[0].FJZMark));
					dictionary.Add("PiBanTime", (viewers4[0].UpdateTime != null) ? ("时间：" + viewers4[0].UpdateTime.Value.ToString("yyyy年MM月dd日")) : "");
				}
				else
				{
					dictionary.Add("YueShi", "");
					dictionary.Add("YueShiTime", "");
					dictionary.Add("PiBan", "");
					dictionary.Add("PiBanTime", "");
				}
			}
			List<string> list = new List<string>();
			List<OA.Model.OA_GongWen_Outer_View> viewers5 = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.ChengBan);
			if (viewers5.Count > 0)
			{
				foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View2 in viewers5)
				{
					if (oa_GongWen_Outer_View2.Mark != "")
					{
						list.Add(YunEdu.Common.StringHelper.ToHtml(oa_GongWen_Outer_View2.Mark));
					}
				}
			}
			dictionary.Add("ChengBan", string.Join("\n", list));
			dictionary.Add("Mark", YunEdu.Common.StringHelper.ToHtml(model.Mark));
			wordMLHelper.ReplaceNodeText(dictionary);
			string text = model.Title.Replace("/", "&#47;");
			if (text.Length > 50)
			{
				text = text.Substring(0, 50).TrimEnd(new char[]
				{
					'.'
				});
			}
			string text2 = text + ".doc";
			filePath = filePath + "/" + text2;
			wordMLHelper.Save(base.Server.MapPath(filePath));
			if (download)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text2),
					"'"
				}));
			}
			wordMLHelper = null;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00022338 File Offset: 0x00020538
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnSubmit");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("btnGuiDang");
				LinkButton linkButton4 = (LinkButton)e.Row.FindControl("btnPrint");
				Label label = (Label)e.Row.FindControl("lblNode");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton4.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				string text = dataRowView["Node"].ToString();
				label.Text = CommonEnum.GetOuterNodeDescription(text);
				if (text == 6.ToString())
				{
					linkButton4.Visible = true;
				}
				if (text == 5.ToString())
				{
					linkButton3.Visible = true;
				}
				if (text == 0.ToString())
				{
					hyperLink.Visible = true;
					linkButton.Visible = true;
					linkButton2.Visible = true;
				}
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000224D8 File Offset: 0x000206D8
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = int.Parse(e.CommandArgument.ToString());
			Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
			OA.BLL.OA_GongWen_Outer oa_GongWen_Outer = new OA.BLL.OA_GongWen_Outer();
			if (e.CommandName == "Del")
			{
				bool flag = oa_GongWen_Outer.Delete(id);
				if (flag)
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('true','删除成功！',1);");
				}
				else
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('false','删除失败！',2);");
				}
				this.BindData();
				return;
			}
			if (e.CommandName == "Sub")
			{
				OA.Model.OA_GongWen_Outer model = oa_GongWen_Outer.GetModel(id);
				model.Node = 1;
				oa_GongWen_Outer.Update(model);
				try
				{
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
					YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
					string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					OA.BLL.OA_GongWen_Outer_View oa_GongWen_Outer_View = new OA.BLL.OA_GongWen_Outer_View();
					List<OA.Model.OA_GongWen_Outer_View> viewers = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = "新的外部来文";
					qyArticlesNews.description = aspnet_Users.GetCName(model.Creator) + "添加新的外部来文\"" + model.Title + "\"，待拟办！";
					qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
					qyArticlesNews.url = string.Concat(new object[]
					{
						"http://",
						base.Request.Url.Authority,
						"/m/oa/gongwen/gongwen_outer_niban_edit.html?category=yun&MenuId=",
						text,
						"&id=",
						model.Id,
						"&IsPush=1"
					});
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
					qyNewsMessage.touser = aspnet_Users.GetUserName(viewers.First<OA.Model.OA_GongWen_Outer_View>().Viewer);
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					qySendMessageApi.SendMessage(qyNewsMessage);
				}
				catch (Exception)
				{
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "showTips('true','提交成功！',1);");
				this.BindData();
				return;
			}
			if (e.CommandName == "GuiDang")
			{
				OA.Model.OA_GongWen_Outer model2 = oa_GongWen_Outer.GetModel(id);
				model2.Node = 6;
				oa_GongWen_Outer.Update(model2);
				YunEdu.Common.MessageBox.ResponseScript(this, "showTips('true','归档成功！',1);");
				this.BindData();
				return;
			}
			if (e.CommandName == "Print")
			{
				OA.Model.OA_GongWen_Outer model3 = oa_GongWen_Outer.GetModel(id);
				string text2 = YunEdu.Common.CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, YunEdu.Common.CodeTable.FileType.files);
				text2 += "/oa/gongwen/";
				string text3 = text2 + "/single/";
				string path = base.Server.MapPath(text2);
				string path2 = base.Server.MapPath(text3);
				if (!Directory.Exists(path2))
				{
					Directory.CreateDirectory(path2);
				}
				else
				{
					Directory.GetFiles(path).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
					Directory.GetFiles(path2).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
				}
				this.Exprot(text3, model3, true);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00022854 File Offset: 0x00020A54
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0002285C File Offset: 0x00020A5C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000275 RID: 629
		protected HtmlForm form1;

		// Token: 0x04000276 RID: 630
		protected DropDownList ddlSize;

		// Token: 0x04000277 RID: 631
		protected DropDownList ddlStatus;

		// Token: 0x04000278 RID: 632
		protected TextBox txtStart;

		// Token: 0x04000279 RID: 633
		protected TextBox txtEnd;

		// Token: 0x0400027A RID: 634
		protected TextBox txtKeyword;

		// Token: 0x0400027B RID: 635
		protected Button btnSearch;

		// Token: 0x0400027C RID: 636
		protected HtmlInputButton btnAdd;

		// Token: 0x0400027D RID: 637
		protected GridView gvInfo;

		// Token: 0x0400027E RID: 638
		protected AspNetPager AspNetPager1;
	}
}
