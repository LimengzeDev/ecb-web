using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000008 RID: 8
	public class gongwen_batchrun : IHttpHandler
	{
		// Token: 0x06000029 RID: 41 RVA: 0x0000796C File Offset: 0x00005B6C
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getmodel")
				{
					this.GetGongwenModel(context);
					return;
				}
				if (a == "getlist")
				{
					this.GetList(context);
					return;
				}
				if (!(a == "banli"))
				{
					return;
				}
				this.GongwenBanLi(context);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000079D4 File Offset: 0x00005BD4
		private void GetGongwenModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					dictionary["code"] = "0";
					dictionary["id"] = model.Id.ToString();
					dictionary["title"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveTitle);
					dictionary["no"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveNo);
					dictionary["recive_unit"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit);
					dictionary["content"] = model.GongWenConent;
					if (!this.bll_view_record.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' AND Viewer='",
						this._ac.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.pibanren),
						"' AND IsRead=1"
					})))
					{
						dictionary["IsRead"] = "0";
					}
					else
					{
						dictionary["IsRead"] = "1";
					}
					OA.BLL.OA_GongWen_Files_New oa_GongWen_Files_New = new OA.BLL.OA_GongWen_Files_New();
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = oa_GongWen_Files_New.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and TypeCode='",
						1.ToString(),
						"'"
					}), "CreateTime");
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New2 = oa_GongWen_Files_New.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Files_New2.FileName,
								Path = oa_GongWen_Files_New2.FilePath,
								Format = oa_GongWen_Files_New2.FilePath.Substring(oa_GongWen_Files_New2.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list;
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00007CC4 File Offset: 0x00005EC4
		protected void GongwenBanLi(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtPiBan"].Trim());
				string mark2 = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtBanLi"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.pibanren, 1, new Guid(this._ac.UserId), "1");
						if (model2 != null)
						{
							if (model2.IsRead == 0)
							{
								int levelIssued = model2.LevelIssued;
								int levelInside = model2.LevelInside;
								model2.Mark = mark;
								model2.CheckResult = new int?(1);
								model2.IsRead = 1;
								model2.UpdateTime = new DateTime?(DateTime.Now);
								if (model.IssuedCode != Convert.ToInt32(CommonEnum.Issued.YiBanLi).ToString())
								{
									model.IssuedCode = Convert.ToInt32(CommonEnum.Issued.YiBanLi).ToString();
									model.LevelIssued++;
								}
								Guid id = Guid.NewGuid();
								List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
								list.Add(new OA.Model.OA_GongWen_View_Record
								{
									Id = id,
									Viewer = new Guid(this._ac.UserId),
									ViewerType = Convert.ToInt32(CommonEnum.ViewerType.banliren).ToString(),
									Mark = mark2,
									CheckResult = new int?(1),
									UpdateTime = new DateTime?(DateTime.Now),
									CreatTime = DateTime.Now,
									Creator = model2.Creator,
									IsOver = new int?(1),
									IsRead = 1,
									LevelIssued = levelIssued,
									LevelInside = levelInside,
									ColumnId = this._ac.modelAreaUser.ColumnID,
									ColumnPath = this._ac.modelAreaUser.ColumnPath
								});
								List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
								bool flag = this.bll_gongwen.UpdateIssuedGongWen(model, model2, list, files);
								if (flag)
								{
									OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
									oa_GongWen_Operations.Id = Guid.NewGuid();
									oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
									oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
									oa_GongWen_Operations.GongWenId = guid;
									oa_GongWen_Operations.KeyId = model2.Id.ToString();
									oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.cleared).ToString();
									oa_GongWen_Operations.Issued = true;
									oa_GongWen_Operations.CreateTime = DateTime.Now;
									oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
									new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
									oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
									oa_GongWen_Operations.Id = Guid.NewGuid();
									oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
									oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
									oa_GongWen_Operations.GongWenId = guid;
									oa_GongWen_Operations.KeyId = id.ToString();
									oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.banliqingkuang).ToString();
									oa_GongWen_Operations.Issued = true;
									oa_GongWen_Operations.CreateTime = DateTime.Now;
									oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
									new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								}
							}
							dictionary["code"] = "0";
							dictionary["msg"] = "批办完成！";
						}
						else
						{
							dictionary["code"] = "2";
							dictionary["msg"] = "获取信息失败！";
						}
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "获取信息失败！";
					}
					goto IL_474;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "批办失败！";
					goto IL_474;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_474:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00008174 File Offset: 0x00006374
		private void GetList(HttpContext context)
		{
			int num = 0;
			int num2 = 1;
			int.TryParse(context.Request.QueryString["pageSize"], out num);
			int.TryParse(context.Request.QueryString["pageIndex"], out num2);
			if (num == 0)
			{
				num = 5;
			}
			if (num2 == 0)
			{
				num2 = 1;
			}
			string text = "OA_GongWen_New a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere(context);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = YunEdu.Common.GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.AddRange(new DataColumn[]
				{
					new DataColumn("NiBan"),
					new DataColumn("LingDao"),
					new DataColumn("PiBan"),
					new DataColumn("IssuedCodeName"),
					new DataColumn("CanEdit")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid guid = new Guid(dataRow["Id"].ToString());
					string value = (dataRow["IssuedCode"] != null) ? dataRow["IssuedCode"].ToString() : "";
					dataRow["IssuedCodeName"] = CommonEnum.GetIssuedDescription(value);
					dataRow["CanEdit"] = "0";
					if (!this.bll_view_record.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						guid,
						"' AND Viewer='",
						this._ac.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.pibanren),
						"' AND IsRead=1"
					})))
					{
						dataRow["CanEdit"] = "1";
					}
					dataRow["NiBan"] = this.bll_view_record.GetNameStringLast(guid, CommonEnum.ViewerType.nibanren, "LevelIssued");
					dataRow["LingDao"] = this.bll_view_record.GetNameStringLast(guid, CommonEnum.ViewerType.lingdao, "LevelIssued");
					dataRow["PiBan"] = this.bll_view_record.GetNameStringLast(guid, CommonEnum.ViewerType.pibanren, "LevelIssued");
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00008498 File Offset: 0x00006698
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.pibanren).ToString(),
				"' and Viewer='",
				this._ac.UserId,
				"')"
			}));
			if (text != "-1")
			{
				stringBuilder.Append(" and IssuedCode='" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "'");
			}
			if (!string.IsNullOrEmpty(text2.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.ReciveTitle like '%{0}%' or a.ReciveNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(text2.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00008574 File Offset: 0x00006774
		private List<OA.Model.OA_GongWen_Files_New> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			DataSet list2 = this.bll_gongwen_file.GetList(string.Concat(new object[]
			{
				"GongWenId='",
				id,
				"' and TypeCode='",
				2.ToString(),
				"'"
			}));
			if (list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Files_New item = this.bll_gongwen_file.DataRowToModel(row);
					list.Add(item);
				}
			}
			string text = context.Request.Form["hidImgList"];
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string text2 in text.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					string text3 = text2.Substring(text2.LastIndexOf('/') + 1);
					string fileName = text3.Substring(0, text3.LastIndexOf('.'));
					list.Add(new OA.Model.OA_GongWen_Files_New
					{
						FileName = fileName,
						FilePath = text2,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						TypeCode = 2.ToString(),
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00008764 File Offset: 0x00006964
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000034 RID: 52
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000035 RID: 53
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000036 RID: 54
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000037 RID: 55
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
