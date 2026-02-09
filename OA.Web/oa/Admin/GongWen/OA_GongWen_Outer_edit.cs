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
	// Token: 0x0200003D RID: 61
	public class OA_GongWen_Outer_edit : AdminCommonJC
	{
		// Token: 0x06000186 RID: 390 RVA: 0x000231DC File Offset: 0x000213DC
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

		// Token: 0x06000187 RID: 391 RVA: 0x00023248 File Offset: 0x00021448
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtMarks.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Mark);
				string[] viewersString = this.bll_gongwen_out_view.GetViewersString(this.model_gongwen_out.Id, CommonEnum.OuterNode.NiBan);
				this.hidpibanren.Value = viewersString[1];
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

		// Token: 0x06000188 RID: 392 RVA: 0x00023424 File Offset: 0x00021624
		private List<OA.Model.OA_GongWen_Outer_View> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_Outer_View> list = new List<OA.Model.OA_GongWen_Outer_View>();
			if (!string.IsNullOrEmpty(this.hidpibanren.Value))
			{
				value = "[" + this.hidpibanren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				list.Add(new OA.Model.OA_GongWen_Outer_View
				{
					Id = Guid.NewGuid(),
					ColumnId = base.modelAreaUser.ColumnID,
					ColumnPath = base.modelAreaUser.ColumnPath,
					Viewer = new Guid(list2[0].UserId),
					ViewerType = 1.ToString(),
					Node = 1,
					IsRead = 0,
					CreatTime = DateTime.Now,
					Creator = new Guid(base.UserId)
				});
			}
			return list;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00023518 File Offset: 0x00021718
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
						Node = 0,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000235F8 File Offset: 0x000217F8
		private void SetData(OA.Model.OA_GongWen_Outer model)
		{
			model.ReciveUnit = YunEdu.Common.StringHelper.ToText(this.txtReciveUnit.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = YunEdu.Common.StringHelper.ToText(this.txtReciveNo.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Title = YunEdu.Common.StringHelper.ToText(this.txtTitle.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Mark = YunEdu.Common.StringHelper.ToText(this.txtMarks.Text.Trim());
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000236CC File Offset: 0x000218CC
		private void AddGongWen()
		{
			this.model_gongwen_out = new OA.Model.OA_GongWen_Outer();
			this.SetData(this.model_gongwen_out);
			if (!string.IsNullOrEmpty(this.model_gongwen_out.ReciveNo) && this.bll_gongwen_out.Exists(Guid.Empty, this.model_gongwen_out.ReciveNo, base.modelAreaUser.ColumnID))
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','来文字号已存在！',0)");
				return;
			}
			this.model_gongwen_out.ColumnId = base.modelAreaUser.ColumnID;
			this.model_gongwen_out.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model_gongwen_out.Creator = new Guid(base.UserId);
			this.model_gongwen_out.CreateTime = DateTime.Now;
			this.model_gongwen_out.Node = 0;
			List<OA.Model.OA_GongWen_Outer_View> viewers = this.GetViewers();
			List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
			bool flag = this.bll_gongwen_out.Add(this.model_gongwen_out, viewers, files);
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000237D0 File Offset: 0x000219D0
		private void EditGongWen()
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.SetData(this.model_gongwen_out);
				if (!string.IsNullOrEmpty(this.model_gongwen_out.ReciveNo) && this.bll_gongwen_out.Exists(this.model_gongwen_out.Id, this.model_gongwen_out.ReciveNo, base.modelAreaUser.ColumnID))
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','来文字号已存在！',0)");
					return;
				}
				List<OA.Model.OA_GongWen_Outer_View> viewers = this.GetViewers();
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
				if (this.model_gongwen_out.Node == 0)
				{
					flag = this.bll_gongwen_out.Update(this.model_gongwen_out, viewers, files);
				}
			}
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000238A2 File Offset: 0x00021AA2
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.GongWenId != Guid.Empty)
			{
				this.EditGongWen();
				return;
			}
			this.AddGongWen();
		}

		// Token: 0x0400029D RID: 669
		public Guid GongWenId = Guid.Empty;

		// Token: 0x0400029E RID: 670
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x0400029F RID: 671
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x040002A0 RID: 672
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x040002A1 RID: 673
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040002A2 RID: 674
		private OA.Model.OA_GongWen_Outer model_gongwen_out = new OA.Model.OA_GongWen_Outer();

		// Token: 0x040002A3 RID: 675
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x040002A4 RID: 676
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040002A5 RID: 677
		protected HtmlForm form1;

		// Token: 0x040002A6 RID: 678
		protected TextBox txtReciveUnit;

		// Token: 0x040002A7 RID: 679
		protected TextBox txtReciveNo;

		// Token: 0x040002A8 RID: 680
		protected TextBox txtTitle;

		// Token: 0x040002A9 RID: 681
		protected HiddenField hidpibanren;

		// Token: 0x040002AA RID: 682
		protected HiddenField hidUploadFile;

		// Token: 0x040002AB RID: 683
		protected TextBox txtMarks;

		// Token: 0x040002AC RID: 684
		protected Button btnSave;
	}
}
