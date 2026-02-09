using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x0200001B RID: 27
	public class ZB_Project_Add_DeviceInfo : AdminCommonJC
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00009BC4 File Offset: 0x00007DC4
		protected void Page_Load(object sender, EventArgs e)
		{
			this._strId = base.Request.QueryString["id"];
			this._type = base.Request.QueryString["type"];
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.model_Project = this.bll_Project.GetModel(new Guid(this._strId));
				if (this.model_Project != null)
				{
					if (this.model_Project.DeliveryMethod == 0.ToString())
					{
						this._DeliveryMethod = "school";
						this.AreasBind();
					}
					else
					{
						this._DeliveryMethod = "county";
					}
				}
				if (!(this._type == "Add"))
				{
					if (this._type == "Edit")
					{
						this._DeliveryId = base.Request.QueryString["DeliveryId"];
						this.isHandTr.Style.Add("display", "none");
						this.tr_Num.Style.Add("display", "none");
						this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(this._DeliveryId));
						if (this.modelDeviceInfo != null)
						{
							this.txtName.Text = this.modelDeviceInfo.DeviceName;
							this.txtDevicePrice.Text = this.modelDeviceInfo.DevicePrice.ToString();
							if (this._DeliveryMethod == "school")
							{
								this.hidSchoolId.Value = this.modelDeviceInfo.ColumnId.ToString();
								this.AreasBind();
								int value = this.modelDeviceInfo.SiteId.Value;
								this.HiddenFieldSite.Value = value.ToString();
								if (this.bllSiteInfo.GetModel(value) != null)
								{
									this.citySelSite.Value = this.bllSiteInfo.GetModel(value).SiteName;
								}
							}
							int value2 = this.modelDeviceInfo.ModelId.Value;
							int value3 = this.modelDeviceInfo.TypeId.Value;
							this.hidBrandId.Value = value2.ToString();
							this.HiddenFieldType.Value = value3.ToString();
							this.modelTypeInfo = this.bllTypeInfo.GetModel(Convert.ToInt32(this.modelDeviceInfo.TypeId));
							if (this.modelTypeInfo != null)
							{
								this.ddlStage.SelectedValue = this.modelTypeInfo.EduStageCode;
							}
							if (this.bllBrandInfo.GetModel(value2) != null)
							{
								this.citySel.Value = this.bllBrandInfo.GetModel(value2).BrandName;
							}
							if (this.bllTypeInfo.GetModel(value3) != null)
							{
								this.citySelType.Value = this.bllTypeInfo.GetModel(value3).TypeName;
							}
							if (!string.IsNullOrEmpty(this.modelDeviceInfo.EquipTime.ToString()))
							{
								this.txtStartTime.Text = this.modelDeviceInfo.EquipTime.Value.ToString("yyyy-MM-dd", DateTimeFormatInfo.InvariantInfo);
							}
							this.txtScore.Text = this.modelDeviceInfo.GuaranteeMonth.ToString();
							this.txtEquipNo.Text = this.modelDeviceInfo.EquipNo;
							this.lblQRCodeNo.Text = this.modelDeviceInfo.QRCodeNo;
						}
					}
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00009FD4 File Offset: 0x000081D4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.checkData())
			{
				this.model_Project = this.bll_Project.GetModel(new Guid(this._strId));
				int num = 0;
				DateTime value = DateTime.Now;
				if (int.TryParse(this.txtScore.Text, out num))
				{
					int months = int.Parse(this.txtScore.Text);
					if (!string.IsNullOrEmpty(this.txtStartTime.Text))
					{
						value = Convert.ToDateTime(this.txtStartTime.Text).AddMonths(months);
					}
					else
					{
						value = default(DateTime);
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请填写正确的时间格式!');</script>");
				}
				string sitePath = string.Empty;
				if (!string.IsNullOrEmpty(this.HiddenFieldSite.Value))
				{
					WXZB.BLL.ZB_SiteInfo zb_SiteInfo = new WXZB.BLL.ZB_SiteInfo();
					sitePath = zb_SiteInfo.GetModel(int.Parse(this.HiddenFieldSite.Value)).SitePath;
				}
				else
				{
					sitePath = "";
				}
				string s = string.Empty;
				if (!string.IsNullOrEmpty(this.HiddenFieldType.Value))
				{
					s = this.HiddenFieldType.Value.ToString();
				}
				else
				{
					sitePath = "";
				}
				string s2 = string.Empty;
				if (!string.IsNullOrEmpty(this.hidBrandId.Value))
				{
					s2 = this.hidBrandId.Value.ToString();
				}
				else
				{
					sitePath = "";
				}
				string deviceCode = string.Empty;
				if (!string.IsNullOrEmpty(this.txtIsHand.Text))
				{
					if (this.bllDeviceInfo.GetList("DeviceCode = '" + this.txtIsHand.Text + "'").Tables[0].Rows.Count > 0)
					{
						MessageBox.Show(this, "装备编号与现有重复，请重新填写！");
						this.txtIsHand.Text = "";
						return;
					}
					deviceCode = this.txtIsHand.Text;
				}
				else
				{
					deviceCode = this.getDeviceCode();
				}
				string value2 = base.modelAreaUser.ColumnID.ToString();
				string columnPath = base.modelAreaUser.ColumnPath;
				if (this.model_Project.DeliveryMethod == 0.ToString())
				{
					value2 = this.hidSchoolId.Value;
					this.modelBM = this.bllBM.GetModel(Convert.ToInt32(value2));
					if (this.modelBM != null)
					{
						columnPath = this.modelBM.ColumnPath;
					}
				}
				if (!string.IsNullOrEmpty(this.txtIsHandItem.Text))
				{
					int num2 = int.Parse(this.txtIsHandItem.Text);
					for (int i = 0; i < num2; i++)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(this.txtName.Text + (i + 1).ToString());
						string deviceName = stringBuilder.ToString();
						WXZB.Model.ZB_DeviceInfo zb_DeviceInfo = new WXZB.Model.ZB_DeviceInfo();
						zb_DeviceInfo.Id = Guid.NewGuid();
						zb_DeviceInfo.DevicePrice = new decimal?(Convert.ToDecimal(this.txtDevicePrice.Text));
						zb_DeviceInfo.DeviceCode = this.getDeviceCode();
						zb_DeviceInfo.DeviceName = deviceName;
						zb_DeviceInfo.ModelId = new int?(int.Parse(s2));
						zb_DeviceInfo.TypeId = new int?(int.Parse(s));
						zb_DeviceInfo.ColumnId = new int?(Convert.ToInt32(value2));
						zb_DeviceInfo.ColumnPath = columnPath;
						if (!string.IsNullOrEmpty(this.HiddenFieldSite.Value))
						{
							zb_DeviceInfo.SiteId = new int?(int.Parse(this.HiddenFieldSite.Value));
						}
						zb_DeviceInfo.SitePath = sitePath;
						zb_DeviceInfo.EquipTime = new DateTime?(Convert.ToDateTime(this.txtStartTime.Text));
						zb_DeviceInfo.GuaranteeMonth = new int?(int.Parse(this.txtScore.Text));
						zb_DeviceInfo.GuaranteePeriod = new DateTime?(value);
						zb_DeviceInfo.CreateTime = new DateTime?(DateTime.Now);
						zb_DeviceInfo.CreateUser = base.modelAreaUser.UserId;
						if (this.model_Project != null)
						{
							this.model_Fun = this.bll_Fun.GetModelByDictValue(Convert.ToInt32(this.model_Project.FundingSourceId), base.modelAreaUser.ColumnID);
							if (this.model_Fun != null)
							{
								zb_DeviceInfo.MoneyPlace = this.model_Fun.DictText;
								zb_DeviceInfo.IsSubmitCountry = this.model_Fun.IsSubmitCountry;
							}
						}
						zb_DeviceInfo.DeviceState = new int?(0);
						zb_DeviceInfo.EquipNo = this.txtEquipNo.Text.Trim();
						if (this.model_Project != null)
						{
							zb_DeviceInfo.Supplier = this.model_Project.Supplier;
							zb_DeviceInfo.ProjectId = this.model_Project.Id;
						}
						zb_DeviceInfo.WLStatus = 0.ToString();
						if (!this.bllDeviceInfo.Add(zb_DeviceInfo))
						{
							throw new Exception("批量新增失败!请重试");
						}
					}
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!'); ColseWindow();</script>");
				}
				else if (this._type == "Add")
				{
					this.GetInfos();
					this.modelDeviceInfo.DeviceCode = deviceCode;
					this.modelDeviceInfo.SitePath = sitePath;
					this.modelDeviceInfo.GuaranteePeriod = new DateTime?(value);
					this.modelDeviceInfo.ColumnId = new int?(Convert.ToInt32(value2));
					this.modelDeviceInfo.ColumnPath = columnPath;
					this.modelDeviceInfo.WLStatus = 0.ToString();
					if (this.model_Project != null)
					{
						this.modelDeviceInfo.ProjectId = this.model_Project.Id;
					}
					this.modelDeviceInfo.Id = Guid.NewGuid();
					if (this.bllDeviceInfo.Add(this.modelDeviceInfo))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!'); ColseWindow();</script>");
					}
				}
				else if (this._type == "Edit")
				{
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(base.Request.QueryString["DeliveryId"].ToString()));
					if (this.modelDeviceInfo != null)
					{
						this.GetInfos();
						this.modelDeviceInfo.SitePath = sitePath;
						this.modelDeviceInfo.GuaranteePeriod = new DateTime?(value);
						this.modelDeviceInfo.ColumnId = new int?(Convert.ToInt32(value2));
						this.modelDeviceInfo.ColumnPath = columnPath;
						this.modelDeviceInfo.WLStatus = 0.ToString();
						if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功!'); ColseWindow();</script>");
						}
					}
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000A778 File Offset: 0x00008978
		public void GetInfos()
		{
			this.modelDeviceInfo.DevicePrice = new decimal?(Convert.ToDecimal(this.txtDevicePrice.Text));
			this.modelDeviceInfo.DeviceName = this.txtName.Text;
			if (!string.IsNullOrEmpty(this.hidBrandId.Value))
			{
				this.modelDeviceInfo.ModelId = new int?(int.Parse(this.hidBrandId.Value));
			}
			if (!string.IsNullOrEmpty(this.HiddenFieldType.Value))
			{
				this.modelDeviceInfo.TypeId = new int?(int.Parse(this.HiddenFieldType.Value));
			}
			if (!string.IsNullOrEmpty(this.HiddenFieldSite.Value))
			{
				this.modelDeviceInfo.SiteId = new int?(int.Parse(this.HiddenFieldSite.Value));
			}
			this.modelDeviceInfo.EquipTime = new DateTime?(Convert.ToDateTime(this.txtStartTime.Text));
			this.modelDeviceInfo.GuaranteeMonth = new int?(int.Parse(this.txtScore.Text));
			this.modelDeviceInfo.CreateTime = new DateTime?(DateTime.Now);
			this.modelDeviceInfo.CreateUser = base.modelAreaUser.UserId;
			if (this.model_Project != null)
			{
				this.model_Fun = this.bll_Fun.GetModelByDictValue(Convert.ToInt32(this.model_Project.FundingSourceId), base.modelAreaUser.ColumnID);
				if (this.model_Fun != null)
				{
					this.modelDeviceInfo.MoneyPlace = this.model_Fun.DictText;
					this.modelDeviceInfo.IsSubmitCountry = this.model_Fun.IsSubmitCountry;
				}
				this.modelDeviceInfo.Supplier = this.model_Project.Supplier;
			}
			this.modelDeviceInfo.DeviceState = new int?(0);
			this.modelDeviceInfo.EquipNo = this.txtEquipNo.Text.Trim();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000A994 File Offset: 0x00008B94
		private string getDeviceCode()
		{
			string result = string.Empty;
			string value = this.HiddenFieldType.Value;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			DataTable dataTable = this.bllDeviceInfo.GetList(1, "TypeId like '" + value + "%'", "DeviceCode desc").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				int num = int.Parse(dataTable.Rows[0]["DeviceCode"].ToString());
				result = (num + 1).ToString();
			}
			else
			{
				result = stringBuilder.Append("00000").ToString();
			}
			return result;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000AA54 File Offset: 0x00008C54
		private bool checkData()
		{
			DateTime now = DateTime.Now;
			bool result;
			if (DateTime.TryParse(this.txtStartTime.Text, out now))
			{
				decimal num = 0m;
				if (decimal.TryParse(this.txtDevicePrice.Text, out num))
				{
					int num2;
					if (int.TryParse(this.txtScore.Text, out num2))
					{
						bool flag = true;
						result = flag;
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('\"保修月份\"请填写正确数字!');</script>");
						result = false;
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('\"设备价格\"请填写正确数字!');</script>");
					result = false;
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请填写正确的时间格式!');</script>");
				result = false;
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000AB44 File Offset: 0x00008D44
		private void AreasBind()
		{
			DataTable dataTable = new DataTable();
			if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				this.modelBM = this.bllBM.GetModel(int.Parse(this.hidSchoolId.Value));
				dataTable = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(this.hidSchoolId.Value, base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear).Tables[0];
			}
			else if (!base.IsPostBack)
			{
				this.modelBM = base.modelAreaUser;
			}
			string[] array = new string[0];
			if (this.modelBM.ColumnPath != null)
			{
				array = this.modelBM.ColumnPath.Split(new char[]
				{
					'|'
				});
			}
			if (base.modelAreaUser.ColumnDepth == 2)
			{
				this.ddlCity.Enabled = false;
			}
			else if (base.modelAreaUser.ColumnDepth == 3)
			{
				this.ddlCity.Enabled = (this.ddlCounty.Enabled = false);
			}
			else if (base.modelAreaUser.ColumnDepth == 4)
			{
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.ddlCity.Enabled = (this.ddlCounty.Enabled = (this.ddlSchool.Enabled = false));
			}
			else if (base.modelAreaUser.ColumnDepth == 5)
			{
				this.ddlCity.Enabled = (this.ddlCounty.Enabled = (this.ddlSchool.Enabled = (this.ddlChildSchool.Enabled = false)));
			}
			switch (this.modelBM.ColumnDepth)
			{
			case 1:
				this.bllBM.BindAreaDropDown(this.ddlCity, array[0], true, "", "地市", "", false);
				break;
			case 2:
				this.bllBM.BindAreaDropDown(this.ddlCity, array[0], true, array[1], "地市", "", false);
				this.bllBM.BindAreaDropDown(this.ddlCounty, array[1], true, "", "市辖区(县)", "", false);
				break;
			case 3:
				this.bllBM.BindAreaDropDown(this.ddlCity, array[0], true, array[1], "地市", "", false);
				this.bllBM.BindAreaDropDown(this.ddlCounty, array[1], true, array[2], "选择市辖区(县)", "", false);
				this.bllBM.BindAreaDropDown(this.ddlSchool, array[2], true, "", "学校", "", false);
				break;
			case 4:
				this.bllBM.BindAreaDropDown(this.ddlCity, array[0], true, array[1], "地市", "", false);
				this.bllBM.BindAreaDropDown(this.ddlCounty, array[1], true, array[2], "选择市辖区(县)", "", false);
				this.bllBM.BindAreaDropDown(this.ddlSchool, array[2], true, array[3], "请选择学校", "", false);
				this.bllBM.BindAreaDropDown(this.ddlChildSchool, array[3], true, "", "请选择附属学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.ddlSchool.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
					}
				}
				else
				{
					this.ddlChildSchool.Visible = false;
				}
				break;
			case 5:
				this.bllBM.BindAreaDropDown(this.ddlCity, array[0], true, array[1], "地市", "", false);
				this.bllBM.BindAreaDropDown(this.ddlCounty, array[1], true, array[2], "选择市辖区(县)", "", false);
				this.bllBM.BindAreaDropDown(this.ddlSchool, array[2], true, array[3], "请选择学校", "", false);
				this.bllBM.BindAreaDropDown(this.ddlChildSchool, array[3], true, array[4], "请选择附属学校", "", false);
				break;
			}
		}

		// Token: 0x0400010D RID: 269
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400010E RID: 270
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400010F RID: 271
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000110 RID: 272
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000111 RID: 273
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000112 RID: 274
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000113 RID: 275
		private WXZB.BLL.ZB_Funding_Sources bll_Fun = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x04000114 RID: 276
		private WXZB.Model.ZB_Funding_Sources model_Fun = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x04000115 RID: 277
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x04000116 RID: 278
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x04000117 RID: 279
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000118 RID: 280
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000119 RID: 281
		public string _strId;

		// Token: 0x0400011A RID: 282
		public string _DeliveryMethod;

		// Token: 0x0400011B RID: 283
		public string _type;

		// Token: 0x0400011C RID: 284
		public string _DeliveryId;

		// Token: 0x0400011D RID: 285
		protected HtmlForm form1;

		// Token: 0x0400011E RID: 286
		protected HtmlInputHidden inrwid;

		// Token: 0x0400011F RID: 287
		protected HtmlInputHidden inOwner;

		// Token: 0x04000120 RID: 288
		protected TextBox txtName;

		// Token: 0x04000121 RID: 289
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x04000122 RID: 290
		protected TextBox txtDevicePrice;

		// Token: 0x04000123 RID: 291
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000124 RID: 292
		protected DropDownList ddlCity;

		// Token: 0x04000125 RID: 293
		protected DropDownList ddlCounty;

		// Token: 0x04000126 RID: 294
		protected DropDownList ddlSchool;

		// Token: 0x04000127 RID: 295
		protected DropDownList ddlChildSchool;

		// Token: 0x04000128 RID: 296
		protected HiddenField hidSchoolId;

		// Token: 0x04000129 RID: 297
		protected DropDownList ddlStage;

		// Token: 0x0400012A RID: 298
		protected HtmlInputText citySelSite;

		// Token: 0x0400012B RID: 299
		protected HtmlInputText citySel;

		// Token: 0x0400012C RID: 300
		protected HtmlInputText citySelType;

		// Token: 0x0400012D RID: 301
		protected TextBox txtStartTime;

		// Token: 0x0400012E RID: 302
		protected TextBox txtScore;

		// Token: 0x0400012F RID: 303
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000130 RID: 304
		protected TextBox txtEquipNo;

		// Token: 0x04000131 RID: 305
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000132 RID: 306
		protected Label lblQRCodeNo;

		// Token: 0x04000133 RID: 307
		protected HtmlTableRow tr_Num;

		// Token: 0x04000134 RID: 308
		protected TextBox txtIsHand;

		// Token: 0x04000135 RID: 309
		protected HtmlTableRow isHandTr;

		// Token: 0x04000136 RID: 310
		protected TextBox txtIsHandItem;

		// Token: 0x04000137 RID: 311
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04000138 RID: 312
		protected Button btnSubmit;

		// Token: 0x04000139 RID: 313
		protected Button btnExit;

		// Token: 0x0400013A RID: 314
		protected HiddenField hidBrandId;

		// Token: 0x0400013B RID: 315
		protected HiddenField HiddenFieldType;

		// Token: 0x0400013C RID: 316
		protected HiddenField HiddenFieldSite;
	}
}
