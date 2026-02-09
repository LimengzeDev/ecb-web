using System;
using System.IO;
using System.Web.Security;
using System.Web.UI.WebControls;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Common
{
	// Token: 0x02000027 RID: 39
	public class Globals
	{
		// Token: 0x0600014B RID: 331 RVA: 0x0000F388 File Offset: 0x0000E388
		public static bool ResetPassword(string UserName, string UserPwd)
		{
			bool flag = Roles.IsUserInRole(UserName, "Teacher") && UserName.Length == 18;
			bool result;
			if (flag)
			{
				GetRecordByPageOrder.ExeSql("update dbo.aspnet_Membership set Password='GPYeRkiY78QQCFWTa9+lPLdNW/U=',PasswordSalt='htFoCpehJh2CoScdW/Ho0w==' where UserId in (select UserId from dbo.aspnet_Users where UserName='" + UserName + "')", null);
				GetRecordByPageOrder.ExeSql(string.Concat(new string[]
				{
					"update userinfos set userpwd='",
					DESEncrypt.Encrypt(UserPwd),
					"' where  UserId in (select UserId from dbo.aspnet_Users where UserName='",
					UserName,
					"')"
				}), null);
				result = Membership.GetUser(UserName).ChangePassword("123456", UserPwd);
			}
			else
			{
				bool flag2 = Roles.IsUserInRole(UserName, "Visitors");
				if (flag2)
				{
					GetRecordByPageOrder.ExeSql("update dbo.aspnet_Membership set Password='GPYeRkiY78QQCFWTa9+lPLdNW/U=',PasswordSalt='htFoCpehJh2CoScdW/Ho0w==' where UserId in (select UserId from dbo.aspnet_Users where UserName='" + UserName + "')", null);
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update Other_Users set userpwd='",
						UserPwd,
						"' where UserNo='",
						UserName,
						"')"
					}), null);
					result = Membership.GetUser(UserName).ChangePassword("123456", UserPwd);
				}
				else
				{
					bool flag3 = Roles.IsUserInRole(UserName, "Organizations");
					if (flag3)
					{
						GetRecordByPageOrder.ExeSql("update dbo.aspnet_Membership set Password='GPYeRkiY78QQCFWTa9+lPLdNW/U=',PasswordSalt='htFoCpehJh2CoScdW/Ho0w==' where UserId in (select UserId from dbo.aspnet_Users where UserName='" + UserName + "')", null);
						GetRecordByPageOrder.ExeSql(string.Concat(new string[]
						{
							"update Train_Organizations set Orgpwd='",
							UserPwd,
							"' where OrgNo='",
							UserName,
							"')"
						}), null);
						result = Membership.GetUser(UserName).ChangePassword("123456", UserPwd);
					}
					else
					{
						bool flag4 = Roles.IsUserInRole(UserName, "SchoolAdmin");
						if (flag4)
						{
							GetRecordByPageOrder.ExeSql("update dbo.aspnet_Membership set Password='GPYeRkiY78QQCFWTa9+lPLdNW/U=',PasswordSalt='htFoCpehJh2CoScdW/Ho0w==' where UserId in (select UserId from dbo.aspnet_Users where UserName='" + UserName + "')", null);
							GetRecordByPageOrder.ExeSql(string.Concat(new string[]
							{
								"update BM_Areas set AreaPwd='",
								UserPwd,
								"' where UserName='",
								UserName,
								"')"
							}), null);
							result = Membership.GetUser(UserName).ChangePassword("123456", UserPwd);
						}
						else
						{
							result = false;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000F570 File Offset: 0x0000E570
		public static string GetDomainName(string SiteUrl)
		{
			bool flag = SiteUrl != null;
			string result;
			if (flag)
			{
				SiteUrl = SiteUrl.Substring(0, SiteUrl.Length - 1);
				result = SiteUrl.Replace("http://", "");
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000F5B8 File Offset: 0x0000E5B8
		public static string GetRecentXmlFile(string strDir, string pattern)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
			int num = directoryInfo.GetFiles(pattern).Length;
			Globals.sFileInfo[] array = new Globals.sFileInfo[num];
			int num2 = 0;
			foreach (FileInfo fileInfo in directoryInfo.GetFiles(pattern))
			{
				array[num2].FileName = fileInfo.Name;
				array[num2].FileCreateTime = fileInfo.CreationTime;
				num2++;
			}
			for (int j = 0; j < num; j++)
			{
				for (int k = j + 1; k < num; k++)
				{
					bool flag = DateTime.Compare(array[j].FileCreateTime, array[k].FileCreateTime) < 0;
					if (flag)
					{
						Globals.sFileInfo sFileInfo = array[j];
						array[j] = array[k];
						array[k] = sFileInfo;
					}
				}
			}
			for (int l = 10; l < array.Length; l++)
			{
				try
				{
					File.Delete(strDir + array[l].FileName);
				}
				catch (Exception ex)
				{
				}
			}
			bool flag2 = array.Length != 0;
			string result;
			if (flag2)
			{
				result = array[0].FileName;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000F728 File Offset: 0x0000E728
		public static void BindThemes(string filePath, DropDownList ddlThemeList, string modelSearchPattern)
		{
			ddlThemeList.DataSource = StringPlus.GetDirectoryName(filePath, modelSearchPattern);
			ddlThemeList.DataBind();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000F740 File Offset: 0x0000E740
		public static string JudgedState(DateTime stime, DateTime etime, bool state)
		{
			string result;
			if (state)
			{
				bool flag = stime > DateTime.Now;
				if (flag)
				{
					result = "暂未开放    开放日期:" + stime.ToShortDateString() + "  ";
				}
				else
				{
					bool flag2 = stime < DateTime.Now && etime > DateTime.Now;
					if (flag2)
					{
						result = "正在进行中...    结束日期:" + etime.ToShortDateString() + "  ";
					}
					else
					{
						bool flag3 = etime < DateTime.Now;
						if (flag3)
						{
							result = "<font color=\"red\">已到期</font>  ";
						}
						else
						{
							result = "<font color=\"red\">已关闭</font>  ";
						}
					}
				}
			}
			else
			{
				result = "<font color=\"red\">未发布</font>";
			}
			return result;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000F7E8 File Offset: 0x0000E7E8
		public static void DelDir(string path)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			for (int i = 0; i < directories.Length; i++)
			{
				Directory.Delete(directories[i].FullName, true);
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000F828 File Offset: 0x0000E828
		public static void DelFile(string path)
		{
			try
			{
				bool flag = File.Exists(path);
				if (flag)
				{
					File.Delete(path);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x02000069 RID: 105
		public struct sFileInfo
		{
			// Token: 0x0400014C RID: 332
			public string FileName;

			// Token: 0x0400014D RID: 333
			public DateTime FileCreateTime;
		}
	}
}
