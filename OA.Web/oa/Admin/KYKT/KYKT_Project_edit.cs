using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.Admin.KYKT
{
	// Token: 0x02000071 RID: 113
	public class KYKT_Project_edit : AdminCommonJC
	{
		// Token: 0x06000291 RID: 657 RVA: 0x00033A58 File Offset: 0x00031C58
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["Id"], out this.ProjectID);
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Bind();
				this.hidProjectID.Value = base.Request.QueryString["Id"];
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00033AD0 File Offset: 0x00031CD0
		private void Bind()
		{
			this.model_project = this.bll_project.GetModel(this.ProjectID);
			if (this.model_project != null)
			{
				this.txtName.Text = this.model_project.ProjectName;
				if (!this.model_project.ProjectType)
				{
					this.radio_heng.Checked = true;
					if (!string.IsNullOrEmpty(this.model_project.NameJia))
					{
						this.txtNameJia.Text = this.model_project.NameJia;
					}
					if (!string.IsNullOrEmpty(this.model_project.HeTongNum))
					{
						this.txtHeTongNum.Text = this.model_project.HeTongNum;
					}
					if (!string.IsNullOrEmpty(this.model_project.HeTongMoney.ToString()))
					{
						this.txtHtTongMoney.Text = this.model_project.HeTongMoney.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_project.YaoQiu))
					{
						this.txtYaoQiu.Text = this.model_project.YaoQiu;
					}
					this.ddlMoneyState.SelectedValue = this.model_project.MoneyState.ToString();
				}
				else
				{
					this.radio_zong.Checked = true;
					this.radio_heng.Checked = false;
					if (!string.IsNullOrEmpty(this.model_project.ComeFrom))
					{
						this.txtComeFrom.Text = this.model_project.ComeFrom;
					}
					if (!string.IsNullOrEmpty(this.model_project.WenHao))
					{
						this.txtWenHao.Text = this.model_project.WenHao;
					}
				}
				this.txtMoney.Text = this.model_project.MoneyAll.ToString();
				this.txtProjectProgress.Text = this.model_project.ProjectProgress;
				if (!string.IsNullOrEmpty(this.model_project.ReMark))
				{
					this.txtReMark.Text = this.model_project.ReMark;
				}
				this.txtScience.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model_project.ScienceMaster);
				this.hidScienceNo.Value = this.model_project.ScienceMaster.ToString();
				this.txtMaster.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model_project.MasterUser);
				this.hidMastreNo.Value = this.model_project.MasterUser.ToString();
				DataTable dataTable = this.bll_member.GetList(string.Format("ProjectID = '{0}'", this.ProjectID.ToString())).Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRow["UserID"].ToString())) + ",");
					text = text + dataRow["UserID"].ToString() + ",";
				}
				string text2 = stringBuilder.Remove(stringBuilder.Length - 1, 1).ToString();
				this.txtMember.Text = text2;
				this.hidMemberNo.Value = text;
				this.txtStartIndate.Text = ((this.model_project.StartTime == null) ? "" : this.model_project.StartTime.Value.ToString("yyyy-MM-dd"));
				this.txtEndIndate.Text = ((this.model_project.EndTime == null) ? "" : this.model_project.EndTime.Value.AddDays(-1.0).ToString("yyyy-MM-dd"));
				StringBuilder stringBuilder2 = new StringBuilder("[");
				DataTable dataTable2 = this.bllAttach.GetList(0, "ProjectID='" + this.ProjectID.ToString() + "'", "CreateDate").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder2.Append(string.Concat(new object[]
					{
						"{\"Name\":\"",
						dataRow2["AttachName"],
						"\",\"Path\":\"",
						dataRow2["CoverImage"],
						"\",\"Format\":\"",
						dataRow2["CoverImage"].ToString().Substring(dataRow2["CoverImage"].ToString().LastIndexOf('.')),
						"\"},"
					}));
				}
				if (dataTable2.Rows.Count > 0)
				{
					stringBuilder2.Remove(stringBuilder2.ToString().LastIndexOf(","), 1);
				}
				stringBuilder2.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder2.ToString() + "');</script>");
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000340A0 File Offset: 0x000322A0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.checkData())
			{
				if (!string.IsNullOrEmpty(this.hidProjectID.Value))
				{
					this.model_project = this.bll_project.GetModel(new Guid(this.hidProjectID.Value));
				}
				this.model_project.ProjectName = this.txtName.Text;
				this.model_project.MasterUser = new Guid(this.hidMastreNo.Value);
				this.model_project.StartTime = new DateTime?(Convert.ToDateTime(this.txtStartIndate.Text));
				this.model_project.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndIndate.Text).AddDays(1.0));
				this.model_project.ProjectProgress = this.txtProjectProgress.Text;
				this.model_project.ScienceMaster = new Guid(this.hidScienceNo.Value);
				this.model_project.MasterUser = new Guid(this.hidMastreNo.Value);
				this.model_project.MoneyAll = new decimal?(Convert.ToDecimal(this.txtMoney.Text));
				this.model_project.MoneySpent = new decimal?(0m);
				if (!string.IsNullOrEmpty(this.txtReMark.Text))
				{
					this.model_project.ReMark = this.txtReMark.Text;
				}
				else
				{
					this.model_project.ReMark = "";
				}
				if (this.radio_zong.Checked)
				{
					this.model_project.ProjectType = true;
					this.model_project.ComeFrom = this.txtComeFrom.Text;
					this.model_project.WenHao = this.txtWenHao.Text;
				}
				else
				{
					this.model_project.ProjectType = false;
					this.model_project.NameJia = this.txtNameJia.Text;
					this.model_project.HeTongNum = this.txtHeTongNum.Text;
					this.model_project.HeTongMoney = new decimal?(Convert.ToDecimal(this.txtHtTongMoney.Text));
					this.model_project.YaoQiu = this.txtYaoQiu.Text;
					this.model_project.MoneyState = new int?(int.Parse(this.ddlMoneyState.SelectedValue));
				}
				if (DateTime.Now < this.model_project.StartTime)
				{
					this.model_project.ProjectState = new int?(0);
				}
				else if (DateTime.Now >= this.model_project.StartTime && DateTime.Now <= this.model_project.EndTime)
				{
					this.model_project.ProjectState = new int?(1);
				}
				else if (DateTime.Now > this.model_project.EndTime)
				{
					this.model_project.ProjectState = new int?(3);
				}
				if (!string.IsNullOrEmpty(this.hidProjectID.Value))
				{
					try
					{
						this.model_project.Id = new Guid(this.hidProjectID.Value);
						this.dataEdit(this.model_project);
						if (this.bll_project.Update(this.model_project))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功!'); ColseWindow();</script>");
						}
						return;
					}
					catch (Exception)
					{
						throw new Exception("参数错误");
					}
				}
				this.model_project.Id = Guid.NewGuid();
				this.model_project.CreateTime = new DateTime?(DateTime.Now);
				this.model_project.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_project.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_project.Creator = new Guid(base.UserId);
				this.dataEdit(this.model_project);
				if (this.bll_project.Add(this.model_project))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功!'); ColseWindow();</script>");
					return;
				}
				try
				{
					this.bll_member.DeleteByProject(this.model_project.Id);
					MessageBox.Show(this, "添加失败!");
				}
				catch (Exception)
				{
					MessageBox.Show(this, "捕捉新增错误");
				}
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00034564 File Offset: 0x00032764
		private bool checkData()
		{
			if (string.IsNullOrEmpty(this.txtName.Text))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘课题名称’格式不正确！');</script>");
				return false;
			}
			if (!this.radio_heng.Checked && !this.radio_zong.Checked)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请选择‘课题类型’！');</script>");
				return false;
			}
			if (this.radio_heng.Checked)
			{
				if (string.IsNullOrEmpty(this.txtNameJia.Text))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘甲方名称’不能为空！');</script>");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtHeTongNum.Text))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘合同编号’不能为空！');</script>");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtHtTongMoney.Text))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘合同金额’不能为空！');</script>");
					return false;
				}
				int num = 0;
				decimal num2 = 0m;
				if (!int.TryParse(this.txtHtTongMoney.Text, out num) && !decimal.TryParse(this.txtHtTongMoney.Text, out num2))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘合同金额’格式错误！');</script>");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtYaoQiu.Text))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('‘支付要求’不能为空！');</script>");
					return false;
				}
			}
			else if (this.radio_zong.Checked && (string.IsNullOrEmpty(this.txtComeFrom.Text) || string.IsNullOrEmpty(this.txtWenHao.Text)))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('课题来源与批准文号不能为空！');</script>");
				return false;
			}
			DateTime dateTime = default(DateTime);
			if (!DateTime.TryParse(this.txtStartIndate.Text, out dateTime) || !DateTime.TryParse(this.txtEndIndate.Text, out dateTime))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请输入正确的开始/结束时间！');</script>");
				return false;
			}
			decimal num3 = 0m;
			if (!decimal.TryParse(this.txtMoney.Text, out num3))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请输入正确的课题经费！');</script>");
				return false;
			}
			if (string.IsNullOrEmpty(this.txtProjectProgress.Text))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请输入执行情况！');</script>");
				return false;
			}
			return true;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000347F4 File Offset: 0x000329F4
		private void dataEdit(OA.Model.OA_KYXM_Project model_project)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.hidMemberNo.Value))
				{
					try
					{
						this.bll_member.DeleteByProject(model_project.Id);
						Guid empty = Guid.Empty;
						foreach (string input in this.hidMemberNo.Value.Split(new char[]
						{
							','
						}))
						{
							if (Guid.TryParse(input, out empty))
							{
								this.model_member.ID = Guid.NewGuid();
								this.model_member.ProjectID = model_project.Id;
								this.model_member.UserID = empty;
								this.bll_member.Add(this.model_member);
							}
						}
					}
					catch (Exception)
					{
						MessageBox.Show(this, "捕捉编辑错误");
					}
				}
			}
			catch (Exception)
			{
				throw new Exception("参数错误！");
			}
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value.ToString()))
			{
				this.bllAttach.DeleteByProjectId(model_project.Id);
				List<File> list = new JavaScriptSerializer().Deserialize<List<File>>(this.hidUploadFile.Value);
				foreach (File file in list)
				{
					this.modelAttach.ID = Guid.NewGuid();
					this.modelAttach.ProjectID = model_project.Id;
					this.modelAttach.AttachName = file.Name;
					this.modelAttach.Attachment = file.Path;
					this.modelAttach.CoverImage = file.Path;
					this.modelAttach.CreateDate = new DateTime?(DateTime.Now);
					this.bllAttach.Add(this.modelAttach);
				}
			}
		}

		// Token: 0x04000592 RID: 1426
		private OA.Model.OA_KYXM_Project model_project = new OA.Model.OA_KYXM_Project();

		// Token: 0x04000593 RID: 1427
		private OA.BLL.OA_KYXM_Project bll_project = new OA.BLL.OA_KYXM_Project();

		// Token: 0x04000594 RID: 1428
		private OA.Model.OA_KYXM_Money model_money = new OA.Model.OA_KYXM_Money();

		// Token: 0x04000595 RID: 1429
		private OA.BLL.OA_KYXM_Money bll_money = new OA.BLL.OA_KYXM_Money();

		// Token: 0x04000596 RID: 1430
		private OA.Model.OA_KYXM_ProjectHeng model_heng = new OA.Model.OA_KYXM_ProjectHeng();

		// Token: 0x04000597 RID: 1431
		private OA.Model.OA_KYXM_ProjectZong model_zong = new OA.Model.OA_KYXM_ProjectZong();

		// Token: 0x04000598 RID: 1432
		private OA.Model.OA_KYXM_Member model_member = new OA.Model.OA_KYXM_Member();

		// Token: 0x04000599 RID: 1433
		private OA.BLL.OA_KYXM_Member bll_member = new OA.BLL.OA_KYXM_Member();

		// Token: 0x0400059A RID: 1434
		private OA.BLL.BM_Areas bll_area = new OA.BLL.BM_Areas();

		// Token: 0x0400059B RID: 1435
		private OA.Model.BM_Areas model_area = new OA.Model.BM_Areas();

		// Token: 0x0400059C RID: 1436
		private OA.BLL.OA_KYXM_Attachment bllAttach = new OA.BLL.OA_KYXM_Attachment();

		// Token: 0x0400059D RID: 1437
		private OA.Model.OA_KYXM_Attachment modelAttach = new OA.Model.OA_KYXM_Attachment();

		// Token: 0x0400059E RID: 1438
		private Guid ProjectID = Guid.Empty;

		// Token: 0x0400059F RID: 1439
		protected HtmlForm form1;

		// Token: 0x040005A0 RID: 1440
		protected TextBox txtName;

		// Token: 0x040005A1 RID: 1441
		protected TextBox txtMoney;

		// Token: 0x040005A2 RID: 1442
		protected TextBox txtScience;

		// Token: 0x040005A3 RID: 1443
		protected Label btnChoseScience;

		// Token: 0x040005A4 RID: 1444
		protected HiddenField hidScienceNo;

		// Token: 0x040005A5 RID: 1445
		protected TextBox txtMaster;

		// Token: 0x040005A6 RID: 1446
		protected Label btnChoseMaster;

		// Token: 0x040005A7 RID: 1447
		protected HiddenField hidMastreNo;

		// Token: 0x040005A8 RID: 1448
		protected TextBox txtMember;

		// Token: 0x040005A9 RID: 1449
		protected Label btnChoseMember;

		// Token: 0x040005AA RID: 1450
		protected HiddenField hidMemberNo;

		// Token: 0x040005AB RID: 1451
		protected DropDownList ddlMoneyState;

		// Token: 0x040005AC RID: 1452
		protected TextBox txtStartIndate;

		// Token: 0x040005AD RID: 1453
		protected TextBox txtEndIndate;

		// Token: 0x040005AE RID: 1454
		protected HtmlTableRow tr_checkType;

		// Token: 0x040005AF RID: 1455
		protected RadioButton radio_heng;

		// Token: 0x040005B0 RID: 1456
		protected RadioButton radio_zong;

		// Token: 0x040005B1 RID: 1457
		protected TextBox txtComeFrom;

		// Token: 0x040005B2 RID: 1458
		protected TextBox txtWenHao;

		// Token: 0x040005B3 RID: 1459
		protected TextBox txtNameJia;

		// Token: 0x040005B4 RID: 1460
		protected TextBox txtHeTongNum;

		// Token: 0x040005B5 RID: 1461
		protected TextBox txtHtTongMoney;

		// Token: 0x040005B6 RID: 1462
		protected TextBox txtYaoQiu;

		// Token: 0x040005B7 RID: 1463
		protected TextBox txtProjectProgress;

		// Token: 0x040005B8 RID: 1464
		protected TextBox txtReMark;

		// Token: 0x040005B9 RID: 1465
		protected HiddenField hidUploadFile;

		// Token: 0x040005BA RID: 1466
		protected Button btnSubmit;

		// Token: 0x040005BB RID: 1467
		protected HiddenField hidProjectType;

		// Token: 0x040005BC RID: 1468
		protected HiddenField hidProjectID;
	}
}
