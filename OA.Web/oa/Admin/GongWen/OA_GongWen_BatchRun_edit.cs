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
	// Token: 0x0200002D RID: 45
	public class OA_GongWen_BatchRun_edit : AdminCommonJC
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00019EEC File Offset: 0x000180EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
			}
			this.Session["path"] = YunEdu.Common.CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, YunEdu.Common.CodeTable.FileType.files);
			if (!base.IsPostBack && this.GongWenId != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00019F80 File Offset: 0x00018180
		public void Show()
		{
			this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
			if (this.modelGongWen != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveTitle);
				this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveNo);
				this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveUnit);
				List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
				DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.modelGongWen.Id + "' and TypeCode=2");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New = this.bll_gongwen_file.DataRowToModel(row);
						list.Add(new OA_UploadFile_Info
						{
							Name = oa_GongWen_Files_New.FileName,
							Path = oa_GongWen_Files_New.FilePath,
							Format = oa_GongWen_Files_New.FilePath.Substring(oa_GongWen_Files_New.FilePath.LastIndexOf('.'))
						});
					}
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0001A114 File Offset: 0x00018314
		private List<OA.Model.OA_GongWen_Files_New> GetFiles()
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<OA_UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<OA_UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (OA_UploadFile_Info oa_UploadFile_Info in list2)
				{
					list.Add(new OA.Model.OA_GongWen_Files_New
					{
						FileName = oa_UploadFile_Info.Name,
						FilePath = oa_UploadFile_Info.Path,
						TypeCode = 2.ToString(),
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0001A1E0 File Offset: 0x000183E0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.btnSave.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()))
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
					if (this.modelGongWen != null)
					{
						this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.pibanren, 1, new Guid(base.UserId), "1");
						if (this.modelGongWenView != null)
						{
							int levelIssued = this.modelGongWenView.LevelIssued;
							int levelInside = this.modelGongWenView.LevelInside;
							this.modelGongWenView.Mark = mark;
							this.modelGongWenView.CheckResult = new int?(1);
							this.modelGongWenView.IsRead = 1;
							this.modelGongWenView.UpdateTime = new DateTime?(DateTime.Now);
							if (this.modelGongWen.IssuedCode != Convert.ToInt32(CommonEnum.Issued.YiBanLi).ToString())
							{
								this.modelGongWen.IssuedCode = Convert.ToInt32(CommonEnum.Issued.YiBanLi).ToString();
								this.modelGongWen.LevelIssued = this.modelGongWen.LevelIssued + 1;
							}
							Guid id = Guid.NewGuid();
							List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
							list.Add(new OA.Model.OA_GongWen_View_Record
							{
								Id = id,
								Viewer = new Guid(base.UserId),
								ViewerType = Convert.ToInt32(CommonEnum.ViewerType.banliren).ToString(),
								ColumnId = base.modelAreaUser.ColumnID,
								ColumnPath = base.modelAreaUser.ColumnPath,
								Mark = this.txtHandle.Text.Trim(),
								CheckResult = new int?(1),
								UpdateTime = new DateTime?(DateTime.Now),
								CreatTime = DateTime.Now,
								Creator = this.modelGongWenView.Creator,
								IsOver = new int?(1),
								IsRead = 1,
								LevelIssued = levelIssued,
								LevelInside = levelInside
							});
							List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
							bool flag = this.bllGongWen.UpdateIssuedGongWen(this.modelGongWen, this.modelGongWenView, list, files);
							if (flag)
							{
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = this.GongWenId;
								oa_GongWen_Operations.KeyId = this.modelGongWenView.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.cleared).ToString();
								oa_GongWen_Operations.Issued = true;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(base.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = this.GongWenId;
								oa_GongWen_Operations.KeyId = id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.banliqingkuang).ToString();
								oa_GongWen_Operations.Issued = true;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(base.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
							}
						}
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '批办完成！', 1);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnSave.Enabled = true;
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '批办失败！', 2);");
					return;
				}
			}
			this.btnSave.Enabled = true;
			YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '信息不全，请检查！', 2);");
		}

		// Token: 0x04000178 RID: 376
		public Guid GongWenId = Guid.Empty;

		// Token: 0x04000179 RID: 377
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x0400017A RID: 378
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400017B RID: 379
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400017C RID: 380
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400017D RID: 381
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400017E RID: 382
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400017F RID: 383
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000180 RID: 384
		protected HtmlForm form1;

		// Token: 0x04000181 RID: 385
		protected TextBox txtTitle;

		// Token: 0x04000182 RID: 386
		protected TextBox txtGongWenNo;

		// Token: 0x04000183 RID: 387
		protected TextBox txtServiceUnit;

		// Token: 0x04000184 RID: 388
		protected HiddenField hidUploadFile;

		// Token: 0x04000185 RID: 389
		protected TextBox txtContents;

		// Token: 0x04000186 RID: 390
		protected TextBox txtHandle;

		// Token: 0x04000187 RID: 391
		protected Button btnSave;
	}
}
