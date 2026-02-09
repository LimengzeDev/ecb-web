using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200003D RID: 61
	public class sms_message : IHttpHandler
	{
		// Token: 0x06000156 RID: 342 RVA: 0x00014ADC File Offset: 0x00012CDC
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (a == "GetReceivers")
				{
					this.GetReceivers(context);
					return;
				}
				if (!(a == "TryAll"))
				{
					return;
				}
				this.TryAll(context);
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00014B2C File Offset: 0x00012D2C
		private void GetReceivers(HttpContext context)
		{
			Guid id;
			if (!string.IsNullOrEmpty(context.Request.QueryString["recordId"]) && Guid.TryParse(context.Request.QueryString["recordId"], out id))
			{
				YunEdu.Model.SMS_Records model = this.bll_SmsRecord.GetModel(id);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00014B84 File Offset: 0x00012D84
		private void TryAll(HttpContext context)
		{
			int num = 0;
			string text;
			if (!string.IsNullOrEmpty(context.Request.QueryString["columnid"]) && int.TryParse(context.Request.QueryString["columnid"], out num))
			{
				string columnPath = new YunEdu.BLL.BM_Areas().GetModel(num).ColumnPath;
				DataTable dtUsers = this.bllUserInfos.GetList("ColumnId=" + num).Tables[0];
				text = this.Try(dtUsers, num, columnPath);
				DataTable dtUsers2 = this.bllFamily.GetList("UserId IS NOT NULL AND ColumnId=" + num).Tables[0];
				text = this.Try(dtUsers2, num, columnPath);
				DataTable dataTable = this.bllStudent.GetList("ColumnId=" + num).Tables[0];
				dataTable.Columns["ID"].ColumnName = "UserId";
				text = this.Try(dataTable, num, columnPath);
				if (text != "")
				{
					context.Response.Write("{\"msg\":\"成功!\"}");
				}
			}
			else
			{
				text = "参数错误:没有当前学校数据!";
			}
			if (text == "")
			{
				text = "试用成功";
			}
			context.Response.Write("{\"msg\":\"" + text + "\"}");
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00014CF0 File Offset: 0x00012EF0
		private string Try(DataTable dtUsers, int columnid, string columnpath)
		{
			string format = "begin tran\r\n                                  begin try  \r\n                                    {0}\r\n                                  end try\r\n                                  begin catch\r\n                                    if(@@trancount>0)\r\n                                      rollback tran\r\n                                  end catch\r\n                                  if(@@trancount>0)\r\n                                    commit tran";
			DataTable dataTable = this.bllModule.GetList("IsTry=1 and IsEnable=1").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				return "无试用模块";
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dtUsers.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					int num = 0;
					int num2 = 0;
					if (dataRow2["TryTimes"] != null)
					{
						int.TryParse(dataRow2["TryTimes"].ToString(), out num);
					}
					if (dataRow2["TryDays"] != null)
					{
						int.TryParse(dataRow2["TryDays"].ToString(), out num2);
					}
					YunEdu.Model.SMS_TryModule model = this.bll_tryModule.GetModel(new Guid(dataRow2["id"].ToString()), new Guid(dataRow["UserID"].ToString()));
					if (model == null)
					{
						stringBuilder.Append(string.Format("INSERT INTO [SMS_TryModule]\r\n                       (id,[ColumnId],[ColumnPath],[UserId],[ModuleId],[TryTimes],[TryUsedTimes],[TryStartTime],[TryEndTime])\r\n                 VALUES ('{0}',{1},'{2}','{3}','{4}',{5},{6},'{7}','{8}')", new object[]
						{
							Guid.NewGuid(),
							columnid,
							columnpath,
							dataRow["UserId"],
							dataRow2["ID"],
							num,
							0,
							DateTime.Now,
							DateTime.Now.AddDays((double)num2)
						}));
					}
					else
					{
						stringBuilder.Append(string.Format(" update SMS_TryModule set [TryTimes]={0},[TryUsedTimes]={1},[TryStartTime]='{2}',[TryEndTime]='{3}' where ModuleId='{4}' and [UserId]='{5}'", new object[]
						{
							num,
							0,
							DateTime.Now,
							DateTime.Now.AddDays((double)num2),
							model.ModuleId,
							model.UserId
						}));
					}
				}
			}
			if (stringBuilder.Length <= 0)
			{
				return "无人员信息";
			}
			if (DbHelperSQL.ExecuteSql(string.Format(format, stringBuilder.ToString()), null) > 0)
			{
				return "";
			}
			return "试用失败,数据回滚!";
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00014FC4 File Offset: 0x000131C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002A0 RID: 672
		private YunEdu.BLL.SMS_Records bll_SmsRecord = new YunEdu.BLL.SMS_Records();

		// Token: 0x040002A1 RID: 673
		private YunEdu.BLL.Payment_Module bllModule = new YunEdu.BLL.Payment_Module();

		// Token: 0x040002A2 RID: 674
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040002A3 RID: 675
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040002A4 RID: 676
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040002A5 RID: 677
		private YunEdu.BLL.SMS_TryModule bll_tryModule = new YunEdu.BLL.SMS_TryModule();
	}
}
