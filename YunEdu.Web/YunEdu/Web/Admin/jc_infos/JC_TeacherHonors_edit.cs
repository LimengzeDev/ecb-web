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
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000199 RID: 409
	public class JC_TeacherHonors_edit : AdminCommonJC
	{
		// Token: 0x06000BB0 RID: 2992 RVA: 0x000FF1A4 File Offset: 0x000FD3A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (base.Request.QueryString["module"] != null)
			{
				this.module = base.Request.QueryString["module"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.DropDS();
				if (base.RoleLevel.Contains(6.ToString()) || base.RoleLevel.Contains(4.ToString()))
				{
					string[] array = base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					});
					if (array.Length > 3)
					{
						this.dropDS.SelectedValue = array[1];
						this.dropDS.Enabled = false;
						this.dropXQ.Items.Clear();
						this.dropXQ.Items.Add(new ListItem(this.bllAreas.GetList(string.Format("ColumnID={0}", array[2])).Tables[0].Rows[0]["AreaName"].ToString(), "0"));
						this.dropXQ.Enabled = false;
						this.dropSchool.Items.Clear();
						this.dropSchool.Items.Add(new ListItem(this.bllAreas.GetList(string.Format("ColumnID={0}", base.modelAreaUser.ColumnID.ToString())).Tables[0].Rows[0]["AreaName"].ToString(), base.modelAreaUser.ColumnID.ToString()));
						this.dropSchool.Enabled = false;
						this.hfldSchool.Value = base.modelAreaUser.ColumnID.ToString();
						if (base.RoleLevel.Contains(6.ToString()))
						{
							YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(new Guid(base.UserId));
							if (modelByUserId != null)
							{
								this.hfldTeacher.Value = modelByUserId.UserNo;
								this.txtTeacher.Text = modelByUserId.TName;
								this.aBtn.Visible = false;
							}
						}
					}
				}
				this.DropDictionarye();
				if (this.id != string.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000FF448 File Offset: 0x000FD648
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

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000FF58C File Offset: 0x000FD78C
		private void DropDS()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("ParentID=1 and IsDelete=0 and IsSub=0");
			GetRecordByPageOrder.BindDropDownList(this.dropDS, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择城市", "");
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000FF5F0 File Offset: 0x000FD7F0
		private void DropXQ()
		{
			this.ds.Clear();
			if (this.dropDS.SelectedValue != string.Empty)
			{
				this.ds = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 AND ParentID=" + this.dropDS.SelectedValue);
				GetRecordByPageOrder.BindDropDownList(this.dropXQ, this.ds.Tables[0], string.Empty, "AreaName", "ColumnPath", "请选择县区", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.dropXQ, null, string.Empty, "", "", "请选择县区", "");
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000FF6A0 File Offset: 0x000FD8A0
		private void DropSchool()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 AND columnPath like '" + this.dropXQ.SelectedValue + "|%'");
			GetRecordByPageOrder.BindDropDownList(this.dropSchool, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择学校", "");
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000FF718 File Offset: 0x000FD918
		private void Add()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			Guid honorCode = Guid.NewGuid();
			jc_TeacherHonors.ID = honorCode;
			jc_TeacherHonors.AwardsName = this.txtName.Text;
			jc_TeacherHonors.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherHonors.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherHonors.TypeCode = this.dropType.SelectedValue;
			jc_TeacherHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherHonors.RankCode = this.dropRank.SelectedValue;
			jc_TeacherHonors.ToAwardsUnit = this.txtBzrName.Text;
			jc_TeacherHonors.AwardsDesc = this.txtSummary.Text;
			jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors))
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
					jc_AwardsAttachment.AttachmentType = new int?(1);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
				}
				if (this.module != "")
				{
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherHonors_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000FFA4C File Offset: 0x000FDC4C
		private void Show()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			jc_TeacherHonors = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
			if (jc_TeacherHonors != null)
			{
				this.txtName.Text = jc_TeacherHonors.AwardsName;
				this.txtBzrName.Text = jc_TeacherHonors.ToAwardsUnit;
				this.txtDate.Text = ((jc_TeacherHonors.AwardsDate == null) ? string.Empty : DateTime.Parse(jc_TeacherHonors.AwardsDate.ToString()).ToString("yyyy-MM-dd"));
				this.txtSummary.Text = jc_TeacherHonors.AwardsDesc;
				this.txtTeacher.Text = new YunEdu.BLL.UserInfos().GetModelByUserNo(jc_TeacherHonors.TeacherNo).TName;
				this.hfldTeacher.Value = jc_TeacherHonors.TeacherNo;
				this.dropType.SelectedValue = jc_TeacherHonors.TypeCode;
				this.dropLeve.SelectedValue = jc_TeacherHonors.LeveCode;
				this.dropRank.SelectedValue = jc_TeacherHonors.RankCode;
				string text = string.Empty;
				string text2 = string.Empty;
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(jc_TeacherHonors.ColumnID.ToString()));
				if (model != null)
				{
					text = model.ColumnPath.Substring(model.ColumnPath.IndexOf("|") + 1, model.ColumnPath.Length - (model.ColumnPath.IndexOf("|") + 1));
					this.dropDS.SelectedValue = text.Substring(0, text.IndexOf("|"));
					this.DropXQ();
					string[] array = model.ColumnPath.Split(new char[]
					{
						'|'
					});
					int num = 0;
					while (num < array.Length && num < 3)
					{
						text2 = text2 + array[num] + "|";
						num++;
					}
					this.dropXQ.SelectedValue = text2.Substring(0, text2.LastIndexOf("|"));
				}
				this.DropSchool();
				this.dropSchool.SelectedValue = jc_TeacherHonors.ColumnID.ToString();
				this.hfldSchool.Value = jc_TeacherHonors.ColumnID.ToString();
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + jc_TeacherHonors.ID + "' and AttachmentType = 1");
				this.pics.InnerHtml = this.GetAlbumHtml(list);
				base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script>GetJson(" + Json.DtToSON(list.Tables[0]) + ");</script>");
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000FFD0C File Offset: 0x000FDF0C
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

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000FFE54 File Offset: 0x000FE054
		private void Edit()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			jc_TeacherHonors.ID = new Guid(this.id);
			jc_TeacherHonors.AwardsName = this.txtName.Text;
			jc_TeacherHonors.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherHonors.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherHonors.TypeCode = this.dropType.SelectedValue;
			jc_TeacherHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherHonors.RankCode = this.dropRank.SelectedValue;
			jc_TeacherHonors.ToAwardsUnit = this.txtBzrName.Text;
			jc_TeacherHonors.AwardsDesc = this.txtSummary.Text;
			jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_TeacherHonors().Update(jc_TeacherHonors))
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
					jc_AwardsAttachment.AttachmentType = new int?(1);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					list.Add("'" + jc_AwardsAttachment.ID + "'");
				}
				new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(this.id), string.Join(",", list));
				if (this.module != "")
				{
					MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherHonors_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x001001CB File Offset: 0x000FE3CB
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x040018BD RID: 6333
		private DataSet ds = new DataSet();

		// Token: 0x040018BE RID: 6334
		private string id = string.Empty;

		// Token: 0x040018BF RID: 6335
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040018C0 RID: 6336
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040018C1 RID: 6337
		private string module = "";

		// Token: 0x040018C2 RID: 6338
		protected HtmlForm form1;

		// Token: 0x040018C3 RID: 6339
		protected TextBox txtName;

		// Token: 0x040018C4 RID: 6340
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040018C5 RID: 6341
		protected DropDownList dropDS;

		// Token: 0x040018C6 RID: 6342
		protected DropDownList dropXQ;

		// Token: 0x040018C7 RID: 6343
		protected DropDownList dropSchool;

		// Token: 0x040018C8 RID: 6344
		protected HiddenField hfldSchool;

		// Token: 0x040018C9 RID: 6345
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040018CA RID: 6346
		protected HiddenField hfldTeacher;

		// Token: 0x040018CB RID: 6347
		protected TextBox txtTeacher;

		// Token: 0x040018CC RID: 6348
		protected HtmlAnchor aBtn;

		// Token: 0x040018CD RID: 6349
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040018CE RID: 6350
		protected DropDownList dropType;

		// Token: 0x040018CF RID: 6351
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040018D0 RID: 6352
		protected DropDownList dropLeve;

		// Token: 0x040018D1 RID: 6353
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x040018D2 RID: 6354
		protected DropDownList dropRank;

		// Token: 0x040018D3 RID: 6355
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x040018D4 RID: 6356
		protected TextBox txtBzrName;

		// Token: 0x040018D5 RID: 6357
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x040018D6 RID: 6358
		protected TextBox txtDate;

		// Token: 0x040018D7 RID: 6359
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x040018D8 RID: 6360
		protected HiddenField hfldFileJSON;

		// Token: 0x040018D9 RID: 6361
		protected HtmlGenericControl pics;

		// Token: 0x040018DA RID: 6362
		protected TextBox txtSummary;

		// Token: 0x040018DB RID: 6363
		protected Button btnSubmit;
	}
}
