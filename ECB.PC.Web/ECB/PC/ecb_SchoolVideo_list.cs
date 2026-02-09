using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200005F RID: 95
	public class ecb_SchoolVideo_list : AdminCommonJC
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0002E1D0 File Offset: 0x0002C3D0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(base.modelAreaUser.ColumnPath, base.Request.Url.Host);
				bool flag2 = model != null;
				if (flag2)
				{
					this.pcServiceApiUrl = model.ApiUrl;
					bool flag3 = !this.pcServiceApiUrl.Contains("http");
					if (flag3)
					{
						this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
					}
				}
				this.Bind();
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0002E260 File Offset: 0x0002C460
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_SchoolVideo ";
			string showField = "*";
			string orderField = " IsTop Desc,Sort,CreateDate Desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0002E2D4 File Offset: 0x0002C4D4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Name)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0002E354 File Offset: 0x0002C554
		public string getImage(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0002E37D File Offset: 0x0002C57D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0002E388 File Offset: 0x0002C588
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelSchoolVideo = this.blllSchoolVideo.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelSchoolVideo != null;
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelSchoolVideo.CreateUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblAuthor");
						label.Text = model.CName;
					}
					bool flag4 = !string.IsNullOrEmpty(this.modelSchoolVideo.CreateDate.ToString());
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblAddTime");
						label2.Text = this.modelSchoolVideo.CreateDate.ToString("yyyy-MM-dd HH:mm");
					}
					bool flag5 = !string.IsNullOrEmpty(this.modelSchoolVideo.Sort.ToString());
					if (flag5)
					{
						Label label3 = (Label)e.Row.FindControl("lblSort");
						label3.Text = this.modelSchoolVideo.Sort.ToString();
					}
					Label label4 = (Label)e.Row.FindControl("btnShow");
					int num = 0;
					ECB.PC.Model.ecb_config model2 = new ECB.PC.BLL.ecb_config().GetModel(this.modelSchoolVideo.ColumnPath);
					bool flag6 = model2 != null;
					if (flag6)
					{
						int? type = this.modelSchoolVideo.Type;
						int num2 = 1;
						bool flag7 = type.GetValueOrDefault() == num2 & type != null;
						if (flag7)
						{
							label4.Attributes.Add("onclick", string.Concat(new string[]
							{
								"javascript:Show('",
								model2.QiniuDomain,
								"/",
								this.modelSchoolVideo.Path,
								"')"
							}));
							num = 1;
						}
						else
						{
							type = this.modelSchoolVideo.Type;
							num2 = 0;
							bool flag8 = type.GetValueOrDefault() == num2 & type != null;
							if (flag8)
							{
								label4.Attributes.Add("onclick", "javascript:Show('" + this.modelSchoolVideo.Path + "')");
							}
						}
					}
					else
					{
						label4.Attributes.Add("onclick", "javascript:layer.msg('请先进行视频相关配置！')");
					}
					LinkButton linkButton = e.Row.FindControl("lbDel") as LinkButton;
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					linkButton.Attributes.Add("onclick", string.Concat(new string[]
					{
						"javascript:return Delete('",
						this.modelSchoolVideo.Path,
						"','",
						num.ToString(),
						"');"
					}));
				}
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0002E37D File Offset: 0x0002C57D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0002E6AC File Offset: 0x0002C8AC
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			Guid id = new Guid(this.gvData.DataKeys[index][0].ToString());
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				this.blllSchoolVideo.Delete(id);
				MessageBox.ResponseScript(this, "layer.msg('删除成功！')");
				this.Bind();
			}
		}

		// Token: 0x0400052A RID: 1322
		private ECB.PC.Model.ecb_SchoolVideo modelSchoolVideo = new ECB.PC.Model.ecb_SchoolVideo();

		// Token: 0x0400052B RID: 1323
		private ECB.PC.BLL.ecb_SchoolVideo blllSchoolVideo = new ECB.PC.BLL.ecb_SchoolVideo();

		// Token: 0x0400052C RID: 1324
		public string pcServiceApiUrl = "";

		// Token: 0x0400052D RID: 1325
		protected HtmlForm form1;

		// Token: 0x0400052E RID: 1326
		protected Panel pnlAdminMB;

		// Token: 0x0400052F RID: 1327
		protected Panel pnlMb;

		// Token: 0x04000530 RID: 1328
		protected TextBox txtSearch;

		// Token: 0x04000531 RID: 1329
		protected Button btnSearch;

		// Token: 0x04000532 RID: 1330
		protected HtmlInputButton btnAdd;

		// Token: 0x04000533 RID: 1331
		protected GridView gvData;

		// Token: 0x04000534 RID: 1332
		protected Panel pnlPage;

		// Token: 0x04000535 RID: 1333
		protected AspNetPager AspNetPager1;
	}
}
