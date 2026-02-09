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
	// Token: 0x020001A1 RID: 417
	public class JC_TeacherResearchs_edit : AdminCommonJC
	{
		// Token: 0x06000BFC RID: 3068 RVA: 0x00105994 File Offset: 0x00103B94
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
			if (base.Request.QueryString["MenuId"] != null)
			{
				this._strMenuId = base.Request.QueryString["MenuId"];
			}
			if (!base.IsPostBack)
			{
				this.DropDS();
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
				this.DropDictionarye();
				if (!string.IsNullOrWhiteSpace(this.id))
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00105C30 File Offset: 0x00103E30
		private void DropDictionarye()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='CGHJLB'";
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

		// Token: 0x06000BFE RID: 3070 RVA: 0x00105D74 File Offset: 0x00103F74
		private void DropDS()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("ParentID=1 and IsDelete=0 and IsSub=0");
			GetRecordByPageOrder.BindDropDownList(this.dropDS, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择城市", "");
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00105DD8 File Offset: 0x00103FD8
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

		// Token: 0x06000C00 RID: 3072 RVA: 0x00105E88 File Offset: 0x00104088
		private void DropSchool()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 AND columnPath like '" + this.dropXQ.SelectedValue + "|%'");
			GetRecordByPageOrder.BindDropDownList(this.dropSchool, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择学校", "");
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00105F00 File Offset: 0x00104100
		private void Add()
		{
			YunEdu.Model.JC_TeacherResearchs jc_TeacherResearchs = new YunEdu.Model.JC_TeacherResearchs();
			Guid honorCode = Guid.NewGuid();
			jc_TeacherResearchs.ID = honorCode;
			jc_TeacherResearchs.AwardsName = this.txtName.Text;
			jc_TeacherResearchs.ResearchName = this.txtResearchs.Text;
			jc_TeacherResearchs.PublishUnit = this.txtPublishUnit.Text;
			jc_TeacherResearchs.PublishDate = new DateTime?(DateTime.Parse(this.txtPublishDate.Text));
			jc_TeacherResearchs.IsFirstAuthor = bool.Parse(this.rbtnList.SelectedValue);
			jc_TeacherResearchs.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherResearchs.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherResearchs.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherResearchs.TypeCode = this.dropType.SelectedValue;
			jc_TeacherResearchs.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherResearchs.RankCode = this.dropRank.SelectedValue;
			jc_TeacherResearchs.ToAwardsUnit = this.txtBzrName.Text;
			jc_TeacherResearchs.AwardsDesc = this.txtSummary.Text;
			jc_TeacherResearchs.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherResearchs.CreateDate = new DateTime?(DateTime.Now);
			jc_TeacherResearchs.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherResearchs.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_TeacherResearchs().Add(jc_TeacherResearchs))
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
					jc_AwardsAttachment.AttachmentType = new int?(2);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherResearchs.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherResearchs.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
				}
				if (this.module != "")
				{
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherResearchs_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherResearchs_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00106284 File Offset: 0x00104484
		private void Show()
		{
			YunEdu.Model.JC_TeacherResearchs jc_TeacherResearchs = new YunEdu.Model.JC_TeacherResearchs();
			jc_TeacherResearchs = new YunEdu.BLL.JC_TeacherResearchs().GetModel(new Guid(this.id));
			if (jc_TeacherResearchs != null)
			{
				this.txtName.Text = jc_TeacherResearchs.AwardsName;
				this.txtResearchs.Text = jc_TeacherResearchs.ResearchName;
				this.txtPublishDate.Text = DateTime.Parse(jc_TeacherResearchs.PublishDate.ToString()).ToString("yyyy-MM-dd");
				this.txtPublishUnit.Text = jc_TeacherResearchs.PublishUnit;
				this.txtBzrName.Text = jc_TeacherResearchs.ToAwardsUnit;
				this.rbtnList.SelectedValue = jc_TeacherResearchs.IsFirstAuthor.ToString();
				this.txtDate.Text = DateTime.Parse(jc_TeacherResearchs.AwardsDate.ToString()).ToString("yyyy-MM-dd");
				this.txtSummary.Text = jc_TeacherResearchs.AwardsDesc;
				this.txtTeacher.Text = new YunEdu.BLL.UserInfos().GetModelByUserNo(jc_TeacherResearchs.TeacherNo).TName;
				this.hfldTeacher.Value = jc_TeacherResearchs.TeacherNo;
				this.dropType.SelectedValue = jc_TeacherResearchs.TypeCode;
				this.dropLeve.SelectedValue = jc_TeacherResearchs.LeveCode;
				this.dropRank.SelectedValue = jc_TeacherResearchs.RankCode;
				string text = string.Empty;
				string text2 = string.Empty;
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(jc_TeacherResearchs.ColumnID.ToString()));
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
				this.dropSchool.SelectedValue = jc_TeacherResearchs.ColumnID.ToString();
				this.hfldSchool.Value = jc_TeacherResearchs.ColumnID.ToString();
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + jc_TeacherResearchs.ID + "' and AttachmentType = 2");
				this.pics.InnerHtml = this.GetAlbumHtml(list);
				base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script>GetJson(" + Json.DtToSON(list.Tables[0]) + ");</script>");
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0010659C File Offset: 0x0010479C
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

		// Token: 0x06000C04 RID: 3076 RVA: 0x001066E4 File Offset: 0x001048E4
		private void Edit()
		{
			YunEdu.Model.JC_TeacherResearchs jc_TeacherResearchs = new YunEdu.Model.JC_TeacherResearchs();
			jc_TeacherResearchs.ID = new Guid(this.id);
			jc_TeacherResearchs.AwardsName = this.txtName.Text;
			jc_TeacherResearchs.ResearchName = this.txtResearchs.Text;
			jc_TeacherResearchs.PublishUnit = this.txtPublishUnit.Text;
			jc_TeacherResearchs.PublishDate = new DateTime?(DateTime.Parse(this.txtPublishDate.Text));
			jc_TeacherResearchs.IsFirstAuthor = bool.Parse(this.rbtnList.SelectedValue);
			jc_TeacherResearchs.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherResearchs.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherResearchs.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherResearchs.TypeCode = this.dropType.SelectedValue;
			jc_TeacherResearchs.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherResearchs.RankCode = this.dropRank.SelectedValue;
			jc_TeacherResearchs.ToAwardsUnit = this.txtBzrName.Text;
			jc_TeacherResearchs.AwardsDesc = this.txtSummary.Text;
			jc_TeacherResearchs.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherResearchs.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherResearchs.LastEditBy = new Guid(base.UserId);
			if (new YunEdu.BLL.JC_TeacherResearchs().Update(jc_TeacherResearchs))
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
					jc_AwardsAttachment.AttachmentType = new int?(2);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherResearchs.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherResearchs.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					list.Add("'" + jc_AwardsAttachment.ID + "'");
				}
				new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(this.id), string.Join(",", list));
				Uri urlReferrer = base.Request.UrlReferrer;
				if (this.module != "")
				{
					MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherResearchs_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherResearchs_list.aspx?MenuId=" + this._strMenuId);
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00106AAB File Offset: 0x00104CAB
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00106ACC File Offset: 0x00104CCC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001977 RID: 6519
		private DataSet ds = new DataSet();

		// Token: 0x04001978 RID: 6520
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001979 RID: 6521
		private string module = "";

		// Token: 0x0400197A RID: 6522
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400197B RID: 6523
		private string id = string.Empty;

		// Token: 0x0400197C RID: 6524
		private string _strMenuId;

		// Token: 0x0400197D RID: 6525
		protected HtmlForm form1;

		// Token: 0x0400197E RID: 6526
		protected TextBox txtResearchs;

		// Token: 0x0400197F RID: 6527
		protected RequiredFieldValidator RequiredFieldValidator9;

		// Token: 0x04001980 RID: 6528
		protected TextBox txtPublishUnit;

		// Token: 0x04001981 RID: 6529
		protected RequiredFieldValidator RequiredFieldValidator10;

		// Token: 0x04001982 RID: 6530
		protected TextBox txtPublishDate;

		// Token: 0x04001983 RID: 6531
		protected RequiredFieldValidator RequiredFieldValidator11;

		// Token: 0x04001984 RID: 6532
		protected RadioButtonList rbtnList;

		// Token: 0x04001985 RID: 6533
		protected TextBox txtName;

		// Token: 0x04001986 RID: 6534
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001987 RID: 6535
		protected DropDownList dropDS;

		// Token: 0x04001988 RID: 6536
		protected DropDownList dropXQ;

		// Token: 0x04001989 RID: 6537
		protected DropDownList dropSchool;

		// Token: 0x0400198A RID: 6538
		protected HiddenField hfldSchool;

		// Token: 0x0400198B RID: 6539
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400198C RID: 6540
		protected HiddenField hfldTeacher;

		// Token: 0x0400198D RID: 6541
		protected TextBox txtTeacher;

		// Token: 0x0400198E RID: 6542
		protected HtmlAnchor aBtn;

		// Token: 0x0400198F RID: 6543
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001990 RID: 6544
		protected DropDownList dropType;

		// Token: 0x04001991 RID: 6545
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001992 RID: 6546
		protected DropDownList dropLeve;

		// Token: 0x04001993 RID: 6547
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x04001994 RID: 6548
		protected DropDownList dropRank;

		// Token: 0x04001995 RID: 6549
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04001996 RID: 6550
		protected TextBox txtDate;

		// Token: 0x04001997 RID: 6551
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x04001998 RID: 6552
		protected TextBox txtBzrName;

		// Token: 0x04001999 RID: 6553
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x0400199A RID: 6554
		protected HiddenField hfldFileJSON;

		// Token: 0x0400199B RID: 6555
		protected HtmlGenericControl pics;

		// Token: 0x0400199C RID: 6556
		protected TextBox txtSummary;

		// Token: 0x0400199D RID: 6557
		protected Button btnSubmit;
	}
}
