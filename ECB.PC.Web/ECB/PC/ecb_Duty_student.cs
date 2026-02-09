using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200001B RID: 27
	public class ecb_Duty_student : AdminCommonJC
	{
		// Token: 0x06000091 RID: 145 RVA: 0x0000C9CC File Offset: 0x0000ABCC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["ClassId"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			this.StudentAdmin = base.Request.QueryString["StudentAdmin"];
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = this.StudentAdmin == "1";
				if (flag3)
				{
					ECB.PC.BLL.ecb_Duty ecb_Duty = this.bll_Duty;
					string fieName = "a.StudentName,a.ID,b.Status,ISNULL(b.Mark,'') Mark";
					string tabName = "JC_StudentInfos a left join ecb_Duty b on a.ID=b.StudentId and  b.Status ='2'";
					string str = "a.ClassID='";
					Guid classId = this.ClassId;
					DataTable value = ecb_Duty.GetList(fieName, tabName, str + classId.ToString() + "' ", "StudentName").Tables[0];
					this.itemsJson = JsonConvert.SerializeObject(value);
				}
				else
				{
					ECB.PC.BLL.ecb_Duty ecb_Duty2 = this.bll_Duty;
					string fieName2 = "a.StudentName,a.ID,b.Status,ISNULL(b.Mark,'') Mark";
					string tabName2 = "JC_StudentInfos a left join ecb_Duty b on a.ID=b.StudentId and  b.Status ='0'";
					string str2 = "a.ClassID='";
					Guid classId = this.ClassId;
					DataTable value2 = ecb_Duty2.GetList(fieName2, tabName2, str2 + classId.ToString() + "' ", "StudentName").Tables[0];
					this.itemsJson = JsonConvert.SerializeObject(value2);
				}
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000CB14 File Offset: 0x0000AD14
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				try
				{
					ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(this.ClassId);
					bool flag2 = model != null;
					if (flag2)
					{
						bool flag3 = this.StudentAdmin == "1";
						if (flag3)
						{
							this.bll_Duty.Delete(curTerm.ID, this.ClassId, 2, "1=1");
							DateTime now = DateTime.Now;
							string[] array = this.hidItems.Value.Substring(0, this.hidItems.Value.Length - 1).Split(new char[]
							{
								'|'
							});
							for (int i = 0; i < array.Length; i++)
							{
								this.model_Duty = new ECB.PC.Model.ecb_Duty();
								this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
								this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_Duty.GradeId = model.GradeId;
								this.model_Duty.ClassId = model.ID;
								this.model_Duty.StudentId = new Guid(array[i].Split(new char[]
								{
									','
								})[0].ToString());
								this.model_Duty.DutyDate = now;
								this.model_Duty.ItemId = Guid.Empty;
								this.model_Duty.Status = new int?(2);
								this.model_Duty.Mark = array[i].Split(new char[]
								{
									','
								})[1].ToString();
								this.model_Duty.TermId = curTerm.ID;
								this.model_Duty.LastEditor = new Guid(base.UserId);
								this.model_Duty.LastEditTime = new DateTime?(now);
								this.bll_Duty.Add(this.model_Duty);
							}
						}
						else
						{
							this.bll_Duty.Delete(curTerm.ID, this.ClassId, 0, "1=1");
							DateTime now2 = DateTime.Now;
							string[] array2 = this.hidItems.Value.Substring(0, this.hidItems.Value.Length - 1).Split(new char[]
							{
								'|'
							});
							for (int j = 0; j < array2.Length; j++)
							{
								this.model_Duty = new ECB.PC.Model.ecb_Duty();
								this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
								this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_Duty.GradeId = model.GradeId;
								this.model_Duty.ClassId = model.ID;
								this.model_Duty.StudentId = new Guid(array2[j].Split(new char[]
								{
									','
								})[0].ToString());
								this.model_Duty.DutyDate = now2;
								this.model_Duty.ItemId = Guid.Empty;
								this.model_Duty.Status = new int?(0);
								this.model_Duty.Mark = array2[j].Split(new char[]
								{
									','
								})[1].ToString();
								this.model_Duty.TermId = curTerm.ID;
								this.model_Duty.LastEditor = new Guid(base.UserId);
								this.model_Duty.LastEditTime = new DateTime?(now2);
								this.bll_Duty.Add(this.model_Duty);
							}
						}
						MessageBox.ResponseScript(this, "showMessage('true','操作成功！',1)");
					}
				}
				catch (Exception ex)
				{
					MessageBox.ResponseScript(this, "showMessage('false','失败！操作有误,请重试',0)");
				}
			}
		}

		// Token: 0x04000175 RID: 373
		public string itemsJson = "";

		// Token: 0x04000176 RID: 374
		public Guid ClassId = Guid.Empty;

		// Token: 0x04000177 RID: 375
		public string StudentAdmin = "";

		// Token: 0x04000178 RID: 376
		private ECB.PC.Model.ecb_Duty model_Duty = new ECB.PC.Model.ecb_Duty();

		// Token: 0x04000179 RID: 377
		private ECB.PC.BLL.ecb_Duty bll_Duty = new ECB.PC.BLL.ecb_Duty();

		// Token: 0x0400017A RID: 378
		protected HtmlForm form1;

		// Token: 0x0400017B RID: 379
		protected HiddenField hidItems;

		// Token: 0x0400017C RID: 380
		protected Button btnsubmit;

		// Token: 0x0400017D RID: 381
		protected Button btncancel;
	}
}
