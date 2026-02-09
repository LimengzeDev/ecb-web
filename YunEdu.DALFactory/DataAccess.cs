using System;
using System.Configuration;
using System.Reflection;
using YunEdu.IDAL;

namespace YunEdu.DALFactory
{
	// Token: 0x02000002 RID: 2
	public sealed class DataAccess
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		private static object CreateObjectNoCache(string AssemblyPath, string classNamespace)
		{
			object result;
			try
			{
				object obj = Assembly.Load(AssemblyPath).CreateInstance(classNamespace);
				result = obj;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002094 File Offset: 0x00000294
		private static object CreateObject(string AssemblyPath, string classNamespace)
		{
			object obj = DataCache.GetCache(classNamespace);
			if (obj == null)
			{
				try
				{
					obj = Assembly.Load(AssemblyPath).CreateInstance(classNamespace);
					DataCache.SetCache(classNamespace, obj);
				}
				catch
				{
				}
			}
			return obj;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020EC File Offset: 0x000002EC
		public static IYWDA_Info CreateYWDA_Info()
		{
			string classNamespace = DataAccess.AssemblyPath + ".YWDA_Info";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IYWDA_Info)obj;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002120 File Offset: 0x00000320
		public static IYWDA_Project CreateYWDA_Project()
		{
			string classNamespace = DataAccess.AssemblyPath + ".YWDA_Project";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IYWDA_Project)obj;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002154 File Offset: 0x00000354
		public static IJK_Areas CreateJK_Areas()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JK_Areas";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJK_Areas)obj;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public static IJK_UserAuthority CreateJK_UserAuthority()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JK_UserAuthority";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJK_UserAuthority)obj;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021BC File Offset: 0x000003BC
		public static IJK_Manages CreateJK_Manages()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JK_Manages";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJK_Manages)obj;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021F0 File Offset: 0x000003F0
		public static IJC_ClassLogs CreateJC_ClassLogs()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_ClassLogs";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_ClassLogs)obj;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002224 File Offset: 0x00000424
		public static IJC_StudentHonors CreateJC_StudentHonors()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentHonors";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentHonors)obj;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002258 File Offset: 0x00000458
		public static IJC_SchoolHonors CreateJC_SchoolHonors()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolHonors";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolHonors)obj;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000228C File Offset: 0x0000048C
		public static IJC_Leaves CreateJC_Leaves()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Leaves";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Leaves)obj;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022C0 File Offset: 0x000004C0
		public static IJC_Timetable CreateJC_Timetable()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Timetable";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Timetable)obj;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022F4 File Offset: 0x000004F4
		public static IJC_AwardsAttachment CreateJC_AwardsAttachment()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_AwardsAttachment";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_AwardsAttachment)obj;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002328 File Offset: 0x00000528
		public static IJC_ClassInfos CreateJC_ClassInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_ClassInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_ClassInfos)obj;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000235C File Offset: 0x0000055C
		public static IJC_Config CreateJC_Config()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Config";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Config)obj;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002390 File Offset: 0x00000590
		public static IJC_Department CreateJC_Department()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Department";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Department)obj;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000023C4 File Offset: 0x000005C4
		public static IJC_FamilyInfos CreateJC_FamilyInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_FamilyInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_FamilyInfos)obj;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000023F8 File Offset: 0x000005F8
		public static IJC_GradeInfos CreateJC_GradeInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_GradeInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_GradeInfos)obj;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000242C File Offset: 0x0000062C
		public static IJC_GradeLeader CreateJC_GradeLeader()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_GradeLeader";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_GradeLeader)obj;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002460 File Offset: 0x00000660
		public static IJC_SchoolConfig CreateJC_SchoolConfig()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolConfig";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolConfig)obj;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002494 File Offset: 0x00000694
		public static IJC_SchoolInfos CreateJC_SchoolInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolInfos)obj;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000024C8 File Offset: 0x000006C8
		public static IJC_StudentInfos CreateJC_StudentInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentInfos)obj;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000024FC File Offset: 0x000006FC
		public static IJC_TeacherDept CreateJC_TeacherDept()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TeacherDept";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TeacherDept)obj;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002530 File Offset: 0x00000730
		public static IJC_TeacherHonors CreateJC_TeacherHonors()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TeacherHonors";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TeacherHonors)obj;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002564 File Offset: 0x00000764
		public static IJC_TeacherResearchs CreateJC_TeacherResearchs()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TeacherResearchs";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TeacherResearchs)obj;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002598 File Offset: 0x00000798
		public static IJC_TermInfos CreateJC_TermInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TermInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TermInfos)obj;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000025CC File Offset: 0x000007CC
		public static IJC_GradeSubjectConfig CreateJC_GradeSubjectConfig()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_GradeSubjectConfig";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_GradeSubjectConfig)obj;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002600 File Offset: 0x00000800
		public static IJC_Subjects CreateJC_Subjects()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Subjects";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Subjects)obj;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002634 File Offset: 0x00000834
		public static IJC_ClassNotes CreateJC_ClassNotes()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_ClassNotes";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_ClassNotes)obj;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002668 File Offset: 0x00000868
		public static IJC_Homeworks CreateJC_Homeworks()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Homeworks";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Homeworks)obj;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000269C File Offset: 0x0000089C
		public static IJC_HomeworkUser CreateJC_HomeworkUser()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_HomeworkUser";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_HomeworkUser)obj;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000026D0 File Offset: 0x000008D0
		public static IJC_Tests CreateJC_Tests()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Tests";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Tests)obj;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002704 File Offset: 0x00000904
		public static IJC_TestScores CreateJC_TestScores()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TestScores";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TestScores)obj;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002738 File Offset: 0x00000938
		public static Iaspnet_Modules Createaspnet_Modules()
		{
			string classNamespace = DataAccess.AssemblyPath + ".aspnet_Modules";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iaspnet_Modules)obj;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000276C File Offset: 0x0000096C
		public static Iaspnet_Modules_m Createaspnet_Modules_m()
		{
			string classNamespace = DataAccess.AssemblyPath + ".aspnet_Modules_m";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iaspnet_Modules_m)obj;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027A0 File Offset: 0x000009A0
		public static Iaspnet_RolesAuthority Createaspnet_RolesAuthority()
		{
			string classNamespace = DataAccess.AssemblyPath + ".aspnet_RolesAuthority";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iaspnet_RolesAuthority)obj;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027D4 File Offset: 0x000009D4
		public static Iaspnet_RolesAuthority_m Createaspnet_RolesAuthority_m()
		{
			string classNamespace = DataAccess.AssemblyPath + ".aspnet_RolesAuthority_m";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iaspnet_RolesAuthority_m)obj;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002808 File Offset: 0x00000A08
		public static Iaspnet_UsersAuthority Createaspnet_UsersAuthority()
		{
			string classNamespace = DataAccess.AssemblyPath + ".aspnet_UsersAuthority";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iaspnet_UsersAuthority)obj;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000283C File Offset: 0x00000A3C
		public static IJC_SchoolNotes CreateJC_SchoolNotes()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolNotes";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolNotes)obj;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002870 File Offset: 0x00000A70
		public static IJC_SchoolLostFound CreateJC_SchoolLostFound()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolLostFound";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolLostFound)obj;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000028A4 File Offset: 0x00000AA4
		public static IJC_StudentComment CreateJC_StudentComment()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentComment";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentComment)obj;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000028D8 File Offset: 0x00000AD8
		public static IJC_StudentEvaluate CreateJC_StudentEvaluate()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentEvaluate";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentEvaluate)obj;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000290C File Offset: 0x00000B0C
		public static IJC_StudentGrowRecord CreateJC_StudentGrowRecord()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentGrowRecord";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentGrowRecord)obj;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002940 File Offset: 0x00000B40
		public static IKQ_Configs CreateKQ_Configs()
		{
			string classNamespace = DataAccess.AssemblyPath + ".KQ_Configs";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IKQ_Configs)obj;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002974 File Offset: 0x00000B74
		public static IKQ_Records CreateKQ_Records()
		{
			string classNamespace = DataAccess.AssemblyPath + ".KQ_Records";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IKQ_Records)obj;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000029A8 File Offset: 0x00000BA8
		public static IJC_SchoolCalendar CreateJC_SchoolCalendar()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SchoolCalendar";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SchoolCalendar)obj;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000029DC File Offset: 0x00000BDC
		public static IJC_Helps CreateJC_Helps()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Helps";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Helps)obj;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002A10 File Offset: 0x00000C10
		public static IJC_DutyScore CreateJC_DutyScore()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_DutyScore";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_DutyScore)obj;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002A44 File Offset: 0x00000C44
		public static IJC_DutyWeekInfos CreateJC_DutyWeekInfos()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_DutyWeekInfos";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_DutyWeekInfos)obj;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002A78 File Offset: 0x00000C78
		public static IJC_TestRank CreateJC_TestRank()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TestRank";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TestRank)obj;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002AAC File Offset: 0x00000CAC
		public static IJC_Students_Exchanges CreateJC_Students_Exchanges()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Students_Exchanges";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Students_Exchanges)obj;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002AE0 File Offset: 0x00000CE0
		public static IJC_EC_User CreateJC_EC_User()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_EC_User";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_EC_User)obj;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002B14 File Offset: 0x00000D14
		public static IJC_ElectiveCourses CreateJC_ElectiveCourses()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_ElectiveCourses";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_ElectiveCourses)obj;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002B48 File Offset: 0x00000D48
		public static IPKC_Tests CreatePKC_Tests()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_Tests";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_Tests)obj;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002B7C File Offset: 0x00000D7C
		public static IPKC_Rooms CreatePKC_Rooms()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_Rooms";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_Rooms)obj;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public static IPKC_TestUsers CreatePKC_TestUsers()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_TestUsers";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_TestUsers)obj;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002BE4 File Offset: 0x00000DE4
		public static IPKC_TestUserHistorys CreatePKC_TestUserHistorys()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_TestUserHistorys";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_TestUserHistorys)obj;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002C18 File Offset: 0x00000E18
		public static IJC_UserTimeTable CreateJC_UserTimeTable()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_UserTimeTable";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_UserTimeTable)obj;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002C4C File Offset: 0x00000E4C
		public static IJC_Salarys CreateJC_Salarys()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Salarys";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Salarys)obj;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002C80 File Offset: 0x00000E80
		public static IPKC_TestTeachers CreatePKC_TestTeachers()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_TestTeachers";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_TestTeachers)obj;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public static IJC_SocialServices CreateJC_SocialServices()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_SocialServices";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_SocialServices)obj;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002CE8 File Offset: 0x00000EE8
		public static IJC_TestSubject CreateJC_TestSubject()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TestSubject";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TestSubject)obj;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002D1C File Offset: 0x00000F1C
		public static IOAuth_WebSites CreateOAuth_WebSites()
		{
			string classNamespace = DataAccess.AssemblyPath + ".OAuth_WebSites";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IOAuth_WebSites)obj;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002D50 File Offset: 0x00000F50
		public static IOAuth_UserLogon CreateOAuth_UserLogon()
		{
			string classNamespace = DataAccess.AssemblyPath + ".OAuth_UserLogon";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IOAuth_UserLogon)obj;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002D84 File Offset: 0x00000F84
		public static IOAuth_Config CreateOAuth_Config()
		{
			string classNamespace = DataAccess.AssemblyPath + ".OAuth_Config";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IOAuth_Config)obj;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002DB8 File Offset: 0x00000FB8
		public static IPKC_TeacherSubjects CreatePKC_TeacherSubjects()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_TeacherSubjects";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_TeacherSubjects)obj;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002DEC File Offset: 0x00000FEC
		public static IPKC_Subjects CreatePKC_Subjects()
		{
			string classNamespace = DataAccess.AssemblyPath + ".PKC_Subjects";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPKC_Subjects)obj;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002E20 File Offset: 0x00001020
		public static Iwx_config Createwx_config()
		{
			string classNamespace = DataAccess.AssemblyPath + ".wx_config";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Iwx_config)obj;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002E54 File Offset: 0x00001054
		public static IKQ_RemoteConfigs CreateKQ_RemoteConfigs()
		{
			string classNamespace = DataAccess.AssemblyPath + ".KQ_RemoteConfigs";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IKQ_RemoteConfigs)obj;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002E88 File Offset: 0x00001088
		public static IJC_Message CreateJC_Message()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_Message";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_Message)obj;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002EBC File Offset: 0x000010BC
		public static IJC_MessageRead CreateJC_MessageRead()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_MessageRead";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_MessageRead)obj;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002EF0 File Offset: 0x000010F0
		public static IJC_ChangeClass CreateJC_ChangeClass()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_ChangeClass";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_ChangeClass)obj;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002F24 File Offset: 0x00001124
		public static IJC_StudentAbnormal CreateJC_StudentAbnormal()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentAbnormal";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentAbnormal)obj;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002F58 File Offset: 0x00001158
		public static IJC_HoliDay CreateJC_HoliDay()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_HoliDay";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_HoliDay)obj;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002F8C File Offset: 0x0000118C
		public static ICards_SendConfig CreateCards_SendConfig()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Cards_SendConfig";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ICards_SendConfig)obj;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002FC0 File Offset: 0x000011C0
		public static ICards_DormKQ CreateCards_DormKQ()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Cards_DormKQ";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ICards_DormKQ)obj;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002FF4 File Offset: 0x000011F4
		public static ISMS_BuyModule CreateSMS_BuyModule()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_BuyModule";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_BuyModule)obj;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003028 File Offset: 0x00001228
		public static ISMS_Config CreateSMS_Config()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_Config";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_Config)obj;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000305C File Offset: 0x0000125C
		public static ISMS_Records CreateSMS_Records()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_Records";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_Records)obj;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003090 File Offset: 0x00001290
		public static ISMS_Records_Detail CreateSMS_Records_Detail()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_Records_Detail";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_Records_Detail)obj;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000030C4 File Offset: 0x000012C4
		public static ISMS_TryModule CreateSMS_TryModule()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_TryModule";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_TryModule)obj;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000030F8 File Offset: 0x000012F8
		public static IPayment_GroupModule CreatePayment_GroupModule()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Payment_GroupModule";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPayment_GroupModule)obj;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000312C File Offset: 0x0000132C
		public static IPayment_Module CreatePayment_Module()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Payment_Module";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPayment_Module)obj;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003160 File Offset: 0x00001360
		public static IPayment_Records CreatePayment_Records()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Payment_Records";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPayment_Records)obj;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003194 File Offset: 0x00001394
		public static IJC_StudentScoreCustom CreateJC_StuentScoreCustom()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentScoreCustom";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentScoreCustom)obj;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000031C8 File Offset: 0x000013C8
		public static ISMS_User_Config CreateSMS_User_Config()
		{
			string classNamespace = DataAccess.AssemblyPath + ".SMS_User_Config";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (ISMS_User_Config)obj;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000031FC File Offset: 0x000013FC
		public static IUserGroup CreateUserGroup()
		{
			string classNamespace = DataAccess.AssemblyPath + ".UserGroup";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IUserGroup)obj;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003230 File Offset: 0x00001430
		public static IUserGroup_detail CreateUserGroup_detail()
		{
			string classNamespace = DataAccess.AssemblyPath + ".UserGroup_detail";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IUserGroup_detail)obj;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003264 File Offset: 0x00001464
		public static Irt_report_data Creatert_report_data()
		{
			string classNamespace = DataAccess.AssemblyPath + ".rt_report_data";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Irt_report_data)obj;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003298 File Offset: 0x00001498
		public static Irt_report_params Creatert_report_params()
		{
			string classNamespace = DataAccess.AssemblyPath + ".rt_report_params";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Irt_report_params)obj;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000032CC File Offset: 0x000014CC
		public static Irt_report_subsys Creatert_report_subsys()
		{
			string classNamespace = DataAccess.AssemblyPath + ".rt_report_subsys";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (Irt_report_subsys)obj;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003300 File Offset: 0x00001500
		public static IWX_Users CreateWX_Users()
		{
			string classNamespace = DataAccess.AssemblyPath + ".WX_Users";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IWX_Users)obj;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003334 File Offset: 0x00001534
		public static IJC_StationSMS_Info CreateJC_StationSMS_Info()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StationSMS_Info";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StationSMS_Info)obj;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003368 File Offset: 0x00001568
		public static IJC_StationSMS_Users CreateJC_StationSMS_Users()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StationSMS_Users";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StationSMS_Users)obj;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000339C File Offset: 0x0000159C
		public static IJC_TimetableConfig CreateJC_TimetableConfig()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TimetableConfig";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TimetableConfig)obj;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000033D0 File Offset: 0x000015D0
		public static IPayment_Orders CreatePayment_Orders()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Payment_Orders";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPayment_Orders)obj;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003404 File Offset: 0x00001604
		public static IPayment_Price CreatePayment_Price()
		{
			string classNamespace = DataAccess.AssemblyPath + ".Payment_Price";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IPayment_Price)obj;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003438 File Offset: 0x00001638
		public static IJC_NotePop CreateJC_NotePop()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_NotePop";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_NotePop)obj;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000346C File Offset: 0x0000166C
		public static IJC_NotePopRead CreateJC_NotePopRead()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_NotePopRead";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_NotePopRead)obj;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000034A0 File Offset: 0x000016A0
		public static IJC_TeacherTimetable CreateJC_TeacherTimetable()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TeacherTimetable";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TeacherTimetable)obj;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000034D4 File Offset: 0x000016D4
		public static IJC_TeacherLeaves CreateJC_TeacherLeaves()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_TeacherLeaves";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_TeacherLeaves)obj;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003508 File Offset: 0x00001708
		public static IJC_StudentClass CreateJC_StudentClass()
		{
			string classNamespace = DataAccess.AssemblyPath + ".JC_StudentClass";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IJC_StudentClass)obj;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000353C File Offset: 0x0000173C
		public static IUserMapping CreateUserMapping()
		{
			string classNamespace = DataAccess.AssemblyPath + ".UserMapping";
			object obj = DataAccess.CreateObject(DataAccess.AssemblyPath, classNamespace);
			return (IUserMapping)obj;
		}

		// Token: 0x04000001 RID: 1
		private static readonly string AssemblyPath = ConfigurationManager.AppSettings["DAL"];
	}
}
