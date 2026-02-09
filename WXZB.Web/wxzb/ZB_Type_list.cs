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

namespace WXZB.Web.wxzb
{
	// Token: 0x0200007E RID: 126
	public class ZB_Type_list : AdminCommonJC
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00038BA8 File Offset: 0x00036DA8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00038BCC File Offset: 0x00036DCC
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

		// Token: 0x06000306 RID: 774 RVA: 0x00038C64 File Offset: 0x00036E64
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.ddlType.Visible = true;
				this.lblType.Visible = true;
				if (this.ddlType.SelectedValue == "")
				{
					stringBuilder.Append(string.Format("((IsPublish=0 and ColumnId={0}) or (IsPublish=1 and ColumnId={1}))", base.modelAreaUser.ColumnID, base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					})[2]));
				}
				else if (this.ddlType.SelectedValue == "1")
				{
					stringBuilder.Append(string.Format("IsPublish=0 and ColumnId={0}", base.modelAreaUser.ColumnID));
				}
				else if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.Append(string.Format("IsPublish=1 and ColumnId={0}", base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					})[2]));
				}
			}
			else
			{
				this.ddlType.Visible = false;
				this.lblType.Visible = false;
				stringBuilder.Append(string.Format("IsPublish=0 and ColumnId={0}", base.modelAreaUser.ColumnID));
			}
			if (this.ddlDepth.SelectedValue != "")
			{
				stringBuilder.Append(" and TypeDepth <=" + this.ddlDepth.SelectedValue);
			}
			stringBuilder.Append(" and EduStageCode=" + this.ddlStage.SelectedValue);
			return stringBuilder.ToString();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00038E40 File Offset: 0x00037040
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

		// Token: 0x06000308 RID: 776 RVA: 0x00038E94 File Offset: 0x00037094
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
					"' AND  ColumnId = '",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "存在装备使用该类型，请删除装备列表中的数据后再删除类型！");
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

		// Token: 0x06000309 RID: 777 RVA: 0x00039068 File Offset: 0x00037268
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("lbnDel");
				Label label = (Label)e.Row.FindControl("btnEdit");
				Label label2 = (Label)e.Row.FindControl("lbnAddChild");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				label.Attributes.Add("onclick", "Edit('" + dataRowView["Id"] + "')");
				int num = 0;
				if (int.TryParse(dataRowView["TypeDepth"].ToString(), out num))
				{
					if (num > 1)
					{
						label2.Visible = false;
					}
					else
					{
						label2.Attributes.Add("onclick", "AddChild('" + dataRowView["Id"] + "')");
					}
				}
				if (this.bllType.GetRecordCount(string.Concat(new object[]
				{
					"ParentId=",
					dataRowView["Id"],
					"AND ColumnId=",
					base.modelAreaUser.ColumnID,
					" AND IsPublish=0"
				})) == 0)
				{
					linkButton3.Visible = true;
				}
				else
				{
					linkButton3.Visible = false;
				}
				if (dataRowView["IsPublish"].ToString().ToLower() == "true")
				{
					linkButton.Visible = false;
					linkButton2.Visible = false;
					linkButton3.Visible = false;
					label2.Visible = false;
					label.Visible = false;
				}
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000392E5 File Offset: 0x000374E5
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000392EF File Offset: 0x000374EF
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000392F9 File Offset: 0x000374F9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00039304 File Offset: 0x00037504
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

		// Token: 0x0600030E RID: 782 RVA: 0x0003944C File Offset: 0x0003764C
		protected string ExeclIn(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dt2 = new Site_Dictionary().GetList(" DictTypeId in (39,86) ").Tables[0];
			int num = 0;
			int num2 = 0;
			string text = " and ColumnId='" + base.modelAreaUser.ColumnID + "'";
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				string text2 = dataRow["一级类型"].ToString();
				string text3 = dataRow["二级类型"].ToString();
				string typeDesc = dataRow["类型简介"].ToString();
				string modelSize = dataRow["规格型号"].ToString();
				string text4 = dataRow["所属分组"].ToString();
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
				string text5 = dataRow["学段"].ToString();
				text4 = this.ChangeCode(dt2, "86", text4);
				text5 = this.ChangeCode(dt2, "39", text5);
				if (string.IsNullOrEmpty(text4))
				{
					stringBuilder.Append("<li>第" + num + "行，所属分组数据存在问题</li>");
				}
				else if (string.IsNullOrEmpty(text5))
				{
					stringBuilder.Append("<li>第" + num + "行，学段数据存在问题</li>");
				}
				else if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					stringBuilder.Append("<li>第" + num + "行，一级类别为空</li>");
				}
				else if (!string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
				{
					DataSet list = this.bllType.GetList(string.Concat(new string[]
					{
						" TypeName='",
						text2,
						"' and IsPublish=0 and ParentID=0 and EduStageCode='",
						text5,
						"'",
						text
					}));
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeParent(typeDesc, text4, units, text5);
						zb_TypeInfo.TypeName = text2;
						zb_TypeInfo.TypeDesc = typeDesc;
						if (this.bllType.Add(zb_TypeInfo) > 0)
						{
							num2++;
						}
					}
				}
				else if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					DataSet list = this.bllType.GetList(string.Concat(new string[]
					{
						" TypeName='",
						text2,
						"' and IsPublish=0  and ParentID=0 and EduStageCode='",
						text5,
						"'",
						text
					}));
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeParent(typeDesc, text4, units, text5);
						zb_TypeInfo.TypeName = text2;
						zb_TypeInfo.TypeDesc = "";
						if (this.bllType.Add(zb_TypeInfo) > 0)
						{
							num2++;
						}
					}
					list = this.bllType.GetList(string.Concat(new string[]
					{
						" TypeName='",
						text2,
						"' and IsPublish=0  and ParentID=0 and EduStageCode='",
						text5,
						"'",
						text
					}));
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 1)
					{
						stringBuilder.Append("<li>存在两个一样的父级数据</li>");
					}
					else if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count == 1)
					{
						WXZB.Model.ZB_TypeInfo zb_TypeInfo = this.TypeChild(text3, typeDesc, text4, units, price, text5, modelSize, list);
						bool flag = zb_TypeInfo.GroupCode == list.Tables[0].Rows[0]["GroupCode"].ToString();
						flag = (zb_TypeInfo.EduStageCode == list.Tables[0].Rows[0]["EduStageCode"].ToString());
						if (flag)
						{
							if (this.bllType.GetRecordCount(string.Format(string.Concat(new object[]
							{
								" TypeName='",
								text3,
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

		// Token: 0x0600030F RID: 783 RVA: 0x00039AA0 File Offset: 0x00037CA0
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
				IsPublish = false,
				TypeCode = this.GetCode(Convert.ToInt32(ds.Tables[0].Rows[0]["Id"])),
				TypeName = TypeChildName,
				ModelSize = ModelSize
			};
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00039BB4 File Offset: 0x00037DB4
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
				IsPublish = false,
				TypeCode = this.GetCode(0),
				ModelSize = ""
			};
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00039C64 File Offset: 0x00037E64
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

		// Token: 0x06000312 RID: 786 RVA: 0x00039D88 File Offset: 0x00037F88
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

		// Token: 0x06000313 RID: 787 RVA: 0x00039DF8 File Offset: 0x00037FF8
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

		// Token: 0x040006E4 RID: 1764
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040006E5 RID: 1765
		private WXZB.Model.ZB_TypeInfo modelType = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040006E6 RID: 1766
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040006E7 RID: 1767
		protected HtmlForm form1;

		// Token: 0x040006E8 RID: 1768
		protected Panel pnlButtons;

		// Token: 0x040006E9 RID: 1769
		protected Button btnOpen;

		// Token: 0x040006EA RID: 1770
		protected FileUpload fuProfessor;

		// Token: 0x040006EB RID: 1771
		protected Button btnImport;

		// Token: 0x040006EC RID: 1772
		protected Button btnExport;

		// Token: 0x040006ED RID: 1773
		protected Label lblMessage;

		// Token: 0x040006EE RID: 1774
		protected Panel pnlSelect;

		// Token: 0x040006EF RID: 1775
		protected Label lblPageSize;

		// Token: 0x040006F0 RID: 1776
		protected DropDownList ddlPageSize;

		// Token: 0x040006F1 RID: 1777
		protected Label Label1;

		// Token: 0x040006F2 RID: 1778
		protected DropDownList ddlDepth;

		// Token: 0x040006F3 RID: 1779
		protected Label lblType;

		// Token: 0x040006F4 RID: 1780
		protected DropDownList ddlType;

		// Token: 0x040006F5 RID: 1781
		protected Label Label2;

		// Token: 0x040006F6 RID: 1782
		protected DropDownList ddlStage;

		// Token: 0x040006F7 RID: 1783
		protected HiddenField hidStage;

		// Token: 0x040006F8 RID: 1784
		protected Button btnSearch;

		// Token: 0x040006F9 RID: 1785
		protected GridView gvInfo;

		// Token: 0x040006FA RID: 1786
		protected AspNetPager AspNetPager1;
	}
}
