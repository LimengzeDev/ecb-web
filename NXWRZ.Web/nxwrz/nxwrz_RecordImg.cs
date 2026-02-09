using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001B RID: 27
	public class nxwrz_RecordImg : AdminCommonJC
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x000105D0 File Offset: 0x0000E7D0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request["classId"], out this.ClassId) && Guid.TryParse(base.Request["tid"], out this.ItemId) && DateTime.TryParse(base.Request["date"], out this.date))
			{
				if (!base.IsPostBack)
				{
					NXWRZ.Model.nxwrz_records model = this.bllRecord.GetModel(this.date, this.ItemId, this.ClassId);
					if (model != null)
					{
						this.txtComment.Text = model.Comment;
					}
				}
				StringBuilder stringBuilder = new StringBuilder("");
				DataTable dataTable = this.bllImg.GetList(string.Format("ItemId='{0}' and ClassId='{1}' and datediff(day,UploadTime,'{2}')=0", this.ItemId, this.ClassId, this.date.ToString("yyyy-MM-dd"))).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["ImgUrl"].ToString();
					string text2 = text.Insert(dataRow["ImgUrl"].ToString().LastIndexOf("."), "_");
					if (File.Exists(base.Server.MapPath(text2)))
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							text2,
							",",
							dataRow["Id"],
							"|"
						}));
					}
					else
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							text,
							",",
							dataRow["Id"],
							"|"
						}));
					}
				}
				this.hidImgList.Value = stringBuilder.ToString();
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000107F8 File Offset: 0x0000E9F8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				NXWRZ.Model.nxwrz_records_img model = this.bllImg.GetModel(this.date, this.ItemId, this.ClassId);
				NXWRZ.Model.nxwrz_records nxwrz_records = this.bllRecord.GetModel(this.date, this.ItemId, this.ClassId);
				YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.ClassId);
				NXWRZ.Model.nxwrz_dutys model3 = new NXWRZ.BLL.nxwrz_dutys().GetModel(model2.GradeId, this.date);
				if (nxwrz_records != null)
				{
					nxwrz_records.Comment = this.txtComment.Text;
					this.bllRecord.Update(nxwrz_records);
					MessageBox.ResponseScript(this, "parent.layer.msg('保存成功',{time:1500});ClosePage();");
				}
				else
				{
					nxwrz_records = new NXWRZ.Model.nxwrz_records();
					nxwrz_records.Id = Guid.NewGuid();
					if (model != null)
					{
						nxwrz_records.Id = model.RecordId;
					}
					nxwrz_records.ItemId = this.ItemId;
					nxwrz_records.UserId = new Guid(base.UserId);
					nxwrz_records.CreateTime = new DateTime?(this.date);
					nxwrz_records.Week = model3.WeekNum;
					nxwrz_records.DutyId = model3.Id;
					nxwrz_records.ClassId = this.ClassId;
					nxwrz_records.ColumnId = new int?(base.modelAreaUser.ColumnID);
					nxwrz_records.ColumnPath = base.modelAreaUser.ColumnPath;
					nxwrz_records.GradeId = model2.GradeId;
					nxwrz_records.Comment = this.txtComment.Text;
					nxwrz_records.ItemScore = -1;
					this.bllRecord.Add(nxwrz_records);
					MessageBox.ResponseScript(this, "parent.layer.msg('保存成功',{time:1500});ClosePage();");
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "layer.msg('保存失败')");
			}
		}

		// Token: 0x0400011E RID: 286
		private NXWRZ.BLL.nxwrz_records_img bllImg = new NXWRZ.BLL.nxwrz_records_img();

		// Token: 0x0400011F RID: 287
		private NXWRZ.BLL.nxwrz_records bllRecord = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x04000120 RID: 288
		private Guid ClassId;

		// Token: 0x04000121 RID: 289
		private Guid ItemId;

		// Token: 0x04000122 RID: 290
		private DateTime date;

		// Token: 0x04000123 RID: 291
		protected HtmlForm form1;

		// Token: 0x04000124 RID: 292
		protected TextBox txtComment;

		// Token: 0x04000125 RID: 293
		protected HiddenField hidUploadFile;

		// Token: 0x04000126 RID: 294
		protected HtmlGenericControl msgFile;

		// Token: 0x04000127 RID: 295
		protected Button btnSave;

		// Token: 0x04000128 RID: 296
		protected HiddenField hidImgList;
	}
}
