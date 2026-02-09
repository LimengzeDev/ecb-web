using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x0200001F RID: 31
	public class eduRecord_comment : AdminCommonJC
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x0000E478 File Offset: 0x0000C678
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (base.IsPostBack)
			{
				return;
			}
			if (this.id != Guid.Empty)
			{
				this.Bind();
				return;
			}
			throw new Exception("参数异常");
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000E4E9 File Offset: 0x0000C6E9
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000E500 File Offset: 0x0000C700
		private void Bind()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("ID", typeof(Guid));
			dataTable.Columns.Add("StudentId", typeof(Guid));
			dataTable.Columns.Add("CreateTime", typeof(DateTime));
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["StudentId"]
			};
			this.modelEduRecord = this.bllEduRecord.GetModel(this.id);
			if (this.modelEduRecord == null)
			{
				base.Response.Redirect("eduRecord_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
			else if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"eduRecord_comment_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnAddComment&MenuId=",
					base.Request.QueryString["MenuId"],
					"&eduRecordId=",
					base.Request.QueryString["id"]
				}));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(" and EduRecordId='" + this.modelEduRecord.ID + "'");
				if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and StudentId in(select id from JC_StudentInfos where studentName LIKE '%",
						DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()),
						"%'AND ClassID='",
						this.modelEduRecord.ClassId,
						"')"
					}));
				}
				DataSet list = new XSDA.BLL.DA_XS_EduCommentClassTeacher().GetList("CreateUserId='" + base.UserId + "'" + stringBuilder.ToString());
				if (list.Tables[0].Rows.Count == 0)
				{
					list = new XSDA.BLL.DA_XS_EduCommentTeacher().GetList("CreateUserId='" + base.UserId + "'" + stringBuilder.ToString());
				}
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!dataTable.Rows.Contains(dataRow["StudentId"]))
					{
						dataTable.Rows.Add(new object[]
						{
							dataRow["ID"],
							dataRow["StudentId"],
							dataRow["CreateTime"]
						});
					}
				}
			}
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000E860 File Offset: 0x0000CA60
		public string GetStudentName(Guid studentId)
		{
			string result = string.Empty;
			if (studentId != Guid.Empty)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(studentId);
				if (model != null)
				{
					result = model.StudentName;
				}
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000E897 File Offset: 0x0000CA97
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000E8A0 File Offset: 0x0000CAA0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					new XSDA.BLL.DA_XS_EduCommentClassTeacher().Delete(this.id, new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][1].ToString()), new Guid(base.UserId));
					new XSDA.BLL.DA_XS_EduCommentTeacher().Delete(this.id, new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][1].ToString()), new Guid(base.UserId));
				}
			}
			this.Bind();
		}

		// Token: 0x04000160 RID: 352
		private XSDA.Model.DA_ZD_EduRecords modelZD_EduRecords = new XSDA.Model.DA_ZD_EduRecords();

		// Token: 0x04000161 RID: 353
		private XSDA.BLL.DA_ZD_EduRecords bllZD_EduRecords = new XSDA.BLL.DA_ZD_EduRecords();

		// Token: 0x04000162 RID: 354
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x04000163 RID: 355
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x04000164 RID: 356
		private XSDA.BLL.DA_ZD_Common bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x04000165 RID: 357
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000166 RID: 358
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000167 RID: 359
		private Guid id = default(Guid);

		// Token: 0x04000168 RID: 360
		protected HtmlForm form1;

		// Token: 0x04000169 RID: 361
		protected Panel PnlAdminTop;

		// Token: 0x0400016A RID: 362
		protected TextBox txtKeywords;

		// Token: 0x0400016B RID: 363
		protected Button btnSearch;

		// Token: 0x0400016C RID: 364
		protected GridView gvInfo;

		// Token: 0x0400016D RID: 365
		protected Panel pnlButtons;

		// Token: 0x0400016E RID: 366
		protected CheckBox chkAll1;

		// Token: 0x0400016F RID: 367
		protected Button btnDel;

		// Token: 0x04000170 RID: 368
		protected HtmlInputButton btnAddComment;
	}
}
