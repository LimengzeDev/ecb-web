using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.teacher_infos
{
	// Token: 0x020000DF RID: 223
	public class YWDA_Teacher_view : Page
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x00086C18 File Offset: 0x00084E18
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request.QueryString["UserId"], out this.UserId) && !base.IsPostBack)
			{
				this.modelUserInfos = this.bllUserInfos.GetModelByUserId(this.UserId);
				this.modelUserInfos_Teacher = this.bllUserInfos_Teacher.GetModel(this.UserId);
				if (this.modelUserInfos != null)
				{
					this.lblTitle.Text = new YunEdu.BLL.BM_Areas().GetModel(this.modelUserInfos.ColumnId).AreaName;
					DataTable dataTable = this.bllTerm.GetList(0, "SchoolColumnId=" + this.modelUserInfos.ColumnId, "BeginDate").Tables[0];
					DataRow[] array = dataTable.Select("IsCurrentTerm=1");
					if (dataTable.Rows.Count > 0)
					{
						if (array.Length > 0)
						{
							this.InitPage(new Guid(array[0]["ID"].ToString()));
						}
						else
						{
							this.InitPage(new Guid(dataTable.Rows[0]["ID"].ToString()));
						}
					}
					else
					{
						this.lblTerm.Text = "当前学校没有学期";
					}
					if (this.modelUserInfos != null)
					{
						DataTable dataTable2 = this.bllDept.GetTeacherDepts(this.modelUserInfos.UserNo).Tables[0];
						string text = "";
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text = dataRow["DeptName"].ToString() + ",";
						}
						if (text.Length > 0)
						{
							this.lblGroup.Text = text.Substring(0, text.Length - 1);
						}
						this.lblName.Text = this.modelUserInfos.TName;
						if (this.modelUserInfos.UserTypeName == "")
						{
							this.lblZW.Text = "&nbsp; ";
						}
						else
						{
							this.lblZW.Text = this.modelUserInfos.UserTypeName;
						}
					}
				}
				if (this.modelUserInfos_Teacher != null)
				{
					DataTable dataTable3 = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictText", "DictTypeId=9 AND DictValue='" + this.modelUserInfos_Teacher.PinJobTtileId + "'", null).Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						this.lblZC.Text = dataTable3.Rows[0]["DictText"].ToString();
					}
				}
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00086EF0 File Offset: 0x000850F0
		private void InitPage(Guid TermId)
		{
			this.hidTerm.Value = TermId.ToString();
			this.modelTerm = this.bllTerm.GetModel(TermId);
			if (this.modelTerm != null)
			{
				this.lblTerm.Text = string.Concat(new string[]
				{
					"（",
					this.modelTerm.SchoolYear,
					"学年&nbsp;",
					this.modelTerm.TermName,
					"）"
				});
			}
			DataTable dataTable = this.bllInfo.GetList(0, string.Format("TermId='{0}' and UserId='{1}'", TermId, this.UserId), "RecordDate,CreateTime").Tables[0];
			this.lbl3.Text = this.GetData(dataTable, 3, "次");
			this.lbl4.Text = this.GetData(dataTable, 4, "次");
			this.lbl5.Text = this.GetData(dataTable, 5, "节");
			this.lbl6.Text = this.GetData(dataTable, 6, "");
			this.lbl7.Text = this.GetData(dataTable, 7, "次");
			this.lbl8.Text = this.GetData(dataTable, 8, "");
			this.lbl9.Text = this.GetData(dataTable, 9, "");
			this.lbl10.Text = this.GetData(dataTable, 10, "");
			this.lbl11.Text = this.GetData(dataTable, 11, "");
			this.lbl12.Text = this.GetData(dataTable, 12, "");
			this.lbl13.Text = this.GetData(dataTable, 13, "");
			this.lbl14.Text = this.GetData(dataTable, 14, "");
			this.lbl15.Text = this.GetData(dataTable, 15, "");
			this.lbl16.Text = this.GetData(dataTable, 16, "");
			this.lbl17.Text = this.GetData(dataTable, 17, "");
			this.lbl18.Text = this.GetData(dataTable, 18, "");
			this.lbl19.Text = this.GetData(dataTable, 19, "");
			this.lbl20.Text = this.GetData(dataTable, 20, "");
			this.lbl21.Text = this.GetData(dataTable, 21, "");
			this.lbl22.Text = this.GetData(dataTable, 22, "");
			this.lbl23.Text = this.GetData(dataTable, 23, "");
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			DataRow[] array = dataTable.Select("ProjectId=" + 36);
			int num = 0;
			foreach (DataRow dataRow in array)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("<br/>");
				}
				stringBuilder.Append("任教班级：" + dataRow["ProjectValue"].ToString());
				stringBuilder.Append(this.GetGroupData(dataTable, 41, dataRow["Group"].ToString(), "", ""));
				if (this.GetGroupData(dataTable, 38, dataRow["Group"].ToString(), "分", "") != "")
				{
					if (num > 1)
					{
						stringBuilder2.Append("<tr>");
					}
					stringBuilder2.Append("<td class='col3'>");
					num++;
					stringBuilder2.Append("任教班级：" + dataRow["ProjectValue"].ToString());
					stringBuilder2.Append(this.GetGroupData(dataTable, 37, dataRow["Group"].ToString(), "", ""));
					stringBuilder2.Append(this.GetGroupData(dataTable, 41, dataRow["Group"].ToString(), "", ""));
					stringBuilder2.Append(this.GetGroupData(dataTable, 38, dataRow["Group"].ToString(), "分", ""));
					stringBuilder2.Append(this.GetGroupData(dataTable, 39, dataRow["Group"].ToString(), "", ""));
					stringBuilder2.Append(this.GetGroupData(dataTable, 40, dataRow["Group"].ToString(), "", ""));
					stringBuilder2.Append("</td></tr>");
				}
			}
			this.lbl35.Text = stringBuilder.ToString();
			string str = string.Concat(new object[]
			{
				"<tr><td class='col1' rowspan='",
				num,
				"'>教学<br />\r\n                            成绩</td>\r\n                        <td class='col2' rowspan='",
				num,
				"'>期末成绩</td>"
			});
			if (stringBuilder2.Length > 0)
			{
				this.lbl36.Text = str + stringBuilder2.ToString();
			}
			else
			{
				this.lbl36.Text = str + "<td class='col3'></td></tr>";
			}
			this.lbl1_2.Text = this.GetData(dataTable, 43, "");
			StringBuilder stringBuilder3 = new StringBuilder();
			DataRow[] array3 = dataTable.Select("ProjectId=" + 25);
			foreach (DataRow dataRow2 in array3)
			{
				DateTime d;
				if (DateTime.TryParse(dataRow2["RecordDate"].ToString(), out d))
				{
					if (stringBuilder3.Length > 0)
					{
						stringBuilder3.Append("<br/>");
					}
					if (d != Convert.ToDateTime("1900-01-01"))
					{
						stringBuilder3.Append(string.Concat(new object[]
						{
							d.Year,
							"年",
							d.Month,
							"月："
						}));
					}
					stringBuilder3.Append(this.GetGroupData(dataTable, 25, dataRow2["Group"].ToString(), "", "0"));
					stringBuilder3.Append(this.GetGroupData(dataTable, 26, dataRow2["Group"].ToString(), "", "0").Replace("早读", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 27, dataRow2["Group"].ToString(), "", "0").Replace("早读", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 28, dataRow2["Group"].ToString(), "", "0").Replace("早读", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 29, dataRow2["Group"].ToString(), "", "0").Replace("早读", ""));
					stringBuilder3.Append("<br/>");
					stringBuilder3.Append("&nbsp; &nbsp; &nbsp;&nbsp;");
					stringBuilder3.Append(this.GetGroupData(dataTable, 30, dataRow2["Group"].ToString(), "", "0"));
					stringBuilder3.Append(this.GetGroupData(dataTable, 31, dataRow2["Group"].ToString(), "", "0").Replace("晚自习", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 32, dataRow2["Group"].ToString(), "", "0").Replace("晚自习", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 33, dataRow2["Group"].ToString(), "", "0").Replace("晚自习", ""));
					stringBuilder3.Append(this.GetGroupData(dataTable, 34, dataRow2["Group"].ToString(), "", "0").Replace("晚自习", ""));
				}
			}
			this.lbl25.Text = stringBuilder3.ToString();
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000877A0 File Offset: 0x000859A0
		private string GetGroupData(DataTable dtAll, int ProjectId, string Group, string Unit = "", string Default = "")
		{
			this.modelProject = this.bllProject.GetModel(ProjectId);
			if (this.modelProject == null)
			{
				return "";
			}
			DataRow[] array = dtAll.Select(string.Concat(new object[]
			{
				"ProjectId=",
				ProjectId,
				" and Group='",
				Group,
				"'"
			}));
			if (array.Length > 0 && array[0]["ProjectValue"].ToString() != "")
			{
				string text = array[0]["ProjectValue"].ToString();
				if (Unit == "分" && text.IndexOf('.') > -1)
				{
					text = text.Substring(0, text.LastIndexOf('.') + 2);
				}
				return string.Concat(new string[]
				{
					"&nbsp; <span>",
					this.modelProject.Name,
					"：",
					text,
					Unit,
					"</span>"
				});
			}
			if (!string.IsNullOrEmpty(Default))
			{
				return string.Concat(new string[]
				{
					"&nbsp; <span>",
					this.modelProject.Name,
					"：",
					Default,
					Unit,
					"</span>"
				});
			}
			return "";
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00087900 File Offset: 0x00085B00
		private string GetData(DataTable dtAll, int ProjectId, string Unit = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modelProject = this.bllProject.GetModel(ProjectId);
			if (this.modelProject != null)
			{
				DataRow[] array = dtAll.Select("ProjectId=" + ProjectId);
				foreach (DataRow dataRow in array)
				{
					DateTime d;
					if (DateTime.TryParse(dataRow["RecordDate"].ToString(), out d))
					{
						if (d != Convert.ToDateTime("1900-01-01"))
						{
							stringBuilder.Append("<span>");
							stringBuilder.Append(string.Concat(new object[]
							{
								d.Year,
								"年",
								d.Month,
								"月："
							}));
							stringBuilder.Append(dataRow["ProjectValue"].ToString() + Unit);
							stringBuilder.Append("</span>");
							stringBuilder.Append("&nbsp; ");
						}
						else
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("<br/>");
							}
							stringBuilder.Append(dataRow["ProjectValue"].ToString() + Unit);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00087A60 File Offset: 0x00085C60
		protected void btnDown_Click(object sender, EventArgs e)
		{
			if (this.hidTerm.Value != "")
			{
				this.modelTerm = this.bllTerm.GetModel(new Guid(this.hidTerm.Value));
				if (this.modelTerm != null)
				{
					DataTable dataTable = this.bllTerm.GetList(0, "SchoolColumnId=" + this.modelTerm.SchoolColumnId, "BeginDate").Tables[0];
					DataRow[] array = dataTable.Select("ID='" + this.modelTerm.ID + "'");
					int num = dataTable.Rows.IndexOf(array[0]);
					if (num > 0)
					{
						this.InitPage(new Guid(dataTable.Rows[num - 1]["ID"].ToString()));
						return;
					}
					this.InitPage(new Guid(dataTable.Rows[dataTable.Rows.Count - 1]["ID"].ToString()));
				}
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00087B80 File Offset: 0x00085D80
		protected void btnUp_Click(object sender, EventArgs e)
		{
			if (this.hidTerm.Value != "")
			{
				this.modelTerm = this.bllTerm.GetModel(new Guid(this.hidTerm.Value));
				if (this.modelTerm != null)
				{
					DataTable dataTable = this.bllTerm.GetList(0, "SchoolColumnId=" + this.modelTerm.SchoolColumnId, "BeginDate").Tables[0];
					DataRow[] array = dataTable.Select("ID='" + this.modelTerm.ID + "'");
					int num = dataTable.Rows.IndexOf(array[0]);
					if (num == dataTable.Rows.Count - 1)
					{
						this.InitPage(new Guid(dataTable.Rows[0]["ID"].ToString()));
						return;
					}
					this.InitPage(new Guid(dataTable.Rows[num + 1]["ID"].ToString()));
				}
			}
		}

		// Token: 0x04000C4D RID: 3149
		private Guid UserId;

		// Token: 0x04000C4E RID: 3150
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000C4F RID: 3151
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000C50 RID: 3152
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000C51 RID: 3153
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000C52 RID: 3154
		private YunEdu.BLL.UserInfos_Teacher bllUserInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000C53 RID: 3155
		private YunEdu.Model.UserInfos_Teacher modelUserInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000C54 RID: 3156
		private YunEdu.BLL.JC_TeacherDept bllDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000C55 RID: 3157
		private YunEdu.BLL.YWDA_Info bllInfo = new YunEdu.BLL.YWDA_Info();

		// Token: 0x04000C56 RID: 3158
		private YunEdu.BLL.YWDA_Project bllProject = new YunEdu.BLL.YWDA_Project();

		// Token: 0x04000C57 RID: 3159
		private YunEdu.Model.YWDA_Project modelProject = new YunEdu.Model.YWDA_Project();

		// Token: 0x04000C58 RID: 3160
		protected HtmlForm form1;

		// Token: 0x04000C59 RID: 3161
		protected Literal lblTitle;

		// Token: 0x04000C5A RID: 3162
		protected Button btnDown;

		// Token: 0x04000C5B RID: 3163
		protected Label lblTerm;

		// Token: 0x04000C5C RID: 3164
		protected Button btnUp;

		// Token: 0x04000C5D RID: 3165
		protected HiddenField hidTerm;

		// Token: 0x04000C5E RID: 3166
		protected Label lblName;

		// Token: 0x04000C5F RID: 3167
		protected Label lblGroup;

		// Token: 0x04000C60 RID: 3168
		protected Label lblZC;

		// Token: 0x04000C61 RID: 3169
		protected Label lblZW;

		// Token: 0x04000C62 RID: 3170
		protected Literal lbl35;

		// Token: 0x04000C63 RID: 3171
		protected Literal lbl1_2;

		// Token: 0x04000C64 RID: 3172
		protected Literal lbl3;

		// Token: 0x04000C65 RID: 3173
		protected Literal lbl4;

		// Token: 0x04000C66 RID: 3174
		protected Literal lbl5;

		// Token: 0x04000C67 RID: 3175
		protected Literal lbl6;

		// Token: 0x04000C68 RID: 3176
		protected Literal lbl25;

		// Token: 0x04000C69 RID: 3177
		protected Literal lbl7;

		// Token: 0x04000C6A RID: 3178
		protected Literal lbl8;

		// Token: 0x04000C6B RID: 3179
		protected Literal lbl36;

		// Token: 0x04000C6C RID: 3180
		protected Literal lbl9;

		// Token: 0x04000C6D RID: 3181
		protected Literal lbl10;

		// Token: 0x04000C6E RID: 3182
		protected Literal lbl11;

		// Token: 0x04000C6F RID: 3183
		protected Literal lbl12;

		// Token: 0x04000C70 RID: 3184
		protected Literal lbl13;

		// Token: 0x04000C71 RID: 3185
		protected Literal lbl14;

		// Token: 0x04000C72 RID: 3186
		protected Literal lbl15;

		// Token: 0x04000C73 RID: 3187
		protected Literal lbl16;

		// Token: 0x04000C74 RID: 3188
		protected Literal lbl17;

		// Token: 0x04000C75 RID: 3189
		protected Literal lbl18;

		// Token: 0x04000C76 RID: 3190
		protected Literal lbl19;

		// Token: 0x04000C77 RID: 3191
		protected Literal lbl20;

		// Token: 0x04000C78 RID: 3192
		protected Literal lbl21;

		// Token: 0x04000C79 RID: 3193
		protected Literal lbl22;

		// Token: 0x04000C7A RID: 3194
		protected Literal lbl23;
	}
}
