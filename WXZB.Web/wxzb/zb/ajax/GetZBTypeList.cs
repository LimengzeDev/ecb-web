using System;
using System.Data;
using System.Text;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000057 RID: 87
	public class GetZBTypeList : AdminCommonJC
	{
		// Token: 0x06000208 RID: 520 RVA: 0x000277AC File Offset: 0x000259AC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["tp"] != null)
				{
					this._type = base.Request.QueryString["tp"];
				}
				string type = this._type;
				if (type != null)
				{
					if (!(type == "typelist"))
					{
						if (!(type == "move"))
						{
							if (type == "deltype")
							{
								this.DeleteType();
							}
						}
						else
						{
							this.MoveType();
						}
					}
					else
					{
						this.GetTypelist();
					}
				}
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00027854 File Offset: 0x00025A54
		private void DeleteType()
		{
			string text = base.Request.Params["cid"];
			try
			{
				if (this.blldevice.GetRecordCount("ModelId=" + text) > 0)
				{
					base.Response.Write("该栏目下存在资源，无法删除。");
				}
				else if (this.blltype.GetRecordCount("ParentID=" + text) > 0)
				{
					base.Response.Write("该栏目下存在子栏目，无法删除。");
				}
				else
				{
					this.blltype.Delete(int.Parse(text));
					base.Response.Write("1");
				}
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			finally
			{
				base.Response.End();
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00027954 File Offset: 0x00025B54
		private void MoveType()
		{
			try
			{
				int columnId = Convert.ToInt32(base.Request.Params["cid"]);
				int newColumnId = Convert.ToInt32(base.Request.Params["ncid"]);
				int uporDown = Convert.ToInt32(base.Request.Params["uord"]);
				int isSubItem = Convert.ToInt32(base.Request.Params["issubitem"]);
				this.blltype.MoveBrand(columnId, uporDown, newColumnId, isSubItem);
				base.Response.Write(1);
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			finally
			{
				base.Response.End();
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00027A3C File Offset: 0x00025C3C
		private void GetTypelist()
		{
			if (base.Request.QueryString["page"] != null)
			{
				this._page = base.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(base.Request.Form["s"]))
			{
				int.TryParse(base.Request.Form["s"], out this._pageSize);
			}
			if (!string.IsNullOrEmpty(base.Request.Form["dropDepthOption"]) && base.Request.Form["dropDepthOption"] != "0")
			{
				this._strWhere = this._strWhere + " and TypeDepth <= " + base.Request.Form["dropDepthOption"];
			}
			GetZBTypeList.CommonModel commonModel = new GetZBTypeList.CommonModel();
			this._orderCondition = "TypeOrder asc";
			this.GetStrWhere();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetList("ZB_TypeInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition, null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string str = "";
					if (dataRow["TypeDepth"].ToString() == "0")
					{
						str = "<span style=\"font-weight:bold;\">" + dataRow["TypeName"].ToString() + "</span>";
					}
					else
					{
						this.sb.Append("<tr>");
					}
					this.sb.Append("<td style=\"width:100px;\">" + str + "</td>");
					if (!string.IsNullOrEmpty(dataRow["TypeIntro"].ToString()))
					{
						if (dataRow["TypeIntro"].ToString().Length > 15)
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a class=\"tooltips\" href=\"#tooltips\">",
								dataRow["TypeIntro"].ToString().Substring(0, 20),
								"...<span>",
								dataRow["TypeIntro"].ToString(),
								"</span></a></td>"
							}));
						}
						else
						{
							this.sb.Append("<td></td>");
						}
					}
					else
					{
						this.sb.Append("<td></td>");
					}
					this.sb.Append("<td>" + this.blldevice.GetRecordCount("ModelId=" + dataRow["TypeId"].ToString()) + "</td>");
					this.sb.Append("<td><a href=\"javascript:moveType(" + dataRow["TypeId"].ToString() + ", 1, 0, 1);\">上移</a> | ");
					this.sb.Append("<a href=\"javascript:moveType(" + dataRow["TypeId"].ToString() + ", 2, 0, 1);\">下移</a></td>");
					this.sb.Append("<td>");
					if (dataRow["ColumnId"].ToString().Equals(base.modelAreaUser.ColumnID.ToString()))
					{
						if (dataRow["TypeDepth"].ToString() == "1")
						{
							this.sb.Append("<a href=\"/ZB/zb_manage/ZB_Type_cu.aspx?pid=" + dataRow["TypeId"].ToString() + "\">添加子类型</a> | ");
						}
						this.sb.Append("<a href=\"/ZB/zb_manage/ZB_Type_cu.aspx?id=" + dataRow["TypeId"].ToString() + "\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:TypeDelete(" + dataRow["TypeId"].ToString() + ");\">删除</a></td>");
					}
					else
					{
						this.sb.Append("<font color=\"red\">县级标配</font>");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			base.Response.Clear();
			commonModel.Content = this.sb.ToString();
			commonModel.totalCount = GetRecordByPageOrder.GetCount("ZB_TypeInfo", this._strWhere, null);
			commonModel.totalPages = (commonModel.totalCount + this._pageSize - 1) / this._pageSize;
			if (commonModel.totalPages == 0)
			{
				commonModel.Content = "<tr><td colspan=\"12\">暂无数据</td></tr>";
				commonModel.totalCount = 0;
				commonModel.totalPages = 1;
			}
			base.Response.Write(JsonConvert.SerializeObject(commonModel));
			base.Response.End();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00027FC4 File Offset: 0x000261C4
		private string GetStrWhere()
		{
			object strWhere = this._strWhere;
			this._strWhere = string.Concat(new object[]
			{
				strWhere,
				" and (ColumnId in (",
				base.modelAreaUser.ColumnID,
				",(select ColumnID from BM_Areas where CHARINDEX(ColumnPath,'",
				base.modelAreaUser.ColumnPath,
				"')>0 and ColumnDepth=3)))"
			});
			if (!string.IsNullOrEmpty(base.Request.Form["inputName"].Trim()))
			{
				this.modeltype = this.blltype.GetModel(StringPlus.SQLSafe(base.Request.Form["inputName"]), this.modelmember.ColumnID);
				if (this.modeltype != null)
				{
					strWhere = this._strWhere;
					this._strWhere = string.Concat(new object[]
					{
						strWhere,
						" and ( TypePath like '",
						this.modeltype.TypePath,
						"|%' or Id=",
						this.modeltype.Id,
						") "
					});
				}
			}
			return this._strWhere;
		}

		// Token: 0x040004AE RID: 1198
		private YunEdu.BLL.aspnet_Membership bllmember = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040004AF RID: 1199
		private YunEdu.Model.aspnet_Membership modelmember = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040004B0 RID: 1200
		private YunEdu.Model.Site_Dictionary modelDictionary = new YunEdu.Model.Site_Dictionary();

		// Token: 0x040004B1 RID: 1201
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040004B2 RID: 1202
		private WXZB.BLL.ZB_DeviceInfo blldevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040004B3 RID: 1203
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040004B4 RID: 1204
		private WXZB.Model.ZB_TypeInfo modeltype = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040004B5 RID: 1205
		private string _type = "";

		// Token: 0x040004B6 RID: 1206
		private string _page = "1";

		// Token: 0x040004B7 RID: 1207
		private string _idlist = "";

		// Token: 0x040004B8 RID: 1208
		private string _strWhere = "1=1";

		// Token: 0x040004B9 RID: 1209
		private string _orderCondition = "CreateTime desc,CreateUser asc";

		// Token: 0x040004BA RID: 1210
		private int _pageSize = 15;

		// Token: 0x040004BB RID: 1211
		private StringBuilder sb = new StringBuilder();

		// Token: 0x02000058 RID: 88
		public class CommonModel
		{
			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600020E RID: 526 RVA: 0x000281A4 File Offset: 0x000263A4
			// (set) Token: 0x0600020F RID: 527 RVA: 0x000281BB File Offset: 0x000263BB
			public string Content { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000210 RID: 528 RVA: 0x000281C4 File Offset: 0x000263C4
			// (set) Token: 0x06000211 RID: 529 RVA: 0x000281DB File Offset: 0x000263DB
			public int totalPages { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000212 RID: 530 RVA: 0x000281E4 File Offset: 0x000263E4
			// (set) Token: 0x06000213 RID: 531 RVA: 0x000281FB File Offset: 0x000263FB
			public int totalCount { get; set; }
		}
	}
}
