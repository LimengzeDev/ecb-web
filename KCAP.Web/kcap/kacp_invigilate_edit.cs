using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x02000005 RID: 5
	public class kacp_invigilate_edit : Page
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00003238 File Offset: 0x00001438
		protected void Page_Load(object sender, EventArgs e)
		{
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			if (!adminCommonJC.User.Identity.IsAuthenticated)
			{
				base.Server.Transfer("/error.aspx?id=-1");
			}
			else
			{
				Guid.TryParse(base.Request.QueryString["roomnumbersid"], out this.roomnumbersid);
				Guid.TryParse(base.Request.QueryString["subjectid"], out this.subjectid);
				this.modelRoomnumbers = new KCAP.BLL.kcap_room_numbers().GetModel(this.roomnumbersid);
				if (this.modelRoomnumbers != null)
				{
					this.schoolid = this.modelRoomnumbers.ColumnId.Value;
				}
				if (!base.IsPostBack)
				{
					KCAP.Model.kcap_Invigilate model = this.bllInvigilate.GetModel(this.roomnumbersid, this.subjectid);
					if (model != null)
					{
						this.schoolid = model.ColumnId.Value;
						this.lblName.Text = new YunEdu.BLL.aspnet_Users().GetCName(model.Invigilator);
					}
					else
					{
						this.trname.Visible = false;
						MessageBox.ResponseScript(this, "selectTeacher()");
					}
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003374 File Offset: 0x00001574
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.modelRoomnumbers == null)
			{
				MessageBox.ResponseScript(this, "parent.layer.alert('未找到考场排布！请刷新页面重新操作.',{title:'提示',icon:2});");
			}
			else if (!new KCAP.BLL.kcap_exam_subject().Exists(this.subjectid))
			{
				MessageBox.ResponseScript(this, "parent.layer.alert('未找到考试科目！请刷新页面重新操作.',{title:'提示',icon:2});");
			}
			else
			{
				KCAP.Model.kcap_exam model = new KCAP.BLL.kcap_exam().GetModel(this.modelRoomnumbers.ExamId);
				if (model == null)
				{
					MessageBox.ResponseScript(this, "parent.layer.alert('未找到考试！请刷新页面重新操作.',{title:'提示',icon:2});");
				}
				else
				{
					YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidUserNo.Value);
					if (modelByUserNo == null)
					{
						MessageBox.ResponseScript(this, "selectTeacher()");
					}
					else
					{
						KCAP.Model.kcap_exam_subject model2 = new KCAP.BLL.kcap_exam_subject().GetModel(this.subjectid);
						if (model2 != null)
						{
							if (this.bllInvigilate.GetRecordCount(string.Concat(new object[]
							{
								"Invigilator='",
								modelByUserNo.UserID,
								"'AND ExamSessionId='",
								model2.Id,
								"'AND ExamRecordId!='",
								this.modelRoomnumbers.Id,
								"'"
							})) > 0)
							{
								MessageBox.ResponseScript(this, "parent.layer.alert('" + modelByUserNo.TName + "老师已有监考班级!',{title:'提示',icon:5});");
							}
							else
							{
								int recordCount = this.bllInvigilate.GetRecordCount(string.Concat(new object[]
								{
									"Invigilator='",
									modelByUserNo.UserID,
									"'AND ExamSessionId IN (SELECT Id FROM kcap_exam_subject WHERE((BeginTime<='",
									model2.BeginTime,
									"'AND EndTime>='",
									model2.BeginTime,
									"')OR(BeginTime<='",
									model2.EndTime,
									"'AND EndTime>='",
									model2.EndTime,
									"')OR(BeginTime<='",
									model2.BeginTime,
									"'AND EndTime>='",
									model2.EndTime,
									"'))AND ExamId!='",
									model.Id,
									"')"
								}));
								if (recordCount > 0)
								{
									MessageBox.ResponseScript(this, string.Concat(new object[]
									{
										"parent.layer.alert('",
										modelByUserNo.TName,
										"老师在当前考试时间内已有其它",
										recordCount,
										"场监考考试!',{title:'提示',icon:5});"
									}));
								}
								else
								{
									MessageBox.ResponseScript(this, "Close()");
									KCAP.Model.kcap_Invigilate kcap_Invigilate = this.bllInvigilate.GetModel(this.roomnumbersid, this.subjectid);
									if (kcap_Invigilate != null)
									{
										kcap_Invigilate.Invigilator = modelByUserNo.UserID;
										kcap_Invigilate.CreatTime = new DateTime?(DateTime.Now);
										this.bllInvigilate.Update(kcap_Invigilate);
									}
									else
									{
										kcap_Invigilate = new KCAP.Model.kcap_Invigilate();
										kcap_Invigilate.ColumnId = this.modelRoomnumbers.ColumnId;
										kcap_Invigilate.Columnpath = this.modelRoomnumbers.Columnpath;
										kcap_Invigilate.ExamRecordId = this.modelRoomnumbers.Id;
										kcap_Invigilate.ExamSessionId = this.subjectid;
										kcap_Invigilate.Invigilator = modelByUserNo.UserID;
										kcap_Invigilate.CreatTime = new DateTime?(DateTime.Now);
										this.bllInvigilate.Add(kcap_Invigilate);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400000D RID: 13
		private KCAP.BLL.kcap_Invigilate bllInvigilate = new KCAP.BLL.kcap_Invigilate();

		// Token: 0x0400000E RID: 14
		private KCAP.Model.kcap_room_numbers modelRoomnumbers = new KCAP.Model.kcap_room_numbers();

		// Token: 0x0400000F RID: 15
		public int schoolid = 0;

		// Token: 0x04000010 RID: 16
		private Guid roomnumbersid = Guid.Empty;

		// Token: 0x04000011 RID: 17
		private Guid subjectid = Guid.Empty;

		// Token: 0x04000012 RID: 18
		protected HtmlForm form1;

		// Token: 0x04000013 RID: 19
		protected HtmlTableRow trname;

		// Token: 0x04000014 RID: 20
		protected Label lblName;

		// Token: 0x04000015 RID: 21
		protected TextBox txtTName;

		// Token: 0x04000016 RID: 22
		protected CustomValidator CustomValidator2;

		// Token: 0x04000017 RID: 23
		protected HiddenField hidUserNo;

		// Token: 0x04000018 RID: 24
		protected Button btnSave;
	}
}
