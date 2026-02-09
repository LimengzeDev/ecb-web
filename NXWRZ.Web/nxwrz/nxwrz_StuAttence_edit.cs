using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000021 RID: 33
	public class nxwrz_StuAttence_edit : AdminCommonJC
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00013940 File Offset: 0x00011B40
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ClassId"]))
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["DataTime"]))
			{
				DateTime.TryParse(base.Request.QueryString["DataTime"], out this.DataTime);
			}
			this._Show = base.Request.QueryString["Show"];
			if (!base.IsPostBack)
			{
				this.Bind();
				if (this.ClassId != Guid.Empty)
				{
					this.Show();
				}
				if (this._Show == "Show")
				{
					this.btnSubmit.Visible = false;
					this.cboxStu.Enabled = false;
					this.txtMark.ReadOnly = true;
				}
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00013A40 File Offset: 0x00011C40
		public void Bind()
		{
			DataTable dataSource = this.bllStudnet.GetList("ClassId ='" + this.ClassId + "' Order By StudentName").Tables[0];
			this.cboxStu.DataSource = dataSource;
			this.cboxStu.DataValueField = "Id";
			this.cboxStu.DataTextField = "StudentName";
			this.cboxStu.DataBind();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00013AB8 File Offset: 0x00011CB8
		public void Show()
		{
			this.modelstuAttencs = this.bllstuAttencs.GetModel(this.DataTime.ToString(), this.ClassId);
			if (this.modelstuAttencs != null)
			{
				DataTable dataTable = this.bllDetailed.GetList("StuAttenceId='" + this.modelstuAttencs.ID + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					for (int i = 0; i < this.cboxStu.Items.Count; i++)
					{
						if (this.cboxStu.Items[i].Value == dataRow["StudentId"].ToString())
						{
							this.cboxStu.Items[i].Selected = true;
							break;
						}
					}
				}
				this.txtMark.Text = this.modelstuAttencs.Reason;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00013BF0 File Offset: 0x00011DF0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.ClassId != Guid.Empty && !string.IsNullOrEmpty(this.DataTime.ToString()))
			{
				try
				{
					Guid guid = Guid.NewGuid();
					this.modelstuAttencs = this.bllstuAttencs.GetModel(this.DataTime.ToString(), this.ClassId);
					if (this.modelstuAttencs != null)
					{
						guid = this.modelstuAttencs.ID;
						this.modelstuAttencs.CreateUserId = new Guid(base.UserId);
						this.modelstuAttencs.Reason = this.txtMark.Text.Trim();
						this.bllstuAttencs.Update(this.modelstuAttencs);
					}
					else
					{
						this.modelstuAttencs = new NXWRZ.Model.nxwrz_StuAttence();
						this.modelstuAttencs.ID = guid;
						this.modelstuAttencs.ClassId = this.ClassId;
						this.modelstuAttencs.CreateUserId = new Guid(base.UserId);
						this.modelstuAttencs.CreateTime = new DateTime?(Convert.ToDateTime(this.DataTime));
						this.modelstuAttencs.Reason = this.txtMark.Text.Trim();
						this.bllstuAttencs.Add(this.modelstuAttencs);
					}
					this.bllDetailed.DeleteByStuAttence(guid);
					foreach (object obj in this.cboxStu.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							this.modelDetailed = new NXWRZ.Model.nxwrz_StuAttence_Detailed();
							this.modelDetailed.ClassId = this.ClassId;
							this.modelDetailed.StudentId = new Guid(listItem.Value);
							this.modelDetailed.StuAttenceId = guid;
							this.modelDetailed.ColumnId = base.modelAreaUser.ColumnID;
							this.modelDetailed.ColumnPath = base.modelAreaUser.ColumnPath;
							this.modelDetailed.CreateDate = this.modelstuAttencs.CreateTime.Value;
							this.modelDetailed.CreateUserId = new Guid(base.UserId);
							this.bllDetailed.Add(this.modelDetailed);
						}
					}
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('操作成功！');ColseWindow();</script>");
				}
				catch (Exception)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('操作失败!请重试');</script>");
				}
			}
		}

		// Token: 0x04000167 RID: 359
		private JC_StudentInfos bllStudnet = new JC_StudentInfos();

		// Token: 0x04000168 RID: 360
		private JC_ClassInfos bllClass = new JC_ClassInfos();

		// Token: 0x04000169 RID: 361
		private NXWRZ.Model.nxwrz_StuAttence modelstuAttencs = new NXWRZ.Model.nxwrz_StuAttence();

		// Token: 0x0400016A RID: 362
		private NXWRZ.BLL.nxwrz_StuAttence bllstuAttencs = new NXWRZ.BLL.nxwrz_StuAttence();

		// Token: 0x0400016B RID: 363
		private NXWRZ.BLL.nxwrz_StuAttence_Detailed bllDetailed = new NXWRZ.BLL.nxwrz_StuAttence_Detailed();

		// Token: 0x0400016C RID: 364
		private NXWRZ.Model.nxwrz_StuAttence_Detailed modelDetailed = new NXWRZ.Model.nxwrz_StuAttence_Detailed();

		// Token: 0x0400016D RID: 365
		public Guid ClassId = Guid.Empty;

		// Token: 0x0400016E RID: 366
		public DateTime DataTime = DateTime.MaxValue;

		// Token: 0x0400016F RID: 367
		public string _Show = string.Empty;

		// Token: 0x04000170 RID: 368
		protected HtmlForm form1;

		// Token: 0x04000171 RID: 369
		protected CheckBoxList cboxStu;

		// Token: 0x04000172 RID: 370
		protected TextBox txtMark;

		// Token: 0x04000173 RID: 371
		protected Button btnSubmit;

		// Token: 0x04000174 RID: 372
		protected Button btnExit;
	}
}
