using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000007 RID: 7
	public class ecb_class_honor_edit : AdminCommonJC
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00003FA4 File Offset: 0x000021A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.ddlGradeBind();
				this.DropDictionarye();
				this.showEdit();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004014 File Offset: 0x00002214
		private void DropDictionarye()
		{
			DataTable dataTable = new Site_DictType().GetAllList().Tables[0];
			DataTable dt = new Site_Dictionary().GetAllList().Tables[0];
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
			DataTable dataTable2 = this.echbll.GetSchool(base.modelAreaUser.ColumnID).Tables[0];
			this.txtSchool.Text = dataTable2.Rows[0]["AreaName"].ToString();
			this.txtSchool.Enabled = false;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000041D0 File Offset: 0x000023D0
		private void showEdit()
		{
			this.echmodel = this.echbll.GetModel(this.Id);
			if (this.echmodel != null)
			{
				this.txtAwardsName.Text = this.echmodel.AwardsName;
				this.txtDate.Text = (string.Format("{0:yyyy-MM-dd }", this.echmodel.CreatDate) ?? "");
				this.txtSummary.Text = this.echmodel.AwardsDesc;
				this.dropType.SelectedValue = this.echmodel.TypeCode;
				this.dropRank.SelectedValue = this.echmodel.RankCode;
				this.dropLeve.SelectedValue = this.echmodel.LeveCode;
				DataTable dataTable = this.echbll.showGC(this.echmodel.ClassId, base.modelAreaUser.ColumnPath).Tables[0];
				if (dataTable != null)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.ddlGrade.SelectedValue = dataRow["GradeId"].ToString();
						this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
						this.ddlClass.SelectedValue = dataRow["Id"].ToString();
					}
				}
				if (this.echmodel.is_show == 1)
				{
					this.cb_isShow.Checked = true;
				}
				if (this.echmodel.is_top == 1)
				{
					this.cb_isTop.Checked = true;
				}
				StringBuilder stringBuilder = new StringBuilder("[");
				DataTable dataTable2 = this.echabll.GetList("HonorCode='" + this.echmodel.ID + "'").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append(string.Concat(new object[]
					{
						"{\"Path\":\"",
						dataRow2["FilePath"],
						"\",\"Name\":\"",
						dataRow2["FileName"],
						"\"},"
					}));
					this.ImgName = this.ImgName + dataRow2["FileName"].ToString() + "|";
				}
				if (this.ImgName.Length > 0)
				{
					this.ImgName.Substring(0, this.ImgName.Length - 1);
				}
				if (dataTable2.Rows.Count > 0)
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

		// Token: 0x06000021 RID: 33 RVA: 0x000045E0 File Offset: 0x000027E0
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_classbrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000466C File Offset: 0x0000286C
		private void ddlClassBind(Guid GradeId)
		{
			DataTable dataSource = this.bll_classbrands.GetClassList(base.modelAreaUser.ColumnPath, GradeId).Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataBind();
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000046FC File Offset: 0x000028FC
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			Guid gradeID = Guid.NewGuid();
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedItem.Value))
			{
				try
				{
					gradeID = new Guid(this.ddlGrade.SelectedItem.Value);
				}
				catch
				{
					gradeID = Guid.Empty;
				}
			}
			bool flag = 1 == 0;
			DataTable dataSource = this.bll_classbrands.GetClassList(base.modelAreaUser.ColumnPath, gradeID).Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataBind();
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000047E8 File Offset: 0x000029E8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.echmodel = this.echbll.GetModel(this.Id);
				this.echmodel.AwardsName = this.txtAwardsName.Text;
				this.echmodel.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.echmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.echmodel.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				this.echmodel.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.echmodel.AwardsDesc = this.txtSummary.Text;
				this.echmodel.LastEditBy = new Guid(base.UserId);
				this.echmodel.LastEditDate = new DateTime?(DateTime.Now);
				this.echmodel.TypeCode = this.dropType.SelectedValue;
				this.echmodel.RankCode = this.dropRank.SelectedValue;
				this.echmodel.LeveCode = this.dropLeve.SelectedValue;
				if (this.cb_isShow.Checked)
				{
					this.echmodel.is_show = new int?(1);
				}
				else
				{
					this.echmodel.is_show = new int?(0);
				}
				if (this.cb_isTop.Checked)
				{
					this.echmodel.is_top = new int?(1);
				}
				else
				{
					this.echmodel.is_top = new int?(0);
				}
				if (this.echbll.Update(this.echmodel))
				{
					List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					if (list.Count > 0)
					{
						this.echabll.Delete(this.echmodel.ID);
						foreach (FileName fileName in list)
						{
							this.echamodel = new ClassBrand.Model.ecb_class_honor_attachement();
							this.echamodel.ID = Guid.NewGuid();
							this.echamodel.HonorCode = this.echmodel.ID;
							this.echamodel.FilePath = fileName.Path;
							this.echamodel.SchoolColumnID = this.echmodel.ColumnID;
							this.echamodel.SchoolColumnPath = this.echmodel.ColumnPath;
							this.echamodel.UploadDate = new DateTime?(DateTime.Now);
							if (!string.IsNullOrEmpty(fileName.Name))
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
				this.echmodel = new ClassBrand.Model.ecb_class_honor();
				this.echmodel.ID = Guid.NewGuid();
				this.echmodel.AwardsName = this.txtAwardsName.Text;
				this.echmodel.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.echmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.echmodel.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				this.echmodel.AwardsDate = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.echmodel.AwardsDesc = this.txtSummary.Text;
				this.echmodel.CreatDate = new DateTime?(DateTime.Now);
				this.echmodel.TypeCode = this.dropType.SelectedValue;
				this.echmodel.RankCode = this.dropRank.SelectedValue;
				this.echmodel.LeveCode = this.dropLeve.SelectedValue;
				if (this.cb_isShow.Checked)
				{
					this.echmodel.is_show = new int?(1);
				}
				else
				{
					this.echmodel.is_show = new int?(0);
				}
				if (this.cb_isTop.Checked)
				{
					this.echmodel.is_top = new int?(1);
				}
				else
				{
					this.echmodel.is_top = new int?(0);
				}
				if (this.echbll.Add(this.echmodel))
				{
					List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					if (list.Count > 0)
					{
						foreach (FileName fileName in list)
						{
							this.echamodel = new ClassBrand.Model.ecb_class_honor_attachement();
							this.echamodel.ID = Guid.NewGuid();
							this.echamodel.HonorCode = this.echmodel.ID;
							this.echamodel.FileName = fileName.Name;
							this.echamodel.FilePath = fileName.Path;
							this.echamodel.SchoolColumnID = this.echmodel.ColumnID;
							this.echamodel.SchoolColumnPath = this.echmodel.ColumnPath;
							this.echamodel.UploadDate = new DateTime?(DateTime.Now);
							this.echabll.Add(this.echamodel);
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x04000037 RID: 55
		private ClassBrand.Model.ecb_class_honor echmodel = new ClassBrand.Model.ecb_class_honor();

		// Token: 0x04000038 RID: 56
		private ClassBrand.BLL.ecb_class_honor echbll = new ClassBrand.BLL.ecb_class_honor();

		// Token: 0x04000039 RID: 57
		private ClassBrand.Model.ecb_class_honor_attachement echamodel = new ClassBrand.Model.ecb_class_honor_attachement();

		// Token: 0x0400003A RID: 58
		private ClassBrand.BLL.ecb_class_honor_attachement echabll = new ClassBrand.BLL.ecb_class_honor_attachement();

		// Token: 0x0400003B RID: 59
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x0400003C RID: 60
		private Guid Id = Guid.Empty;

		// Token: 0x0400003D RID: 61
		public string ImgName = "";

		// Token: 0x0400003E RID: 62
		protected HtmlForm form1;

		// Token: 0x0400003F RID: 63
		protected TextBox txtAwardsName;

		// Token: 0x04000040 RID: 64
		protected TextBox txtSchool;

		// Token: 0x04000041 RID: 65
		protected ScriptManager ScriptManager1;

		// Token: 0x04000042 RID: 66
		protected UpdatePanel UpdatePanel2;

		// Token: 0x04000043 RID: 67
		protected DropDownList ddlGrade;

		// Token: 0x04000044 RID: 68
		protected DropDownList ddlClass;

		// Token: 0x04000045 RID: 69
		protected DropDownList dropType;

		// Token: 0x04000046 RID: 70
		protected DropDownList dropLeve;

		// Token: 0x04000047 RID: 71
		protected DropDownList dropRank;

		// Token: 0x04000048 RID: 72
		protected TextBox txtDate;

		// Token: 0x04000049 RID: 73
		protected HiddenField hidUploadFile;

		// Token: 0x0400004A RID: 74
		protected TextBox txtSummary;

		// Token: 0x0400004B RID: 75
		protected CheckBox cb_isShow;

		// Token: 0x0400004C RID: 76
		protected CheckBox cb_isTop;

		// Token: 0x0400004D RID: 77
		protected Button btnSubmit;

		// Token: 0x0400004E RID: 78
		protected Button btncancel;
	}
}
