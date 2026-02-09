using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200003C RID: 60
	public class OA_GongWen_Outer_ChengBan_edit : AdminCommonJC
	{
		// Token: 0x06000181 RID: 385 RVA: 0x00022C38 File Offset: 0x00020E38
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
			}
			if (!base.IsPostBack && this.GongWenId != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00022CA4 File Offset: 0x00020EA4
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtMarks.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Mark);
				this.txtNiBan.Text = YunEdu.Common.StringHelper.ToHtml(this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.NiBan)[0].Mark);
				List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.YueShi);
				OA.Model.OA_GongWen_Outer_View viewers2 = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.ChengBan, new Guid(base.UserId));
				if (viewers.Count > 0)
				{
					this.txtYueShi.Text = YunEdu.Common.StringHelper.ToHtml(viewers[0].JZMark);
					OA.Model.OA_GongWen_Outer_View viewers3 = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.PiBan, viewers2.Creator);
					this.txtPiBan.Text = YunEdu.Common.StringHelper.ToHtml(viewers3.FJZMark);
				}
				else
				{
					OA.Model.OA_GongWen_Outer_View viewers4 = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.PiBan, viewers2.Creator);
					this.txtYueShi.Text = YunEdu.Common.StringHelper.ToHtml(viewers4.JZMark);
					this.txtPiBan.Text = YunEdu.Common.StringHelper.ToHtml(viewers4.FJZMark);
				}
				List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
				DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.model_gongwen_out.Id + "'");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						OA.Model.OA_GongWen_Outer_Files oa_GongWen_Outer_Files = this.bll_gongwen_file.DataRowToModel(row);
						list.Add(new OA_UploadFile_Info
						{
							Name = oa_GongWen_Outer_Files.FileName,
							Path = oa_GongWen_Outer_Files.FilePath,
							Format = oa_GongWen_Outer_Files.FilePath.Substring(oa_GongWen_Outer_Files.FilePath.LastIndexOf('.'))
						});
					}
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00022F74 File Offset: 0x00021174
		private List<OA.Model.OA_GongWen_Outer_Files> GetFiles()
		{
			List<OA.Model.OA_GongWen_Outer_Files> list = new List<OA.Model.OA_GongWen_Outer_Files>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<OA_UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<OA_UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (OA_UploadFile_Info oa_UploadFile_Info in list2)
				{
					list.Add(new OA.Model.OA_GongWen_Outer_Files
					{
						FileName = oa_UploadFile_Info.Name,
						FilePath = oa_UploadFile_Info.Path,
						Node = 4,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00023054 File Offset: 0x00021254
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null && this.model_gongwen_out.Node == 4)
			{
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
				OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.ChengBan, new Guid(base.UserId));
				viewers.Mark = YunEdu.Common.StringHelper.ToText(this.txtChengBan.Text.Trim());
				viewers.IsRead = 1;
				viewers.UpdateTime = new DateTime?(DateTime.Now);
				this.model_gongwen_out.Mark = YunEdu.Common.StringHelper.ToText(this.txtMarks.Text.Trim());
				if (this.bll_gongwen_out_view.GetChengBanNotWriteCount(this.model_gongwen_out.Id, new Guid(base.UserId)) == 0)
				{
					this.model_gongwen_out.Node = 5;
				}
				flag = this.bll_gongwen_out.MoveNext(this.model_gongwen_out, viewers, null, files);
			}
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x04000289 RID: 649
		public Guid GongWenId = Guid.Empty;

		// Token: 0x0400028A RID: 650
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x0400028B RID: 651
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x0400028C RID: 652
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400028D RID: 653
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400028E RID: 654
		private OA.Model.OA_GongWen_Outer model_gongwen_out = new OA.Model.OA_GongWen_Outer();

		// Token: 0x0400028F RID: 655
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x04000290 RID: 656
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000291 RID: 657
		protected HtmlForm form1;

		// Token: 0x04000292 RID: 658
		protected TextBox txtReciveUnit;

		// Token: 0x04000293 RID: 659
		protected TextBox txtReciveNo;

		// Token: 0x04000294 RID: 660
		protected TextBox txtTitle;

		// Token: 0x04000295 RID: 661
		protected HiddenField hidUploadFile;

		// Token: 0x04000296 RID: 662
		protected TextBox txtNiBan;

		// Token: 0x04000297 RID: 663
		protected HtmlGenericControl yueshi_important;

		// Token: 0x04000298 RID: 664
		protected TextBox txtYueShi;

		// Token: 0x04000299 RID: 665
		protected TextBox txtPiBan;

		// Token: 0x0400029A RID: 666
		protected TextBox txtChengBan;

		// Token: 0x0400029B RID: 667
		protected TextBox txtMarks;

		// Token: 0x0400029C RID: 668
		protected Button btnSave;
	}
}
