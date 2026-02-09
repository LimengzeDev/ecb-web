using System;
using System.Data;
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
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000031 RID: 49
	public class OA_GongWen_check_show : AdminCommonJC
	{
		// Token: 0x06000123 RID: 291 RVA: 0x0001C1F8 File Offset: 0x0001A3F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.show();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0001C250 File Offset: 0x0001A450
		private void show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_gongwen = this.bll_gongwen.GetModel(this.Id);
				if (this.model_gongwen != null)
				{
					this.LiteralNo.Text = this.model_gongwen.GongWenNo;
					this.Literalunit.Text = this.model_gongwen.ServiceUnit;
					if (this.model_gongwen.Title.Length > 200)
					{
						this.Literaltitle.Text = this.model_gongwen.Title.Substring(0, 200) + "...";
					}
					else
					{
						this.Literaltitle.Text = this.model_gongwen.Title;
					}
					this.model_mbp = this.bll_mbp.GetModel(this.model_gongwen.Creator);
					if (this.model_mbp != null)
					{
						this.Literalcreator.Text = this.model_mbp.CName;
						this.Literalcreattime.Text = this.model_gongwen.CreateTime.ToShortDateString();
					}
					StringBuilder stringBuilder = new StringBuilder();
					DataSet listdiff = this.bll_gongwen_file.GetListdiff("GongWenId='" + this.Id + "'");
					foreach (object obj in listdiff.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<dl>");
						stringBuilder.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
						{
							'.'
						}).Last<string>());
						stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
						stringBuilder.Append("</dl>");
					}
					if (stringBuilder.Length == 0)
					{
						stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
					}
					this.Literalfile.Text = stringBuilder.ToString();
					this.lblcontent.Text = this.model_gongwen.GongWenConent;
					if (!this.model_gongwen.Issued)
					{
						this.xiafa.Visible = false;
					}
					this.gvInfo1.DataSource = this.bll_operations.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						this.Id,
						"' and Issued = 0 and  OperationCode <> ",
						5
					}), "CreateTime");
					this.gvInfo1.DataBind();
					this.Bind();
					this.getstring();
				}
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001C540 File Offset: 0x0001A740
		protected void gvInfo1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
				this.model_operations = this.bll_operations.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_operations != null)
				{
					this.model_mbp = this.bll_mbp.GetModel(new Guid(dataRowView["Creator"].ToString()));
					if (this.model_mbp != null)
					{
						label4.Text = this.model_mbp.CName;
					}
					label2.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_operations.CreateTime);
					label.Text = CommonEnum.GetInsideoper_Description(this.model_operations.OperationCode);
					this.model_gongwen_record = this.bll_gongwen_record.GetModel(new Guid(this.model_operations.KeyId));
					if (this.model_gongwen_record != null)
					{
						label3.Text = this.model_gongwen_record.Mark;
					}
				}
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		public void getstring()
		{
			DataSet list = this.bll_gongwen_record.GetList(string.Concat(new object[]
			{
				"GongWenId='",
				this.Id,
				"' and ViewerType=",
				5,
				" and LevelInside = (SELECT ISNULL(max(LevelInside),0) FROM OA_GongWen_View_Record where GongWenId='",
				this.Id,
				"' and ViewerType=",
				5,
				" ) AND IsRead = 1 "
			}));
			StringBuilder stringBuilder = new StringBuilder();
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				int num = 1;
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.model_mbp = this.bll_mbp.GetModel(new Guid(dataRow["Viewer"].ToString()));
					if (this.model_mbp != null)
					{
						if (num == 1)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<tr align='center'><td align='center'>",
								this.model_mbp.CName,
								"</td><td align='center' style='vertical-align: inherit;' rowspan= ",
								list.Tables[0].Rows.Count,
								">流转结束</td><td align='left' style='white-space: normal;'>",
								dataRow["Mark"].ToString(),
								"</td><td align='center'>",
								string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["UpdateTime"].ToString()),
								"</td></tr>"
							}));
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<tr align='center'><td align='center'>",
								this.model_mbp.CName,
								"</td><td align='left' style='white-space: normal;'>",
								dataRow["Mark"].ToString(),
								"</td><td align='center'>",
								string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["UpdateTime"].ToString()),
								"</td></tr>"
							}));
						}
					}
					num++;
				}
			}
			this.hidhtml.Value = stringBuilder.ToString();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001C938 File Offset: 0x0001AB38
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnView");
				Label label5 = (Label)e.Row.FindControl("lblUnit");
				this.model_operations = this.bll_operations.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_operations != null)
				{
					this.model_mbp = this.bll_mbp.GetModel(new Guid(dataRowView["Creator"].ToString()));
					if (this.model_mbp != null)
					{
						label4.Text = this.model_mbp.CName;
						YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.model_mbp.ColumnID);
						if (model != null)
						{
							label5.Text = model.AreaName;
						}
					}
					label2.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_operations.CreateTime);
					label.Text = CommonEnum.GetIssuedoper_Description(this.model_operations.OperationCode);
					this.model_gongwen_record = this.bll_gongwen_record.GetModel(new Guid(this.model_operations.KeyId));
					if (this.model_gongwen_record != null)
					{
						label3.Text = this.model_gongwen_record.Mark;
						if (this.model_gongwen_record.ViewerType != Convert.ToInt32(7).ToString())
						{
							hyperLink.Visible = false;
						}
					}
				}
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001CB24 File Offset: 0x0001AD24
		public void Bind()
		{
			string text = "dbo.OA_GongWen_Operations g";
			string showField = "g.*";
			string orderField = "CreateTime";
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, string.Concat(new object[]
			{
				"GongWenId='",
				this.Id,
				"' AND Issued = 1 and  OperationCode = ",
				2,
				" "
			}), null);
			this.GridView1.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, string.Concat(new object[]
			{
				"GongWenId='",
				this.Id,
				"' AND Issued = 1 and  OperationCode = ",
				2,
				" "
			}), orderField, null);
			this.GridView1.DataBind();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001CC09 File Offset: 0x0001AE09
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001C9 RID: 457
		private OA.Model.OA_GongWen_New model_gongwen = new OA.Model.OA_GongWen_New();

		// Token: 0x040001CA RID: 458
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x040001CB RID: 459
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x040001CC RID: 460
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x040001CD RID: 461
		private OA.Model.OA_GongWen_Operations model_operations = new OA.Model.OA_GongWen_Operations();

		// Token: 0x040001CE RID: 462
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x040001CF RID: 463
		private OA.Model.OA_GongWen_Files_New model_gongwen_file = new OA.Model.OA_GongWen_Files_New();

		// Token: 0x040001D0 RID: 464
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x040001D1 RID: 465
		private YunEdu.BLL.UserInfos bll_uifo = new YunEdu.BLL.UserInfos();

		// Token: 0x040001D2 RID: 466
		private YunEdu.Model.UserInfos model_uifo = new YunEdu.Model.UserInfos();

		// Token: 0x040001D3 RID: 467
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040001D4 RID: 468
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040001D5 RID: 469
		public Guid Id;

		// Token: 0x040001D6 RID: 470
		protected HtmlForm form1;

		// Token: 0x040001D7 RID: 471
		protected Literal LiteralNo;

		// Token: 0x040001D8 RID: 472
		protected Literal Literalunit;

		// Token: 0x040001D9 RID: 473
		protected Literal Literaltitle;

		// Token: 0x040001DA RID: 474
		protected Literal Literalcreator;

		// Token: 0x040001DB RID: 475
		protected Literal Literalcreattime;

		// Token: 0x040001DC RID: 476
		protected Literal Literalfile;

		// Token: 0x040001DD RID: 477
		protected Literal lblcontent;

		// Token: 0x040001DE RID: 478
		protected GridView gvInfo1;

		// Token: 0x040001DF RID: 479
		protected HiddenField hidhtml;

		// Token: 0x040001E0 RID: 480
		protected HtmlGenericControl xiafa;

		// Token: 0x040001E1 RID: 481
		protected GridView GridView1;

		// Token: 0x040001E2 RID: 482
		protected AspNetPager AspNetPager1;
	}
}
