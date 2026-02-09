using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000035 RID: 53
	public class GetTestUsers : IHttpHandler
	{
		// Token: 0x06000127 RID: 295 RVA: 0x000122CC File Offset: 0x000104CC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string text = context.Request.QueryString["tp"];
			this.id = context.Request.Form["id"];
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (!(type == "import"))
				{
					return;
				}
				this.btnImport_Click(context);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001237C File Offset: 0x0001057C
		private void btnImport_Click(HttpContext context)
		{
			GetTestUsers.OperateResult operateResult = new GetTestUsers.OperateResult();
			string text = "";
			try
			{
				string whereStudent = this.GetWhereStudent();
				foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "*", whereStudent, "CreateDate desc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["ID"].ToString()));
					if (this.modelstudentinfos != null && GetRecordByPageOrder.GetCount("PKC_TestUsers", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId='",
						dataRow["ID"].ToString(),
						"'"
					}), null) == 0)
					{
						this.modeltestusers = new YunEdu.Model.PKC_TestUsers();
						this.modeltestusers.TestId = new Guid(this.id);
						this.modeltestusers.UserId = this.modelstudentinfos.ID;
						this.modeltestusers.AbilityValue = new decimal?(0m);
						this.blltestusers.Add(this.modeltestusers);
						text += "导入成功。<br />";
					}
				}
				operateResult.Result = text;
				operateResult.rType = "success";
			}
			catch (Exception ex)
			{
				operateResult.rType = "error";
				operateResult.Result = "操作失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00012580 File Offset: 0x00010780
		private string GetWhereStudent()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			string text = this.modeltests.GradeId.ToString();
			string text2 = this.modeltests.ClassId.ToString();
			if (!text.Equals("00000000-0000-0000-0000-000000000000"))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + text + "'");
			}
			if (!text2.Equals("00000000-0000-0000-0000-000000000000"))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassId='" + text2 + "'");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00012675 File Offset: 0x00010875
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000286 RID: 646
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000287 RID: 647
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000288 RID: 648
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000289 RID: 649
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x0400028A RID: 650
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x0400028B RID: 651
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x0400028C RID: 652
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400028D RID: 653
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400028E RID: 654
		private YunEdu.BLL.JC_SchoolInfos bllJC_SchoolInfos = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x0400028F RID: 655
		private YunEdu.Model.JC_SchoolInfos modelJC_SchoolInfos = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x04000290 RID: 656
		private YunEdu.BLL.JC_GradeInfos bllJC_GradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000291 RID: 657
		private YunEdu.Model.JC_GradeInfos modelJC_GradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000292 RID: 658
		private YunEdu.BLL.JC_ClassInfos bllJC_ClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000293 RID: 659
		private YunEdu.Model.JC_ClassInfos modelJC_ClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000294 RID: 660
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000295 RID: 661
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000296 RID: 662
		private string _type = "";

		// Token: 0x04000297 RID: 663
		private string id;

		// Token: 0x02000036 RID: 54
		public class OperateResult
		{
			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600012C RID: 300 RVA: 0x00012746 File Offset: 0x00010946
			// (set) Token: 0x0600012D RID: 301 RVA: 0x0001274E File Offset: 0x0001094E
			public string Result { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600012E RID: 302 RVA: 0x00012757 File Offset: 0x00010957
			// (set) Token: 0x0600012F RID: 303 RVA: 0x0001275F File Offset: 0x0001095F
			public string rType { get; set; }
		}
	}
}
