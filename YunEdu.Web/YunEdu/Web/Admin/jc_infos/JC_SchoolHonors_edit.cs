using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000168 RID: 360
	public class JC_SchoolHonors_edit : AdminCommonJC
	{
		// Token: 0x06000A2B RID: 2603 RVA: 0x000DF104 File Offset: 0x000DD304
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.DropDictionarye();
				if (this.id != string.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x000DF170 File Offset: 0x000DD370
		private void DropDictionarye()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='JSHJLB'";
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

		// Token: 0x06000A2D RID: 2605 RVA: 0x000DF2B4 File Offset: 0x000DD4B4
		private void Add()
		{
			YunEdu.Model.JC_SchoolHonors jc_SchoolHonors = new YunEdu.Model.JC_SchoolHonors();
			Guid honorCode = Guid.NewGuid();
			jc_SchoolHonors.ID = honorCode;
			jc_SchoolHonors.AwardsName = this.txtName.Text;
			jc_SchoolHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.UC_GetAreaList.SchoolValue)).ColumnPath;
			jc_SchoolHonors.ColumnID = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jc_SchoolHonors.TypeCode = this.dropType.SelectedValue;
			jc_SchoolHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_SchoolHonors.RankCode = this.dropRank.SelectedValue;
			jc_SchoolHonors.ToAwardsUnit = this.txtBzrName.Text;
			jc_SchoolHonors.AwardsDesc = this.txtSummary.Text;
			jc_SchoolHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_SchoolHonors.CreateDate = new DateTime?(DateTime.Now);
			jc_SchoolHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_SchoolHonors.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_SchoolHonors().Add(jc_SchoolHonors))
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
					jc_AwardsAttachment.AttachmentType = new int?(3);
					jc_AwardsAttachment.SchoolColumnID = jc_SchoolHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_SchoolHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
				}
				MessageBox.ShowAndRedirect(this, "添加成功！", "JC_SchoolHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000DF58C File Offset: 0x000DD78C
		private void Show()
		{
			YunEdu.Model.JC_SchoolHonors jc_SchoolHonors = new YunEdu.Model.JC_SchoolHonors();
			jc_SchoolHonors = new YunEdu.BLL.JC_SchoolHonors().GetModel(new Guid(this.id));
			if (jc_SchoolHonors != null)
			{
				this.txtName.Text = jc_SchoolHonors.AwardsName;
				this.txtBzrName.Text = jc_SchoolHonors.ToAwardsUnit;
				this.txtDate.Text = ((jc_SchoolHonors.AwardsDate == null) ? string.Empty : DateTime.Parse(jc_SchoolHonors.AwardsDate.ToString()).ToString("yyyy-MM-dd"));
				this.txtSummary.Text = jc_SchoolHonors.AwardsDesc;
				this.dropType.SelectedValue = jc_SchoolHonors.TypeCode;
				this.dropLeve.SelectedValue = jc_SchoolHonors.LeveCode;
				this.dropRank.SelectedValue = jc_SchoolHonors.RankCode;
				this.UC_GetAreaList.SchoolValue = jc_SchoolHonors.ColumnID.ToString();
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + jc_SchoolHonors.ID + "' order by UploadDate");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					this.pics.InnerHtml = this.GetAlbumHtml(list);
					base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script>GetJson(" + Json.DtToSON(list.Tables[0]) + ");</script>");
				}
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x000DF724 File Offset: 0x000DD924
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

		// Token: 0x06000A30 RID: 2608 RVA: 0x000DF86C File Offset: 0x000DDA6C
		private void Edit()
		{
			YunEdu.Model.JC_SchoolHonors jc_SchoolHonors = new YunEdu.Model.JC_SchoolHonors();
			jc_SchoolHonors.ID = new Guid(this.id);
			jc_SchoolHonors.AwardsName = this.txtName.Text;
			jc_SchoolHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.UC_GetAreaList.SchoolValue)).ColumnPath;
			jc_SchoolHonors.ColumnID = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jc_SchoolHonors.TypeCode = this.dropType.SelectedValue;
			jc_SchoolHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_SchoolHonors.RankCode = this.dropRank.SelectedValue;
			jc_SchoolHonors.ToAwardsUnit = this.txtBzrName.Text;
			jc_SchoolHonors.AwardsDesc = this.txtSummary.Text;
			jc_SchoolHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_SchoolHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_SchoolHonors.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_SchoolHonors().Update(jc_SchoolHonors))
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
					jc_AwardsAttachment.HonorCode = new Guid(this.id);
					jc_AwardsAttachment.UploadDate = list2[i].UploadDate;
					jc_AwardsAttachment.FileSize = list2[i].FileSize;
					jc_AwardsAttachment.FileFormatCode = list2[i].FileFormatCode;
					string str = DateTime.Now.ToString("yyyyMMddhhmmssfff") + i;
					File.Move(base.Server.MapPath(list2[i].FilePath), base.Server.MapPath(directory + str + list2[i].FileFormatCode));
					jc_AwardsAttachment.FilePath = directory + str + list2[i].FileFormatCode;
					jc_AwardsAttachment.AttachmentType = new int?(3);
					jc_AwardsAttachment.SchoolColumnID = jc_SchoolHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_SchoolHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					list.Add("'" + jc_AwardsAttachment.ID + "'");
				}
				new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(this.id), string.Join(",", list));
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_SchoolHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000DFB8A File Offset: 0x000DDD8A
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x0400146B RID: 5227
		private DataSet ds = new DataSet();

		// Token: 0x0400146C RID: 5228
		private string id = string.Empty;

		// Token: 0x0400146D RID: 5229
		private AdminCommon ac = new AdminCommon();

		// Token: 0x0400146E RID: 5230
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400146F RID: 5231
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001470 RID: 5232
		protected HtmlForm form1;

		// Token: 0x04001471 RID: 5233
		protected TextBox txtName;

		// Token: 0x04001472 RID: 5234
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001473 RID: 5235
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001474 RID: 5236
		protected CustomValidator CustomValidator1;

		// Token: 0x04001475 RID: 5237
		protected DropDownList dropType;

		// Token: 0x04001476 RID: 5238
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001477 RID: 5239
		protected DropDownList dropLeve;

		// Token: 0x04001478 RID: 5240
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x04001479 RID: 5241
		protected DropDownList dropRank;

		// Token: 0x0400147A RID: 5242
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x0400147B RID: 5243
		protected TextBox txtBzrName;

		// Token: 0x0400147C RID: 5244
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x0400147D RID: 5245
		protected TextBox txtDate;

		// Token: 0x0400147E RID: 5246
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x0400147F RID: 5247
		protected HiddenField hfldFileJSON;

		// Token: 0x04001480 RID: 5248
		protected HtmlGenericControl pics;

		// Token: 0x04001481 RID: 5249
		protected TextBox txtSummary;

		// Token: 0x04001482 RID: 5250
		protected Button btnSubmit;
	}
}
