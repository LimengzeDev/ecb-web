using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Http;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;

namespace OA.WebApi
{
	// Token: 0x02000018 RID: 24
	public class OfficeController : BaseController
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00004A78 File Offset: 0x00002C78
		[ActionName("mydoc")]
		[HttpGet]
		public string GongWenList(string user, int d)
		{
			Guid userId;
			Guid.TryParse(user, out userId);
			this._page = d;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetMyGongWenList(userId);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[ActionName("mydoc")]
		[HttpPost]
		public string GongWenSearch(BaseController.SearchForm search)
		{
			this._strWhere = "GongWenTitle LIKE '%" + search.KeyWord + "%'";
			Guid userId;
			Guid.TryParse(search.UserId, out userId);
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetMyGongWenList(userId);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004B10 File Offset: 0x00002D10
		[ActionName("docinfo")]
		[HttpGet]
		public string GongWenInfo(string user, string d)
		{
			OfficeController.GongWenReceive gongWenReceive = new OfficeController.GongWenReceive();
			if (!string.IsNullOrEmpty(d))
			{
				this.modelgongwen = this.bllgongwen.GetModel(int.Parse(d));
				if (this.modelgongwen != null)
				{
					this.CheckRead(this.modelgongwen, user, new OA.BLL.aspnet_Users().GetCName(new Guid(user)));
					this.modelcheck = this.bllcheck.GetModel(this.modelgongwen.GongWenID, new Guid(user));
					gongWenReceive.GongWenID = this.modelgongwen.GongWenID.ToString();
					gongWenReceive.GongWenTitle = this.modelgongwen.GongWenTitle.ToString();
					gongWenReceive.SendUserId = this.modelgongwen.SendUserID.ToString();
					gongWenReceive.SendUser = new OA.BLL.aspnet_Users().GetCName(this.modelgongwen.SendUserID);
					gongWenReceive.SendTime = this.modelgongwen.SendTime.Value.ToString();
					gongWenReceive.Status = this.bllgongwen.GetGongWenLiuChengDetail(this.modelgongwen.GongWenID.ToString());
					gongWenReceive.GongWenContent = this.modelgongwen.GongWenContent;
					gongWenReceive.IsPass = this.modelcheck.IsPassed;
					gongWenReceive.FileList = this.bllfile.GetModelList("GongWenID=" + this.modelgongwen.GongWenID);
				}
			}
			return JsonConvert.SerializeObject(gongWenReceive);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004C9C File Offset: 0x00002E9C
		[ActionName("docinfo")]
		[HttpPost]
		public string CheckGongWen(OfficeController.CheckGongWenFrom check)
		{
			string result = "none";
			try
			{
				if (!string.IsNullOrEmpty(check.ID))
				{
					this.modelgongwen = this.bllgongwen.GetModel(int.Parse(check.ID));
					if (this.modelgongwen.LiuChengID > 0)
					{
						this._strWhere = string.Concat(new object[]
						{
							"GongWenID=",
							this.modelgongwen.GongWenID,
							" and CheckUser='",
							check.UserId,
							"' and LiuChengID=",
							this.modelgongwen.NowNode
						});
					}
					else if (!string.IsNullOrWhiteSpace(this.modelgongwen.ReceiveUsers))
					{
						this._strWhere = string.Concat(new object[]
						{
							"GongWenID=",
							this.modelgongwen.GongWenID,
							" and CheckUser='",
							check.UserId,
							"'"
						});
					}
					List<OA.Model.OA_GongWen_Check> modelList = this.bllcheck.GetModelList(this._strWhere);
					if (modelList.Count > 0)
					{
						this.modelcheck = modelList[0];
						this.modelcheck.IsPassed = (check.Tongguo == "1");
						this.modelcheck.Remark = check.Remark;
						if (check.Type.Equals("2"))
						{
							this.modelcheck.IsToOther = true;
							this.modelcheck.OtherID = check.CheckUser;
						}
						if (this.bllcheck.Update(this.modelcheck))
						{
							this.bllgongwen.CheckLiuChengStatus(this.modelgongwen.GongWenID.ToString(), this.modelcheck.IsPassed);
						}
						result = "操作成功";
					}
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004EB4 File Offset: 0x000030B4
		[ActionName("gongwencu")]
		[HttpPost]
		public string GongWenCu(OfficeController.GongWenSend gongwen)
		{
			string result = "";
			try
			{
				this.modelgongwen = new OA.Model.OA_GongWen();
				this.modelgongwen.GongWenTitle = gongwen.Title;
				this.modelgongwen.GongWenContent = gongwen.Content;
				this.modelgongwen.IsGlobal = false;
				this.modelgongwen.LiuChengID = new int?(0);
				this.modelgongwen.ReceiveUsers = gongwen.ReceiverId;
				this.modelgongwen.Views = new int?(0);
				this.modelgongwen.SendTime = new DateTime?(DateTime.Now);
				this.modelgongwen.SendUserID = new Guid(gongwen.UserId);
				this.modelgongwen.UpdateTime = new DateTime?(DateTime.Now);
				this.modelgongwen.CanForward = (gongwen.IsZhuanfa == "1");
				this.modelgongwen.GongWenStatus = new int?(0);
				this.modelgongwen.AreaId = new int?(base.GetColumnID(gongwen.UserId));
				this.modelgongwen.AreaPath = base.GetColumnPath(gongwen.UserId);
				int gongWenID = this.bllgongwen.Add(this.modelgongwen);
				string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(gongwen.UserId));
				if (!this.bllgongwen.GetCheckKey())
				{
					this.modelgongwen = this.bllgongwen.GetModel(gongWenID);
					if (this.modelgongwen != null)
					{
						this.modelgongwen.GongWenStatus = new int?(1);
						if (this.modelgongwen.IsGlobal)
						{
							OA.BLL.OA_Messages.SendMessage(gongwen.UserId, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						else if (this.modelgongwen.ReceiveUsers != "")
						{
							OA.BLL.OA_Messages.SendMessage(gongwen.UserId, this.modelgongwen.ReceiveUsers, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						else if (this.modelgongwen.LiuChengID > 0 && this.modelgongwen.NowNode == 0)
						{
							string toUserList = "";
							this.modelgongwen.NowNode = new int?(this.bllliucheng.FindNowNode(this.modelgongwen.LiuChengID.Value, out toUserList));
							OA.BLL.OA_Messages.SendMessage(base.UserId, toUserList, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						this.bllgongwen.Update(this.modelgongwen);
					}
				}
				result = "success";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000051BC File Offset: 0x000033BC
		[ActionName("workcheck")]
		[HttpPost]
		public string GetWorkCheck(OfficeController.WorkCheck workcheck)
		{
			OA.BLL.OA_TimeSheets oa_TimeSheets = new OA.BLL.OA_TimeSheets();
			StringBuilder stringBuilder = new StringBuilder();
			string star = workcheck.star;
			string end = workcheck.end;
			if (!string.IsNullOrEmpty(star) || !string.IsNullOrEmpty(end))
			{
				stringBuilder.Append("[");
				DataSet list = oa_TimeSheets.GetList(0, string.Concat(new string[]
				{
					"KaoQingTime BETWEEN '",
					star,
					"' AND '",
					end,
					"' AND UserID='",
					workcheck.UserId,
					"'"
				}), "KaoQingTime asc");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string arg = "";
					DateTime dateTime = DateTime.Parse(dataRow["KaoQingTime"].ToString());
					string a;
					if ((a = dataRow["Type"].ToString()) == null)
					{
						goto IL_154;
					}
					string arg2;
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							goto IL_154;
						}
						arg2 = (dateTime.ToString("HH:mm") ?? "");
						arg = "#ff3300";
					}
					else
					{
						arg2 = (dateTime.ToString("HH:mm") ?? "");
						arg = "#3a87ad";
					}
					IL_15B:
					stringBuilder.Append("{");
					stringBuilder.AppendFormat("title:\"{0}\",start:\"{1}\",color:\"{2}\"", arg2, dateTime.ToShortDateString(), arg);
					stringBuilder.Append("},");
					continue;
					IL_154:
					arg2 = "";
					goto IL_15B;
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder = stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000053B4 File Offset: 0x000035B4
		[HttpPost]
		[ActionName("worklevel")]
		public string DoWorkLevle(OfficeController.WorkLevelModel worklevel)
		{
			OA.BLL.OA_WorkLeave oa_WorkLeave = new OA.BLL.OA_WorkLeave();
			OA.Model.OA_WorkLeave oa_WorkLeave2 = new OA.Model.OA_WorkLeave();
			string result = "";
			try
			{
				oa_WorkLeave2 = new OA.Model.OA_WorkLeave();
				oa_WorkLeave2.CreateTime = new DateTime?(DateTime.Now);
				oa_WorkLeave2.UserID = new Guid(worklevel.UserId);
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(worklevel.UserId));
				if (modelByUserId != null)
				{
					oa_WorkLeave2.DeptID = new int?(modelByUserId[0].ID);
				}
				oa_WorkLeave2.LeaveName = worklevel.Name;
				oa_WorkLeave2.LeaveType = new int?(int.Parse(worklevel.Type));
				oa_WorkLeave2.LeaveReason = worklevel.ReMark;
				oa_WorkLeave2.BeginTime = new DateTime?(DateTime.Parse(worklevel.BeginTime));
				oa_WorkLeave2.EndTime = new DateTime?(DateTime.Parse(worklevel.EndTime));
				oa_WorkLeave2.CheckUser = new Guid(worklevel.CheckUser);
				oa_WorkLeave2.AreaId = new int?(base.GetColumnID(worklevel.UserId));
				oa_WorkLeave2.AreaPath = base.GetColumnPath(worklevel.UserId);
				oa_WorkLeave.Add(oa_WorkLeave2);
				result = "success";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000054FC File Offset: 0x000036FC
		[NonAction]
		private void CheckRead(OA.Model.OA_GongWen modelgongwen, string uID, string userName)
		{
			string strWhere = "";
			bool flag = false;
			this.modelcheck = new OA.Model.OA_GongWen_Check();
			this.modelcheck.GongWenID = new int?(modelgongwen.GongWenID);
			this.modelcheck.CheckUser = new Guid(uID);
			this.modelcheck.CheckName = userName;
			this.modelcheck.CheckTime = new DateTime?(DateTime.Now);
			this.modelcheck.IsPassed = false;
			this.modelcheck.IsToOther = false;
			if (modelgongwen.IsGlobal)
			{
				flag = true;
				this.modelcheck.LiuChengID = new int?(0);
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					uID,
					"'"
				});
			}
			else if (modelgongwen.LiuChengID > 0)
			{
				flag = this.bllliucheng.CheckLiuChengUsers(modelgongwen.LiuChengID.Value, uID);
				this.modelcheck.LiuChengID = modelgongwen.NowNode;
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					uID,
					"' and LiuChengID=",
					modelgongwen.NowNode
				});
			}
			else if (!string.IsNullOrWhiteSpace(modelgongwen.ReceiveUsers))
			{
				flag = this.bllgongwen.CheckReviceUser(modelgongwen.GongWenID, uID);
				this.modelcheck.LiuChengID = new int?(0);
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					uID,
					"'"
				});
			}
			if (flag && this.bllcheck.GetRecordCount(strWhere) == 0)
			{
				this.bllcheck.Add(this.modelcheck);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005704 File Offset: 0x00003904
		[NonAction]
		private string GetMyGongWenList(Guid userId)
		{
			OfficeController.GongWenReceiveList gongWenReceiveList = new OfficeController.GongWenReceiveList();
			object strWhere = this._strWhere;
			this._strWhere = string.Concat(new object[]
			{
				strWhere,
				"and GongWenStatus<>2 and ((LiuChengID > 0 and NowNode in (SELECT LiuChengID FROM OA_LiuCheng WHERE CheckUsers LIKE '%",
				userId,
				"%')) or (ReceiveUsers LIKE '%",
				userId,
				"%') or (GongWenID in (SELECT GongWenID FROM OA_GongWen_Check WHERE OtherID='",
				userId,
				"')) or (GongWenStatus=3 and GongWenID in (SELECT GongWenID FROM OA_GongWen_Check WHERE CheckUser='",
				userId,
				"'))) "
			});
			this._orderCondition = "GongWenID desc";
			this._field = "[GongWenID],[GongWenTitle],[SendUserID],[SendTime],[GongWenStatus]";
			IList<OfficeController.GongWenReceive> list = new List<OfficeController.GongWenReceive>();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen", this._pageSize, this._page, this._field, this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					list.Add(new OfficeController.GongWenReceive
					{
						GongWenID = dataRow["GongWenID"].ToString(),
						GongWenTitle = StringPlus.LeftWith(dataRow["GongWenTitle"].ToString(), 15),
						SendUser = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SendUserID"].ToString())),
						SendTime = dataRow["SendTime"].ToString(),
						Status = this.bllgongwen.GetStatusOfMine(dataRow["GongWenID"].ToString(), userId.ToString())
					});
				}
				catch (Exception)
				{
				}
			}
			gongWenReceiveList.GongWenReceive = list;
			gongWenReceiveList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen", this._strWhere);
			gongWenReceiveList.totalPages = (gongWenReceiveList.totalCount + this._pageSize - 1) / this._pageSize;
			if (gongWenReceiveList.totalPages == 0)
			{
				gongWenReceiveList.totalCount = 0;
				gongWenReceiveList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(gongWenReceiveList);
		}

		// Token: 0x0400007A RID: 122
		private OA.BLL.OA_GongWen bllgongwen = new OA.BLL.OA_GongWen();

		// Token: 0x0400007B RID: 123
		private OA.Model.OA_GongWen modelgongwen = new OA.Model.OA_GongWen();

		// Token: 0x0400007C RID: 124
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x0400007D RID: 125
		private OA.Model.OA_GongWen_Check modelcheck = new OA.Model.OA_GongWen_Check();

		// Token: 0x0400007E RID: 126
		private OA.BLL.OA_GongWen_Files bllfile = new OA.BLL.OA_GongWen_Files();

		// Token: 0x0400007F RID: 127
		private OA.Model.OA_GongWen_Files modelfile = new OA.Model.OA_GongWen_Files();

		// Token: 0x04000080 RID: 128
		private OA.BLL.OA_LiuCheng bllliucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x04000081 RID: 129
		private string _strWhere = "1=1";

		// Token: 0x04000082 RID: 130
		private string _orderCondition = "";

		// Token: 0x04000083 RID: 131
		private string _field = "";

		// Token: 0x04000084 RID: 132
		private int _page = 1;

		// Token: 0x04000085 RID: 133
		private int _pageSize = 5;

		// Token: 0x02000019 RID: 25
		public class GongWenSend
		{
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x000059D3 File Offset: 0x00003BD3
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x000059DB File Offset: 0x00003BDB
			public string ReceiverId { get; set; }

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060000E7 RID: 231 RVA: 0x000059E4 File Offset: 0x00003BE4
			// (set) Token: 0x060000E8 RID: 232 RVA: 0x000059EC File Offset: 0x00003BEC
			public string Title { get; set; }

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060000E9 RID: 233 RVA: 0x000059F5 File Offset: 0x00003BF5
			// (set) Token: 0x060000EA RID: 234 RVA: 0x000059FD File Offset: 0x00003BFD
			public string Content { get; set; }

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060000EB RID: 235 RVA: 0x00005A06 File Offset: 0x00003C06
			// (set) Token: 0x060000EC RID: 236 RVA: 0x00005A0E File Offset: 0x00003C0E
			public string IsZhuanfa { get; set; }

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x060000ED RID: 237 RVA: 0x00005A17 File Offset: 0x00003C17
			// (set) Token: 0x060000EE RID: 238 RVA: 0x00005A1F File Offset: 0x00003C1F
			public string UserId { get; set; }
		}

		// Token: 0x0200001A RID: 26
		public class GongWenReceiveList
		{
			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060000F0 RID: 240 RVA: 0x00005A30 File Offset: 0x00003C30
			// (set) Token: 0x060000F1 RID: 241 RVA: 0x00005A38 File Offset: 0x00003C38
			public IList<OfficeController.GongWenReceive> GongWenReceive { get; set; }

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060000F2 RID: 242 RVA: 0x00005A41 File Offset: 0x00003C41
			// (set) Token: 0x060000F3 RID: 243 RVA: 0x00005A49 File Offset: 0x00003C49
			public int totalPages { get; set; }

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060000F4 RID: 244 RVA: 0x00005A52 File Offset: 0x00003C52
			// (set) Token: 0x060000F5 RID: 245 RVA: 0x00005A5A File Offset: 0x00003C5A
			public int totalCount { get; set; }
		}

		// Token: 0x0200001B RID: 27
		public class GongWenReceive
		{
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005A6B File Offset: 0x00003C6B
			// (set) Token: 0x060000F8 RID: 248 RVA: 0x00005A73 File Offset: 0x00003C73
			public string GongWenID { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060000F9 RID: 249 RVA: 0x00005A7C File Offset: 0x00003C7C
			// (set) Token: 0x060000FA RID: 250 RVA: 0x00005A84 File Offset: 0x00003C84
			public string GongWenTitle { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060000FB RID: 251 RVA: 0x00005A8D File Offset: 0x00003C8D
			// (set) Token: 0x060000FC RID: 252 RVA: 0x00005A95 File Offset: 0x00003C95
			public string SendUserId { get; set; }

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x060000FD RID: 253 RVA: 0x00005A9E File Offset: 0x00003C9E
			// (set) Token: 0x060000FE RID: 254 RVA: 0x00005AA6 File Offset: 0x00003CA6
			public string SendUser { get; set; }

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060000FF RID: 255 RVA: 0x00005AAF File Offset: 0x00003CAF
			// (set) Token: 0x06000100 RID: 256 RVA: 0x00005AB7 File Offset: 0x00003CB7
			public string SendTime { get; set; }

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000101 RID: 257 RVA: 0x00005AC0 File Offset: 0x00003CC0
			// (set) Token: 0x06000102 RID: 258 RVA: 0x00005AC8 File Offset: 0x00003CC8
			public string Status { get; set; }

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000103 RID: 259 RVA: 0x00005AD1 File Offset: 0x00003CD1
			// (set) Token: 0x06000104 RID: 260 RVA: 0x00005AD9 File Offset: 0x00003CD9
			public string GongWenContent { get; set; }

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000105 RID: 261 RVA: 0x00005AE2 File Offset: 0x00003CE2
			// (set) Token: 0x06000106 RID: 262 RVA: 0x00005AEA File Offset: 0x00003CEA
			public bool IsPass { get; set; }

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000107 RID: 263 RVA: 0x00005AF3 File Offset: 0x00003CF3
			// (set) Token: 0x06000108 RID: 264 RVA: 0x00005AFB File Offset: 0x00003CFB
			public IList<OA.Model.OA_GongWen_Files> FileList { get; set; }
		}

		// Token: 0x0200001C RID: 28
		public class CheckGongWenFrom
		{
			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600010A RID: 266 RVA: 0x00005B0C File Offset: 0x00003D0C
			// (set) Token: 0x0600010B RID: 267 RVA: 0x00005B14 File Offset: 0x00003D14
			public string ID { get; set; }

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600010C RID: 268 RVA: 0x00005B1D File Offset: 0x00003D1D
			// (set) Token: 0x0600010D RID: 269 RVA: 0x00005B25 File Offset: 0x00003D25
			public string Tongguo { get; set; }

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600010E RID: 270 RVA: 0x00005B2E File Offset: 0x00003D2E
			// (set) Token: 0x0600010F RID: 271 RVA: 0x00005B36 File Offset: 0x00003D36
			public string Remark { get; set; }

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000110 RID: 272 RVA: 0x00005B3F File Offset: 0x00003D3F
			// (set) Token: 0x06000111 RID: 273 RVA: 0x00005B47 File Offset: 0x00003D47
			public string Type { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000112 RID: 274 RVA: 0x00005B50 File Offset: 0x00003D50
			// (set) Token: 0x06000113 RID: 275 RVA: 0x00005B58 File Offset: 0x00003D58
			public string CheckUser { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000114 RID: 276 RVA: 0x00005B61 File Offset: 0x00003D61
			// (set) Token: 0x06000115 RID: 277 RVA: 0x00005B69 File Offset: 0x00003D69
			public string UserId { get; set; }
		}

		// Token: 0x0200001D RID: 29
		public class WorkCheck
		{
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000117 RID: 279 RVA: 0x00005B7A File Offset: 0x00003D7A
			// (set) Token: 0x06000118 RID: 280 RVA: 0x00005B82 File Offset: 0x00003D82
			public string star { get; set; }

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000119 RID: 281 RVA: 0x00005B8B File Offset: 0x00003D8B
			// (set) Token: 0x0600011A RID: 282 RVA: 0x00005B93 File Offset: 0x00003D93
			public string end { get; set; }

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600011B RID: 283 RVA: 0x00005B9C File Offset: 0x00003D9C
			// (set) Token: 0x0600011C RID: 284 RVA: 0x00005BA4 File Offset: 0x00003DA4
			public string UserId { get; set; }
		}

		// Token: 0x0200001E RID: 30
		public class WorkLevelModel
		{
			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600011E RID: 286 RVA: 0x00005BB5 File Offset: 0x00003DB5
			// (set) Token: 0x0600011F RID: 287 RVA: 0x00005BBD File Offset: 0x00003DBD
			public string Name { get; set; }

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000120 RID: 288 RVA: 0x00005BC6 File Offset: 0x00003DC6
			// (set) Token: 0x06000121 RID: 289 RVA: 0x00005BCE File Offset: 0x00003DCE
			public string CheckUser { get; set; }

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000122 RID: 290 RVA: 0x00005BD7 File Offset: 0x00003DD7
			// (set) Token: 0x06000123 RID: 291 RVA: 0x00005BDF File Offset: 0x00003DDF
			public string Type { get; set; }

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000124 RID: 292 RVA: 0x00005BE8 File Offset: 0x00003DE8
			// (set) Token: 0x06000125 RID: 293 RVA: 0x00005BF0 File Offset: 0x00003DF0
			public string BeginTime { get; set; }

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000126 RID: 294 RVA: 0x00005BF9 File Offset: 0x00003DF9
			// (set) Token: 0x06000127 RID: 295 RVA: 0x00005C01 File Offset: 0x00003E01
			public string EndTime { get; set; }

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000128 RID: 296 RVA: 0x00005C0A File Offset: 0x00003E0A
			// (set) Token: 0x06000129 RID: 297 RVA: 0x00005C12 File Offset: 0x00003E12
			public string ReMark { get; set; }

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600012A RID: 298 RVA: 0x00005C1B File Offset: 0x00003E1B
			// (set) Token: 0x0600012B RID: 299 RVA: 0x00005C23 File Offset: 0x00003E23
			public string UserId { get; set; }
		}
	}
}
