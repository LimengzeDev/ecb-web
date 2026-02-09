using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000092 RID: 146
	public class JC_TeacherHonors_edit : AdminCommonJC
	{
		// Token: 0x060003AE RID: 942 RVA: 0x00047620 File Offset: 0x00045820
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			bool flag2 = base.Request.QueryString["module"] != null;
			if (flag2)
			{
				this.module = base.Request.QueryString["module"].ToString();
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.DropDS();
				bool flag4 = base.RoleLevel.Contains(6.ToString()) || base.RoleLevel.Contains(4.ToString());
				if (flag4)
				{
					string[] array = base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					});
					bool flag5 = array.Length > 3;
					if (flag5)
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
						bool flag6 = base.RoleLevel.Contains(6.ToString());
						if (flag6)
						{
							YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(new Guid(base.UserId));
							bool flag7 = modelByUserId != null;
							if (flag7)
							{
								this.hfldTeacher.Value = modelByUserId.UserNo;
								this.txtTeacher.Text = modelByUserId.TName;
								this.aBtn.Visible = false;
							}
						}
					}
				}
				this.DropDictionarye();
				bool flag8 = this.id != string.Empty;
				if (flag8)
				{
					this.Show();
				}
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0004790C File Offset: 0x00045B0C
		private void DropDictionarye()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='JSHJLB'";
			bool flag = dataTable.DefaultView.Count > 0;
			if (flag)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
			bool flag2 = dataTable.DefaultView.Count > 0;
			if (flag2)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropLeve, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择级别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
			bool flag3 = dataTable.DefaultView.Count > 0;
			if (flag3)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropRank, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择等级", "");
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00047A6C File Offset: 0x00045C6C
		private void DropDS()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("ParentID=1 and IsDelete=0 and IsSub=0");
			GetRecordByPageOrder.BindDropDownList(this.dropDS, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择城市", "");
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00047AD4 File Offset: 0x00045CD4
		private void DropXQ()
		{
			this.ds.Clear();
			bool flag = this.dropDS.SelectedValue != string.Empty;
			if (flag)
			{
				this.ds = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 AND ParentID=" + this.dropDS.SelectedValue);
				GetRecordByPageOrder.BindDropDownList(this.dropXQ, this.ds.Tables[0], string.Empty, "AreaName", "ColumnPath", "请选择县区", "");
			}
			else
			{
				GetRecordByPageOrder.BindDropDownList(this.dropXQ, null, string.Empty, "", "", "请选择县区", "");
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00047B8C File Offset: 0x00045D8C
		private void DropSchool()
		{
			this.ds.Clear();
			this.ds = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 AND columnPath like '" + this.dropXQ.SelectedValue + "|%'");
			GetRecordByPageOrder.BindDropDownList(this.dropSchool, this.ds.Tables[0], string.Empty, "AreaName", "ColumnID", "请选择学校", "");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00047C08 File Offset: 0x00045E08
		private void Add()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			Guid guid = Guid.NewGuid();
			jc_TeacherHonors.ID = guid;
			jc_TeacherHonors.AwardsName = StringHelper.FilterIllegalWords(this.txtName.Text);
			jc_TeacherHonors.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherHonors.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherHonors.TypeCode = this.dropType.SelectedValue;
			jc_TeacherHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherHonors.RankCode = this.dropRank.SelectedValue;
			jc_TeacherHonors.ToAwardsUnit = StringHelper.FilterIllegalWords(this.txtBzrName.Text);
			jc_TeacherHonors.AwardsDesc = StringHelper.FilterIllegalWords(this.txtSummary.Text);
			jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditBy = new Guid(base.UserId);
			bool flag = new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors);
			if (flag)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
				bool flag2 = !Directory.Exists(base.Server.MapPath(directory));
				if (flag2)
				{
					Directory.CreateDirectory(base.Server.MapPath(directory));
				}
				List<YunEdu.Model.JC_AwardsAttachment> list = javaScriptSerializer.Deserialize(this.hfldFileJSON.Value, typeof(List<YunEdu.Model.JC_AwardsAttachment>)) as List<YunEdu.Model.JC_AwardsAttachment>;
				for (int i = 0; i < list.Count; i++)
				{
					YunEdu.Model.JC_AwardsAttachment jc_AwardsAttachment = new YunEdu.Model.JC_AwardsAttachment();
					jc_AwardsAttachment.HonorCode = guid;
					jc_AwardsAttachment.UploadDate = list[i].UploadDate;
					jc_AwardsAttachment.FileSize = list[i].FileSize;
					jc_AwardsAttachment.FileFormatCode = list[i].FileFormatCode;
					string str = DateTime.Now.ToString("yyyyMMddhhmmssfff") + i.ToString();
					File.Move(base.Server.MapPath(list[i].FilePath), base.Server.MapPath(directory + str + list[i].FileFormatCode));
					jc_AwardsAttachment.FilePath = directory + str + list[i].FileFormatCode;
					jc_AwardsAttachment.AttachmentType = new int?(1);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
				}
				ECB.PC.Model.ecb_Active_School ecb_Active_School = new ECB.PC.Model.ecb_Active_School();
				ecb_Active_School.ColumnId = jc_TeacherHonors.ColumnID;
				ecb_Active_School.ColumnPath = jc_TeacherHonors.ColumnPath;
				ecb_Active_School.ScoreType = new int?(2);
				ecb_Active_School.Score = new decimal?(1);
				ecb_Active_School.ContinueDays = new int?(0);
				ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
				ECB.PC.BLL.ecb_Active_School ecb_Active_School2 = new ECB.PC.BLL.ecb_Active_School();
				ecb_Active_School2.addActiveScore(ecb_Active_School);
				bool flag3 = this.module != "";
				if (flag3)
				{
					List<Guid> list2 = new List<Guid>();
					List<ECB.PC.Model.xy_app_msg> list3 = new List<ECB.PC.Model.xy_app_msg>();
					List<ECB.PC.Model.xy_app_msg_receive> list4 = new List<ECB.PC.Model.xy_app_msg_receive>();
					YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(this.hfldTeacher.Value);
					bool flag4 = modelByUserNo != null;
					if (flag4)
					{
						int num = 0;
						string[] array = new string[5];
						array[0] = "{\"content\":\"";
						array[1] = modelByUserNo.TName;
						array[2] = "教师的荣誉待审核。\",\"url\":\"/htmls/app-list/teacherHonors_audit.html?id=";
						int num2 = 3;
						Guid guid2 = guid;
						array[num2] = guid2.ToString();
						array[4] = "\",\"pcUrl\":\"\"}";
						string msg_content = string.Concat(array);
						this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
						this.modelxy_app_msg.id = Guid.NewGuid();
						this.modelxy_app_msg.cateId = "11";
						this.modelxy_app_msg.catePath = "11";
						this.modelxy_app_msg.businessId = guid.ToString();
						this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
						this.modelxy_app_msg.send_userId = new Guid(base.UserId);
						this.modelxy_app_msg.msg_type = new int?(2);
						this.modelxy_app_msg.receive_type = new int?(3);
						this.modelxy_app_msg.msg_title = "教师荣誉待审核";
						this.modelxy_app_msg.msg_content = msg_content;
						DataTable dataTable = new YunEdu.BLL.aspnet_UsersInRoles().GetList(" ColumnID=193 AND ColumnDepth=4  AND UserId!='" + base.UserId + "'").Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							bool flag5 = !list2.Contains(new Guid(dataRow["UserId"].ToString()));
							if (flag5)
							{
								list2.Add(new Guid(dataRow["UserId"].ToString()));
								list4.Add(this.modelxy_app_msg_receive);
								num++;
							}
						}
						this.modelxy_app_msg.receive_num = new int?(num);
						list3.Add(this.modelxy_app_msg);
						this.bllxy_app_msg_receive.Addappmsg(list3, list4);
					}
					MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherHonors_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
				}
				else
				{
					MessageBox.ShowAndRedirect(this, "添加成功！", "JC_TeacherHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00048338 File Offset: 0x00046538
		private void Show()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			jc_TeacherHonors = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
			bool flag = jc_TeacherHonors != null;
			if (flag)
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
				bool flag2 = model != null;
				if (flag2)
				{
					text = model.ColumnPath.Substring(model.ColumnPath.IndexOf("|") + 1, model.ColumnPath.Length - (model.ColumnPath.IndexOf("|") + 1));
					this.dropDS.SelectedValue = text.Substring(0, text.IndexOf("|"));
					this.DropXQ();
					string[] array = model.ColumnPath.Split(new char[]
					{
						'|'
					});
					for (int i = 0; i < array.Length; i++)
					{
						bool flag3 = i < 3;
						if (!flag3)
						{
							break;
						}
						text2 = text2 + array[i] + "|";
					}
					this.dropXQ.SelectedValue = text2.Substring(0, text2.LastIndexOf("|"));
				}
				this.DropSchool();
				this.dropSchool.SelectedValue = jc_TeacherHonors.ColumnID.ToString();
				this.hfldSchool.Value = jc_TeacherHonors.ColumnID.ToString();
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + jc_TeacherHonors.ID.ToString() + "' and AttachmentType = 1");
				this.pics.InnerHtml = this.GetAlbumHtml(list);
				base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script>GetJson(" + Json.DtToSON(list.Tables[0]) + ");</script>");
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00048638 File Offset: 0x00046838
		private string GetAlbumHtml(DataSet ds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string str = "    <li class=\"myli\" id=\"";
				object obj = ds.Tables[0].Rows[i]["FilePath"];
				stringBuilder2.Append(str + ((obj != null) ? obj.ToString() : null) + "\">");
				StringBuilder stringBuilder3 = stringBuilder;
				string[] array = new string[5];
				array[0] = "    <a href=\"";
				int num = 1;
				object obj2 = ds.Tables[0].Rows[i]["FilePath"];
				array[num] = ((obj2 != null) ? obj2.ToString() : null);
				array[2] = "\" target=\"_blank\"><img style=\"border:3px solid rgba(221, 221, 221, 1);\" src=\"";
				int num2 = 3;
				object obj3 = ds.Tables[0].Rows[i]["FilePath"];
				array[num2] = ((obj3 != null) ? obj3.ToString() : null);
				array[4] = "\" class=\"myimg\"/></a>";
				stringBuilder3.Append(string.Concat(array));
				stringBuilder.Append("    <div style=\" position:absolute; right:8px; bottom:5px;\">");
				StringBuilder stringBuilder4 = stringBuilder;
				string str2 = "        <img title=\"点击删除\" src=\"../images/delete.png\" onclick=\"delImage('";
				object obj4 = ds.Tables[0].Rows[i]["FilePath"];
				stringBuilder4.Append(str2 + ((obj4 != null) ? obj4.ToString() : null) + "');\" />");
				stringBuilder.Append("    </div>");
				stringBuilder.Append("    </li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000487B8 File Offset: 0x000469B8
		private void Edit()
		{
			YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
			jc_TeacherHonors.ID = new Guid(this.id);
			jc_TeacherHonors.AwardsName = StringHelper.FilterIllegalWords(this.txtName.Text);
			jc_TeacherHonors.TeacherNo = this.hfldTeacher.Value;
			jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ColumnPath;
			jc_TeacherHonors.ColumnID = new int?(int.Parse(this.hfldSchool.Value));
			jc_TeacherHonors.TypeCode = this.dropType.SelectedValue;
			jc_TeacherHonors.LeveCode = this.dropLeve.SelectedValue;
			jc_TeacherHonors.RankCode = this.dropRank.SelectedValue;
			jc_TeacherHonors.ToAwardsUnit = StringHelper.FilterIllegalWords(this.txtBzrName.Text);
			jc_TeacherHonors.AwardsDesc = StringHelper.FilterIllegalWords(this.txtSummary.Text);
			jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Now);
			jc_TeacherHonors.LastEditBy = new Guid(base.UserId);
			bool flag = new YunEdu.BLL.JC_TeacherHonors().Update(jc_TeacherHonors);
			if (flag)
			{
				List<string> list = new List<string>();
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
				bool flag2 = !Directory.Exists(base.Server.MapPath(directory));
				if (flag2)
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
					string str = DateTime.Now.ToString("yyyyMMddhhmmssfff") + i.ToString();
					File.Move(base.Server.MapPath(list2[i].FilePath), base.Server.MapPath(directory + str + list2[i].FileFormatCode));
					jc_AwardsAttachment.FilePath = directory + str + list2[i].FileFormatCode;
					jc_AwardsAttachment.AttachmentType = new int?(1);
					jc_AwardsAttachment.SchoolColumnID = jc_TeacherHonors.ColumnID;
					jc_AwardsAttachment.SchoolColumnPath = jc_TeacherHonors.ColumnPath;
					jc_AwardsAttachment.ID = Guid.NewGuid();
					new YunEdu.BLL.JC_AwardsAttachment().Add(jc_AwardsAttachment);
					list.Add("'" + jc_AwardsAttachment.ID.ToString() + "'");
				}
				new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(this.id), string.Join(",", list));
				bool flag3 = this.module != "";
				if (flag3)
				{
					MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherHonors_list.aspx?module=" + this.module + "&MenuId=" + base.Request.QueryString["MenuId"]);
				}
				else
				{
					MessageBox.ShowAndRedirect(this, "修改成功！", "JC_TeacherHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00048B84 File Offset: 0x00046D84
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.id == string.Empty;
			if (flag)
			{
				this.Add();
			}
			else
			{
				this.Edit();
			}
		}

		// Token: 0x04000843 RID: 2115
		private DataSet ds = new DataSet();

		// Token: 0x04000844 RID: 2116
		private string id = string.Empty;

		// Token: 0x04000845 RID: 2117
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000846 RID: 2118
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000847 RID: 2119
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x04000848 RID: 2120
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x04000849 RID: 2121
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x0400084A RID: 2122
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x0400084B RID: 2123
		private string module = "";

		// Token: 0x0400084C RID: 2124
		protected HtmlForm form1;

		// Token: 0x0400084D RID: 2125
		protected TextBox txtName;

		// Token: 0x0400084E RID: 2126
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400084F RID: 2127
		protected DropDownList dropDS;

		// Token: 0x04000850 RID: 2128
		protected DropDownList dropXQ;

		// Token: 0x04000851 RID: 2129
		protected DropDownList dropSchool;

		// Token: 0x04000852 RID: 2130
		protected HiddenField hfldSchool;

		// Token: 0x04000853 RID: 2131
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000854 RID: 2132
		protected HiddenField hfldTeacher;

		// Token: 0x04000855 RID: 2133
		protected TextBox txtTeacher;

		// Token: 0x04000856 RID: 2134
		protected HtmlAnchor aBtn;

		// Token: 0x04000857 RID: 2135
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000858 RID: 2136
		protected DropDownList dropType;

		// Token: 0x04000859 RID: 2137
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400085A RID: 2138
		protected DropDownList dropLeve;

		// Token: 0x0400085B RID: 2139
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x0400085C RID: 2140
		protected DropDownList dropRank;

		// Token: 0x0400085D RID: 2141
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x0400085E RID: 2142
		protected TextBox txtBzrName;

		// Token: 0x0400085F RID: 2143
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04000860 RID: 2144
		protected TextBox txtDate;

		// Token: 0x04000861 RID: 2145
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x04000862 RID: 2146
		protected HiddenField hfldFileJSON;

		// Token: 0x04000863 RID: 2147
		protected HtmlGenericControl pics;

		// Token: 0x04000864 RID: 2148
		protected TextBox txtSummary;

		// Token: 0x04000865 RID: 2149
		protected Button btnSubmit;
	}
}
