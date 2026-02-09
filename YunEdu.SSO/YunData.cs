using System;
using System.Data;
using YunEdu.DBUtility;

namespace YunEdu.SSO
{
	// Token: 0x02000039 RID: 57
	internal class YunData
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x000080E8 File Offset: 0x000062E8
		public static DataTable GetStudentByParent(string UserId)
		{
			string sqlstring = string.Format("SELECT b.id,\r\n                   b.StudentName,\r\n                   b.UserName,\r\n                   b.ClassId,\r\n                   b.ToSchoolYear,\r\n                   c.ClassName,\r\n                   b.GradeID,\r\n                   d.GradeName,\r\n                   d.GradeCode\r\n            FROM   JC_FamilyInfos a\r\n                   LEFT JOIN JC_StudentFamily e\r\n                        ON a.ID=e.FamilyId\r\n                   JOIN JC_StudentInfos b\r\n                        ON  e.StudentId = b.ID\r\n                   LEFT JOIN JC_ClassInfos c\r\n                        ON  b.ClassID = c.ID\r\n                   LEFT JOIN JC_GradeInfos d\r\n                        ON  b.GradeID = d.ID\r\n                    Where a.UserId='{0}'\r\n            UNION ALL\r\n            SELECT a.id,\r\n                   a.StudentName,\r\n                   a.UserName,\r\n                   b.id     ClassID,\r\n                   a.ToSchoolYear,\r\n                   b.ClassName,\r\n                   c.ID     GradeID,\r\n                   c.GradeName,\r\n                   c.GradeCode\r\n            FROM   JC_StudentInfos a\r\n                   LEFT JOIN JC_ClassInfos b\r\n                        ON  a.ClassID = b.ID\r\n                   LEFT JOIN JC_GradeInfos c\r\n                        ON  a.gradeid = c.id\r\n                   where a.id='{0}'", UserId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00008118 File Offset: 0x00006318
		public static DataTable GetStudentByClass(string ClassId)
		{
			string sqlstring = string.Format("\r\n                       SELECT a.ID,a.StudentName,a.UserName,a.ToSchoolYear,b.GradeCode,a.Sex,a.AttendSchoolCode,a.StudentCode\r\n                       FROM   JC_StudentInfos a left JOIN JC_GradeInfos b ON a.GradeID=b.ID\r\n                       WHERE  a.ClassId = '{0}'", ClassId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00008148 File Offset: 0x00006348
		public static DataTable GetClassInfos(string UserId)
		{
			string sqlstring = string.Format("\r\n            SELECT c.id     ClassID,\r\n                   c.ClassName,\r\n                   d.ID     GradeId,\r\n                   d.GradeName\r\n            FROM   JC_FamilyInfos a\r\n                   LEFT JOIN JC_StudentFamily e\r\n                        ON a.ID=e.FamilyId\r\n                   LEFT JOIN JC_StudentInfos b\r\n                        ON  e.StudentId = b.ID\r\n                   LEFT JOIN JC_ClassInfos c\r\n                        ON  b.ClassID = c.ID\r\n                   LEFT JOIN JC_GradeInfos d\r\n                        ON  b.GradeID = d.ID\r\n                   Where a.UserId='{0}'\r\n                        UNION ALL\r\n            SELECT b.id     ClassID,\r\n                   b.ClassName,\r\n                   c.ID     GradeID,\r\n                   c.GradeName\r\n            FROM   JC_StudentInfos a\r\n                   LEFT JOIN JC_ClassInfos b\r\n                        ON  a.ClassID = b.ID\r\n                   LEFT JOIN JC_GradeInfos c\r\n                        ON  a.gradeid = c.id\r\n                    WHERE  a.id = '{0}'", UserId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00008178 File Offset: 0x00006378
		public static DataTable GetTeachClassInfo(string UserName)
		{
			string sqlstring = string.Format("SELECT a.*,\r\n                   b.DictText SubjectName,\r\n                   c.ClassName,c.TeacherNo Leader,D.GradeName,D.GradeCode\r\n            FROM   JC_Subjects a\r\n                   LEFT JOIN Site_Dictionary b\r\n                        ON  a.subjectcode = b.dictvalue\r\n                        AND b.DictTypeId = 28\r\n                        LEFT JOIN JC_ClassInfos c\r\n                        ON a.ClassID=c.ID\r\n                        LEFT JOIN JC_GradeInfos d\r\n                        ON a.GradeID=d.ID\r\n                        LEFT JOIN JC_TermInfos e\r\n                        ON a.TermID=e.ID\r\n                        WHERE a.TeacherNo = '{0}' AND a.StatusCode = '1' AND e.IsCurrentTerm=1", UserName);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000081A8 File Offset: 0x000063A8
		public static DataTable GetRoles(Guid UserID)
		{
			string sqlstring = string.Format("SELECT a.*\r\n            FROM   aspnet_Roles a\r\n            WHERE  a.RoleId IN (SELECT b.RoleId\r\n                                FROM   aspnet_UsersInRoles b\r\n                                WHERE  b.UserId = '{0}'\r\n                                       AND a.ColumnID = b.ColumnID\r\n                                       AND a.ColumnPath = b.ColumnPath\r\n                                       AND a.ColumnDepth = b.ColumnDepth)", UserID);
			return DbHelperSQL.Query(sqlstring, DbHelperSQL.CommonConnection).Tables[0];
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000081E4 File Offset: 0x000063E4
		public static DataTable GetUserInfo(Guid UserID)
		{
			string sqlstring = string.Format("  SELECT *\r\n              FROM   (\r\n                         SELECT *\r\n                         FROM   aspnet_Users\r\n                         WHERE  userid = '{0}'\r\n                     ) a\r\n                     LEFT JOIN aspnet_Membership b\r\n                          ON  a.UserId = b.UserId", UserID);
			return DbHelperSQL.Query(sqlstring, DbHelperSQL.CommonConnection).Tables[0];
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00008220 File Offset: 0x00006420
		public static DataTable GetPhoto(Guid UserID)
		{
			string sqlstring = string.Format("SELECT UserPhoto\r\n            FROM   UserInfos\r\n            WHERE  UserID = '{0}'\r\n            UNION ALL\r\n            SELECT Photo UserPhoto\r\n            FROM   JC_StudentInfos\r\n            WHERE  ID = '{0}'\r\n            UNION ALL\r\n            SELECT b.Photo UserPhoto\r\n            FROM   (\r\n                       SELECT *\r\n                       FROM   JC_FamilyInfos\r\n                       WHERE  UserId = '{0}'\r\n                   )a\r\n                   LEFT JOIN JC_StudentFamily c on a.ID=c.FamilyId\r\n                   LEFT JOIN JC_StudentInfos b\r\n                        ON  c.StudentId = b.ID", UserID);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00008258 File Offset: 0x00006458
		public static DataTable GetClass(int ColumnID)
		{
			string sqlstring = string.Format("SELECT a.ID ClassId,\r\n                   a.ClassName,\r\n                   b.ID GradeId,\r\n                   b.GradeName,\r\n                   b.GradeCode,\r\n                   b.EnterSchoolYear,\r\n                   a.OrderId\r\n            FROM   JC_ClassInfos a\r\n                   LEFT JOIN JC_GradeInfos b\r\n                        ON  a.GradeId = b.ID\r\n                   LEFT JOIN JC_TermInfos c\r\n                        ON  a.SchoolYear = c.SchoolYear AND a.SchoolId=c.SchoolColumnId\r\n            WHERE  c.SchoolColumnId = '{0}'\r\n                   AND c.IsCurrentTerm = 1\r\n            ORDER BY\r\n                   b.OrderId,\r\n                   a.OrderId ", ColumnID);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}
	}
}
