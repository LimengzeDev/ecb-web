using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200004D RID: 77
	public class OA_GongWen_SuedShow : AdminCommonJC
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x0002A080 File Offset: 0x00028280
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

		// Token: 0x060001F8 RID: 504 RVA: 0x0002A0D8 File Offset: 0x000282D8
		private void show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_gongwen = this.bll_gongwen.GetModel(this.Id);
				if (this.model_gongwen != null)
				{
					this.LiteralNo.Text = this.model_gongwen.ReciveNo;
					this.Literalunit.Text = this.model_gongwen.ReciveUnit;
					if (this.model_gongwen.ReciveTitle.Length > 50)
					{
						this.Literaltitle.Text = this.model_gongwen.ReciveTitle.Substring(0, 50) + "...";
					}
					else
					{
						this.Literaltitle.Text = this.model_gongwen.ReciveTitle;
					}
					this.model_mbp = this.bll_mbp.GetModel(this.model_gongwen.Creator);
					if (this.model_mbp != null)
					{
						this.Literalcreator.Text = this.model_mbp.CName;
						this.Literalcreattime.Text = this.model_gongwen.CreateTime.ToShortDateString();
					}
					StringBuilder stringBuilder = new StringBuilder();
					DataSet list = this.bll_gongwen_file.GetList("GongWenId='" + this.Id + "' and TypeCode=2");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<dl>");
						stringBuilder.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
						{
							'.'
						})[1]);
						stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
						stringBuilder.Append("</dl>");
					}
					if (stringBuilder.Length == 0)
					{
						stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
					}
					this.Literalfile.Text = stringBuilder.ToString();
					this.lblcontent.Text = this.model_gongwen.GongWenConent;
					string text = string.Concat(new object[]
					{
						" and OperationCode!='",
						Convert.ToInt32(CommonEnum.OperationCode_issued.cleared),
						"' AND  OperationCode!='",
						Convert.ToInt32(CommonEnum.OperationCode_issued.banliqingkuang),
						"'"
					});
					this.GridView1.DataSource = this.bll_operations.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						this.Id,
						"' AND Issued = 1  ",
						text
					}), "OperationCode, CreateTime");
					this.GridView1.DataBind();
					string text2 = string.Concat(new object[]
					{
						"GongWenId='",
						this.Id,
						"' AND Issued = 1  AND OperationCode='",
						Convert.ToInt32(CommonEnum.OperationCode_issued.banliqingkuang),
						"'"
					});
					DataTable dataTable = this.bll_gongwen_record.GetList(string.Concat(new object[]
					{
						"GongWenId='",
						this.Id,
						"' AND  Viewer='",
						base.UserId,
						"' order  by ViewerType"
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						if (Convert.ToInt32(dataTable.Rows[0]["ViewerType"]) == 7)
						{
							object obj2 = text2;
							text2 = string.Concat(new object[]
							{
								obj2,
								" AND KeyId IN  (SELECT Id FROM  dbo.OA_GongWen_View_Record WHERE  GongWenId ='",
								this.Id,
								"'  AND Creator='",
								base.UserId,
								"'  AND ViewerType=",
								Convert.ToInt32(CommonEnum.ViewerType.banliren),
								")"
							});
						}
						else if (Convert.ToInt32(dataTable.Rows[0]["ViewerType"]) > 7)
						{
							text2 = text2 + " AND  Creator='" + base.UserId + "'";
						}
					}
					this.gvbanli.DataSource = this.bll_operations.GetList(0, text2, "CreateTime");
					this.gvbanli.DataBind();
				}
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0002A59C File Offset: 0x0002879C
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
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
					}
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0002A748 File Offset: 0x00028948
		protected void gvbanli_RowDataBound(object sender, GridViewRowEventArgs e)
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
					label.Text = CommonEnum.GetIssuedoper_Description(this.model_operations.OperationCode);
					this.model_gongwen_record = this.bll_gongwen_record.GetModel(new Guid(this.model_operations.KeyId));
					if (this.model_gongwen_record != null)
					{
						label3.Text = this.model_gongwen_record.Mark;
					}
				}
			}
		}

		// Token: 0x0400038F RID: 911
		private OA.Model.OA_GongWen_New model_gongwen = new OA.Model.OA_GongWen_New();

		// Token: 0x04000390 RID: 912
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000391 RID: 913
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x04000392 RID: 914
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000393 RID: 915
		private OA.Model.OA_GongWen_Operations model_operations = new OA.Model.OA_GongWen_Operations();

		// Token: 0x04000394 RID: 916
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000395 RID: 917
		private OA.Model.OA_GongWen_Files_New model_gongwen_file = new OA.Model.OA_GongWen_Files_New();

		// Token: 0x04000396 RID: 918
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000397 RID: 919
		private YunEdu.BLL.UserInfos bll_uifo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000398 RID: 920
		private YunEdu.Model.UserInfos model_uifo = new YunEdu.Model.UserInfos();

		// Token: 0x04000399 RID: 921
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400039A RID: 922
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400039B RID: 923
		public Guid Id;

		// Token: 0x0400039C RID: 924
		protected HtmlForm form1;

		// Token: 0x0400039D RID: 925
		protected Literal LiteralNo;

		// Token: 0x0400039E RID: 926
		protected Literal Literalunit;

		// Token: 0x0400039F RID: 927
		protected Literal Literaltitle;

		// Token: 0x040003A0 RID: 928
		protected Literal Literalcreator;

		// Token: 0x040003A1 RID: 929
		protected Literal Literalcreattime;

		// Token: 0x040003A2 RID: 930
		protected Literal Literalfile;

		// Token: 0x040003A3 RID: 931
		protected Literal lblcontent;

		// Token: 0x040003A4 RID: 932
		protected GridView GridView1;

		// Token: 0x040003A5 RID: 933
		protected GridView gvbanli;
	}
}
