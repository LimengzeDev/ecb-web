using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Security;
using System.Web.Services;
using System.Xml.Serialization;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.webservice
{
	// Token: 0x0200030F RID: 783
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class SyncData : WebService
	{
		// Token: 0x06001622 RID: 5666 RVA: 0x0015E228 File Offset: 0x0015C428
		[XmlInclude(typeof(YunEdu.Model.JC_StudentInfos))]
		[WebMethod(Description = "同步学生信息至云平台")]
		[XmlInclude(typeof(YunEdu.Model.JC_FamilyInfos))]
		public string SyncStudent(YunEdu.Model.JC_StudentInfos student, List<YunEdu.Model.JC_FamilyInfos> familys)
		{
			string text = "0";
			Guid guid = Guid.Empty;
			string text2 = string.Empty;
			bool flag = false;
			if (this.ValidateStudentData(student, ref text))
			{
				YunEdu.Model.aspnet_Roles model = this.bll_roles.GetModel(AdminCommonJC.ApplicationId, "Students", student.ColumnId.Value);
				if (model != null)
				{
					Random random = new Random();
					text2 = this.bll_student.GetUserName(student.ColumnId.ToString(), DateTime.Now.Year.ToString());
					string text3 = random.Next(111111, 999999).ToString();
					MembershipUser membershipUser = null;
					try
					{
						membershipUser = Membership.CreateUser(text2, text3);
					}
					catch (Exception)
					{
						text = "-8";
					}
					if (membershipUser == null)
					{
						goto IL_39A;
					}
					guid = new Guid(membershipUser.ProviderUserKey.ToString());
					try
					{
						this.model_UsersInRoles.RoleId = model.RoleId;
						this.model_UsersInRoles.UserId = guid;
						this.model_UsersInRoles.ColumnID = student.ColumnId.Value;
						this.model_UsersInRoles.ColumnDepth = model.ColumnDepth;
						this.model_UsersInRoles.ColumnPath = model.ColumnPath;
						this.bll_usersInRoles.Add(this.model_UsersInRoles);
						student.ID = guid;
						student.UserName = text2;
						this.bll_student.Add(student);
						this.model_membership = this.bll_membership.GetModel(guid);
						this.model_membership.ColumnID = student.ColumnId.Value;
						this.model_membership.ColumnPath = student.ColumnPath;
						this.model_membership.MobilePhone = DESEncrypt.Encrypt(student.TelPhone);
						this.model_membership.DPassword = DESEncrypt.Encrypt(text3, "t@oZh1#888~");
						this.model_membership.IDCardNo = student.IdCardNo;
						this.model_membership.CName = student.StudentName;
						this.model_membership.StudentCode = student.StudentCode;
						this.model_membership.Photo = student.Photo;
						this.bll_membership.Update(this.model_membership);
						YunEdu.Model.JC_SchoolConfig jc_SchoolConfig = this.bll_schoolConfig.GetModel(student.ColumnId.ToString(), DateTime.Now.Year.ToString());
						if (jc_SchoolConfig == null)
						{
							jc_SchoolConfig = new YunEdu.Model.JC_SchoolConfig();
							jc_SchoolConfig.ColumnID = student.ColumnId.ToString();
							jc_SchoolConfig.EnterSchoolYear = DateTime.Now.Year.ToString();
							jc_SchoolConfig.MaxStudentNum = new int?(1);
							this.bll_schoolConfig.Add(jc_SchoolConfig);
						}
						else
						{
							if (jc_SchoolConfig.MaxStudentNum == null)
							{
								jc_SchoolConfig.MaxStudentNum = new int?(1);
							}
							else
							{
								jc_SchoolConfig.MaxStudentNum = new int?(jc_SchoolConfig.MaxStudentNum.Value + 1);
							}
							this.bll_schoolConfig.Update(jc_SchoolConfig);
						}
						goto IL_39A;
					}
					catch (Exception)
					{
						this.bll_usersInRoles.Delete(guid, model.RoleId, student.ColumnId.Value);
						this.bllUsers.Delete(AdminCommonJC.ApplicationName, guid);
						this.bll_membership.Delete(guid);
						text = "-9";
						goto IL_39A;
					}
				}
				text = "-7";
			}
			else if (text == "-3")
			{
				try
				{
					this.bll_student.Update(student);
					guid = student.ID;
					text2 = student.UserName;
					flag = true;
				}
				catch (Exception)
				{
					text = "-9";
				}
			}
			IL_39A:
			if (guid != Guid.Empty && !flag)
			{
				YunEdu.Model.aspnet_Roles model2 = this.bll_roles.GetModel(AdminCommonJC.ApplicationId, "Parents", student.ColumnId.Value);
				if (model2 != null)
				{
					using (List<YunEdu.Model.JC_FamilyInfos>.Enumerator enumerator = familys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							YunEdu.Model.JC_FamilyInfos jc_FamilyInfos = enumerator.Current;
							if (this.ValidateFamilyData(jc_FamilyInfos, ref text))
							{
								int recordCount = this.bll_family.GetRecordCount("StudentId = '" + guid + "' and UserId is not null");
								if (jc_FamilyInfos.IsGuardian)
								{
									if (recordCount < 2)
									{
										string userNameByTelPhone = this.bll_family.GetUserNameByTelPhone(jc_FamilyInfos.TelPhone);
										string text4 = "123456";
										MembershipUser membershipUser2 = null;
										bool flag2 = false;
										try
										{
											membershipUser2 = Membership.CreateUser(userNameByTelPhone, text4);
										}
										catch (Exception)
										{
											flag2 = true;
											membershipUser2 = Membership.GetUser(userNameByTelPhone);
										}
										if (membershipUser2 == null)
										{
											continue;
										}
										Guid userId = new Guid(membershipUser2.ProviderUserKey.ToString());
										try
										{
											jc_FamilyInfos.UserId = userId;
											jc_FamilyInfos.UserName = membershipUser2.UserName;
											if (!flag2)
											{
												this.model_UsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();
												this.model_UsersInRoles.RoleId = model2.RoleId;
												this.model_UsersInRoles.UserId = userId;
												this.model_UsersInRoles.ColumnID = student.ColumnId.Value;
												this.model_UsersInRoles.ColumnDepth = model2.ColumnDepth;
												this.model_UsersInRoles.ColumnPath = model2.ColumnPath;
												this.bll_usersInRoles.Add(this.model_UsersInRoles);
												this.model_membership = this.bll_membership.GetModel(new Guid(membershipUser2.ProviderUserKey.ToString()));
												this.model_membership.ColumnID = student.ColumnId.Value;
												this.model_membership.ColumnPath = student.ColumnPath;
												this.model_membership.DPassword = DESEncrypt.Encrypt(text4);
												this.model_membership.MobilePhone = DESEncrypt.Encrypt(jc_FamilyInfos.TelPhone);
												this.model_membership.CName = jc_FamilyInfos.Name;
												this.bll_membership.Update(this.model_membership);
												jc_FamilyInfos.ID = Guid.NewGuid();
												this.bll_family.Add(jc_FamilyInfos);
											}
											else
											{
												YunEdu.Model.JC_FamilyInfos modelByUserId = this.bll_family.GetModelByUserId(userId.ToString());
												jc_FamilyInfos.ID = modelByUserId.ID;
												this.bll_family.Update(jc_FamilyInfos);
											}
											if (this.bll_family.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", guid, jc_FamilyInfos.ID)) == 0)
											{
												this.bll_family.AddStuFamily(guid, jc_FamilyInfos.ID, jc_FamilyInfos.RelationCode);
											}
											continue;
										}
										catch (Exception)
										{
											if (!flag2)
											{
												this.bll_usersInRoles.Delete(userId, model2.RoleId, student.ColumnId.Value);
												this.bllUsers.Delete(AdminCommonJC.ApplicationName, userId);
												this.bll_membership.Delete(userId);
											}
											text = "-14";
											continue;
										}
									}
									text = "-17";
								}
								else
								{
									try
									{
										jc_FamilyInfos.ID = Guid.NewGuid();
										if (this.bll_family.GetModel(jc_FamilyInfos.Name, jc_FamilyInfos.TelPhone) == null)
										{
											this.bll_family.Add(jc_FamilyInfos);
										}
										if (this.bll_family.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", guid, jc_FamilyInfos.ID)) == 0)
										{
											this.bll_family.AddStuFamily(guid, jc_FamilyInfos.ID, jc_FamilyInfos.RelationCode);
										}
									}
									catch (Exception)
									{
										text = "-14";
									}
								}
							}
						}
						return text;
					}
				}
				text = "-10";
			}
			return text;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x0015EA44 File Offset: 0x0015CC44
		private bool ValidateStudentData(YunEdu.Model.JC_StudentInfos student, ref string code)
		{
			bool result = true;
			if (student != null)
			{
				if (!string.IsNullOrEmpty(student.StudentName) && !string.IsNullOrEmpty(student.IdCardNo) && student.ColumnId != null && !string.IsNullOrEmpty(student.SchoolYear) && student.GradeID != Guid.Empty && student.ClassID != Guid.Empty)
				{
					YunEdu.Model.JC_StudentInfos modelByIdCard = this.bll_student.GetModelByIdCard(student.IdCardNo);
					if (modelByIdCard == null)
					{
						YunEdu.Model.BM_Areas model = this.bll_area.GetModel(student.ColumnId.Value);
						if (model != null)
						{
							student.ColumnPath = model.ColumnPath;
						}
						else
						{
							code = "-4";
							result = false;
						}
						YunEdu.Model.JC_GradeInfos model2 = this.bll_grade.GetModel(student.GradeID);
						if (model2 != null && model2.SchoolYear.Equals(student.SchoolYear))
						{
							YunEdu.Model.JC_ClassInfos model3 = this.bll_class.GetModel(student.ClassID);
							if (model3 == null || !model3.GradeId.Equals(model2.ID))
							{
								code = "-6";
								result = false;
							}
						}
						else
						{
							code = "-5";
							result = false;
						}
					}
					else
					{
						code = "-3";
						student.ID = modelByIdCard.ID;
						student.UserName = modelByIdCard.UserName;
						result = false;
					}
				}
				else
				{
					code = "-2";
					result = false;
				}
			}
			else
			{
				code = "-1";
				result = false;
			}
			return result;
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x0015EBBC File Offset: 0x0015CDBC
		private bool ValidateFamilyData(YunEdu.Model.JC_FamilyInfos family, ref string code)
		{
			bool result = true;
			if (family != null)
			{
				if (string.IsNullOrEmpty(family.Name))
				{
					code = "-11";
					result = false;
				}
				if (!PageValidate.IsMobilePhone(family.TelPhone))
				{
					code = "-15";
					result = false;
				}
			}
			else
			{
				code = "-12";
				result = false;
			}
			return result;
		}

		// Token: 0x040021C3 RID: 8643
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040021C4 RID: 8644
		private YunEdu.BLL.JC_FamilyInfos bll_family = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040021C5 RID: 8645
		private YunEdu.BLL.JC_TermInfos bll_term = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040021C6 RID: 8646
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040021C7 RID: 8647
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040021C8 RID: 8648
		private YunEdu.BLL.JC_SchoolConfig bll_schoolConfig = new YunEdu.BLL.JC_SchoolConfig();

		// Token: 0x040021C9 RID: 8649
		private YunEdu.BLL.BM_Areas bll_area = new YunEdu.BLL.BM_Areas();

		// Token: 0x040021CA RID: 8650
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040021CB RID: 8651
		private YunEdu.BLL.aspnet_UsersInRoles bll_usersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x040021CC RID: 8652
		private YunEdu.Model.aspnet_UsersInRoles model_UsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();

		// Token: 0x040021CD RID: 8653
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040021CE RID: 8654
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040021CF RID: 8655
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();
	}
}
