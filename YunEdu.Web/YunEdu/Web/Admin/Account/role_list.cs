using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000014 RID: 20
	public class role_list : AdminCommonJC
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00005334 File Offset: 0x00003534
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				throw new Exception("当前角色没有权限!");
			}
			this._UserColumnId = base.modelAreaUser.ColumnID;
			this._UserColumnDepth = base.modelAreaUser.ColumnDepth;
			this._UserColumnPath = base.modelAreaUser.ColumnPath;
			this.hid_UserColumnDepth.Value = this._UserColumnDepth.ToString();
			this.hid_UserColumnId.Value = this._UserColumnId.ToString();
			this.hid_UserColumnPath.Value = this._UserColumnPath;
			if (!base.IsPostBack)
			{
				this.BindRoleLevel();
				this.BindgvData();
				return;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000542C File Offset: 0x0000362C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00005438 File Offset: 0x00003638
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlAdminRoleLevel, typeof(CodeTable.AdminRoleLevel));
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				int i = 0;
				while (i < this.ddlAdminRoleLevel.Items.Count)
				{
					if (int.Parse(this.ddlAdminRoleLevel.Items[i].Value) < this._UserColumnDepth)
					{
						this.ddlAdminRoleLevel.Items.RemoveAt(i);
						i = 0;
					}
					else
					{
						i++;
					}
				}
				int j = 0;
				while (j < this.ddlSearchRoleLevel.Items.Count)
				{
					if (int.Parse(this.ddlSearchRoleLevel.Items[j].Value) < this._UserColumnDepth)
					{
						this.ddlSearchRoleLevel.Items.RemoveAt(j);
						j = 0;
					}
					else
					{
						j++;
					}
				}
			}
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00005550 File Offset: 0x00003750
		private string GetStrWhere()
		{
			Guid.Empty.ToString();
			string text = " 1=1 ";
			if (base.RoleLevel.Contains(1.ToString()))
			{
				text += " ";
			}
			else if (base.RoleLevel.Contains(2.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 2);
			}
			else if (base.RoleLevel.Contains(3.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 3);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 4);
			}
			else
			{
				text += string.Format("  and (ColumnDepth>={0}) ", 6);
			}
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				text += string.Format(" and ((IsSub=0 and ColumnDepth>{0} and ColumnPath+'|' like '{1}|%') or (IsSub=1 and ColumnDepth>={0} and ColumnPath like '{1}%'))", base.modelAreaUser.ColumnDepth, base.modelAreaUser.ColumnPath);
			}
			if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and ColumnDepth={0} ", this.ddlSearchRoleLevel.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				text += string.Format(" and ColumnPath+'|' like '{0}|%' ", this.hid_search_columnPath.Value);
			}
			string text2 = DataSecurity.FilteSQLStr(this.txtKeys.Text.Trim());
			if (!string.IsNullOrEmpty(text2))
			{
				text += string.Format(" and (RoleName like '{0}%' or Description like '{0}%') ", text2);
			}
			this.txtKeys.Text = text2;
			return text;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000572C File Offset: 0x0000392C
		private string SetRecordCount()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = this.bll_roles.GetRecordCount(strWhere);
			return strWhere;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005758 File Offset: 0x00003958
		private void BindgvData()
		{
			string strWhere = this.SetRecordCount();
			this.gvData.DataSource = this.bll_roles.GetListByPage(strWhere, " ColumnDepth,ColumnID,IsSub ", (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvData.DataBind();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000057C8 File Offset: 0x000039C8
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblArea");
				string value = ((HiddenField)e.Row.FindControl("hid_ColumnId")).Value;
				if (value == "0")
				{
					label.Text = "全局";
					return;
				}
				this.modelArea = this.bllArea.GetModel(int.Parse(value));
				if (this.modelArea != null)
				{
					label.Text = this.modelArea.AreaName;
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005860 File Offset: 0x00003A60
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
			YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string text = this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString();
					Guid roleId = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][1].ToString());
					int num = int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][2].ToString());
					string text2 = "|admin|ProvinceAdmin|CityAdmin|CountyAdmin|SchoolAdmin|Teacher|Students|Parents|";
					if (text2.ToLower().Contains(string.Format("|{0}|", text.ToLower())))
					{
						ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", string.Format("alert(\"系统内置角色‘{0}’不能被删除！\");", text), true);
					}
					else
					{
						aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, num);
						if (aspnet_RolesAuthority2 != null)
						{
							string moduleStr = aspnet_RolesAuthority2.ModuleStr;
							aspnet_RolesAuthority.Delete(roleId, num);
						}
						aspnet_UsersInRoles.Delete(roleId, num);
						this.bll_roles.Delete(roleId, num);
					}
				}
			}
			this.BindgvData();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005A08 File Offset: 0x00003C08
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005A10 File Offset: 0x00003C10
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005A29 File Offset: 0x00003C29
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005A40 File Offset: 0x00003C40
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string g = this.gvData.DataKeys[e.RowIndex].Values[1].ToString();
			string s = this.gvData.DataKeys[e.RowIndex].Values[2].ToString();
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txt_edit_description")).Text;
			YunEdu.Model.aspnet_Roles model = this.bll_roles.GetModel(new Guid(g), int.Parse(s));
			model.Description = text;
			this.bll_roles.Update(model);
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005B04 File Offset: 0x00003D04
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "ExportAuthority")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				Guid roleId = new Guid(this.gvData.DataKeys[index][1].ToString());
				int columnId = int.Parse(this.gvData.DataKeys[index][2].ToString());
				string fileName = string.Format("{0}-{1}-角色权限数据-{2}.txt", ((Label)this.gvData.Rows[index].FindControl("lblArea")).Text, ((Label)this.gvData.Rows[index].FindControl("lbl_description")).Text, DateTime.Now.ToString("yyyyMMdd"));
				this.ExportAuthority(roleId, columnId, fileName);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005BE8 File Offset: 0x00003DE8
		private void ExportAuthority(Guid roleId, int columnId, string fileName)
		{
			try
			{
				string text = "";
				YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
				YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
				aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, columnId);
				if (!object.Equals(aspnet_RolesAuthority2, null))
				{
					text = aspnet_RolesAuthority2.AppStr + "&" + aspnet_RolesAuthority2.ModuleStr;
				}
				string value = DESEncrypt.Encrypt(text);
				string directoryTemp = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				string text2 = base.Server.MapPath(directoryTemp);
				new Random();
				string text3 = text2 + fileName;
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				FileStream fileStream = new FileStream(text3, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(value);
				streamWriter.Close();
				fileStream.Close();
				FileInfo fileInfo = new FileInfo(text3);
				base.Response.Clear();
				base.Response.ClearContent();
				base.Response.ClearHeaders();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName, Encoding.UTF8));
				base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
				base.Response.AddHeader("Content-Transfer-Encoding", "binary");
				base.Response.ContentType = "application/octet-stream";
				base.Response.ContentEncoding = Encoding.GetEncoding("utf-8");
				base.Response.WriteFile(fileInfo.FullName);
				base.Response.Flush();
				base.Response.End();
			}
			catch (Exception ex)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", string.Format("alert(\"错误：{0}\");", ex.Message), true);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005DD0 File Offset: 0x00003FD0
		protected void lnkbtn_ExportAuthority_Init(object sender, EventArgs e)
		{
			this.ScriptManager1.RegisterPostBackControl((Control)sender);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005DE3 File Offset: 0x00003FE3
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005DEB File Offset: 0x00003FEB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.BindgvData();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005E00 File Offset: 0x00004000
		protected void btnImportAuthority_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = null;
			string[] array2 = null;
			string text = "";
			if (this.fufile.HasFile)
			{
				string a = this.fufile.PostedFile.ContentType.ToLower();
				if (a == "text/plain")
				{
					if (this.fufile.PostedFile.ContentLength <= 4194304)
					{
						string directoryTemp = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						Random random = new Random();
						string str = string.Format("{0}-import-{1}-{2}.txt", Path.GetFileNameWithoutExtension(this.fufile.PostedFile.FileName), DateTime.Now.ToString("HHmmss"), random.Next(1000, 9999));
						string text2 = base.Server.MapPath(directoryTemp);
						string text3 = text2 + str;
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						this.fufile.SaveAs(text3);
						if (File.Exists(text3))
						{
							try
							{
								try
								{
									FileStream fileStream = new FileStream(text3, FileMode.Open, FileAccess.Read);
									StreamReader streamReader = new StreamReader(fileStream);
									text = streamReader.ReadLine();
									streamReader.Close();
									fileStream.Close();
									if (string.IsNullOrEmpty(text))
									{
										stringBuilder.AppendLine("<li>错误：文件内容为空！</li>");
									}
									else
									{
										text = DESEncrypt.Decrypt(text);
									}
									if (!string.IsNullOrEmpty(text))
									{
										array = text.Split(new char[]
										{
											'&'
										})[0].Split(new char[]
										{
											'|'
										}, StringSplitOptions.RemoveEmptyEntries);
										array2 = text.Split(new char[]
										{
											'&'
										})[1].Split(new char[]
										{
											'|'
										}, StringSplitOptions.RemoveEmptyEntries);
									}
								}
								catch (Exception ex)
								{
									stringBuilder.AppendLine(string.Format("<li>错误：{0}！</li>", ex.Message));
								}
								goto IL_23B;
							}
							finally
							{
								this.lbl_msg.Text = stringBuilder.ToString();
							}
						}
						stringBuilder.AppendLine("<li>错误：权限数据文件导入不成功！</li>");
					}
					else
					{
						stringBuilder.AppendLine("<li>错误：选择的文件不能大于4Mb！</li>");
					}
				}
				else
				{
					stringBuilder.AppendLine("<li>错误：选择的文件类型不正确！</li>");
				}
			}
			else
			{
				stringBuilder.AppendLine("<li>错误：请选择权限数据文件！</li>");
			}
			IL_23B:
			if (array != null || array2 != null)
			{
				using (IEnumerator enumerator = this.gvData.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridViewRow gridViewRow = (GridViewRow)obj;
						CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
						if (checkBox != null && checkBox.Checked)
						{
							this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString();
							Guid roleId = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][1].ToString());
							int num = int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][2].ToString());
							string columnPath = this.gvData.DataKeys[gridViewRow.RowIndex][3].ToString();
							int columnDepth = int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][4].ToString());
							aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, num);
							string text4;
							string text5;
							if (aspnet_RolesAuthority2 != null)
							{
								text4 = aspnet_RolesAuthority2.AppStr;
								text5 = aspnet_RolesAuthority2.ModuleStr;
								for (int i = 0; i < array.Length; i++)
								{
									text5 = text5.Replace(string.Format("|{0}|", array[i]), "|");
								}
								text4 += text.Split(new char[]
								{
									'&'
								})[0];
								text4 = text4.Replace("||", "|");
								for (int j = 0; j < array2.Length; j++)
								{
									text5 = text5.Replace(string.Format("|{0}|", array2[j]), "|");
								}
								text5 += text.Split(new char[]
								{
									'&'
								})[1];
								text5 = text5.Replace("||", "|");
							}
							else
							{
								aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
								text4 = text.Split(new char[]
								{
									'&'
								})[0];
								text5 = text.Split(new char[]
								{
									'&'
								})[1];
							}
							aspnet_RolesAuthority2.AppId = Guid.Empty;
							aspnet_RolesAuthority2.RoleId = roleId;
							aspnet_RolesAuthority2.AppStr = text4;
							aspnet_RolesAuthority2.ModuleStr = text5;
							aspnet_RolesAuthority2.LastEditDate = new DateTime?(DateTime.Now);
							aspnet_RolesAuthority2.LastEditBy = new Guid(base.UserId);
							aspnet_RolesAuthority2.ColumnID = num;
							aspnet_RolesAuthority2.ColumnDepth = columnDepth;
							aspnet_RolesAuthority2.ColumnPath = columnPath;
							aspnet_RolesAuthority.Update(aspnet_RolesAuthority2);
							stringBuilder.AppendLine(string.Format("<li>成功：导入权限数据到‘{0}-{1}’成功！</li>", ((Label)this.gvData.Rows[gridViewRow.RowIndex].FindControl("lblArea")).Text, ((Label)this.gvData.Rows[gridViewRow.RowIndex].FindControl("lbl_description")).Text));
						}
					}
					goto IL_581;
				}
			}
			stringBuilder.AppendLine("<li>错误：选择的文件没有权限数据！</li>");
			IL_581:
			this.lbl_msg.Text = stringBuilder.ToString();
		}

		// Token: 0x040000E5 RID: 229
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040000E6 RID: 230
		private YunEdu.Model.aspnet_Roles model_roles = new YunEdu.Model.aspnet_Roles();

		// Token: 0x040000E7 RID: 231
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000E8 RID: 232
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000E9 RID: 233
		protected int _UserColumnId;

		// Token: 0x040000EA RID: 234
		protected int _UserColumnDepth;

		// Token: 0x040000EB RID: 235
		protected string _UserColumnPath = "";

		// Token: 0x040000EC RID: 236
		protected HtmlForm form1;

		// Token: 0x040000ED RID: 237
		protected Panel pnlAdminTop;

		// Token: 0x040000EE RID: 238
		protected DropDownList ddlAdminRoleLevel;

		// Token: 0x040000EF RID: 239
		protected DropDownList ddlIsSub;

		// Token: 0x040000F0 RID: 240
		protected DropDownList ddlS2;

		// Token: 0x040000F1 RID: 241
		protected DropDownList ddlS3;

		// Token: 0x040000F2 RID: 242
		protected DropDownList ddlS4;

		// Token: 0x040000F3 RID: 243
		protected DropDownList ddlS5;

		// Token: 0x040000F4 RID: 244
		protected TextBox txtDescription;

		// Token: 0x040000F5 RID: 245
		protected TextBox txtRoleName;

		// Token: 0x040000F6 RID: 246
		protected HtmlInputButton btnAddSys;

		// Token: 0x040000F7 RID: 247
		protected Panel pnSearch;

		// Token: 0x040000F8 RID: 248
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x040000F9 RID: 249
		protected DropDownList ddlA2;

		// Token: 0x040000FA RID: 250
		protected DropDownList ddlA3;

		// Token: 0x040000FB RID: 251
		protected DropDownList ddlA4;

		// Token: 0x040000FC RID: 252
		protected DropDownList ddlA5;

		// Token: 0x040000FD RID: 253
		protected TextBox txtKeys;

		// Token: 0x040000FE RID: 254
		protected Button btnSearch;

		// Token: 0x040000FF RID: 255
		protected ScriptManager ScriptManager1;

		// Token: 0x04000100 RID: 256
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000101 RID: 257
		protected Panel PnlList;

		// Token: 0x04000102 RID: 258
		protected GridView gvData;

		// Token: 0x04000103 RID: 259
		protected AspNetPager AspNetPager1;

		// Token: 0x04000104 RID: 260
		protected Panel pnlButtons;

		// Token: 0x04000105 RID: 261
		protected Button btnDel;

		// Token: 0x04000106 RID: 262
		protected HtmlInputButton btnAddAuthority;

		// Token: 0x04000107 RID: 263
		protected HtmlInputButton btnCancelAuthority;

		// Token: 0x04000108 RID: 264
		protected FileUpload fufile;

		// Token: 0x04000109 RID: 265
		protected Button btnImportAuthority;

		// Token: 0x0400010A RID: 266
		protected Label lbl_msg;

		// Token: 0x0400010B RID: 267
		protected Button btnQuery;

		// Token: 0x0400010C RID: 268
		protected HiddenField hid_AppName;

		// Token: 0x0400010D RID: 269
		protected HiddenField hidSchoolId;

		// Token: 0x0400010E RID: 270
		protected HiddenField hidChildSchool;

		// Token: 0x0400010F RID: 271
		protected HiddenField hid_UserColumnId;

		// Token: 0x04000110 RID: 272
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x04000111 RID: 273
		protected HiddenField hid_UserColumnPath;

		// Token: 0x04000112 RID: 274
		protected HiddenField hid_columnId_ddlS2;

		// Token: 0x04000113 RID: 275
		protected HiddenField hid_columnId_ddlS3;

		// Token: 0x04000114 RID: 276
		protected HiddenField hid_columnId_ddlS4;

		// Token: 0x04000115 RID: 277
		protected HiddenField hid_columnId_ddlS5;

		// Token: 0x04000116 RID: 278
		protected HiddenField hid_columnPath_ddlS2;

		// Token: 0x04000117 RID: 279
		protected HiddenField hid_columnPath_ddlS3;

		// Token: 0x04000118 RID: 280
		protected HiddenField hid_columnPath_ddlS4;

		// Token: 0x04000119 RID: 281
		protected HiddenField hid_columnPath_ddlS5;

		// Token: 0x0400011A RID: 282
		protected HiddenField hid_search_columnId;

		// Token: 0x0400011B RID: 283
		protected HiddenField hid_search_columnPath;
	}
}
