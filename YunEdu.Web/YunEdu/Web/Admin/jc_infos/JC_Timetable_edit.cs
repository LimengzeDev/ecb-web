using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AD RID: 429
	public class JC_Timetable_edit : AdminCommonJC
	{
		// Token: 0x06000C6C RID: 3180 RVA: 0x00110D60 File Offset: 0x0010EF60
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["ID"], out this.id);
			if (base.Request.QueryString["module"] == "teacher")
			{
				this._isTeacherEdit = true;
				this.btnCancel.Text = "关闭";
			}
			else
			{
				this.btnCancel.Text = "返回";
			}
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				YunEdu.Model.JC_Timetable model = this.bllTimetable.GetModel(this.id);
				if (model != null)
				{
					this.Area_Class1.CurrentColumnPath = model.SchoolColumnPath;
					this.Area_Class1.GradeId = model.GradeID.ToString();
					this.Area_Class1.ClassId = model.ClassID.ToString();
					this.Area_Class1.TermId = model.TermID.ToString();
					this.Area_Class1.IsTermEnable = true;
					this.Area_Class1.Enabled = false;
					this.Show(this.Area_Class1.ClassId, this.Area_Class1.TermId);
				}
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00110EE8 File Offset: 0x0010F0E8
		private void Add()
		{
			if (this.bllTimetable.GetRecordCount(string.Concat(new string[]
			{
				"classID='",
				this.Area_Class1.ClassId,
				"' and TermID='",
				this.Area_Class1.TermId,
				"'"
			})) > 0)
			{
				MessageBox.Show(this, "添加失败 课表已存在！");
				return;
			}
			YunEdu.Model.JC_Timetable jc_Timetable = new YunEdu.Model.JC_Timetable();
			jc_Timetable.SchoolColumnID = this.Area_Class1.CurrentColumnId;
			jc_Timetable.SchoolColumnPath = this.Area_Class1.CurrentColumnPath;
			jc_Timetable.SchoolYear = this.Area_Class1.SchoolYear;
			jc_Timetable.GradeID = new Guid(this.Area_Class1.GradeId);
			jc_Timetable.ClassID = new Guid(this.Area_Class1.ClassId);
			jc_Timetable.TermID = new Guid(this.Area_Class1.TermId);
			for (int i = 1; i <= 7; i++)
			{
				jc_Timetable.Weekday = i.ToString();
				DropDownList dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "0");
				if (dropDownList != null)
				{
					jc_Timetable.Class0 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "1");
				if (dropDownList != null)
				{
					jc_Timetable.Class1 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "2");
				if (dropDownList != null)
				{
					jc_Timetable.Class2 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "3");
				if (dropDownList != null)
				{
					jc_Timetable.Class3 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "4");
				if (dropDownList != null)
				{
					jc_Timetable.Class4 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "5");
				if (dropDownList != null)
				{
					jc_Timetable.Class5 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "6");
				if (dropDownList != null)
				{
					jc_Timetable.Class6 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "7");
				if (dropDownList != null)
				{
					jc_Timetable.Class7 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "8");
				if (dropDownList != null)
				{
					jc_Timetable.Class8 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "9");
				if (dropDownList != null)
				{
					jc_Timetable.Class9 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "10");
				if (dropDownList != null)
				{
					jc_Timetable.Class10 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "11");
				if (dropDownList != null)
				{
					jc_Timetable.Class11 = dropDownList.SelectedValue;
				}
				dropDownList = (DropDownList)this.FindControl("dropSubject" + i + "12");
				if (dropDownList != null)
				{
					jc_Timetable.Class12 = dropDownList.SelectedValue;
				}
				this.bllTimetable.Add(jc_Timetable);
			}
			MessageBox.ShowAndRedirect(this, "添加成功！", "JC_Timetable_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00111294 File Offset: 0x0010F494
		private void Edit()
		{
			YunEdu.Model.JC_Timetable model = this.bllTimetable.GetModel(this.id);
			if (model != null)
			{
				DataTable dataTable = this.bllTimetable.GetList(string.Concat(new object[]
				{
					"ClassID='",
					model.ClassID,
					"' and TermID='",
					model.TermID,
					"'"
				})).Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					string text;
					if (!string.IsNullOrEmpty(text = dataTable.Rows[i]["Weekday"].ToString()))
					{
						model.ID = new Guid(dataTable.Rows[i]["ID"].ToString());
						model.Weekday = text;
						DropDownList dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "0");
						if (dropDownList != null)
						{
							model.Class0 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "1");
						if (dropDownList != null)
						{
							model.Class1 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "2");
						if (dropDownList != null)
						{
							model.Class2 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "3");
						if (dropDownList != null)
						{
							model.Class3 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "4");
						if (dropDownList != null)
						{
							model.Class4 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "5");
						if (dropDownList != null)
						{
							model.Class5 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "6");
						if (dropDownList != null)
						{
							model.Class6 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "7");
						if (dropDownList != null)
						{
							model.Class7 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "8");
						if (dropDownList != null)
						{
							model.Class8 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "9");
						if (dropDownList != null)
						{
							model.Class9 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "10");
						if (dropDownList != null)
						{
							model.Class10 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "11");
						if (dropDownList != null)
						{
							model.Class11 = dropDownList.SelectedValue;
						}
						dropDownList = (DropDownList)this.FindControl("dropSubject" + text + "12");
						if (dropDownList != null)
						{
							model.Class12 = dropDownList.SelectedValue;
						}
						this.bllTimetable.Update(model);
					}
				}
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_Timetable_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0011161C File Offset: 0x0010F81C
		private void Show(string classId, string termId)
		{
			DataTable dataTable = this.bllTimetable.GetList(string.Concat(new string[]
			{
				"ClassID='",
				classId,
				"' and TermID='",
				termId,
				"'"
			})).Tables[0];
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["Weekday"]
			};
			DataSet subjectByClassID = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByClassID(classId, "DictText,DictValue", false);
			DataRow dataRow = subjectByClassID.Tables[0].NewRow();
			dataRow["DictText"] = "自习";
			dataRow["DictValue"] = "0";
			subjectByClassID.Tables[0].Rows.InsertAt(dataRow, 0);
			dataRow = subjectByClassID.Tables[0].NewRow();
			dataRow["DictText"] = "班会";
			dataRow["DictValue"] = "CM";
			subjectByClassID.Tables[0].Rows.InsertAt(dataRow, 1);
			for (int i = 1; i <= 7; i++)
			{
				DataRow dataRow2 = dataTable.Rows.Find(i);
				for (int j = 0; j < 13; j++)
				{
					DropDownList dropDownList = (DropDownList)this.FindControl("dropSubject" + i + j);
					if (dropDownList != null)
					{
						dropDownList.DataSource = subjectByClassID;
						dropDownList.DataTextField = "DictText";
						dropDownList.DataValueField = "DictValue";
						dropDownList.DataBind();
						dropDownList.Items.Insert(0, new ListItem("", ""));
						dropDownList.SelectedValue = "";
						if (j == 0)
						{
							dropDownList.Items.Insert(1, new ListItem("早自习", "AMStudy"));
						}
						if (dataRow2 != null)
						{
							dropDownList.SelectedValue = dataRow2["Class" + j].ToString();
						}
					}
				}
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0011183C File Offset: 0x0010FA3C
		private void SaveTeacherTimetable()
		{
			YunEdu.Model.JC_TeacherTimetable jc_TeacherTimetable = new YunEdu.Model.JC_TeacherTimetable();
			YunEdu.BLL.JC_TeacherTimetable jc_TeacherTimetable2 = new YunEdu.BLL.JC_TeacherTimetable();
			DataTable dataTable = this.bllTimetable.GetList(string.Concat(new string[]
			{
				"TermId='",
				this.Area_Class1.TermId,
				"'AND ClassId='",
				this.Area_Class1.ClassId,
				"'"
			})).Tables[0];
			for (int i = 1; i <= 7; i++)
			{
				for (int j = 0; j < 13; j++)
				{
					DropDownList dropDownList = (DropDownList)this.FindControl("dropSubject" + i + j);
					jc_TeacherTimetable = jc_TeacherTimetable2.GetModel(new Guid(this.Area_Class1.ClassId), new Guid(this.Area_Class1.TermId), i, j);
					dataTable.DefaultView.RowFilter = string.Concat(new object[]
					{
						"Weekday='",
						i,
						"'AND Class",
						j,
						"<>''"
					});
					if (dataTable.DefaultView.Count == 0 && !string.IsNullOrEmpty(dropDownList.SelectedValue))
					{
						if (jc_TeacherTimetable != null)
						{
							jc_TeacherTimetable.ClassID = new Guid(this.Area_Class1.ClassId);
							jc_TeacherTimetable.SubjectCode = dropDownList.SelectedValue;
							jc_TeacherTimetable2.Update(jc_TeacherTimetable);
						}
						else
						{
							jc_TeacherTimetable2.Add(new YunEdu.Model.JC_TeacherTimetable
							{
								ColumnID = this.Area_Class1.CurrentColumnId,
								ColumnPath = this.Area_Class1.CurrentColumnPath,
								SchoolYear = this.Area_Class1.SchoolYear,
								TermID = new Guid(this.Area_Class1.TermId),
								ClassID = new Guid(this.Area_Class1.ClassId),
								TeacherNo = base.UserName,
								SubjectCode = dropDownList.SelectedValue,
								Weekday = new int?(i),
								Class = new int?(j)
							});
						}
					}
					else if (jc_TeacherTimetable != null)
					{
						jc_TeacherTimetable2.Delete(jc_TeacherTimetable.ID);
					}
				}
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00111A7C File Offset: 0x0010FC7C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._isTeacherEdit)
			{
				this.SaveTeacherTimetable();
				string text = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]);
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"top.topManager.reloadPage('",
					text,
					"');layer.alert('保存成功!',{icon:1,title:'提示'},function(index){top.topManager.openPage({id:'",
					text,
					"'});layer.close(index);});"
				}));
				return;
			}
			if (this.id == Guid.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00111B05 File Offset: 0x0010FD05
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			if (this._isTeacherEdit)
			{
				MessageBox.ResponseScript(this, "top.topManager.closePage();");
				return;
			}
			base.Response.Redirect("JC_Timetable_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00111B48 File Offset: 0x0010FD48
		protected void Area_Class1_ClassSelectChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId));
				if (model == null)
				{
					MessageBox.ResponseScript(this, "layer.alert('班级不存在!请刷新页面',{icon:5,title:'提示'});");
					return;
				}
				if (!this._isTeacherEdit && this.bllTimetable.GetRecordCount(string.Concat(new string[]
				{
					"TermId='",
					this.Area_Class1.TermId,
					"'AND ClassId='",
					this.Area_Class1.ClassId,
					"'"
				})) > 0)
				{
					this.Area_Class1.ClassId = "";
					MessageBox.ResponseScript(this, "layer.alert('" + model.ClassName + "已有课表记录！请选择其它班级添加课表', {icon:5,title:'提示'});");
					return;
				}
				if (this._isTeacherEdit)
				{
					if (new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new string[]
					{
						"ID='",
						this.Area_Class1.ClassId,
						"'AND TeacherNo='",
						base.UserName,
						"'"
					})) == 0)
					{
						this.Area_Class1.ClassId = "";
						MessageBox.ResponseScript(this, "layer.alert('您不是\"" + model.ClassName + "\"班主任，您没有权限操作！', {icon:5,title:'提示'});");
						return;
					}
					this.Show(this.Area_Class1.ClassId, this.Area_Class1.TermId);
					DataTable dataTable = new YunEdu.BLL.JC_TeacherTimetable().GetList(string.Concat(new string[]
					{
						"TeacherNo='",
						base.UserName,
						"'AND TermID='",
						this.Area_Class1.TermId,
						"'AND ClassID='",
						this.Area_Class1.ClassId,
						"'"
					})).Tables[0];
					for (int i = 1; i <= 7; i++)
					{
						for (int j = 0; j < 13; j++)
						{
							DropDownList dropDownList = (DropDownList)this.FindControl("dropSubject" + i + j);
							if (dropDownList != null)
							{
								dropDownList.Enabled = true;
								if (!string.IsNullOrEmpty(dropDownList.SelectedValue))
								{
									dropDownList.Enabled = false;
								}
								else
								{
									DataRow[] array = dataTable.Select(string.Concat(new object[]
									{
										"WeekDay=",
										i,
										" AND Class=",
										j
									}));
									if (array.Length > 0)
									{
										dropDownList.SelectedValue = array[0]["SubjectCode"].ToString();
									}
								}
							}
						}
					}
					return;
				}
				else
				{
					this.Show(this.Area_Class1.ClassId, this.Area_Class1.TermId);
				}
			}
		}

		// Token: 0x04001A74 RID: 6772
		private YunEdu.BLL.JC_Timetable bllTimetable = new YunEdu.BLL.JC_Timetable();

		// Token: 0x04001A75 RID: 6773
		private Guid id = Guid.Empty;

		// Token: 0x04001A76 RID: 6774
		public bool _isTeacherEdit;

		// Token: 0x04001A77 RID: 6775
		protected HtmlForm form1;

		// Token: 0x04001A78 RID: 6776
		protected Area_Class Area_Class1;

		// Token: 0x04001A79 RID: 6777
		protected DropDownList dropSubject10;

		// Token: 0x04001A7A RID: 6778
		protected DropDownList dropSubject20;

		// Token: 0x04001A7B RID: 6779
		protected DropDownList dropSubject30;

		// Token: 0x04001A7C RID: 6780
		protected DropDownList dropSubject40;

		// Token: 0x04001A7D RID: 6781
		protected DropDownList dropSubject50;

		// Token: 0x04001A7E RID: 6782
		protected DropDownList dropSubject60;

		// Token: 0x04001A7F RID: 6783
		protected DropDownList dropSubject70;

		// Token: 0x04001A80 RID: 6784
		protected DropDownList dropSubject11;

		// Token: 0x04001A81 RID: 6785
		protected DropDownList dropSubject21;

		// Token: 0x04001A82 RID: 6786
		protected DropDownList dropSubject31;

		// Token: 0x04001A83 RID: 6787
		protected DropDownList dropSubject41;

		// Token: 0x04001A84 RID: 6788
		protected DropDownList dropSubject51;

		// Token: 0x04001A85 RID: 6789
		protected DropDownList dropSubject61;

		// Token: 0x04001A86 RID: 6790
		protected DropDownList dropSubject71;

		// Token: 0x04001A87 RID: 6791
		protected DropDownList dropSubject12;

		// Token: 0x04001A88 RID: 6792
		protected DropDownList dropSubject22;

		// Token: 0x04001A89 RID: 6793
		protected DropDownList dropSubject32;

		// Token: 0x04001A8A RID: 6794
		protected DropDownList dropSubject42;

		// Token: 0x04001A8B RID: 6795
		protected DropDownList dropSubject52;

		// Token: 0x04001A8C RID: 6796
		protected DropDownList dropSubject62;

		// Token: 0x04001A8D RID: 6797
		protected DropDownList dropSubject72;

		// Token: 0x04001A8E RID: 6798
		protected DropDownList dropSubject13;

		// Token: 0x04001A8F RID: 6799
		protected DropDownList dropSubject23;

		// Token: 0x04001A90 RID: 6800
		protected DropDownList dropSubject33;

		// Token: 0x04001A91 RID: 6801
		protected DropDownList dropSubject43;

		// Token: 0x04001A92 RID: 6802
		protected DropDownList dropSubject53;

		// Token: 0x04001A93 RID: 6803
		protected DropDownList dropSubject63;

		// Token: 0x04001A94 RID: 6804
		protected DropDownList dropSubject73;

		// Token: 0x04001A95 RID: 6805
		protected DropDownList dropSubject14;

		// Token: 0x04001A96 RID: 6806
		protected DropDownList dropSubject24;

		// Token: 0x04001A97 RID: 6807
		protected DropDownList dropSubject34;

		// Token: 0x04001A98 RID: 6808
		protected DropDownList dropSubject44;

		// Token: 0x04001A99 RID: 6809
		protected DropDownList dropSubject54;

		// Token: 0x04001A9A RID: 6810
		protected DropDownList dropSubject64;

		// Token: 0x04001A9B RID: 6811
		protected DropDownList dropSubject74;

		// Token: 0x04001A9C RID: 6812
		protected DropDownList dropSubject15;

		// Token: 0x04001A9D RID: 6813
		protected DropDownList dropSubject25;

		// Token: 0x04001A9E RID: 6814
		protected DropDownList dropSubject35;

		// Token: 0x04001A9F RID: 6815
		protected DropDownList dropSubject45;

		// Token: 0x04001AA0 RID: 6816
		protected DropDownList dropSubject55;

		// Token: 0x04001AA1 RID: 6817
		protected DropDownList dropSubject65;

		// Token: 0x04001AA2 RID: 6818
		protected DropDownList dropSubject75;

		// Token: 0x04001AA3 RID: 6819
		protected DropDownList dropSubject16;

		// Token: 0x04001AA4 RID: 6820
		protected DropDownList dropSubject26;

		// Token: 0x04001AA5 RID: 6821
		protected DropDownList dropSubject36;

		// Token: 0x04001AA6 RID: 6822
		protected DropDownList dropSubject46;

		// Token: 0x04001AA7 RID: 6823
		protected DropDownList dropSubject56;

		// Token: 0x04001AA8 RID: 6824
		protected DropDownList dropSubject66;

		// Token: 0x04001AA9 RID: 6825
		protected DropDownList dropSubject76;

		// Token: 0x04001AAA RID: 6826
		protected DropDownList dropSubject17;

		// Token: 0x04001AAB RID: 6827
		protected DropDownList dropSubject27;

		// Token: 0x04001AAC RID: 6828
		protected DropDownList dropSubject37;

		// Token: 0x04001AAD RID: 6829
		protected DropDownList dropSubject47;

		// Token: 0x04001AAE RID: 6830
		protected DropDownList dropSubject57;

		// Token: 0x04001AAF RID: 6831
		protected DropDownList dropSubject67;

		// Token: 0x04001AB0 RID: 6832
		protected DropDownList dropSubject77;

		// Token: 0x04001AB1 RID: 6833
		protected DropDownList dropSubject18;

		// Token: 0x04001AB2 RID: 6834
		protected DropDownList dropSubject28;

		// Token: 0x04001AB3 RID: 6835
		protected DropDownList dropSubject38;

		// Token: 0x04001AB4 RID: 6836
		protected DropDownList dropSubject48;

		// Token: 0x04001AB5 RID: 6837
		protected DropDownList dropSubject58;

		// Token: 0x04001AB6 RID: 6838
		protected DropDownList dropSubject68;

		// Token: 0x04001AB7 RID: 6839
		protected DropDownList dropSubject78;

		// Token: 0x04001AB8 RID: 6840
		protected DropDownList dropSubject19;

		// Token: 0x04001AB9 RID: 6841
		protected DropDownList dropSubject29;

		// Token: 0x04001ABA RID: 6842
		protected DropDownList dropSubject39;

		// Token: 0x04001ABB RID: 6843
		protected DropDownList dropSubject49;

		// Token: 0x04001ABC RID: 6844
		protected DropDownList dropSubject59;

		// Token: 0x04001ABD RID: 6845
		protected DropDownList dropSubject69;

		// Token: 0x04001ABE RID: 6846
		protected DropDownList dropSubject79;

		// Token: 0x04001ABF RID: 6847
		protected DropDownList dropSubject110;

		// Token: 0x04001AC0 RID: 6848
		protected DropDownList dropSubject210;

		// Token: 0x04001AC1 RID: 6849
		protected DropDownList dropSubject310;

		// Token: 0x04001AC2 RID: 6850
		protected DropDownList dropSubject410;

		// Token: 0x04001AC3 RID: 6851
		protected DropDownList dropSubject510;

		// Token: 0x04001AC4 RID: 6852
		protected DropDownList dropSubject610;

		// Token: 0x04001AC5 RID: 6853
		protected DropDownList dropSubject710;

		// Token: 0x04001AC6 RID: 6854
		protected DropDownList dropSubject111;

		// Token: 0x04001AC7 RID: 6855
		protected DropDownList dropSubject211;

		// Token: 0x04001AC8 RID: 6856
		protected DropDownList dropSubject311;

		// Token: 0x04001AC9 RID: 6857
		protected DropDownList dropSubject411;

		// Token: 0x04001ACA RID: 6858
		protected DropDownList dropSubject511;

		// Token: 0x04001ACB RID: 6859
		protected DropDownList dropSubject611;

		// Token: 0x04001ACC RID: 6860
		protected DropDownList dropSubject711;

		// Token: 0x04001ACD RID: 6861
		protected DropDownList dropSubject112;

		// Token: 0x04001ACE RID: 6862
		protected DropDownList dropSubject212;

		// Token: 0x04001ACF RID: 6863
		protected DropDownList dropSubject312;

		// Token: 0x04001AD0 RID: 6864
		protected DropDownList dropSubject412;

		// Token: 0x04001AD1 RID: 6865
		protected DropDownList dropSubject512;

		// Token: 0x04001AD2 RID: 6866
		protected DropDownList dropSubject612;

		// Token: 0x04001AD3 RID: 6867
		protected DropDownList dropSubject712;

		// Token: 0x04001AD4 RID: 6868
		protected Button btnSubmit;

		// Token: 0x04001AD5 RID: 6869
		protected Button btnCancel;
	}
}
