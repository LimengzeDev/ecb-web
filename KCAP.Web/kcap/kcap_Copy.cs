using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;

namespace KCAP.Web.kcap
{
	// Token: 0x02000006 RID: 6
	public class kcap_Copy : AdminCommonJC
	{
		// Token: 0x0600000F RID: 15 RVA: 0x0000375C File Offset: 0x0000195C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				DataTable dataSource = this.BLL_Exam.GetList(string.Concat(new object[]
				{
					" ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and E.Id!='",
					this.ID,
					"' "
				}), "CreatTime DESC").Tables[0];
				this.ddlExamName.DataSource = dataSource;
				this.ddlExamName.DataValueField = "Id";
				this.ddlExamName.DataTextField = "Name";
				this.ddlExamName.DataBind();
				this.ddlExamName.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003878 File Offset: 0x00001A78
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model_Exam = this.BLL_Exam.GetModel(this.ID);
			Guid guid = new Guid(this.ddlExamName.SelectedValue);
			KCAP.Model.kcap_exam kcap_exam = new KCAP.Model.kcap_exam();
			kcap_exam = this.BLL_Exam.GetModel(guid);
			if (this.model_Exam != null && kcap_exam != null)
			{
				int days = Convert.ToDateTime(this.model_Exam.TimeEnd).Subtract(Convert.ToDateTime(this.model_Exam.TimeBegin)).Days;
				int days2 = Convert.ToDateTime(kcap_exam.TimeEnd).Subtract(Convert.ToDateTime(kcap_exam.TimeBegin)).Days;
				if (days != days2)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('这两场考试的考试天数不相同！无法复用');</script>");
				}
				else
				{
					int days3 = Convert.ToDateTime(kcap_exam.TimeEnd).Subtract(Convert.ToDateTime(this.model_Exam.TimeEnd)).Days;
					this.bll_Subject.DeleteByExamId(guid);
					DataTable dataTable = this.bll_Subject.GetList("ExamId='" + this.ID + "'").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_Subject = new KCAP.Model.kcap_exam_subject();
						this.model_Subject.ColumnId = new int?(Convert.ToInt32(dataRow["ColumnId"]));
						this.model_Subject.Columnpath = dataRow["Columnpath"].ToString();
						this.model_Subject.ExamSubject = dataRow["ExamSubject"].ToString();
						this.model_Subject.BeginTime = new DateTime?(Convert.ToDateTime(dataRow["BeginTime"]).AddDays((double)days3));
						this.model_Subject.EndTime = new DateTime?(Convert.ToDateTime(dataRow["EndTime"]).AddDays((double)days3));
						this.model_Subject.ExamId = guid;
						this.bll_Subject.Add(this.model_Subject);
					}
					DataTable dataTable2 = this.bllRoomNumbers.GetList("ExamId='" + this.ID + "'").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						this.modelRoomNumbers = new KCAP.Model.kcap_room_numbers();
						this.modelRoomNumbers.ColumnId = new int?(Convert.ToInt32(dataRow["ColumnId"]));
						this.modelRoomNumbers.Columnpath = dataRow["Columnpath"].ToString();
						this.modelRoomNumbers.RoomId = new Guid(dataRow["RoomId"].ToString());
						this.modelRoomNumbers.Number = dataRow["Number"].ToString();
						this.modelRoomNumbers.Sort = new int?(Convert.ToInt32(dataRow["Sort"]));
						this.modelRoomNumbers.ExamId = guid;
						this.bllRoomNumbers.Add(this.modelRoomNumbers);
					}
					DataTable dataTable3 = this.bll_Subject.GetList("ExamId='" + guid + "'").Tables[0];
					foreach (object obj3 in dataTable3.Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						this.model_Subject = this.bll_Subject.GetModel(string.Concat(new object[]
						{
							"ExamId='",
							this.ID,
							"' AND ExamSubject='",
							dataRow["ExamSubject"],
							"'"
						}));
						if (this.model_Subject != null)
						{
							DataTable dataTable4 = this.bllRoomNumbers.GetList("ExamId='" + guid + "'").Tables[0];
							foreach (object obj4 in dataTable4.Rows)
							{
								DataRow dataRow2 = (DataRow)obj4;
								this.modelRoomNumbers = this.bllRoomNumbers.GetModel(string.Concat(new object[]
								{
									"ExamId='",
									this.ID,
									"' AND Number='",
									dataRow2["Number"],
									"'"
								}));
								if (this.modelRoomNumbers != null)
								{
									DataTable dataTable5 = this.bllInvigilate.GetList(string.Concat(new object[]
									{
										"ExamSessionId  ='",
										this.model_Subject.Id,
										"' and ExamRecordId='",
										this.modelRoomNumbers.Id,
										"'"
									})).Tables[0];
									foreach (object obj5 in dataTable5.Rows)
									{
										DataRow dataRow3 = (DataRow)obj5;
										this.modelInvigilate = new KCAP.Model.kcap_Invigilate();
										this.modelInvigilate.ColumnId = new int?(Convert.ToInt32(dataRow3["ColumnId"]));
										this.modelInvigilate.Columnpath = dataRow3["Columnpath"].ToString();
										this.modelInvigilate.ExamRecordId = new Guid(dataRow2["Id"].ToString());
										this.modelInvigilate.ExamSessionId = new Guid(dataRow["Id"].ToString());
										this.modelInvigilate.Invigilator = new Guid(dataRow3["Invigilator"].ToString());
										this.modelInvigilate.CreatTime = new DateTime?(DateTime.Now);
										this.bllInvigilate.Add(this.modelInvigilate);
									}
								}
							}
						}
					}
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('复用成功！');ColseWindow();</script>");
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('复用失败！请稍后重试');ColseWindow();</script>");
			}
		}

		// Token: 0x04000019 RID: 25
		public new Guid ID = Guid.Empty;

		// Token: 0x0400001A RID: 26
		private KCAP.BLL.kcap_exam BLL_Exam = new KCAP.BLL.kcap_exam();

		// Token: 0x0400001B RID: 27
		private KCAP.Model.kcap_exam model_Exam = new KCAP.Model.kcap_exam();

		// Token: 0x0400001C RID: 28
		private KCAP.BLL.kcap_exam_subject bll_Subject = new KCAP.BLL.kcap_exam_subject();

		// Token: 0x0400001D RID: 29
		private KCAP.Model.kcap_exam_subject model_Subject = new KCAP.Model.kcap_exam_subject();

		// Token: 0x0400001E RID: 30
		private KCAP.BLL.kcap_Invigilate bllInvigilate = new KCAP.BLL.kcap_Invigilate();

		// Token: 0x0400001F RID: 31
		private KCAP.Model.kcap_Invigilate modelInvigilate = new KCAP.Model.kcap_Invigilate();

		// Token: 0x04000020 RID: 32
		private KCAP.BLL.kcap_room_numbers bllRoomNumbers = new KCAP.BLL.kcap_room_numbers();

		// Token: 0x04000021 RID: 33
		private KCAP.Model.kcap_room_numbers modelRoomNumbers = new KCAP.Model.kcap_room_numbers();

		// Token: 0x04000022 RID: 34
		protected HtmlForm form1;

		// Token: 0x04000023 RID: 35
		protected DropDownList ddlExamName;

		// Token: 0x04000024 RID: 36
		protected Button btnSubmit;

		// Token: 0x04000025 RID: 37
		protected Button btnExit;
	}
}
