using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000091 RID: 145
	public class JC_TeacherHonors : AdminCommonJC
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00046DE8 File Offset: 0x00044FE8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.RoleLevel.Contains(4.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				this.btnSubmit.Visible = false;
			}
			bool flag2 = base.Request.QueryString["ID"] != null;
			if (flag2)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			else
			{
				MessageBox.ShowAndRedirect(this, "信息有误!", "JC_TeacherHonors_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				try
				{
					this.Show();
				}
				catch (Exception)
				{
					MessageBox.Show(this, "信息初始化失败!");
				}
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00046F24 File Offset: 0x00045124
		private void Show()
		{
			this.model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
			bool flag = this.model != null;
			if (flag)
			{
				this.lblHonors.Text = this.model.AwardsName;
				this.lblToUnit.Text = this.model.ToAwardsUnit;
				this.lblAwardsDate.Text = this.model.AwardsDate.ToString();
				this.lblAwardsDesc.Text = this.model.AwardsDesc;
				this.lblTeacher.Text = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.model.TeacherNo).TName;
				bool flag2 = this.dllDic.GetModelList(string.Format("DictTypeId=20 and DictValue='{0}'", this.model.TypeCode)).Count != 0;
				if (flag2)
				{
					this.lblType.Text = this.dllDic.GetModelList(string.Format("DictTypeId=20 and DictValue='{0}'", this.model.TypeCode))[0].DictText;
				}
				bool flag3 = this.dllDic.GetModelList(string.Format("DictTypeId=22 and DictValue='{0}'", this.model.LeveCode)).Count != 0;
				if (flag3)
				{
					this.lblLevel.Text = this.dllDic.GetModelList(string.Format("DictTypeId=22 and DictValue='{0}'", this.model.LeveCode))[0].DictText;
				}
				bool flag4 = this.dllDic.GetModelList(string.Format("DictTypeId=23 and DictValue='{0}'", this.model.RankCode)).Count != 0;
				if (flag4)
				{
					this.lblRank.Text = this.dllDic.GetModelList(string.Format("DictTypeId=23 and DictValue='{0}'", this.model.RankCode))[0].DictText;
				}
				string[] array = this.bllAreas.GetModel(int.Parse(this.model.ColumnID.ToString())).ColumnPath.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries);
				this.lblSchool.Text = string.Concat(new string[]
				{
					this.bllAreas.GetModel(int.Parse(array[1])).AreaName,
					" ",
					this.bllAreas.GetModel(int.Parse(array[2])).AreaName,
					" ",
					this.bllAreas.GetModel(int.Parse(array[3])).AreaName
				});
				DataTable dataTable = this.bllAttachment.GetList(string.Format("HonorCode='{0}'", this.model.ID)).Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				bool flag5 = dataTable.Rows.Count != 0;
				if (flag5)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						StringBuilder stringBuilder2 = stringBuilder;
						string str = "    <li class=\"myli\" id=\"";
						object obj2 = dataRow["FilePath"];
						stringBuilder2.Append(str + ((obj2 != null) ? obj2.ToString() : null) + "\">");
						StringBuilder stringBuilder3 = stringBuilder;
						string[] array2 = new string[5];
						array2[0] = "    <a href=\"";
						int num = 1;
						object obj3 = dataRow["FilePath"];
						array2[num] = ((obj3 != null) ? obj3.ToString() : null);
						array2[2] = "\" target=\"_blank\"><img style=\"border:3px solid rgba(221, 221, 221, 1);\" src=\"";
						int num2 = 3;
						object obj4 = dataRow["FilePath"];
						array2[num2] = ((obj4 != null) ? obj4.ToString() : null);
						array2[4] = "\" class=\"myimg\"/></a>";
						stringBuilder3.Append(string.Concat(array2));
						stringBuilder.Append("    </li>");
					}
				}
				this.pics.InnerHtml = stringBuilder.ToString();
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00047330 File Offset: 0x00045530
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
			bool flag = this.model != null;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.model.IsPassSchool = true;
					this.model.SchoolPassTime = new DateTime?(DateTime.Now);
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(3.ToString());
					if (flag3)
					{
						bool isPassSchool = this.model.IsPassSchool;
						if (!isPassSchool)
						{
							MessageBox.Show(this, "此荣誉需先通过学校审核!");
							return;
						}
						this.model.IsPassCounty = true;
						this.model.CountyPassTime = new DateTime?(DateTime.Now);
					}
					else
					{
						bool flag4 = base.RoleLevel.Contains(2.ToString());
						if (flag4)
						{
							bool isPassCounty = this.model.IsPassCounty;
							if (!isPassCounty)
							{
								MessageBox.Show(this, "此荣誉需先通过县级审核!");
								return;
							}
							this.model.IsPassCity = true;
							this.model.CitylPassTime = new DateTime?(DateTime.Now);
						}
						else
						{
							bool flag5 = base.RoleLevel.Contains(1.ToString());
							if (flag5)
							{
								bool isPassCity = this.model.IsPassCity;
								if (!isPassCity)
								{
									MessageBox.Show(this, "此荣誉需先通过市级审核!");
									return;
								}
								this.model.IsPassProvince = true;
								this.model.ProvincePassTime = new DateTime?(DateTime.Now);
							}
						}
					}
				}
				bool flag6 = (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && this.bllHonors.Update(this.model);
				if (flag6)
				{
					MessageBox.ShowAndRedirect(this, "审核通过!", "JC_TeacherHonors_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
				}
				else
				{
					MessageBox.Show(this, "审核失败!");
				}
			}
			else
			{
				MessageBox.Show(this, "审核信息错误,审核失败!");
			}
		}

		// Token: 0x04000830 RID: 2096
		private string id = string.Empty;

		// Token: 0x04000831 RID: 2097
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000832 RID: 2098
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000833 RID: 2099
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000834 RID: 2100
		private YunEdu.Model.JC_TeacherHonors model = new YunEdu.Model.JC_TeacherHonors();

		// Token: 0x04000835 RID: 2101
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04000836 RID: 2102
		private YunEdu.BLL.JC_TeacherHonors bllHonors = new YunEdu.BLL.JC_TeacherHonors();

		// Token: 0x04000837 RID: 2103
		protected HtmlForm form1;

		// Token: 0x04000838 RID: 2104
		protected Label lblHonors;

		// Token: 0x04000839 RID: 2105
		protected Label lblSchool;

		// Token: 0x0400083A RID: 2106
		protected Label lblTeacher;

		// Token: 0x0400083B RID: 2107
		protected Label lblType;

		// Token: 0x0400083C RID: 2108
		protected Label lblLevel;

		// Token: 0x0400083D RID: 2109
		protected Label lblRank;

		// Token: 0x0400083E RID: 2110
		protected Label lblToUnit;

		// Token: 0x0400083F RID: 2111
		protected Label lblAwardsDate;

		// Token: 0x04000840 RID: 2112
		protected HtmlGenericControl pics;

		// Token: 0x04000841 RID: 2113
		protected Label lblAwardsDesc;

		// Token: 0x04000842 RID: 2114
		protected Button btnSubmit;
	}
}
