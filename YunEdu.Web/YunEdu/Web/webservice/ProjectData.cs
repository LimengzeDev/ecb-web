using System;
using System.ComponentModel;
using System.Data;
using System.Web.Security;
using System.Web.Services;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.webservice
{
	// Token: 0x0200030D RID: 781
	[WebService(Namespace = "http://tempuri.org/")]
	[ToolboxItem(false)]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	public class ProjectData : WebService
	{
		// Token: 0x0600161C RID: 5660 RVA: 0x0015DBD4 File Offset: 0x0015BDD4
		[WebMethod(Description = "设置用户的成绩参数说明:Year为培训年份;ProjectNo为项目代码例如201;Achievement为成绩：分类不合格，合格，优秀;idCard为身份证号。返回值：验证身份证是是否存在：0表示身份证不存在-1为非法身份证 1表示存在，但不存在项目信息，大于1表示身份证号有重复，100表示更新成功")]
		public int Set(int year, string ProjectNo, string Achievement, string idCard)
		{
			if (!PageValidate.CheckIDCard(idCard))
			{
				return -1;
			}
			int count = GetRecordByPageOrder.GetCount("UserInfos", "newcardid='" + idCard + "'", null);
			if (count == 1)
			{
				return count;
			}
			return count;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0015DC10 File Offset: 0x0015BE10
		[WebMethod(Description = "通过机构帐号和密码获取项目编号")]
		public DataTable GetProjects(string JgNo, string UserPwd)
		{
			DataTable result = null;
			if (Membership.ValidateUser(JgNo, UserPwd))
			{
				YunEdu.Model.Train_Organizations train_Organizations = new YunEdu.Model.Train_Organizations();
				YunEdu.BLL.Train_Organizations train_Organizations2 = new YunEdu.BLL.Train_Organizations();
				train_Organizations = train_Organizations2.GetModel(JgNo);
				string text = Guid.Empty.ToString();
				if (train_Organizations != null)
				{
					text = train_Organizations.OrganizationID.ToString();
				}
				string strWhere = string.Concat(new string[]
				{
					" parentId in (select columnId from Train_Infos where projectId in (select projectId from  Train_OrgInfos where orgId='",
					text,
					"' and ParentProjectId='",
					Guid.Empty.ToString(),
					"')) and IsPassed=1 and ispublished=1"
				});
				result = GetRecordByPageOrder.GetListByVW("Train_Infos", 0, "projectId,ProjectTitle", strWhere, "projectId asc", null).Tables[0];
			}
			return result;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x0015DCDC File Offset: 0x0015BEDC
		[WebMethod(Description = "通过ProjectId获取所有的学员信息及辅导员信息")]
		public DataTable GetProjectUsers(string ProjectId, string JgNo, string UserPwd)
		{
			DataTable dataTable = null;
			if (Membership.ValidateUser(JgNo, UserPwd))
			{
				YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
				YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
				YunEdu.Model.Train_Organizations train_Organizations = new YunEdu.Model.Train_Organizations();
				YunEdu.BLL.Train_Organizations train_Organizations2 = new YunEdu.BLL.Train_Organizations();
				train_Organizations = train_Organizations2.GetModel(JgNo);
				string text = Guid.Empty.ToString();
				if (train_Organizations != null)
				{
					text = train_Organizations.OrganizationID.ToString();
				}
				string strWhere = string.Concat(new string[]
				{
					"ProjectId='",
					ProjectId,
					"' and (projectId in (select projectId from  Train_OrgInfos where orgId='",
					text,
					"' and ParentProjectId='",
					Guid.Empty.ToString(),
					"'))"
				});
				dataTable = new DataTable();
				dataTable.TableName = "学员信息表";
				dataTable.Columns.Add("省");
				dataTable.Columns.Add("市");
				dataTable.Columns.Add("县区");
				dataTable.Columns.Add("学校");
				dataTable.Columns.Add("教师编号");
				dataTable.Columns.Add("身份证号");
				dataTable.Columns.Add("姓名");
				dataTable.Columns.Add("电话");
				dataTable.Columns.Add("学段学科");
				dataTable.Columns.Add("用户邮箱");
				dataTable.Columns.Add("QQ");
				dataTable.Columns.Add("用户密码");
				dataTable.Columns.Add("模块");
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
				new YunEdu.Model.BM_Areas();
				YunEdu.BLL.BM_Areas bm_Areas4 = new YunEdu.BLL.BM_Areas();
				foreach (object obj in GetRecordByPageOrder.GetListByVW("train_newUsers", 0, "*", strWhere, "columnId asc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = "江西省";
					bm_Areas = bm_Areas4.GetModel(int.Parse(dataRow["columnId"].ToString()));
					if (bm_Areas != null)
					{
						dataRow2[3] = bm_Areas.AreaName;
						bm_Areas2 = bm_Areas4.GetModel(int.Parse(bm_Areas.ParentID.ToString()));
						if (bm_Areas2 != null)
						{
							dataRow2[2] = bm_Areas2.AreaName;
							bm_Areas3 = bm_Areas4.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
							if (bm_Areas3 != null)
							{
								dataRow2[1] = bm_Areas3.AreaName;
							}
							else
							{
								dataRow2[1] = "";
							}
						}
						else
						{
							dataRow2[2] = "";
						}
					}
					else
					{
						dataRow2[3] = "";
					}
					userInfos = userInfos2.GetModelByUserId(new Guid(dataRow["userid"].ToString()));
					if (userInfos != null)
					{
						dataRow2[4] = userInfos.UserNo;
						try
						{
							dataRow2[5] = DESEncrypt.Decrypt(userInfos.IdCard);
						}
						catch (Exception)
						{
							dataRow2[5] = "";
						}
						dataRow2[6] = userInfos.TName;
						try
						{
							dataRow2[7] = DESEncrypt.Decrypt(userInfos.MobilePhone);
						}
						catch (Exception)
						{
							dataRow2[7] = "";
						}
						dataRow2[8] = dataRow["trainsubject"].ToString();
						try
						{
							dataRow2[9] = DESEncrypt.Decrypt(userInfos.Email);
						}
						catch (Exception)
						{
							dataRow2[9] = userInfos.Email;
						}
						dataRow2[10] = userInfos.UserQQ;
						try
						{
							dataRow2[11] = DESEncrypt.Decrypt(userInfos.UserPwd);
						}
						catch (Exception)
						{
							dataRow2[11] = "";
						}
						dataRow2[12] = dataRow["modelId"].ToString();
					}
					dataTable.Rows.Add(dataRow2);
				}
			}
			return dataTable;
		}
	}
}
