using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000E1 RID: 225
	public class getUserChose : IHttpHandler
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x00066DDC File Offset: 0x00064FDC
		public void ProcessRequest(HttpContext context)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._Connection[0] = connectionString;
			context.Response.ContentType = "application/plain";
			string text = string.Empty;
			if (context.Request.Form["tp"] != null)
			{
				text = context.Request.Form["tp"];
			}
			string key;
			switch (key = text)
			{
			case "getAreaName":
				this.GetAreaName(context);
				return;
			case "getDeptNodes":
				this.GetDeptNodes(context);
				return;
			case "getDeptUser":
				this.GetDeptUser(context);
				return;
			case "node":
				this.GetNodeList(context);
				return;
			case "binddept":
				this.GetDeptList(context);
				return;
			case "GetLiTitle":
				this.GetLiTitle(context);
				return;
			case "GetUser":
				this.GetUser(context);
				break;

				return;
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00066F28 File Offset: 0x00065128
		private void GetAreaName(HttpContext context)
		{
			string s = string.Empty;
			string text = context.Request.Form["cid"];
			if (!string.IsNullOrEmpty(text))
			{
				DataSet list = this.bllArea.GetList("ColumnID=" + text);
				if (list != null && list.Tables.Count > 0)
				{
					List<object> list2 = this.GetList(list.Tables[0], "ColumnID", "AreaName", "", "false");
					s = JsonConvert.SerializeObject(list2);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00066FBC File Offset: 0x000651BC
		private void GetDeptNodes(HttpContext context)
		{
			string text = context.Request.Form["id"];
			string a = context.Request.Form["curType"];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			try
			{
				List<object> value = new List<object>();
				if (a == "false")
				{
					string strWhere = "ColumnId=" + text + " and ParentId=0";
					DataSet list = this.bllDept.GetList(strWhere);
					if (list != null && list.Tables.Count > 0)
					{
						value = this.GetList(list.Tables[0], "ID", "DeptName", "", "true");
					}
					string s = JsonConvert.SerializeObject(value);
					context.Response.Write(s);
				}
				else
				{
					string strWhere2 = "ParentId=" + text;
					DataSet list2 = this.bllDept.GetList(strWhere2);
					if (list2 != null && list2.Tables.Count > 0)
					{
						value = this.GetList(list2.Tables[0], "ID", "DeptName", text, "true");
					}
					context.Response.Write(JsonConvert.SerializeObject(value));
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00067104 File Offset: 0x00065304
		private void GetLiTitle(HttpContext context)
		{
			string text = context.Request.Form["id"];
			try
			{
				string text2 = string.Empty;
				OA.Model.JC_Department jc_Department = new OA.Model.JC_Department();
				if (!string.IsNullOrEmpty(text))
				{
					jc_Department = this.bllDept.GetModel(int.Parse(text));
					this.modelarea = this.bllArea.GetModel((jc_Department != null) ? jc_Department.ColumnId.Value : 0);
					text2 = ((this.modelarea != null) ? this.modelarea.AreaName : string.Empty);
					text2 = text2 + "," + ((jc_Department != null) ? jc_Department.DeptName : string.Empty);
				}
				context.Response.Write(text2);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000671CC File Offset: 0x000653CC
		private void GetUser(HttpContext context)
		{
			string text = context.Request.Form["id"];
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
				if (!string.IsNullOrEmpty(text))
				{
					userInfos = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(text));
					if (userInfos != null)
					{
						DataSet list = new OA.BLL.JC_TeacherDept().GetList("TeacherNo='" + userInfos.UserNo + "'");
						string text2 = string.Empty;
						if (!string.IsNullOrEmpty(userInfos.MobilePhone))
						{
							text2 = DESEncrypt.Decrypt(userInfos.MobilePhone);
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"{\"Name\":\"",
							userInfos.TName,
							"\",\"UserNo\":\"",
							userInfos.UserNo,
							"\",\"DeptId\":\"",
							(list.Tables[0].Rows.Count > 0) ? list.Tables[0].Rows[0]["DeptId"] : string.Empty,
							"\",\"ColumnPath\":\"",
							userInfos.ColumnPath,
							"\",\"ColumnId\":\"",
							userInfos.ColumnId,
							"\",\"Phone\":\"",
							text2,
							"\"}"
						}));
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(stringBuilder.ToString()));
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00067368 File Offset: 0x00065568
		private void GetDeptUser(HttpContext context)
		{
			string text = context.Request.Form["id"];
			string a = context.Request.Form["curType"];
			string text2 = YunEdu.Common.DataSecurity.FilteSQLStr(context.Request.Form["search"]);
			string s = string.Empty;
			DataSet dataSet = null;
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (a == "true")
			{
				text3 = "a.deptId=" + text;
				OA.Model.JC_Department model = this.bllDept.GetModel(int.Parse(text));
				if (model != null)
				{
					text4 = model.ColumnId.ToString();
				}
			}
			else
			{
				text3 = "b.ColumnId=" + text;
				text4 = text;
			}
			OA.Model.BM_Areas bm_Areas = null;
			if (!string.IsNullOrEmpty(text4))
			{
				bm_Areas = this.bllArea.GetModel(int.Parse(text4));
			}
			if (bm_Areas != null)
			{
				if (bm_Areas.ColumnDepth < 4)
				{
					text3 += " and b.IsOrg=1";
				}
				else
				{
					text3 += " and b.IsOrg=0";
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text3 = text3 + " and b.TName LIKE '" + text2 + "%'";
				}
				dataSet = OA.Common.GetRecordByPageOrder.GetListByVW("JC_TeacherDept a inner JOIN UserInfos b ON a.TeacherNo=b.UserNo", 0, "b.UserId as id,0 as pId,b.TName as name,'false' as isParent,a.deptid,b.ColumnId,b.ColumnPath,b.userNo,b.MobilePhone as Phone", text3, "", this._Connection);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
						{
							dataRow["Phone"] = DESEncrypt.Decrypt(dataRow["Phone"].ToString());
						}
					}
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				s = JsonConvert.SerializeObject(dataSet.Tables[0]);
			}
			else
			{
				s = "[]";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000675F8 File Offset: 0x000657F8
		private void GetNodeList(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder("[");
			if (string.IsNullOrEmpty(context.Request.Form["id"]))
			{
				this.modelarea = this.bllArea.GetModel(1);
				if (this.modelarea != null)
				{
					stringBuilder.Append("{ ");
					stringBuilder.AppendFormat("id: {0}, pId: {1}, name: \"{2}\", isParent:true, nocheck: true,open:true", this.modelarea.ColumnID, this.modelarea.ParentID, this.modelarea.AreaName);
					stringBuilder.Append("},");
				}
			}
			else
			{
				string s = context.Request.Form["id"];
				this.modelarea = this.bllArea.GetModel(int.Parse(s));
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				OA.Model.BM_Areas modelByUserName = this.bllArea.GetModelByUserName(userName);
				string text = "";
				if (modelByUserName.ColumnPath.Length > this.modelarea.ColumnPath.Length)
				{
					for (int i = 0; i < modelByUserName.ColumnPath.Split(new char[]
					{
						'|'
					}).Length; i++)
					{
						if (this.modelarea.ColumnDepth >= i)
						{
							text = text + modelByUserName.ColumnPath.Split(new char[]
							{
								'|'
							})[i] + "|";
						}
					}
					if (text != "")
					{
						text = text.Remove(text.Length - 1, 1);
					}
				}
				else
				{
					text = this.modelarea.ColumnPath;
				}
				DataSet list = this.bllArea.GetList(0, string.Concat(new object[]
				{
					"ColumnPath like '",
					text,
					"%' and ColumnID<>",
					this.modelarea.ColumnID,
					" and ColumnDepth=",
					this.modelarea.ColumnDepth + 1
				}), "ColumnOrder asc");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{ ");
					stringBuilder.AppendFormat("id: {0}, pId: {1}, name: \"{2}\", {3} nocheck: true", new object[]
					{
						dataRow["ColumnID"].ToString(),
						dataRow["ParentID"].ToString().Equals("0") ? modelByUserName.ColumnID.ToString() : dataRow["ParentID"].ToString(),
						dataRow["AreaName"].ToString(),
						this.HasChild(dataRow["ColumnID"].ToString()) ? "isParent:true," : ""
					});
					stringBuilder.Append("},");
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			context.Response.Write(stringBuilder.ToString());
			context.Response.End();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000679BC File Offset: 0x00065BBC
		public bool HasChild(string columnId)
		{
			return this.bllArea.GetList("ParentID=" + columnId).Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00067BC4 File Offset: 0x00065DC4
		private void GetDeptList(HttpContext context)
		{
			new StringBuilder("");
			string text = context.Request.Form["cid"];
			List<object> list = new List<object>();
			string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			OA.Model.BM_Areas modelByUserName = this.bllArea.GetModelByUserName(userName);
			if (!string.IsNullOrEmpty(context.Request.Form["t"]) && context.Request.Form["t"].Equals("self"))
			{
				text = modelByUserName.ColumnID.ToString();
			}
			if (!string.IsNullOrEmpty(text))
			{
				DataSet list2 = this.bllDept.GetList(0, "ColumnID=" + text, "OrderId asc");
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					var item = new
					{
						id = dataRow["ID"].ToString(),
						pId = dataRow["ParentID"].ToString(),
						name = dataRow["DeptName"].ToString(),
						nocheck = true
					};
					list.Add(item);
				}
			}
			string s = JsonConvert.SerializeObject(list);
			context.Response.Write(s);
			context.Response.End();
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00067D58 File Offset: 0x00065F58
		private bool HasChild(string currentId, string curType)
		{
			int num = 0;
			if (curType == "false")
			{
				string text = "ParentID=" + currentId;
				num = this.bllArea.GetListCount(text);
				if (num == 0)
				{
					text = "ColumnId=" + currentId;
					num = this.bllDept.GetRecordCount(text);
				}
			}
			else if (curType == "true")
			{
				string strWhere = "ParentId=" + currentId;
				num = this.bllDept.GetRecordCount(strWhere);
			}
			return num > 0;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00068010 File Offset: 0x00066210
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string isDept)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string empty = string.Empty;
					bool isParent = this.HasChild(dataRow[colId].ToString(), isDept);
					var item = new
					{
						id = dataRow[colId],
						pId = parentId,
						name = dataRow[colName],
						isParent = isParent,
						curType = isDept
					};
					list.Add(item);
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000680CC File Offset: 0x000662CC
		private DataTable GetDistinctTable(DataTable dt, string colName)
		{
			DataView defaultView = dt.DefaultView;
			DataTable dataTable = defaultView.ToTable(true, new string[]
			{
				colName
			});
			DataTable dataTable2 = new DataTable();
			dataTable2 = defaultView.ToTable();
			dataTable2.Clear();
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				DataRow dataRow = dt.Select(colName + "='" + dataTable.Rows[i][0].ToString() + "'")[0];
				dataTable2.Rows.Add(dataRow.ItemArray);
			}
			return dataTable2;
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00068165 File Offset: 0x00066365
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A59 RID: 2649
		private OA.BLL.BM_Areas bllArea = new OA.BLL.BM_Areas();

		// Token: 0x04000A5A RID: 2650
		private OA.Model.BM_Areas modelarea = new OA.Model.BM_Areas();

		// Token: 0x04000A5B RID: 2651
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000A5C RID: 2652
		private OA.BLL.aspnet_Users bllUsers = new OA.BLL.aspnet_Users();

		// Token: 0x04000A5D RID: 2653
		private string[] _Connection = new string[1];
	}
}
