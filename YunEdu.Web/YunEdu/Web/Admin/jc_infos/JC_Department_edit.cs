using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000141 RID: 321
	public class JC_Department_edit : AdminCommonJC
	{
		// Token: 0x060008DF RID: 2271 RVA: 0x000C1B24 File Offset: 0x000BFD24
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["parentId"]))
				{
					string text = base.Request.QueryString["parentId"];
					if (text == "0")
					{
						string text2 = base.Request.QueryString["schoolId"];
						if (!string.IsNullOrEmpty(text2))
						{
							this.InitData(int.Parse(text2));
						}
					}
					else
					{
						YunEdu.Model.JC_Department model = this.bllDept.GetModel(Convert.ToInt32(text));
						this.InitData(model.ColumnId.Value);
						this.ddlDepts.SelectedValue = text;
						this.hidParentId.Value = text;
					}
					this.ddlDepts.Enabled = false;
					return;
				}
				this.GetArea();
				if (!string.IsNullOrEmpty(base.Request["ID"]))
				{
					this.LoadDeptData(Convert.ToInt32(base.Request["ID"]));
				}
			}
			if (base.Request["action"] != null)
			{
				this._action = base.Request["action"];
			}
			if (base.Request.QueryString["MenuId"] != null)
			{
				this.strMenuId = base.Request.QueryString["MenuId"];
			}
			if (base.Request["type"] != null)
			{
				base.Response.Clear();
				base.Response.Write(this.SelectDept(base.Request["ColumnId"]));
				base.Response.End();
			}
			if (this.hidSchoolId.Value.Equals("1") || this.hidSchoolId.Value.Equals("0"))
			{
				this.S2.Items.Clear();
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0", 3, this.S2, "", true, "=请选择县区=");
				this.S3.Items.Clear();
				this.S3.Items.Insert(0, new ListItem("==请选择学校==", "0"));
				this.ddlChildSchool.Items.Clear();
				this.ddlChildSchool.Items.Insert(0, new ListItem("==请选择附属学校==", ""));
				return;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
			if (this.modelArea == null)
			{
				return;
			}
			string str = " and IsDelete=0";
			string[] array = this.modelArea.ColumnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 2:
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, "", true, "=请选择县区=");
				break;
			case 3:
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, array[2], true, "=请选择县区=");
				this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + array[2] + str, 4, this.S3, "", true, "=请选择附属学校=");
				break;
			case 4:
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, array[2], true, "=请选择县区=");
				this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + array[2] + str, 4, this.S3, array[3], true, "=请选择学校=");
				this.bllArea.BindColumnList("ColumnDepth=5 and parentId=" + array[3] + str, 4, this.ddlChildSchool, "", true, "=请选择附属学校=");
				break;
			case 5:
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, array[2], true, "=请选择县区=");
				this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + array[2] + str, 4, this.S3, array[3], true, "=请选择学校=");
				this.bllArea.BindColumnList("ColumnDepth=5 and parentId=" + array[3] + str, 4, this.ddlChildSchool, array[4], true, "=请选择附属学校=");
				break;
			}
			this.S1.SelectedValue = array[1];
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x000C1FC7 File Offset: 0x000C01C7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000C1FD0 File Offset: 0x000C01D0
		private void GetArea()
		{
			AdminCommon adminCommon = new AdminCommon();
			this.hidSchoolId.Value = adminCommon.modelAreaUser.ColumnID.ToString();
			switch (adminCommon.modelAreaUser.ColumnDepth)
			{
			case 1:
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, "", true, "==选择地市==");
				return;
			case 2:
				this.S1.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, adminCommon.modelAreaUser.ColumnID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + adminCommon.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
				return;
			case 3:
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, adminCommon.modelAreaUser.ParentID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + adminCommon.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, adminCommon.modelAreaUser.ColumnID.ToString(), true, "请选择县区");
				this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + adminCommon.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 3, this.S3, "", true, "请选择学校");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + adminCommon.modelAreaUser.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, "", true, "==选择学校==");
				return;
			case 4:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = this.bllArea.GetModel(int.Parse(adminCommon.modelAreaUser.ParentID.ToString()));
				if (bm_Areas != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, adminCommon.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + bm_Areas.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, adminCommon.modelAreaUser.ColumnID.ToString(), true, "==选择学校==");
				return;
			}
			case 5:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				string[] array = adminCommon.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				});
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
				if (bm_Areas2 != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas2.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas2.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, adminCommon.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				this.bllArea.BindColumnList("ColumnDepth>4 and parentId=" + adminCommon.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 3, this.S3, adminCommon.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x000C24E8 File Offset: 0x000C06E8
		private void LoadDeptData(int id)
		{
			this.modelDept = this.bllDept.GetModel(id);
			this.txtDeptName.Text = this.modelDept.DeptName;
			this.txtDeptDesc.Text = this.modelDept.DeptDesc;
			this.txtDeptPhone.Text = this.modelDept.DeptPhone;
			this.hidDeptId.Value = this.modelDept.ID.ToString();
			this.hidChildsNum.Value = this.modelDept.ChildsNum.ToString();
			this.InitData(this.modelDept.ColumnId.Value);
			this.ddlDepts.SelectedValue = this.modelDept.ParentId.ToString();
			this.hidParentId.Value = this.modelDept.ParentId.ToString();
			this.ddlDepts.Enabled = false;
			if (this.modelDept.OrderId != null)
			{
				this.txtOrder.Text = this.modelDept.OrderId.ToString();
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000C2634 File Offset: 0x000C0834
		private void InitData(int id)
		{
			this.ddlDepts.DataSource = this.bllDept.GetList(0, "ColumnId=" + id.ToString(), "OrderId");
			this.ddlDepts.DataTextField = "DeptName";
			this.ddlDepts.DataValueField = "ID";
			this.ddlDepts.DataBind();
			this.ddlDepts.Items.Insert(0, new ListItem("==请选择部门==", "0"));
			this.modelArea = this.bllArea.GetModel(id);
			string str = " and IsDelete=0";
			string[] array = this.modelArea.ColumnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindColumnList("ColumnDepth=2 and parentId=" + array[0] + str, 1, this.S1, array[1], true, "=请选择地市=");
			this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 2, this.S2, array[2], true, "请选择县区");
			this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + array[2] + str, 3, this.S3, array[3], true, "请选择学校");
			this.S1.SelectedValue = array[1];
			this.S2.SelectedValue = array[2];
			this.S3.SelectedValue = array[3];
			this.hidSchoolId.Value = array[3];
			if (this.modelArea.ColumnDepth > 4)
			{
				this.bllArea.BindColumnList("ColumnDepth>4 and parentId=" + array[3] + str, 5, this.ddlChildSchool, array[4], true, "==请选择附属学校==");
				this.hidSchoolId.Value = array[4];
			}
			this.S1.Enabled = false;
			this.S2.Enabled = false;
			this.S3.Enabled = false;
			this.ddlChildSchool.Enabled = false;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x000C2818 File Offset: 0x000C0A18
		public string SelectDept(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return "";
			}
			if (!id.Equals("0"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				DataTable dataTable = this.bllDept.GetList(0, "ColumnId=" + id, "OrderId").Tables[0];
				stringBuilder.Append("[");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow[0],
						"\",\"DeptName\":\"",
						dataRow[1],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
			return "";
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000C2950 File Offset: 0x000C0B50
		private void SyncDeptToOtherSystem(string action, string preDeptName, YunEdu.Model.JC_Department model)
		{
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.Model.OAuth_Config modelByDomain = oauth_Config.GetModelByDomain(base.Request.Url.Authority.ToLower());
			if (modelByDomain != null)
			{
				YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
				DataSet list = oauth_WebSites.GetList("ConfigID='" + modelByDomain.ConfigID + "' and SiteName='JCJS'");
				if (list.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
					var value = new
					{
						oauth_WebSites2.AppKey,
						oauth_WebSites2.AppSecret
					};
					string text = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					string siteDomain = oauth_WebSites2.SiteDomain;
					if (siteDomain != "")
					{
						string url = string.Concat(new string[]
						{
							siteDomain,
							siteDomain.EndsWith("/") ? "" : "/",
							"api/Dept.ashx?action=",
							action,
							"&access_token=",
							text
						});
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("DeptName", model.DeptName);
						dictionary.Add("ParentName", (model.ParentId.Value == 0) ? "0" : this.bllDept.GetModel(model.ParentId.Value).DeptName);
						dictionary.Add("ColumnId", model.ColumnId);
						dictionary.Add("Columnpath", model.Columnpath);
						dictionary.Add("DeptPhone", model.DeptPhone);
						dictionary.Add("DeptDesc", model.DeptDesc);
						dictionary.Add("OrderId", model.OrderId);
						dictionary.Add("PreDeptName", preDeptName);
						try
						{
							CommonHttpUtility.HttpPost<string>(url, JsonConvert.SerializeObject(dictionary));
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x000C2B68 File Offset: 0x000C0D68
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string empty = string.Empty;
			int value = 99;
			int.TryParse(this.txtOrder.Text, out value);
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
			bool flag = false;
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelDept = this.bllDept.GetModel(Convert.ToInt32(this.hidDeptId.Value));
				string deptName = this.modelDept.DeptName;
			}
			if (this.modelDept != null && model != null)
			{
				this.modelDept.DeptName = this.txtDeptName.Text.Trim();
				this.modelDept.ParentId = new int?((string.IsNullOrEmpty(this.hidParentId.Value) || this.hidParentId.Value == "0") ? 0 : Convert.ToInt32(this.hidParentId.Value));
				this.modelDept.ColumnId = new int?(model.ColumnID);
				this.modelDept.Columnpath = model.ColumnPath;
				this.modelDept.DeptPhone = this.txtDeptPhone.Text.Trim();
				this.modelDept.DeptDesc = this.txtDeptDesc.Text.Trim();
				this.modelDept.ChildsNum = new int?(Convert.ToInt32(this.hidChildsNum.Value));
				this.modelDept.OrderId = new int?(value);
				if (this._action == CodeTable.ActionType.Add.ToString())
				{
					this.modelDept.ChildsNum = new int?(0);
					flag = this.bllDept.Add(this.modelDept);
					if (flag)
					{
					}
				}
				else if (this._action == CodeTable.ActionType.Edit.ToString())
				{
					this.modelDept.ID = Convert.ToInt32(this.hidDeptId.Value);
					flag = this.bllDept.Update(this.modelDept);
				}
				if (flag)
				{
					string text = "true";
					MessageBox.Show(this, "保存成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "a01", string.Concat(new string[]
					{
						"<script>CloseWindow('",
						this.modelDept.DeptName,
						"','",
						text,
						"');</script>"
					}));
					return;
				}
				MessageBox.Show(this.Page, "保存失败!");
			}
		}

		// Token: 0x040010B9 RID: 4281
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040010BA RID: 4282
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040010BB RID: 4283
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040010BC RID: 4284
		private string _action = CodeTable.ActionType.Add.ToString();

		// Token: 0x040010BD RID: 4285
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x040010BE RID: 4286
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040010BF RID: 4287
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040010C0 RID: 4288
		private string strMenuId;

		// Token: 0x040010C1 RID: 4289
		protected HtmlForm form1;

		// Token: 0x040010C2 RID: 4290
		protected Panel pnlAdminTop;

		// Token: 0x040010C3 RID: 4291
		protected DropDownList S1;

		// Token: 0x040010C4 RID: 4292
		protected DropDownList S2;

		// Token: 0x040010C5 RID: 4293
		protected DropDownList S3;

		// Token: 0x040010C6 RID: 4294
		protected DropDownList ddlChildSchool;

		// Token: 0x040010C7 RID: 4295
		protected CustomValidator CustomValidator1;

		// Token: 0x040010C8 RID: 4296
		protected HiddenField hidSchoolId;

		// Token: 0x040010C9 RID: 4297
		protected TextBox txtDeptName;

		// Token: 0x040010CA RID: 4298
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040010CB RID: 4299
		protected DropDownList ddlDepts;

		// Token: 0x040010CC RID: 4300
		protected TextBox txtDeptPhone;

		// Token: 0x040010CD RID: 4301
		protected TextBox txtDeptDesc;

		// Token: 0x040010CE RID: 4302
		protected TextBox txtOrder;

		// Token: 0x040010CF RID: 4303
		protected HiddenField hidParentId;

		// Token: 0x040010D0 RID: 4304
		protected HiddenField hidDeptId;

		// Token: 0x040010D1 RID: 4305
		protected HiddenField hidChildsNum;

		// Token: 0x040010D2 RID: 4306
		protected Button btnSubmit;
	}
}
