using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000013 RID: 19
	public class ecb_class_honor_edit : AdminCommonJC
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00008A08 File Offset: 0x00006C08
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
				this.ddlGradeBind();
				this.DropDictionarye();
				this.showEdit();
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00008A7C File Offset: 0x00006C7C
		private void DropDictionarye()
		{
			DataTable dataTable = new Site_DictType().GetAllList().Tables[0];
			DataTable dt = new Site_Dictionary().GetAllList().Tables[0];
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
			DataTable dataTable2 = this.echbll.GetSchool(base.modelAreaUser.ColumnID).Tables[0];
			this.txtSchool.Text = dataTable2.Rows[0]["AreaName"].ToString();
			this.txtSchool.Enabled = false;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00008C34 File Offset: 0x00006E34
		private void showEdit()
		{
			this.echmodel = this.echbll.GetModel(this.Id);
			bool flag = this.echmodel != null;
			if (flag)
			{
				this.txtAwardsName.Text = this.echmodel.AwardsName;
				this.txtDate.Text = (string.Format("{0:yyyy-MM-dd }", this.echmodel.CreatDate) ?? "");
				this.txtSummary.Text = this.echmodel.AwardsDesc;
				this.dropType.SelectedValue = this.echmodel.TypeCode;
				this.dropRank.SelectedValue = this.echmodel.RankCode;
				this.dropLeve.SelectedValue = this.echmodel.LeveCode;
				DataTable dataTable = this.echbll.showGC(this.echmodel.ClassId, base.modelAreaUser.ColumnPath).Tables[0];
				bool flag2 = dataTable != null;
				if (flag2)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.ddlGrade.SelectedValue = dataRow["GradeId"].ToString();
						this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
						this.ddlClass.SelectedValue = dataRow["Id"].ToString();
					}
				}
				int? num = this.echmodel.is_show;
				int num2 = 1;
				bool flag3 = num.GetValueOrDefault() == num2 & num != null;
				if (flag3)
				{
					this.cb_isShow.Checked = true;
				}
				num = this.echmodel.is_top;
				num2 = 1;
				bool flag4 = num.GetValueOrDefault() == num2 & num != null;
				if (flag4)
				{
					this.cb_isTop.Checked = true;
				}
				StringBuilder stringBuilder = new StringBuilder("[");
				DataTable dataTable2 = this.echabll.GetList("HonorCode='" + this.echmodel.ID.ToString() + "'").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					StringBuilder stringBuilder2 = stringBuilder;
					string[] array = new string[5];
					array[0] = "{\"Path\":\"";
					int num3 = 1;
					object obj3 = dataRow2["FilePath"];
					array[num3] = ((obj3 != null) ? obj3.ToString() : null);
					array[2] = "\",\"Name\":\"";
					int num4 = 3;
					object obj4 = dataRow2["FileName"];
					array[num4] = ((obj4 != null) ? obj4.ToString() : null);
					array[4] = "\"},";
					stringBuilder2.Append(string.Concat(array));
					this.ImgName = this.ImgName + dataRow2["FileName"].ToString() + "|";
				}
				bool flag5 = this.ImgName.Length > 0;
				if (flag5)
				{
					this.ImgName.Substring(0, this.ImgName.Length - 1);
				}
				bool flag6 = dataTable2.Rows.Count > 0;
				if (flag6)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
			}
			else
			{
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000903C File Offset: 0x0000723C
		private void ddlGradeBind()
		{
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				DataTable dataSource = new JC_GradeInfos().GetList(string.Concat(new string[]
				{
					"(ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='",
					base.UserName,
					"') OR ID IN (SELECT GradeId FROM dbo.ecb_TimeTable WHERE TeacherId='",
					base.UserId,
					"')) and SchoolYear='",
					new JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).SchoolYear,
					"'"
				})).Tables[0];
				this.ddlGrade.DataSource = dataSource;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			else
			{
				DataTable dataSource2 = this.bll_ClassBrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
				this.ddlGrade.DataSource = dataSource2;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000091BC File Offset: 0x000073BC
		private void ddlClassBind(Guid GradeId)
		{
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				string[] array = new string[7];
				array[0] = " GradeId='";
				int num = 1;
				Guid guid = GradeId;
				array[num] = guid.ToString();
				array[2] = "' AND (  ID IN (SELECT ID FROM dbo.JC_ClassInfos WHERE TeacherNo='";
				array[3] = base.UserName;
				array[4] = "') OR ID IN (SELECT ClassID FROM dbo.JC_Subjects WHERE TeacherNo='";
				array[5] = base.UserName;
				array[6] = "'))";
				DataTable dataSource = jc_ClassInfos.GetList(string.Concat(array), "*", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			else
			{
				DataTable dataSource2 = this.bll_ClassBrands.GetClassList(base.modelAreaUser.ColumnPath, GradeId).Tables[0];
				this.ddlClass.DataSource = dataSource2;
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00009340 File Offset: 0x00007540
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			Guid guid = Guid.NewGuid();
			bool flag = !string.IsNullOrEmpty(this.ddlGrade.SelectedItem.Value);
			if (flag)
			{
				try
				{
					guid = new Guid(this.ddlGrade.SelectedItem.Value);
				}
				catch
				{
					guid = Guid.Empty;
				}
			}
			bool flag2 = !base.RoleLevel.Contains(4.ToString());
			if (flag2)
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				string[] array = new string[7];
				array[0] = " GradeId='";
				int num = 1;
				Guid guid2 = guid;
				array[num] = guid2.ToString();
				array[2] = "' AND (  ID IN (SELECT ID FROM dbo.JC_ClassInfos WHERE TeacherNo='";
				array[3] = base.UserName;
				array[4] = "') OR ID IN (SELECT ClassID FROM dbo.JC_Subjects WHERE TeacherNo='";
				array[5] = base.UserName;
				array[6] = "'))";
				DataTable dataSource = jc_ClassInfos.GetList(string.Concat(array), "*", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
			else
			{
				DataTable dataSource2 = this.bll_ClassBrands.GetClassList(base.modelAreaUser.ColumnPath, guid).Tables[0];
				this.ddlClass.DataSource = dataSource2;
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00009524 File Offset: 0x00007724
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.echmodel = this.echbll.GetModel(this.Id);
				this.echmodel.AwardsName = StringHelper.FilterIllegalWords(this.txtAwardsName.Text);
				this.echmodel.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.echmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.echmodel.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				this.echmodel.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.echmodel.AwardsDesc = StringHelper.FilterIllegalWords(this.txtSummary.Text);
				this.echmodel.LastEditBy = new Guid(base.UserId);
				this.echmodel.LastEditDate = new DateTime?(DateTime.Now);
				this.echmodel.TypeCode = this.dropType.SelectedValue;
				this.echmodel.RankCode = this.dropRank.SelectedValue;
				this.echmodel.LeveCode = this.dropLeve.SelectedValue;
				bool @checked = this.cb_isShow.Checked;
				if (@checked)
				{
					this.echmodel.is_show = new int?(1);
				}
				else
				{
					this.echmodel.is_show = new int?(0);
				}
				bool checked2 = this.cb_isTop.Checked;
				if (checked2)
				{
					this.echmodel.is_top = new int?(1);
				}
				else
				{
					this.echmodel.is_top = new int?(0);
				}
				bool flag2 = this.echbll.Update(this.echmodel);
				if (flag2)
				{
					List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					bool flag3 = list != null && list.Count > 0;
					if (flag3)
					{
						this.echabll.Delete(this.echmodel.ID);
						foreach (FileName fileName in list)
						{
							this.echamodel = new ECB.PC.Model.ecb_class_honor_attachement();
							this.echamodel.ID = Guid.NewGuid();
							this.echamodel.HonorCode = this.echmodel.ID;
							this.echamodel.FilePath = fileName.Path;
							this.echamodel.SchoolColumnID = this.echmodel.ColumnID;
							this.echamodel.SchoolColumnPath = this.echmodel.ColumnPath;
							this.echamodel.UploadDate = new DateTime?(DateTime.Now);
							bool flag4 = !string.IsNullOrEmpty(fileName.Name);
							if (flag4)
							{
								this.echamodel.FileName = fileName.Name;
							}
							this.echabll.Add(this.echamodel);
						}
					}
					else
					{
						this.echabll.Delete(this.echmodel.ID);
					}
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
			else
			{
				this.echmodel = new ECB.PC.Model.ecb_class_honor();
				this.echmodel.ID = Guid.NewGuid();
				this.echmodel.AwardsName = StringHelper.FilterIllegalWords(this.txtAwardsName.Text);
				this.echmodel.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.echmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.echmodel.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				this.echmodel.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.echmodel.AwardsDesc = StringHelper.FilterIllegalWords(this.txtSummary.Text);
				this.echmodel.CreatDate = new DateTime?(DateTime.Now);
				this.echmodel.LastEditBy = new Guid(base.UserId);
				this.echmodel.LastEditDate = new DateTime?(DateTime.Now);
				this.echmodel.TypeCode = this.dropType.SelectedValue;
				this.echmodel.RankCode = this.dropRank.SelectedValue;
				this.echmodel.LeveCode = this.dropLeve.SelectedValue;
				bool checked3 = this.cb_isShow.Checked;
				if (checked3)
				{
					this.echmodel.is_show = new int?(1);
				}
				else
				{
					this.echmodel.is_show = new int?(0);
				}
				bool checked4 = this.cb_isTop.Checked;
				if (checked4)
				{
					this.echmodel.is_top = new int?(1);
				}
				else
				{
					this.echmodel.is_top = new int?(0);
				}
				bool flag5 = this.echbll.Add(this.echmodel);
				if (flag5)
				{
					List<FileName> list2 = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					bool flag6 = list2 != null && list2.Count > 0;
					if (flag6)
					{
						foreach (FileName fileName2 in list2)
						{
							this.echamodel = new ECB.PC.Model.ecb_class_honor_attachement();
							this.echamodel.ID = Guid.NewGuid();
							this.echamodel.HonorCode = this.echmodel.ID;
							bool flag7 = !string.IsNullOrEmpty(fileName2.Name);
							if (flag7)
							{
								this.echamodel.FileName = fileName2.Name;
							}
							this.echamodel.FilePath = fileName2.Path;
							this.echamodel.SchoolColumnID = this.echmodel.ColumnID;
							this.echamodel.SchoolColumnPath = this.echmodel.ColumnPath;
							this.echamodel.UploadDate = new DateTime?(DateTime.Now);
							this.echabll.Add(this.echamodel);
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					ECB.PC.Model.ecb_Active_School ecb_Active_School = new ECB.PC.Model.ecb_Active_School();
					ecb_Active_School.ColumnId = this.echmodel.ColumnID;
					ecb_Active_School.ColumnPath = this.echmodel.ColumnPath;
					ecb_Active_School.ScoreType = new int?(2);
					ecb_Active_School.Score = new decimal?(1);
					ecb_Active_School.ContinueDays = new int?(0);
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					ECB.PC.BLL.ecb_Active_School ecb_Active_School2 = new ECB.PC.BLL.ecb_Active_School();
					ecb_Active_School2.addActiveScore(ecb_Active_School);
					ECB.PC.Model.ecb_Active_Class ecb_Active_Class = new ECB.PC.Model.ecb_Active_Class();
					ecb_Active_Class.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
					ecb_Active_Class.ColumnId = this.echmodel.ColumnID.Value;
					ecb_Active_Class.ColumnPath = this.echmodel.ColumnPath;
					ecb_Active_Class.ScoreType = new int?(2);
					ecb_Active_Class.Score = new decimal?(1);
					ecb_Active_Class.ContinueDays = new int?(0);
					ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					new ECB.PC.BLL.ecb_Active_Class().addActiveScore(ecb_Active_Class);
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x040000F7 RID: 247
		private ECB.PC.Model.ecb_class_honor echmodel = new ECB.PC.Model.ecb_class_honor();

		// Token: 0x040000F8 RID: 248
		private ECB.PC.BLL.ecb_class_honor echbll = new ECB.PC.BLL.ecb_class_honor();

		// Token: 0x040000F9 RID: 249
		private ECB.PC.Model.ecb_class_honor_attachement echamodel = new ECB.PC.Model.ecb_class_honor_attachement();

		// Token: 0x040000FA RID: 250
		private ECB.PC.BLL.ecb_class_honor_attachement echabll = new ECB.PC.BLL.ecb_class_honor_attachement();

		// Token: 0x040000FB RID: 251
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x040000FC RID: 252
		private Guid Id = Guid.Empty;

		// Token: 0x040000FD RID: 253
		public string ImgName = "";

		// Token: 0x040000FE RID: 254
		protected HtmlForm form1;

		// Token: 0x040000FF RID: 255
		protected TextBox txtAwardsName;

		// Token: 0x04000100 RID: 256
		protected TextBox txtSchool;

		// Token: 0x04000101 RID: 257
		protected ScriptManager ScriptManager1;

		// Token: 0x04000102 RID: 258
		protected UpdatePanel UpdatePanel2;

		// Token: 0x04000103 RID: 259
		protected DropDownList ddlGrade;

		// Token: 0x04000104 RID: 260
		protected DropDownList ddlClass;

		// Token: 0x04000105 RID: 261
		protected DropDownList dropType;

		// Token: 0x04000106 RID: 262
		protected DropDownList dropLeve;

		// Token: 0x04000107 RID: 263
		protected DropDownList dropRank;

		// Token: 0x04000108 RID: 264
		protected TextBox txtDate;

		// Token: 0x04000109 RID: 265
		protected HiddenField hidUploadFile;

		// Token: 0x0400010A RID: 266
		protected TextBox txtSummary;

		// Token: 0x0400010B RID: 267
		protected CheckBox cb_isShow;

		// Token: 0x0400010C RID: 268
		protected CheckBox cb_isTop;

		// Token: 0x0400010D RID: 269
		protected Button btnSubmit;
	}
}
