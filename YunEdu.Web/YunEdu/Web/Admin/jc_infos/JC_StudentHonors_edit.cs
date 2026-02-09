using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000188 RID: 392
	public class JC_StudentHonors_edit : AdminCommonJC
	{
		// Token: 0x06000B19 RID: 2841 RVA: 0x000EF2B8 File Offset: 0x000ED4B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.aBtn.Visible = false;
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
				if (model != null)
				{
					this.txtStudent.Text = model.StudentName;
					this.hfldStudent.Value = base.UserId;
					YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
					if (model2 != null)
					{
						this.lblClassName.Text = model2.ClassName;
					}
					this.Area_Class1.ClassId = model.ClassID.ToString();
				}
			}
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = false;
			if (!base.IsPostBack)
			{
				this.DropDictionarye();
				if (this.id != string.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000EF41C File Offset: 0x000ED61C
		private void DropDictionarye()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='XSHJLB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropLeve, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择级别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropRank, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择等级", "");
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000EF560 File Offset: 0x000ED760
		private void Add()
		{
			YunEdu.Model.JC_StudentHonors jc_StudentHonors = new YunEdu.Model.JC_StudentHonors();
			Guid honorCode = Guid.NewGuid();
			jc_StudentHonors.ID = honorCode;
			jc_StudentHonors.AwardsName = this.txtName.Text;
			jc_StudentHonors.UserID = new Guid(this.hfldStudent.Value);
			jc_StudentHonors.StudentCode = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_StudentHonors.UserID).StudentCode;
			jc_StudentHonors.ColumnID = this.Area_Class1.CurrentColumnId;
			jc_StudentHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_StudentHonors.ColumnID.Value).ColumnPath;
			jc_StudentHonors.GradeID = new Guid(this.Area_Class1.GradeId);
			jc_StudentHonors.ClassID = new Guid(this.Area_Class1.ClassId);
			jc_StudentHonors.TypeCode = this.dropType.SelectedValue;
			jc_StudentHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_StudentHonors.RankCode = this.dropRank.SelectedValue;
			jc_StudentHonors.ToAwardsUnit = this.txtBzrName.Text;
			jc_StudentHonors.AwardsDesc = this.txtSummary.Text;
			jc_StudentHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_StudentHonors.CreateDate = new DateTime?(DateTime.Now);
			jc_StudentHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_StudentHonors.LastEditBy = new Guid(base.UserId);
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(jc_StudentHonors.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				jc_StudentHonors.SchoolYear = jc_TermInfos.SchoolYear;
				jc_StudentHonors.TermID = jc_TermInfos.ID;
				jc_StudentHonors.Tutor = Guid.Empty;
				if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
				{
					YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(DataSecurity.FilteSQLStrAll(this.hidTeacherNo.Value));
					if (modelByUserNo != null)
					{
						jc_StudentHonors.Tutor = modelByUserNo.UserID;
					}
				}
				if (new YunEdu.BLL.JC_StudentHonors().Add(jc_StudentHonors))
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
					if (!Directory.Exists(base.Server.MapPath(directory)))
					{
						Directory.CreateDirectory(base.Server.MapPath(directory));
					}
					List<YunEdu.Model.JC_AwardsAttachment> list = javaScriptSerializer.Deserialize(this.hfldFileJSON.Value, typeof(List<YunEdu.Model.JC_AwardsAttachment>)) as List<YunEdu.Model.JC_AwardsAttachment>;
					for (int i = 0; i < list.Count; i++)
					{
						YunEdu.Model.JC_AwardsAttachment jc_AwardsAttachment = new YunEdu.Model.JC_AwardsAttachment();
						jc_AwardsAttachment.HonorCode = honorCode;
						jc_AwardsAttachment.UploadDate = list[i].UploadDate;
						jc_AwardsAttachment.FileSize = list[i].FileSize;
						jc_AwardsAttachment.FileFormatCode = list[i].FileFormatCode;
						string str = DateTime.Now.ToString("yyyyMMddhhmmssfff") + i;
						File.Move(base.Server.MapPath(list[i].FilePath), base.Server.MapPath(directory + str + list[i].FileFormatCode));
						jc_AwardsAttachment.FilePath = directory + str + list[i].FileFormatCode;
						jc_AwardsAttachment.AttachmentType = new int?(4);
						jc_AwardsAttachment.SchoolColumnID = jc_StudentHonors.ColumnID;
						jc_AwardsAttachment.SchoolColumnPath = jc_StudentHonors.ColumnPath;
						jc_AwardsAttachment.ID = Guid.NewGuid();
						new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					}
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_StudentHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
				return;
			}
			MessageBox.Show(this, "添加失败：学校没有添加当前学期！");
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000EF920 File Offset: 0x000EDB20
		private void Show()
		{
			YunEdu.Model.JC_StudentHonors jc_StudentHonors = new YunEdu.Model.JC_StudentHonors();
			jc_StudentHonors = new YunEdu.BLL.JC_StudentHonors().GetModel(new Guid(this.id));
			if (jc_StudentHonors != null)
			{
				this.Area_Class1.ClassId = jc_StudentHonors.ClassID.ToString();
				this.txtName.Text = jc_StudentHonors.AwardsName;
				this.txtBzrName.Text = jc_StudentHonors.ToAwardsUnit;
				this.txtDate.Text = jc_StudentHonors.AwardsDate.ToString();
				this.txtSummary.Text = jc_StudentHonors.AwardsDesc;
				this.txtStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_StudentHonors.UserID).StudentName;
				this.hfldStudent.Value = jc_StudentHonors.UserID.ToString();
				this.dropType.SelectedValue = jc_StudentHonors.TypeCode;
				this.dropLeve.SelectedValue = jc_StudentHonors.LeveCode;
				this.dropRank.SelectedValue = jc_StudentHonors.RankCode;
				this.aBtn.Visible = false;
				Guid tutor = jc_StudentHonors.Tutor;
				if (jc_StudentHonors.Tutor != Guid.Empty)
				{
					YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(jc_StudentHonors.Tutor);
					if (modelByUserId != null)
					{
						this.txtTName.Text = modelByUserId.TName;
						this.hidTeacherNo.Value = modelByUserId.UserNo;
					}
				}
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + jc_StudentHonors.ID + "'");
				this.pics.InnerHtml = this.GetAlbumHtml(list);
				base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script>GetJson(" + Json.DtToSON(list.Tables[0]) + ");</script>");
			}
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000EFB00 File Offset: 0x000EDD00
		private string GetAlbumHtml(DataSet ds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
			{
				stringBuilder.Append("    <li class=\"myli\" id=\"" + ds.Tables[0].Rows[i]["FilePath"] + "\">");
				stringBuilder.Append(string.Concat(new object[]
				{
					"    <a href=\"",
					ds.Tables[0].Rows[i]["FilePath"],
					"\" target=\"_blank\"><img style=\"border:3px solid rgba(221, 221, 221, 1);\" src=\"",
					ds.Tables[0].Rows[i]["FilePath"],
					"\" class=\"myimg\"/></a>"
				}));
				stringBuilder.Append("    <div style=\" position:absolute; right:8px; bottom:5px;\">");
				stringBuilder.Append("        <img title=\"点击删除\" src=\"../images/delete.png\" onclick=\"delImage('" + ds.Tables[0].Rows[i]["FilePath"] + "');\" />");
				stringBuilder.Append("    </div>");
				stringBuilder.Append("    </li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x000EFC48 File Offset: 0x000EDE48
		private void Edit()
		{
			YunEdu.Model.JC_StudentHonors model = new YunEdu.BLL.JC_StudentHonors().GetModel(new Guid(this.id));
			model.AwardsName = this.txtName.Text;
			model.TypeCode = this.dropType.SelectedValue;
			model.LeveCode = this.dropLeve.SelectedValue;
			model.RankCode = this.dropRank.SelectedValue;
			model.ToAwardsUnit = this.txtBzrName.Text;
			model.AwardsDesc = this.txtSummary.Text;
			model.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			model.LastEditDate = new DateTime?(DateTime.Now);
			model.LastEditBy = new Guid(base.UserId);
			model.Tutor = Guid.Empty;
			if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
			{
				YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(DataSecurity.FilteSQLStrAll(this.hidTeacherNo.Value));
				if (modelByUserNo != null)
				{
					model.Tutor = modelByUserNo.UserID;
				}
			}
			if (new YunEdu.BLL.JC_StudentHonors().Update(model))
			{
				List<string> list = new List<string>();
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
				if (!Directory.Exists(base.Server.MapPath(directory)))
				{
					Directory.CreateDirectory(base.Server.MapPath(directory));
				}
				List<YunEdu.Model.JC_AwardsAttachment> list2 = javaScriptSerializer.Deserialize(this.hfldFileJSON.Value, typeof(List<YunEdu.Model.JC_AwardsAttachment>)) as List<YunEdu.Model.JC_AwardsAttachment>;
				for (int i = 0; i < list2.Count; i++)
				{
					YunEdu.Model.JC_AwardsAttachment jc_AwardsAttachment = new YunEdu.Model.JC_AwardsAttachment();
					jc_AwardsAttachment.HonorCode = model.ID;
					jc_AwardsAttachment.UploadDate = list2[i].UploadDate;
					jc_AwardsAttachment.FileSize = list2[i].FileSize;
					jc_AwardsAttachment.FileFormatCode = list2[i].FileFormatCode;
					string str = DateTime.Now.ToString("yyyyMMddhhmmssfff") + i;
					File.Move(base.Server.MapPath(list2[i].FilePath), base.Server.MapPath(directory + str + list2[i].FileFormatCode));
					jc_AwardsAttachment.FilePath = directory + str + list2[i].FileFormatCode;
					jc_AwardsAttachment.AttachmentType = new int?(4);
					jc_AwardsAttachment.SchoolColumnID = model.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = model.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					list.Add("'" + jc_AwardsAttachment.ID.ToString() + "'");
				}
				new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(this.id), string.Join(",", list));
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_StudentHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000EFF77 File Offset: 0x000EE177
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x040016FF RID: 5887
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001700 RID: 5888
		private string id = string.Empty;

		// Token: 0x04001701 RID: 5889
		protected HtmlForm form1;

		// Token: 0x04001702 RID: 5890
		protected TextBox txtName;

		// Token: 0x04001703 RID: 5891
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001704 RID: 5892
		protected Label lblClassName;

		// Token: 0x04001705 RID: 5893
		protected Area_Class Area_Class1;

		// Token: 0x04001706 RID: 5894
		protected HiddenField hfldStudent;

		// Token: 0x04001707 RID: 5895
		protected TextBox txtStudent;

		// Token: 0x04001708 RID: 5896
		protected HtmlAnchor aBtn;

		// Token: 0x04001709 RID: 5897
		protected CustomValidator CustomValidator1;

		// Token: 0x0400170A RID: 5898
		protected DropDownList dropType;

		// Token: 0x0400170B RID: 5899
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400170C RID: 5900
		protected DropDownList dropLeve;

		// Token: 0x0400170D RID: 5901
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x0400170E RID: 5902
		protected DropDownList dropRank;

		// Token: 0x0400170F RID: 5903
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04001710 RID: 5904
		protected TextBox txtBzrName;

		// Token: 0x04001711 RID: 5905
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04001712 RID: 5906
		protected TextBox txtTName;

		// Token: 0x04001713 RID: 5907
		protected Button btnSelect;

		// Token: 0x04001714 RID: 5908
		protected HiddenField hidTeacherNo;

		// Token: 0x04001715 RID: 5909
		protected TextBox txtDate;

		// Token: 0x04001716 RID: 5910
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x04001717 RID: 5911
		protected HiddenField hfldFileJSON;

		// Token: 0x04001718 RID: 5912
		protected HtmlGenericControl pics;

		// Token: 0x04001719 RID: 5913
		protected TextBox txtSummary;

		// Token: 0x0400171A RID: 5914
		protected Button btnSubmit;
	}
}
