using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200005B RID: 91
	public class ecb_SchoolStars_edit : AdminCommonJC
	{
		// Token: 0x06000252 RID: 594 RVA: 0x0002BDA8 File Offset: 0x00029FA8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.BindDDL();
				bool flag3 = this.Id != Guid.Empty;
				if (flag3)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002BE2C File Offset: 0x0002A02C
		public void BindDDL()
		{
			DataTable dataTable = this.bllSchoolStarsType.GetList(" ColumnId=" + base.modelAreaUser.ColumnID.ToString() + " ORDER BY OrderId ").Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlStarsType, dataTable, "", "Name", "ID", "请选择校园之星类别", "");
			}
			DataTable dataTable2 = new YunEdu.BLL.JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0];
			bool flag2 = dataTable2.Rows.Count > 0;
			if (flag2)
			{
				DataTable dt = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", dataTable2.Rows[0]["SchoolYear"].ToString(), base.modelAreaUser.ColumnID), "OrderId").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002BF74 File Offset: 0x0002A174
		public void Show()
		{
			this.modelSchoolStars = this.bllSchoolStars.GetModel(this.Id);
			this.ddlGrade.SelectedValue = this.modelSchoolStars.GradeId.ToString();
			this.ddlClass.Items.Clear();
			DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(string.Format("ID='{0}'", this.modelSchoolStars.ClassId), "*", "OrderId").Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				this.ddlClass.Items.Add(new ListItem(dataTable.Rows[0]["ClassName"].ToString(), dataTable.Rows[0]["Id"].ToString()));
			}
			this.ddlStarsType.SelectedValue = this.modelSchoolStars.TypeId.ToString();
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelSchoolStars.StudentId);
			bool flag2 = model != null;
			if (flag2)
			{
				this.txtStudentName.Text = model.StudentName;
			}
			this.txtContents.Text = this.modelSchoolStars.PraiseDesc;
			this.hidStudentId.Value = this.modelSchoolStars.StudentId.ToString() + ",";
			bool flag3 = base.Request.QueryString["action"] == CodeTable.ActionType.View.ToString();
			if (flag3)
			{
				this.ddlGrade.Enabled = (this.ddlClass.Enabled = (this.ddlStarsType.Enabled = (this.txtContents.Enabled = false)));
				this.btnUser.Visible = (this.btnSubmit.Visible = false);
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002C198 File Offset: 0x0002A398
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue == "";
			if (!flag)
			{
				DataTable dt = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ID,ClassName", "GradeID='" + this.ddlGrade.SelectedValue + "' ORDER BY OrderId", null).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "0");
				this.txtStudentName.Text = "";
				this.hidStudentId.Value = "";
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0002C240 File Offset: 0x0002A440
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolStars = this.bllSchoolStars.GetModel(this.Id);
				this.modelSchoolStars.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.modelSchoolStars.ClassId = new Guid(this.ddlClass.SelectedValue);
				this.modelSchoolStars.StudentId = new Guid(this.hidStudentId.Value.Substring(0, this.hidStudentId.Value.Length - 1));
				this.modelSchoolStars.TypeId = new Guid(this.ddlStarsType.SelectedValue);
				this.modelSchoolStars.PraiseDesc = StringHelper.FilterIllegalWords(this.txtContents.Text);
				bool flag2 = !this.bllSchoolStars.ExistsbyType(base.modelAreaUser.ColumnID, this.modelSchoolStars.TermId, new Guid(this.ddlStarsType.SelectedValue), this.Id);
				if (flag2)
				{
					bool flag3 = this.bllSchoolStars.Update(this.modelSchoolStars);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',2)");
					}
				}
				else
				{
					string str = "showMessage('false','编辑失败,";
					ListItem selectedItem = this.ddlStarsType.SelectedItem;
					MessageBox.ResponseScript(this, str + ((selectedItem != null) ? selectedItem.ToString() : null) + "已存在！请重新指定',0)");
				}
			}
			else
			{
				this.modelSchoolStars = new ECB.PC.Model.ecb_SchoolStars();
				DataTable dataTable = new YunEdu.BLL.JC_TermInfos().GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0];
				this.modelSchoolStars.Id = Guid.NewGuid();
				this.modelSchoolStars.TermId = new Guid(dataTable.Rows[0]["Id"].ToString());
				this.modelSchoolStars.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.modelSchoolStars.ClassId = new Guid(this.ddlClass.SelectedValue);
				this.modelSchoolStars.StudentId = new Guid(this.hidStudentId.Value.Substring(0, this.hidStudentId.Value.Length - 1));
				this.modelSchoolStars.TypeId = new Guid(this.ddlStarsType.SelectedValue);
				this.modelSchoolStars.PraiseDesc = StringHelper.FilterIllegalWords(this.txtContents.Text);
				this.modelSchoolStars.ColumnId = base.modelAreaUser.ColumnID;
				this.modelSchoolStars.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelSchoolStars.CreateUserId = new Guid(base.UserId);
				this.modelSchoolStars.CreateTime = DateTime.Now;
				bool flag4 = !this.bllSchoolStars.ExistsbyType(base.modelAreaUser.ColumnID, this.modelSchoolStars.TermId, new Guid(this.ddlStarsType.SelectedValue), this.Id);
				if (flag4)
				{
					bool flag5 = this.bllSchoolStars.Add(this.modelSchoolStars);
					if (flag5)
					{
						List<Guid> list = new List<Guid>();
						List<ECB.PC.Model.xy_app_msg> list2 = new List<ECB.PC.Model.xy_app_msg>();
						List<ECB.PC.Model.xy_app_msg_receive> list3 = new List<ECB.PC.Model.xy_app_msg_receive>();
						string areaName = new YunEdu.BLL.BM_Areas().GetModel(base.modelAreaUser.ColumnID).AreaName;
						int num = 0;
						string msg_content = string.Concat(new string[]
						{
							"{\"content\":\"",
							areaName,
							"新一代校园之星产生了，快来看看吧！\",\"url\":\"/htmls/app-list/school-star-view.html?id=",
							this.modelSchoolStars.Id.ToString(),
							"\",\"pcUrl\":\"\"}"
						});
						this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
						this.modelxy_app_msg.id = Guid.NewGuid();
						this.modelxy_app_msg.cateId = "05";
						this.modelxy_app_msg.catePath = "05";
						this.modelxy_app_msg.businessId = this.modelSchoolStars.Id.ToString();
						this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
						this.modelxy_app_msg.send_userId = new Guid(base.UserId);
						this.modelxy_app_msg.msg_type = new int?(2);
						this.modelxy_app_msg.receive_type = new int?(3);
						this.modelxy_app_msg.msg_title = "校园之星";
						this.modelxy_app_msg.msg_content = msg_content;
						DataTable dataTable2 = new YunEdu.BLL.aspnet_UsersInRoles().GetList(" ColumnID=193 AND ColumnDepth=4  AND UserId!='" + base.UserId + "'").Tables[0];
						foreach (object obj in dataTable2.Rows)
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
							bool flag6 = !list.Contains(new Guid(dataRow["UserId"].ToString()));
							if (flag6)
							{
								list.Add(new Guid(dataRow["UserId"].ToString()));
								list3.Add(this.modelxy_app_msg_receive);
								num++;
							}
						}
						DataTable dataTable3 = new YunEdu.BLL.UserInfos().GetList(string.Concat(new string[]
						{
							" ColumnPath='",
							this.modelSchoolStars.ColumnPath,
							"' AND UserId!='",
							base.UserId,
							"'"
						})).Tables[0];
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(dataRow2["UserID"].ToString());
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							bool flag7 = !list.Contains(new Guid(dataRow2["UserID"].ToString()));
							if (flag7)
							{
								list.Add(new Guid(dataRow2["UserID"].ToString()));
								list3.Add(this.modelxy_app_msg_receive);
								num++;
							}
						}
						DataTable dataTable4 = new YunEdu.BLL.JC_FamilyInfos().GetListByStudentId(" StudentId='" + this.modelSchoolStars.StudentId.ToString() + "'").Tables[0];
						foreach (object obj3 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(dataRow3["UserId"].ToString());
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							bool flag8 = !list.Contains(new Guid(dataRow3["UserId"].ToString()));
							if (flag8)
							{
								list.Add(new Guid(dataRow3["UserId"].ToString()));
								list3.Add(this.modelxy_app_msg_receive);
								num++;
							}
						}
						this.modelxy_app_msg.receive_num = new int?(num);
						list2.Add(this.modelxy_app_msg);
						this.bllxy_app_msg_receive.Addappmsg(list2, list3);
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','新增失败！',2)");
					}
				}
				else
				{
					string str2 = "showMessage('false','添加失败,";
					ListItem selectedItem2 = this.ddlStarsType.SelectedItem;
					MessageBox.ResponseScript(this, str2 + ((selectedItem2 != null) ? selectedItem2.ToString() : null) + "已存在！请重新指定',0)");
				}
			}
		}

		// Token: 0x040004EB RID: 1259
		private Guid Id = Guid.Empty;

		// Token: 0x040004EC RID: 1260
		private ECB.PC.BLL.ecb_SchoolStarsType bllSchoolStarsType = new ECB.PC.BLL.ecb_SchoolStarsType();

		// Token: 0x040004ED RID: 1261
		private ECB.PC.BLL.ecb_SchoolStars bllSchoolStars = new ECB.PC.BLL.ecb_SchoolStars();

		// Token: 0x040004EE RID: 1262
		private ECB.PC.Model.ecb_SchoolStars modelSchoolStars = new ECB.PC.Model.ecb_SchoolStars();

		// Token: 0x040004EF RID: 1263
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040004F0 RID: 1264
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x040004F1 RID: 1265
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040004F2 RID: 1266
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040004F3 RID: 1267
		protected HtmlForm form1;

		// Token: 0x040004F4 RID: 1268
		protected DropDownList ddlGrade;

		// Token: 0x040004F5 RID: 1269
		protected CustomValidator CustomValidator2;

		// Token: 0x040004F6 RID: 1270
		protected DropDownList ddlClass;

		// Token: 0x040004F7 RID: 1271
		protected CustomValidator CustomValidator3;

		// Token: 0x040004F8 RID: 1272
		protected DropDownList ddlStarsType;

		// Token: 0x040004F9 RID: 1273
		protected CustomValidator CustomValidator4;

		// Token: 0x040004FA RID: 1274
		protected TextBox txtStudentName;

		// Token: 0x040004FB RID: 1275
		protected HtmlInputButton btnUser;

		// Token: 0x040004FC RID: 1276
		protected HiddenField hidStudentId;

		// Token: 0x040004FD RID: 1277
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040004FE RID: 1278
		protected TextBox txtContents;

		// Token: 0x040004FF RID: 1279
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000500 RID: 1280
		protected Button btnSubmit;
	}
}
