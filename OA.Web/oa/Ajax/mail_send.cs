using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000E5 RID: 229
	public class mail_send : IHttpHandler
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x00069E50 File Offset: 0x00068050
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "save"))
				{
					return;
				}
				this.Save(context);
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00069E98 File Offset: 0x00068098
		private void Save(HttpContext context)
		{
			bool flag = true;
			OA.Model.OA_MailInfo oa_MailInfo = new OA.Model.OA_MailInfo();
			OA.BLL.JC_TeacherDept jc_TeacherDept = new OA.BLL.JC_TeacherDept();
			OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			OA.BLL.OA_Files oa_Files = new OA.BLL.OA_Files();
			string s = string.Empty;
			string text = context.Request.Form["receives"].ToString();
			string text2 = context.Request.Form["title"].ToString();
			string mailContent = context.Request.Form["content"].ToString();
			bool flag2 = bool.Parse(context.Request.Form["MailRank"]);
			string text3 = context.Request.Form["fujian"].ToString();
			string text4 = context.Request.Form["mailId"].ToString();
			bool flag3 = bool.Parse(context.Request.Form["fjChange"]);
			bool flag4 = bool.Parse(context.Request.Form["receivesChange"]);
			context.Request.Form["fujian"].ToString();
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(text.Trim()) && !string.IsNullOrEmpty(text2.Trim()))
			{
				if (!string.IsNullOrEmpty(text4))
				{
					oa_MailInfo.MailID = new Guid(text4);
				}
				else
				{
					oa_MailInfo.MailID = Guid.NewGuid();
				}
				oa_MailInfo.ColumnID = new int?(this._ac.modelAreaUser.ColumnID);
				oa_MailInfo.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				oa_MailInfo.SenderID = new Guid(this._ac.UserId);
				oa_MailInfo.SendTime = new DateTime?(DateTime.Now);
				oa_MailInfo.States = new int?(2);
				if (this._ac.RoleLevel.Contains(6.ToString()))
				{
					DataSet list = jc_TeacherDept.GetList("TeacherNo='" + this._ac.UserName + "'");
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						oa_MailInfo.DeptID = new int?(int.Parse(list.Tables[0].Rows[0]["deptId"].ToString()));
					}
				}
				else
				{
					OA.Model.BM_Areas modelByUserName = bm_Areas.GetModelByUserName(this._ac.UserName);
					if (modelByUserName != null)
					{
						oa_MailInfo.DeptID = modelByUserName.DeptId;
					}
				}
				oa_MailInfo.MailTitle = DataSecurity.FilteSQLStrAll(text2.Trim());
				oa_MailInfo.MailContent = mailContent;
				oa_MailInfo.MailRank = new int?(flag2 ? 0 : 1);
				string[] array = text3.Split(new char[]
				{
					','
				});
				if (array.Length > 1)
				{
					oa_MailInfo.IsFiles = true;
				}
				else
				{
					oa_MailInfo.IsFiles = false;
				}
				oa_MailInfo.IsDelete = false;
				oa_MailInfo.IsDustbin = false;
				string text5 = string.Empty;
				string value = "[" + text + "]";
				List<AdminHomePage.Receive> list2 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
				foreach (AdminHomePage.Receive receive in list2)
				{
					text5 = text5 + "," + receive.UserId;
				}
				oa_MailInfo.AllReceiverID = text5;
				bool flag5;
				if (!string.IsNullOrEmpty(text4))
				{
					flag5 = this.bllMailInfo.Update(oa_MailInfo);
				}
				else
				{
					flag5 = this.bllMailInfo.Add(oa_MailInfo);
				}
				if (flag5)
				{
					if (flag3)
					{
						if (!string.IsNullOrEmpty(text4))
						{
							oa_Files.Delete(oa_MailInfo.MailID);
						}
						string text6 = "0|1|2|3|4|5|6|7|8|9";
						text6.Split(new char[]
						{
							'|'
						});
						new Random();
						OA.Model.OA_Files oa_Files2 = new OA.Model.OA_Files();
						foreach (string text7 in array)
						{
							if (!string.IsNullOrWhiteSpace(text7))
							{
								oa_Files2.FilePath = text7;
								oa_Files2.MailID = oa_MailInfo.MailID;
								oa_Files2.FileType = text7.Substring(text7.LastIndexOf('.') + 1);
								FileInfo fileInfo = new FileInfo(this._ac.Server.MapPath(text7));
								oa_Files2.FileSize = new int?((int)fileInfo.Length / 1024);
								oa_Files2.CreateTime = new DateTime?(DateTime.Now);
								oa_Files2.IsDelete = false;
								oa_Files.Add(oa_Files2);
							}
						}
					}
					if (flag && flag4)
					{
						if (!string.IsNullOrEmpty(text4))
						{
							oa_MailReceive.Delete(oa_MailInfo.MailID);
						}
						OA.Model.OA_MailReceive oa_MailReceive2 = new OA.Model.OA_MailReceive();
						string value2 = "[" + text + "]";
						List<AdminHomePage.Receive> list3 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value2);
						foreach (AdminHomePage.Receive receive2 in list3)
						{
							if (receive2 != null)
							{
								oa_MailReceive2.MailID = oa_MailInfo.MailID;
								oa_MailReceive2.ReceiverID = new Guid(receive2.UserId);
								if (receive2.DeptId != null && !string.IsNullOrEmpty(receive2.DeptId.ToString()))
								{
									oa_MailReceive2.DeptID = new int?(int.Parse(receive2.DeptId.ToString()));
								}
								if (receive2.ColumnId != null && !string.IsNullOrEmpty(receive2.ColumnId.ToString()))
								{
									oa_MailReceive2.ColumnID = new int?(int.Parse(receive2.ColumnId.ToString()));
								}
								oa_MailReceive2.ColumnPath = receive2.ColumnPath;
								oa_MailReceive2.IsRead = false;
								oa_MailReceive2.IsDelete = false;
								oa_MailReceive.Add(oa_MailReceive2);
							}
						}
					}
				}
			}
			if (flag)
			{
				s = "{\"success\":1,\"MailId\":\"" + oa_MailInfo.MailID + "\"}";
			}
			else
			{
				if (string.IsNullOrEmpty(text4))
				{
					this.bllMailInfo.Delete(oa_MailInfo.MailID);
				}
				s = "{\"fall\":2,\"MailId\":\"" + oa_MailInfo.MailID + "\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0006A508 File Offset: 0x00068708
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A70 RID: 2672
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A71 RID: 2673
		private OA.BLL.OA_MailInfo bllMailInfo = new OA.BLL.OA_MailInfo();
	}
}
