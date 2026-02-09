using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000079 RID: 121
	public class ZB_StandardConfig : AdminCommonJC
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00035DB0 File Offset: 0x00033FB0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00035DD4 File Offset: 0x00033FD4
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			string text = "ZB_TypeInfo a left join Site_Dictionary b on a.GroupCode=b.DictValue and b.DictTypeId=86";
			string where = this.GetWhere();
			string showField = "a.*,b.DictText GroupName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, " a.TypeOrder", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00035E6C File Offset: 0x0003406C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("IsPublish=1 and ColumnId=" + base.modelAreaUser.ColumnID);
			if (this.ddlDepth.SelectedValue != "")
			{
				stringBuilder.Append(" and TypeDepth <=" + this.ddlDepth.SelectedValue);
			}
			stringBuilder.Append(" and EduStageCode=" + this.ddlStage.SelectedValue);
			return stringBuilder.ToString();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00035F04 File Offset: 0x00034104
		public string ChangClass(string cateName, int cateDepth)
		{
			string str = "&nbsp;";
			string result;
			if (cateDepth >= 2)
			{
				for (int i = 0; i < cateDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				result = str + cateName;
			}
			else
			{
				result = str + cateName;
			}
			return result;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00035F58 File Offset: 0x00034158
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			base.CheckIsHistory(false);
			if (e.CommandName == "MoveUp")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string text = this.gvInfo.DataKeys[index][0].ToString();
				this.bllType.MoveUp(Convert.ToInt32(text));
				this.Bind();
			}
			else if (e.CommandName == "MoveDown")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string text = this.gvInfo.DataKeys[index][0].ToString();
				this.bllType.Movedown(Convert.ToInt32(text));
				this.Bind();
			}
			else if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string text = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllDeviceInfo.GetList(string.Concat(new string[]
				{
					"TypeId = '",
					text,
					"' AND  ColumnPath Like '",
					base.modelAreaUser.ColumnPath,
					"%'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "存在下属学校的装备使用该类型，请删除装备列表中的数据后再删除类型！");
				}
				else if (this.bllType.Delete(Convert.ToInt32(text)))
				{
					MessageBox.Show(this, "删除成功!");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除失败!");
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00036120 File Offset: 0x00034320
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("lbnDel");
				Label label = (Label)e.Row.FindControl("lbnAddChild");
				Label label2 = (Label)e.Row.FindControl("lblRule");
				Label label3 = (Label)e.Row.FindControl("lblNum");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				int num = 0;
				if (int.TryParse(dataRowView["TypeDepth"].ToString(), out num))
				{
					if (num > 1)
					{
						label.Visible = false;
						label2.Visible = false;
						label3.Attributes.Add("onclick", "AddNum('" + dataRowView["Id"] + "')");
					}
					else
					{
						label3.Visible = false;
						label2.Attributes.Add("onclick", "AddRule('" + dataRowView["Id"] + "')");
						label.Attributes.Add("onclick", "AddChild('" + dataRowView["Id"] + "')");
					}
				}
				if (this.bllType.GetRecordCount(string.Concat(new object[]
				{
					"ParentId=",
					dataRowView["Id"],
					"AND ColumnId=",
					base.modelAreaUser.ColumnID,
					" AND IsPublish=1"
				})) == 0)
				{
					linkButton3.Visible = true;
				}
				else
				{
					linkButton3.Visible = false;
				}
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000363A1 File Offset: 0x000345A1
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000363AB File Offset: 0x000345AB
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000363B5 File Offset: 0x000345B5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000363C0 File Offset: 0x000345C0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新登录！");
						return;
					}
					if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Execl文件！");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ExeclIn(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00036508 File Offset: 0x00034708
		protected string ExeclIn(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dt2 = new Site_Dictionary().GetList(" DictTypeId in (39,86) ").Tables[0];
			int num = 0;
			int num2 = 0;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				string text = dataRow["一级类型"].ToString();
				string text2 = dataRow["二级类型"].ToString();
				string typeDesc = dataRow["类型简介"].ToString();
				string modelSize = dataRow["规格型号"].ToString();
				string text3 = dataRow["所属分组"].ToString();
				string units = "";
				if (dataRow["单位"].ToString().Trim() != "")
				{
					units = dataRow["单位"].ToString();
				}
				decimal price = 0m;
				if (dataRow["单价"].ToString().Trim() != "")
				{
					price = Convert.ToDecimal(dataRow["单价"]);
				}
				string text4 = dataRow["学段"].ToString();
				text3 = this.ChangeCode(dt2, "86", text3);
				text4 = this.ChangeCode(dt2, "39", text4);
				if (string.IsNullOrEmpty(text3))
				{
					stringBuilder.Append("<li>第" + num + "行，所属分组数据存在问题</li>");
				}
				else if (string.IsNullOrEmpty(text4))
				{
					stringBuilder.Append("<li>第" + num + "行，学段数据存在问题</li>");
				}
				else if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append("<li>第" + num + "行，一级类别为空</li>");
				}
				else if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
				{
					DataSet list = this.bllType.GetList(string.Concat(new object[]
					{
						" TypeName='",
						text,
						"' and IsPublish=1 and ParentID=0 and EduStageCode='",
						text4,
						"' and ColumnID=",
						base.modelAreaUser.ColumnID
					}));
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeParent(typeDesc, text3, units, text4);
						zb_TypeInfo.TypeName = text;
						zb_TypeInfo.TypeDesc = typeDesc;
						if (this.bllType.Add(zb_TypeInfo) > 0)
						{
							num2++;
						}
					}
				}
				else if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					DataSet list = this.bllType.GetList(string.Concat(new object[]
					{
						" TypeName='",
						text,
						"' and IsPublish=1 and ParentID=0 and EduStageCode='",
						text4,
						"' and ColumnID=",
						base.modelAreaUser.ColumnID
					}));
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeParent(typeDesc, text3, units, text4);
						zb_TypeInfo.TypeName = text;
						zb_TypeInfo.TypeDesc = "";
						if (this.bllType.Add(zb_TypeInfo) > 0)
						{
							num2++;
						}
					}
					list = this.bllType.GetList(string.Concat(new object[]
					{
						" TypeName='",
						text,
						"'  and IsPublish=1 and ParentID=0 and EduStageCode='",
						text4,
						"' and ColumnID=",
						base.modelAreaUser.ColumnID
					}));
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 1)
					{
						MessageBox.Show(this, "存在两个一样的父级数据");
					}
					else if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count == 1)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeChild(text2, typeDesc, text3, units, price, text4, modelSize, list);
						bool flag = zb_TypeInfo.GroupCode == list.Tables[0].Rows[0]["GroupCode"].ToString();
						flag = (zb_TypeInfo.EduStageCode == list.Tables[0].Rows[0]["EduStageCode"].ToString());
						if (flag)
						{
							if (this.bllType.GetRecordCount(string.Format(string.Concat(new object[]
							{
								" TypeName='",
								text2,
								"' and ParentID=",
								zb_TypeInfo.ParentID
							}), new object[0])) == 0)
							{
								if (this.bllType.Add(zb_TypeInfo) > 0)
								{
									num2++;
								}
							}
						}
						else
						{
							stringBuilder.Append("<li>第" + num + "行，一级类别和二级类别信息不符合</li>");
						}
					}
				}
			}
			stringBuilder.Append("成功导入" + num2 + "条数据");
			return stringBuilder.ToString();
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00036B68 File Offset: 0x00034D68
		private WXZB.Model.ZB_TypeInfo TypeChild(string TypeChildName, string TypeDesc, string TypeGroup, string Units, decimal Price, string EduStage, string ModelSize, DataSet ds)
		{
			return new WXZB.Model.ZB_TypeInfo
			{
				ColumnId = new int?(base.modelAreaUser.ColumnID),
				ColumnPath = base.modelAreaUser.ColumnPath,
				CreateTime = new DateTime?(DateTime.Now),
				CreateUser = base.modelAreaUser.UserId,
				EduStageCode = EduStage,
				GroupCode = TypeGroup,
				ParentID = new int?(Convert.ToInt32(ds.Tables[0].Rows[0]["Id"])),
				Price = new decimal?(Price),
				TypeDesc = TypeDesc,
				Units = Units,
				IsPublish = true,
				TypeCode = this.GetCode(Convert.ToInt32(ds.Tables[0].Rows[0]["Id"])),
				TypeName = TypeChildName,
				ModelSize = ModelSize
			};
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00036C7C File Offset: 0x00034E7C
		private WXZB.Model.ZB_TypeInfo TypeParent(string TypeDesc, string TypeGroup, string Units, string EduStage)
		{
			return new WXZB.Model.ZB_TypeInfo
			{
				ColumnId = new int?(base.modelAreaUser.ColumnID),
				ColumnPath = base.modelAreaUser.ColumnPath,
				CreateTime = new DateTime?(DateTime.Now),
				CreateUser = base.modelAreaUser.UserId,
				EduStageCode = EduStage,
				GroupCode = TypeGroup,
				ParentID = new int?(0),
				Units = "",
				IsPublish = true,
				TypeCode = this.GetCode(0),
				ModelSize = ""
			};
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00036D2C File Offset: 0x00034F2C
		private string GetCode(int ParentId)
		{
			int max = this.bllType.GetMax(string.Concat(new object[]
			{
				"ParentID=",
				ParentId,
				" and ColumnId=",
				base.modelAreaUser.ColumnID
			}));
			string result;
			if (ParentId == 0)
			{
				if (max.ToString().Length < 2 && max != 9)
				{
					result = "0" + (max + 1);
				}
				else
				{
					result = (max + 1).ToString();
				}
			}
			else
			{
				this.modelType = this.bllType.GetModel(ParentId);
				if (max.ToString().Length < 2 && max != 9)
				{
					result = this.modelType.TypeCode + "0" + (max + 1);
				}
				else
				{
					result = this.modelType.TypeCode + (max + 1);
				}
			}
			return result;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00036E50 File Offset: 0x00035050
		public string ChangeCode(DataTable dt, string typeId, string text)
		{
			dt.DefaultView.RowFilter = string.Format(" DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dt.DefaultView.Count > 0)
			{
				result = dt.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			return result;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00036EC0 File Offset: 0x000350C0
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet exportExcelData = this.bllType.GetExportExcelData(this.GetWhere());
			if (exportExcelData != null && exportExcelData.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "装备类型.xls";
				DataToExcel.ExportEasy(exportExcelData.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("装备类型.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x040006A7 RID: 1703
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040006A8 RID: 1704
		private WXZB.Model.ZB_TypeInfo modelType = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040006A9 RID: 1705
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040006AA RID: 1706
		protected HtmlForm form1;

		// Token: 0x040006AB RID: 1707
		protected Panel pnlSelect;

		// Token: 0x040006AC RID: 1708
		protected Label lblPageSize;

		// Token: 0x040006AD RID: 1709
		protected DropDownList ddlPageSize;

		// Token: 0x040006AE RID: 1710
		protected Label Label1;

		// Token: 0x040006AF RID: 1711
		protected DropDownList ddlDepth;

		// Token: 0x040006B0 RID: 1712
		protected Label Label2;

		// Token: 0x040006B1 RID: 1713
		protected DropDownList ddlStage;

		// Token: 0x040006B2 RID: 1714
		protected HiddenField hidStage;

		// Token: 0x040006B3 RID: 1715
		protected Button btnSearch;

		// Token: 0x040006B4 RID: 1716
		protected Button btnExport;

		// Token: 0x040006B5 RID: 1717
		protected FileUpload fuProfessor;

		// Token: 0x040006B6 RID: 1718
		protected Button btnImport;

		// Token: 0x040006B7 RID: 1719
		protected Label lblMessage;

		// Token: 0x040006B8 RID: 1720
		protected GridView gvInfo;

		// Token: 0x040006B9 RID: 1721
		protected AspNetPager AspNetPager1;
	}
}
