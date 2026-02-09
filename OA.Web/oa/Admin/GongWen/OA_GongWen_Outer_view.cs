using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000048 RID: 72
	public class OA_GongWen_Outer_view : Page
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x00027690 File Offset: 0x00025890
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
				this.Show(this.GongWenId);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000276F0 File Offset: 0x000258F0
		private void Show(Guid id)
		{
			OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
			if (model != null)
			{
				this.litReciveNo.Text = model.ReciveNo;
				this.litReciveUnit.Text = model.ReciveUnit;
				this.litTitle.Text = model.Title;
				List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
				if (viewers.Count > 0)
				{
					this.litNiBanContent.Text = viewers[0].Mark;
					if (viewers[0].Mark != "")
					{
						this.litNiBanSignature.Text = this.bll_users.GetCName(viewers[0].Viewer) + "&nbsp;&nbsp;" + ((viewers[0].UpdateTime != null) ? viewers[0].UpdateTime.Value.ToString("yyyy年MM月dd日") : "");
					}
				}
				List<OA.Model.OA_GongWen_Outer_View> viewers2 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi);
				if (viewers2.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in viewers2)
					{
						stringBuilder.Append("<div class='mark'>" + oa_GongWen_Outer_View.JZMark + "</div>");
						if (!string.IsNullOrEmpty(oa_GongWen_Outer_View.JZMark))
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<div class='signature'>",
								this.bll_users.GetCName(oa_GongWen_Outer_View.Viewer),
								"&nbsp;&nbsp;",
								(oa_GongWen_Outer_View.UpdateTime != null) ? oa_GongWen_Outer_View.UpdateTime.Value.ToString("yyyy年MM月dd日") : "",
								"</div>"
							}));
						}
					}
					this.litLinDaoYueShiContent.Text = stringBuilder.ToString();
				}
				else
				{
					List<OA.Model.OA_GongWen_Outer_View> viewers3 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan);
					if (viewers3.Count > 0)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View2 in viewers3)
						{
							if (!string.IsNullOrEmpty(oa_GongWen_Outer_View2.JZMark))
							{
								stringBuilder2.Append("<div class='mark'>" + oa_GongWen_Outer_View2.JZMark + "</div>");
								stringBuilder2.Append(string.Concat(new string[]
								{
									"<div class='signature'>",
									this.bll_users.GetCName(oa_GongWen_Outer_View2.Viewer),
									"&nbsp;&nbsp;",
									(oa_GongWen_Outer_View2.UpdateTime != null) ? oa_GongWen_Outer_View2.UpdateTime.Value.ToString("yyyy年MM月dd日") : "",
									"</div>"
								}));
							}
						}
						this.litLinDaoYueShiContent.Text = stringBuilder2.ToString();
					}
				}
				StringBuilder stringBuilder3 = new StringBuilder();
				List<OA.Model.OA_GongWen_Outer_View> viewers4 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.ChengBan);
				if (viewers4.Count > 0)
				{
					foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View3 in viewers4)
					{
						if (oa_GongWen_Outer_View3.Mark != "")
						{
							stringBuilder3.Append("<div>");
							stringBuilder3.Append("<div class='mark'>" + oa_GongWen_Outer_View3.Mark + "</li>");
							stringBuilder3.Append(string.Concat(new string[]
							{
								"<div class='signature'>",
								this.bll_users.GetCName(oa_GongWen_Outer_View3.Viewer),
								"&nbsp;&nbsp;",
								(oa_GongWen_Outer_View3.UpdateTime != null) ? oa_GongWen_Outer_View3.UpdateTime.Value.ToString("yyyy年MM月dd日") : "",
								"</li>"
							}));
							stringBuilder3.Append("</div>");
						}
					}
				}
				this.litMark.Text = model.Mark;
				StringBuilder stringBuilder4 = new StringBuilder();
				DataSet list = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder4.Append("<dl>");
					stringBuilder4.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
					{
						'.'
					}).Last<string>());
					stringBuilder4.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
					stringBuilder4.Append("</dl>");
				}
				if (stringBuilder4.Length == 0)
				{
					stringBuilder4.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
				}
				this.litFiles.Text = stringBuilder4.ToString();
				string text = "GongWenId='" + model.Id + "' AND IsRead=1";
				this.gvniban.DataSource = this.bll_gongwen_out_view.GetList(0, string.Concat(new object[]
				{
					text,
					" and Node='",
					3,
					"'"
				}), "CreatTime");
				this.gvniban.DataBind();
				this.Bind();
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00027D58 File Offset: 0x00025F58
		public void Bind()
		{
			OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (model != null)
			{
				string text = "GongWenId='" + model.Id + "' AND IsRead=1";
				DataTable dataTable = this.bll_gongwen_out_view.GetList(string.Concat(new object[]
				{
					"GongWenId='",
					model.Id,
					"' AND  Viewer='",
					this._ac.UserId,
					"' order  by ViewerType"
				})).Tables[0];
				if (dataTable.Rows.Count > 0 && Convert.ToInt32(dataTable.Rows[0]["ViewerType"]) == 4)
				{
					text = text + " AND Viewer = '" + this._ac.UserId + "'";
				}
				string text2 = "dbo.OA_GongWen_Outer_View  ";
				string showField = "*";
				string orderField = "CreatTime";
				string strWhere = string.Concat(new object[]
				{
					text,
					" and Node='",
					4,
					"'"
				});
				this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text2, strWhere, null);
				this.gvchengban.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text2, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, strWhere, orderField, null);
				this.gvchengban.DataBind();
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00027ED4 File Offset: 0x000260D4
		protected void gvniban_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
				this.model_gongwen_out_view = this.bll_gongwen_out_view.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_gongwen_out_view != null)
				{
					label4.Text = this.bll_users.GetCName(new Guid(dataRowView["Viewer"].ToString()));
					label2.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_gongwen_out_view.CreatTime);
					label.Text = CommonEnum.GetOuterNodeDescription(this.model_gongwen_out_view.Node.ToString());
					label3.Text = this.model_gongwen_out_view.FJZMark;
				}
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00028004 File Offset: 0x00026204
		protected void gvchengban_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
				this.model_gongwen_out_view = this.bll_gongwen_out_view.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_gongwen_out_view != null)
				{
					label4.Text = this.bll_users.GetCName(new Guid(dataRowView["Viewer"].ToString()));
					label2.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_gongwen_out_view.CreatTime);
					label.Text = CommonEnum.GetOuterNodeDescription(this.model_gongwen_out_view.Node.ToString());
					if (this.model_gongwen_out_view.Node == 4)
					{
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRowView["Viewer"].ToString()));
						if (model != null)
						{
							YunEdu.Model.BM_Areas model2 = new YunEdu.BLL.BM_Areas().GetModel(model.ColumnID);
							if (model2 != null && model2.IsSchool > 0)
							{
								label.Text = model2.AreaName + "承办";
							}
						}
					}
					label3.Text = this.model_gongwen_out_view.Mark;
				}
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0002819F File Offset: 0x0002639F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000339 RID: 825
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400033A RID: 826
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400033B RID: 827
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x0400033C RID: 828
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400033D RID: 829
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x0400033E RID: 830
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x0400033F RID: 831
		private Guid GongWenId = Guid.Empty;

		// Token: 0x04000340 RID: 832
		protected HtmlForm form1;

		// Token: 0x04000341 RID: 833
		protected Literal litReciveNo;

		// Token: 0x04000342 RID: 834
		protected Literal litReciveUnit;

		// Token: 0x04000343 RID: 835
		protected Literal litTitle;

		// Token: 0x04000344 RID: 836
		protected Literal litNiBanContent;

		// Token: 0x04000345 RID: 837
		protected Literal litNiBanSignature;

		// Token: 0x04000346 RID: 838
		protected Literal litLinDaoYueShiContent;

		// Token: 0x04000347 RID: 839
		protected GridView gvniban;

		// Token: 0x04000348 RID: 840
		protected GridView gvchengban;

		// Token: 0x04000349 RID: 841
		protected AspNetPager AspNetPager1;

		// Token: 0x0400034A RID: 842
		protected Literal litMark;

		// Token: 0x0400034B RID: 843
		protected Literal litFiles;
	}
}
