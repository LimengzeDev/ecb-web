using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B4 RID: 436
	public class JC_UserTimeTable_edit : AdminCommonJC
	{
		// Token: 0x06000C9C RID: 3228 RVA: 0x00115188 File Offset: 0x00113388
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.DropBind();
				if (string.IsNullOrEmpty(this.id) && base.RoleLevel.Contains(7.ToString()))
				{
					this.id = new YunEdu.BLL.JC_UserTimeTable().GetCurrentTermByTableID(base.UserId);
					DataSet currentTerm = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(base.modelAreaUser.ColumnID.ToString());
					if (currentTerm.Tables[0].Rows.Count > 0)
					{
						this.divStudent.InnerText = currentTerm.Tables[0].Rows[0]["FullTermName"].ToString();
					}
					HtmlGenericControl htmlGenericControl = this.divStudent;
					htmlGenericControl.InnerText += " 我的选修课程";
					this.divStudent.Style["font-weight"] = "bold";
					this.divStudent.Style["font-size"] = "15pt";
					this.divUC.Style["display"] = "none";
					this.hdStudentList.Value = base.UserId;
				}
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show();
					this._isEdit = 1;
				}
				base.ClientScript.RegisterStartupScript(base.GetType(), "", "<script defer>var _isEdit=" + this._isEdit + ";</script>");
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00115348 File Offset: 0x00113548
		private void DropBind()
		{
			this.UC_GetAreaList.DefaultTerm = true;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00115358 File Offset: 0x00113558
		private void Show()
		{
			this.modelutt = this.bllutt.GetModel(new Guid(this.id));
			this.UC_GetAreaList.IsTerm = true;
			this.UC_GetAreaList.TermValue = this.modelutt.TermID.ToString();
			this.UC_GetAreaList.ClassValue = this.modelutt.ClassID.ToString();
			this.hdStudentList.Value = this.modelutt.UserID.ToString();
			string text = "";
			string text2 = "";
			foreach (object obj in this.bllutt.GetList(string.Concat(new object[]
			{
				"TermID='",
				this.modelutt.TermID,
				"' and UserID='",
				this.modelutt.UserID,
				"'"
			})).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				for (int i = 1; i < 13; i++)
				{
					if (dataRow["Class" + i].ToString() != "00000000-0000-0000-0000-000000000000")
					{
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							dataRow["Weekday"].ToString(),
							"|",
							i,
							"|",
							dataRow["Class" + i].ToString(),
							","
						});
						object obj3 = text2;
						text2 = string.Concat(new object[]
						{
							obj3,
							"dropSubject",
							dataRow["Weekday"].ToString(),
							i,
							","
						});
					}
				}
			}
			this.hdElectiveCourses.Value = text;
			this.hdElectiveSelect.Value = text2;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x001155DC File Offset: 0x001137DC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string url = "JC_UserTimetable_list.aspx?MenuId=" + base.Request.QueryString["MenuId"];
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.hdStudentList.Value = base.UserId;
				url = "JC_UserTimetable_edit.aspx?MenuId=" + base.Request.QueryString["MenuId"];
			}
			this.Add();
			MessageBox.ShowAndRedirect(this, "保存成功！", url);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00115664 File Offset: 0x00113864
		private void Add()
		{
			this.modelArea = this.bllArea.GetModel(int.Parse(this.UC_GetAreaList.SchoolValue));
			for (int i = 0; i < this.hdStudentList.Value.Split(new char[]
			{
				','
			}).Length; i++)
			{
				string text = this.hdStudentList.Value.Split(new char[]
				{
					','
				})[i];
				if (!string.IsNullOrWhiteSpace(text))
				{
					string[] array = this.hdElectiveCourses.Value.Split(new char[]
					{
						','
					});
					for (int j = 0; j < array.Length; j++)
					{
						try
						{
							string[] array2 = array[j].Split(new char[]
							{
								'|'
							});
							if (array2.Length == 3)
							{
								string text2 = array2[0];
								string text3 = array2[1];
								Guid ecid = new Guid(array2[2]);
								if (this.bllutt.GetRecordCount("UserID='" + text + "' and Weekday=" + text2) > 0)
								{
									this.modelutt = this.bllutt.GetModelList("UserID='" + text + "' and Weekday=" + text2)[0];
									this._isEdit = 1;
								}
								else
								{
									this.modelutt = new YunEdu.Model.JC_UserTimeTable();
									this._isEdit = 0;
								}
								this.modelutt.UserID = new Guid(text);
								this.modelutt.StudentCode = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelutt.UserID).StudentCode;
								this.modelutt.SchoolColumnID = new int?(this.modelArea.ColumnID);
								this.modelutt.SchoolColumnPath = this.modelArea.ColumnPath;
								this.modelutt.GradeID = Guid.Parse(this.UC_GetAreaList.GradeValue);
								this.modelutt.ClassID = Guid.Parse(this.UC_GetAreaList.ClassValue);
								this.modelutt.TermID = Guid.Parse(this.UC_GetAreaList.TermValue);
								this.modelutt.SchoolYear = base.ModelTermInfos(this.UC_GetAreaList.SchoolValue).SchoolYear;
								this.modelutt.Weekday = text2;
								string key;
								switch (key = text3)
								{
								case "1":
									this.modelutt.Class1 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 1, this.modelutt);
									break;
								case "2":
									this.modelutt.Class2 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 2, this.modelutt);
									break;
								case "3":
									this.modelutt.Class3 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 3, this.modelutt);
									break;
								case "4":
									this.modelutt.Class4 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 4, this.modelutt);
									break;
								case "5":
									this.modelutt.Class5 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 5, this.modelutt);
									break;
								case "6":
									this.modelutt.Class6 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 6, this.modelutt);
									break;
								case "7":
									this.modelutt.Class7 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 7, this.modelutt);
									break;
								case "8":
									this.modelutt.Class8 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 8, this.modelutt);
									break;
								case "9":
									this.modelutt.Class9 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 9, this.modelutt);
									break;
								case "10":
									this.modelutt.Class10 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 10, this.modelutt);
									break;
								case "11":
									this.modelutt.Class11 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 11, this.modelutt);
									break;
								case "12":
									this.modelutt.Class12 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 12, this.modelutt);
									break;
								}
								if (this._isEdit == 0)
								{
									this.bllutt.Add(this.modelutt);
								}
								else
								{
									this.bllutt.Delete(this.modelutt.UserID, this.modelutt.TermID);
									this.bllutt.Add(this.modelutt);
								}
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		// Token: 0x04001B02 RID: 6914
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001B03 RID: 6915
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001B04 RID: 6916
		private YunEdu.BLL.JC_UserTimeTable bllutt = new YunEdu.BLL.JC_UserTimeTable();

		// Token: 0x04001B05 RID: 6917
		private YunEdu.Model.JC_UserTimeTable modelutt = new YunEdu.Model.JC_UserTimeTable();

		// Token: 0x04001B06 RID: 6918
		private string id = string.Empty;

		// Token: 0x04001B07 RID: 6919
		public string SubjectData = "''";

		// Token: 0x04001B08 RID: 6920
		private int _isEdit;

		// Token: 0x04001B09 RID: 6921
		protected HtmlForm form1;

		// Token: 0x04001B0A RID: 6922
		protected HtmlGenericControl divUC;

		// Token: 0x04001B0B RID: 6923
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001B0C RID: 6924
		protected HiddenField hdStudentList;

		// Token: 0x04001B0D RID: 6925
		protected HtmlGenericControl divStudent;

		// Token: 0x04001B0E RID: 6926
		protected DropDownList dropSubject11;

		// Token: 0x04001B0F RID: 6927
		protected DropDownList dropSubject21;

		// Token: 0x04001B10 RID: 6928
		protected DropDownList dropSubject31;

		// Token: 0x04001B11 RID: 6929
		protected DropDownList dropSubject41;

		// Token: 0x04001B12 RID: 6930
		protected DropDownList dropSubject51;

		// Token: 0x04001B13 RID: 6931
		protected DropDownList dropSubject61;

		// Token: 0x04001B14 RID: 6932
		protected DropDownList dropSubject71;

		// Token: 0x04001B15 RID: 6933
		protected DropDownList dropSubject12;

		// Token: 0x04001B16 RID: 6934
		protected DropDownList dropSubject22;

		// Token: 0x04001B17 RID: 6935
		protected DropDownList dropSubject32;

		// Token: 0x04001B18 RID: 6936
		protected DropDownList dropSubject42;

		// Token: 0x04001B19 RID: 6937
		protected DropDownList dropSubject52;

		// Token: 0x04001B1A RID: 6938
		protected DropDownList dropSubject62;

		// Token: 0x04001B1B RID: 6939
		protected DropDownList dropSubject72;

		// Token: 0x04001B1C RID: 6940
		protected DropDownList dropSubject13;

		// Token: 0x04001B1D RID: 6941
		protected DropDownList dropSubject23;

		// Token: 0x04001B1E RID: 6942
		protected DropDownList dropSubject33;

		// Token: 0x04001B1F RID: 6943
		protected DropDownList dropSubject43;

		// Token: 0x04001B20 RID: 6944
		protected DropDownList dropSubject53;

		// Token: 0x04001B21 RID: 6945
		protected DropDownList dropSubject63;

		// Token: 0x04001B22 RID: 6946
		protected DropDownList dropSubject73;

		// Token: 0x04001B23 RID: 6947
		protected DropDownList dropSubject14;

		// Token: 0x04001B24 RID: 6948
		protected DropDownList dropSubject24;

		// Token: 0x04001B25 RID: 6949
		protected DropDownList dropSubject34;

		// Token: 0x04001B26 RID: 6950
		protected DropDownList dropSubject44;

		// Token: 0x04001B27 RID: 6951
		protected DropDownList dropSubject54;

		// Token: 0x04001B28 RID: 6952
		protected DropDownList dropSubject64;

		// Token: 0x04001B29 RID: 6953
		protected DropDownList dropSubject74;

		// Token: 0x04001B2A RID: 6954
		protected DropDownList dropSubject15;

		// Token: 0x04001B2B RID: 6955
		protected DropDownList dropSubject25;

		// Token: 0x04001B2C RID: 6956
		protected DropDownList dropSubject35;

		// Token: 0x04001B2D RID: 6957
		protected DropDownList dropSubject45;

		// Token: 0x04001B2E RID: 6958
		protected DropDownList dropSubject55;

		// Token: 0x04001B2F RID: 6959
		protected DropDownList dropSubject65;

		// Token: 0x04001B30 RID: 6960
		protected DropDownList dropSubject75;

		// Token: 0x04001B31 RID: 6961
		protected DropDownList dropSubject16;

		// Token: 0x04001B32 RID: 6962
		protected DropDownList dropSubject26;

		// Token: 0x04001B33 RID: 6963
		protected DropDownList dropSubject36;

		// Token: 0x04001B34 RID: 6964
		protected DropDownList dropSubject46;

		// Token: 0x04001B35 RID: 6965
		protected DropDownList dropSubject56;

		// Token: 0x04001B36 RID: 6966
		protected DropDownList dropSubject66;

		// Token: 0x04001B37 RID: 6967
		protected DropDownList dropSubject76;

		// Token: 0x04001B38 RID: 6968
		protected DropDownList dropSubject17;

		// Token: 0x04001B39 RID: 6969
		protected DropDownList dropSubject27;

		// Token: 0x04001B3A RID: 6970
		protected DropDownList dropSubject37;

		// Token: 0x04001B3B RID: 6971
		protected DropDownList dropSubject47;

		// Token: 0x04001B3C RID: 6972
		protected DropDownList dropSubject57;

		// Token: 0x04001B3D RID: 6973
		protected DropDownList dropSubject67;

		// Token: 0x04001B3E RID: 6974
		protected DropDownList dropSubject77;

		// Token: 0x04001B3F RID: 6975
		protected DropDownList dropSubject18;

		// Token: 0x04001B40 RID: 6976
		protected DropDownList dropSubject28;

		// Token: 0x04001B41 RID: 6977
		protected DropDownList dropSubject38;

		// Token: 0x04001B42 RID: 6978
		protected DropDownList dropSubject48;

		// Token: 0x04001B43 RID: 6979
		protected DropDownList dropSubject58;

		// Token: 0x04001B44 RID: 6980
		protected DropDownList dropSubject68;

		// Token: 0x04001B45 RID: 6981
		protected DropDownList dropSubject78;

		// Token: 0x04001B46 RID: 6982
		protected DropDownList dropSubject19;

		// Token: 0x04001B47 RID: 6983
		protected DropDownList dropSubject29;

		// Token: 0x04001B48 RID: 6984
		protected DropDownList dropSubject39;

		// Token: 0x04001B49 RID: 6985
		protected DropDownList dropSubject49;

		// Token: 0x04001B4A RID: 6986
		protected DropDownList dropSubject59;

		// Token: 0x04001B4B RID: 6987
		protected DropDownList dropSubject69;

		// Token: 0x04001B4C RID: 6988
		protected DropDownList dropSubject79;

		// Token: 0x04001B4D RID: 6989
		protected DropDownList dropSubject110;

		// Token: 0x04001B4E RID: 6990
		protected DropDownList dropSubject210;

		// Token: 0x04001B4F RID: 6991
		protected DropDownList dropSubject310;

		// Token: 0x04001B50 RID: 6992
		protected DropDownList dropSubject410;

		// Token: 0x04001B51 RID: 6993
		protected DropDownList dropSubject510;

		// Token: 0x04001B52 RID: 6994
		protected DropDownList dropSubject610;

		// Token: 0x04001B53 RID: 6995
		protected DropDownList dropSubject710;

		// Token: 0x04001B54 RID: 6996
		protected DropDownList dropSubject111;

		// Token: 0x04001B55 RID: 6997
		protected DropDownList dropSubject211;

		// Token: 0x04001B56 RID: 6998
		protected DropDownList dropSubject311;

		// Token: 0x04001B57 RID: 6999
		protected DropDownList dropSubject411;

		// Token: 0x04001B58 RID: 7000
		protected DropDownList dropSubject511;

		// Token: 0x04001B59 RID: 7001
		protected DropDownList dropSubject611;

		// Token: 0x04001B5A RID: 7002
		protected DropDownList dropSubject711;

		// Token: 0x04001B5B RID: 7003
		protected DropDownList dropSubject112;

		// Token: 0x04001B5C RID: 7004
		protected DropDownList dropSubject212;

		// Token: 0x04001B5D RID: 7005
		protected DropDownList dropSubject312;

		// Token: 0x04001B5E RID: 7006
		protected DropDownList dropSubject412;

		// Token: 0x04001B5F RID: 7007
		protected DropDownList dropSubject512;

		// Token: 0x04001B60 RID: 7008
		protected DropDownList dropSubject612;

		// Token: 0x04001B61 RID: 7009
		protected DropDownList dropSubject712;

		// Token: 0x04001B62 RID: 7010
		protected HiddenField hdElectiveSelect;

		// Token: 0x04001B63 RID: 7011
		protected HiddenField hdElectiveCourses;

		// Token: 0x04001B64 RID: 7012
		protected Button btnSubmit;
	}
}
