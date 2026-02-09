using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace WeiXin.BLL
{
	// Token: 0x02000008 RID: 8
	public class WX_Users
	{
		// Token: 0x0600005D RID: 93 RVA: 0x000067E0 File Offset: 0x000049E0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from WX_Users");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006840 File Offset: 0x00004A40
		public bool Add(WX_Users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into WX_Users(");
			stringBuilder.Append("Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel,Department,CorpConfigId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@UserName,@UserCName,@UserId,@ColumnId,@ColumnPath,@Mobile,@WeixinId,@Avatar,@Status,@RoleLevel,@Department,@CorpConfigId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Mobile", SqlDbType.NVarChar, 13),
				new SqlParameter("@WeixinId", SqlDbType.NVarChar, 100),
				new SqlParameter("@Avatar", SqlDbType.NVarChar, 255),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50),
				new SqlParameter("@Department", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserName;
			array[2].Value = model.UserCName;
			array[3].Value = model.UserId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.Mobile;
			array[7].Value = model.WeixinId;
			array[8].Value = model.Avatar;
			array[9].Value = model.Status;
			array[10].Value = model.RoleLevel;
			array[11].Value = model.Department;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006A2C File Offset: 0x00004C2C
		public bool Update(WX_Users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update WX_Users set ");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("UserCName=@UserCName,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Mobile=@Mobile,");
			stringBuilder.Append("WeixinId=@WeixinId,");
			stringBuilder.Append("Avatar=@Avatar,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("RoleLevel=@RoleLevel,");
			stringBuilder.Append("Department=@Department,");
			stringBuilder.Append("CorpConfigId=@CorpConfigId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Mobile", SqlDbType.NVarChar, 13),
				new SqlParameter("@WeixinId", SqlDbType.NVarChar, 100),
				new SqlParameter("@Avatar", SqlDbType.NVarChar, 255),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50),
				new SqlParameter("@Department", SqlDbType.NVarChar, 20),
				new SqlParameter("@CorpConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserName;
			array[1].Value = model.UserCName;
			array[2].Value = model.UserId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.Mobile;
			array[6].Value = model.WeixinId;
			array[7].Value = model.Avatar;
			array[8].Value = model.Status;
			array[9].Value = model.RoleLevel;
			array[10].Value = model.Department;
			array[11].Value = model.CorpConfigId;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006CB8 File Offset: 0x00004EB8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WX_Users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006D20 File Offset: 0x00004F20
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WX_Users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006D6C File Offset: 0x00004F6C
		public WX_Users GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel,Department,CorpConfigId from WX_Users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new WX_Users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006E0C File Offset: 0x0000500C
		public WX_Users DataRowToModel(DataRow row)
		{
			WX_Users wx_Users = new WX_Users();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wx_Users.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserName"] != null)
				{
					wx_Users.UserName = row["UserName"].ToString();
				}
				if (row["UserCName"] != null)
				{
					wx_Users.UserCName = row["UserCName"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					wx_Users.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wx_Users.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wx_Users.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Mobile"] != null)
				{
					wx_Users.Mobile = row["Mobile"].ToString();
				}
				if (row["WeixinId"] != null)
				{
					wx_Users.WeixinId = row["WeixinId"].ToString();
				}
				if (row["Avatar"] != null)
				{
					wx_Users.Avatar = row["Avatar"].ToString();
				}
				if (row["Status"] != null)
				{
					wx_Users.Status = row["Status"].ToString();
				}
				if (row["RoleLevel"] != null)
				{
					wx_Users.RoleLevel = row["RoleLevel"].ToString();
				}
				if (row["Department"] != null)
				{
					wx_Users.Department = row["Department"].ToString();
				}
				if (row["CorpConfigId"] != null && row["CorpConfigId"].ToString() != "")
				{
					wx_Users.CorpConfigId = new Guid(row["CorpConfigId"].ToString());
				}
			}
			return wx_Users;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007078 File Offset: 0x00005278
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel,Department,CorpConfigId ");
			stringBuilder.Append(" FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000070D4 File Offset: 0x000052D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel,Department,CorpConfigId ");
			stringBuilder.Append(" FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000716C File Offset: 0x0000536C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000071C8 File Offset: 0x000053C8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WX_Users T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000727C File Offset: 0x0000547C
		public bool SynchroData(WX_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Mobile", SqlDbType.NVarChar, 13),
				new SqlParameter("@WeixinId", SqlDbType.NVarChar, 100),
				new SqlParameter("@Avatar", SqlDbType.NVarChar, 255),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50),
				new SqlParameter("@Department", SqlDbType.NVarChar, 20),
				new SqlParameter("@CorpConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.UserName;
			array[2].Value = model.UserCName;
			array[3].Value = model.UserId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.Mobile;
			array[7].Value = model.WeixinId;
			array[8].Value = model.Avatar;
			array[9].Value = model.Status;
			array[10].Value = model.RoleLevel;
			array[11].Value = model.Department;
			array[12].Value = model.CorpConfigId;
			DbHelperSQL.RunProcedure("UP_WX_Users_SynchroData", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000745C File Offset: 0x0000565C
		public bool IsUserConcern(Guid userId)
		{
			bool result = false;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			string sqlstring = "select * from WX_Users where UserId=@UserId";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				WX_Users wx_Users = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				if (wx_Users.Status == "1")
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007504 File Offset: 0x00005704
		public DataSet GetUserStatusStatByClass(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n           declare @SchoolYear nvarchar(10);\r\n           select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;\r\n           with teachers as\r\n           (\r\n             select * from JC_Subjects a where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear and a.StatusCode=1\r\n           ),\r\n           students as\r\n           (\r\n             select * from JC_StudentInfos a where a.ColumnId=@ColumnId and a.SchoolYear=@SchoolYear\r\n           ),\r\n           familys as\r\n           (\r\n             select a.*,b.ClassID from JC_FamilyInfos a left join JC_StudentFamily c on a.Id=c.FamilyId left join JC_StudentInfos b on c.StudentId=b.ID where b.SchoolYear=@SchoolYear and a.ColumnID=@ColumnId and ISNULL(a.UserName,'')<>'' and b.ID is not null\r\n           ),\r\n           weixin as\r\n           (\r\n             select * from WX_Users a where a.ColumnId=@ColumnId\r\n           ),\r\n           schools_stat as\r\n           (\r\n           select b.OrderId,a.ColumnID,a.AreaName,b.ClassName,\r\n           --教师数量\r\n           (select COUNT(1) from teachers c where c.ClassID=b.ID) TeacherCount,\r\n           --学生数量\r\n           (select COUNT(1) from students d where d.ClassID=b.ID) StudentCount,\r\n           --家长数量\r\n           (select COUNT(1) from familys e where e.ClassID=b.ID) FamilyCount,\r\n           --教师关注数量\r\n           (select COUNT(1) from teachers g left join weixin h on g.TeacherNo=h.UserName where g.ClassID=b.ID and h.Status=1) TeacherGZCount,\r\n           --教师未关注数量\r\n           (select COUNT(1) from teachers g where g.ColumnId=@ColumnId and g.ClassID=b.ID and g.TeacherNo not in (select UserName from weixin where Status=1)) TeacherWGZCount,\r\n           --家长关注数量\r\n           (select COUNT(1) from familys m left join weixin n on m.UserName=n.UserName where m.ClassID=b.ID and n.Status=1) FamilyGZCount,\r\n           --家长未关注数量\r\n           (select COUNT(1) from familys m where m.ColumnId=@ColumnId and m.ClassID=b.ID and m.UserName not in (select UserName from weixin where Status=1)) FamilyWGZCount\r\n            from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId\r\n           )\r\n           select * from (\r\n           select * from schools_stat union all\r\n           select \r\n           -1  OrderId,\r\n           @ColumnId ColumnID,\r\n           '合计：未任课教师:'+convert(nvarchar(20),(select COUNT(1) from UserInfos b where b.ColumnId=@ColumnId and b.UserNo not in (select TeacherNo from teachers))) AreaName,\r\n           cast((select COUNT(1) from JC_ClassInfos a where a.SchoolId=@ColumnId and a.SchoolYear=@SchoolYear) as nvarchar(20)) ClassName,\r\n           (select count(1) from (select TeacherNo from teachers a group by a.TeacherNo) a) TeacherCount,\r\n           (select COUNT(1) from students) StudentCount,\r\n           (select count(1) from familys) FamilyCount,\r\n           (select count(1) from weixin a where CHARINDEX(',6,',','+RoleLevel+',')>0 and a.Status='1') TeacherGZCount,\r\n           (select count(distinct TeacherNo) from teachers a where a.TeacherNo not in (select UserName from weixin b where CHARINDEX(',6,',','+b.RoleLevel+',')>0 and b.Status='1')) TeacherWGZCount,\r\n           (select count(1) from weixin a where CHARINDEX(',8,',','+RoleLevel+',')>0 and a.Status='1') FamilyGZCount,\r\n           (select count(1) from familys a where a.UserName not in (select UserName from weixin b where CHARINDEX(',8,',','+RoleLevel+',')>0 and b.Status='1')) FamilyWGZCount\r\n           ) a order by a.OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007558 File Offset: 0x00005758
		public DataSet GetUserStatusStatBySchool(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n            declare @ColumnPath nvarchar(100)\r\n            select @ColumnPath=ColumnPath from BM_Areas where ColumnId=@ColumnId\r\n            select \r\n            a.ColumnID,a.AreaName,\r\n            (select COUNT(1) from JC_ClassInfos b where b.SchoolId=a.ColumnID) ClassName,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID) TeacherCount,\r\n            (select COUNT(1) from JC_StudentInfos b where b.ColumnId=a.ColumnID) StudentCount,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnID=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null) FamilyCount ,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1) TeacherGZCount,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID and b.UserNo not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1)) TeacherWGZCount,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1) FamilyGZCount,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnId=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null and b.UserName not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1)) FamilyWGZCount\r\n            from BM_Areas a where ColumnPath like @ColumnPath+'|%' and IsSchool=1 order by ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000075AC File Offset: 0x000057AC
		public DataSet GetTeacherStatusStatByClass(int columnId)
		{
			string text = "declare @SchoolYear nvarchar(10)\r\n           DECLARE @WRJ_Teacher INT\r\n           select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1\r\n           select @WRJ_Teacher=COUNT(1) from UserInfos b where b.ColumnId=@ColumnId and b.UserNo not in \r\n           (select TeacherNo from JC_Subjects a where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear and a.StatusCode=1);\r\n           with teachers as\r\n           (\r\n             select * from JC_Subjects a where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear and a.StatusCode=1\r\n           ),\r\n           weixin as\r\n           (\r\n             select * from WX_Users a where a.ColumnId=@ColumnId\r\n           ),\r\n           schools_stat as\r\n           (\r\n           select b.OrderId,a.ColumnID,a.AreaName,b.ClassName,b.ID as ClassId,\r\n           --教师数量\r\n           (select COUNT(1) from teachers c where c.ClassID=b.ID) TeacherCount,\r\n           --教师关注数量\r\n           (select COUNT(1) from teachers g left join weixin h on g.TeacherNo=h.UserName where CHARINDEX(',6,',','+h.RoleLevel+',')>0 and g.ClassID=b.ID and h.Status=1) TeacherGZCount,\r\n           --教师未关注数量\r\n           (select COUNT(1) from teachers g where g.ColumnId=@ColumnId and g.ClassID=b.ID and g.TeacherNo not in (select UserName from weixin h where CHARINDEX(',6,',','+h.RoleLevel+',')>0 and Status=1)) TeacherWGZCount\r\n            from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId\r\n           )\r\n           select * from (\r\n           select * from schools_stat union all\r\n           select \r\n           -1  OrderId,\r\n           @ColumnId ColumnID,\r\n           '合计：未任课教师:'+convert(nvarchar(20),@WRJ_Teacher) AreaName,\r\n           cast((select COUNT(1) from JC_ClassInfos a where a.SchoolId=@ColumnId and a.SchoolYear=@SchoolYear) as nvarchar(20)) ClassName,\r\n           '00000000-0000-0000-0000-000000000000' ClassId,\r\n           (select count(1) from (select TeacherNo from teachers a group by a.TeacherNo) a) TeacherCount,\r\n           (select count(1) from weixin a where CHARINDEX(',6,',','+RoleLevel+',')>0 and a.Status='1') TeacherGZCount,\r\n           (SELECT count(1) FROM UserInfos a WHERE a.ColumnId=@ColumnId AND a.UserNo NOT IN (SELECT UserName FROM WX_Users b WHERE CHARINDEX(',6,',','+b.RoleLevel+',')>0 AND b.[Status]=1)) TeacherWGZCount\r\n           ) a order by a.OrderId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000075F4 File Offset: 0x000057F4
		public DataSet GetTeacherStatusStatBySchool(int columnId)
		{
			string text = "            declare @ColumnPath nvarchar(100)\r\n            select @ColumnPath=ColumnPath from BM_Areas where ColumnId=@ColumnId\r\n            select \r\n            a.ColumnID,a.AreaName,\r\n            (select COUNT(1) from JC_ClassInfos b where b.SchoolId=a.ColumnID) ClassName,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID) TeacherCount,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1) TeacherGZCount,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID and b.UserNo not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1)) TeacherWGZCount\r\n            from BM_Areas a where ColumnPath like @ColumnPath+'|%' and IsSchool=1 order by ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000763C File Offset: 0x0000583C
		public DataSet GetFamilyStatusStatByClass(int columnId)
		{
			string text = "       declare @SchoolYear nvarchar(10);\r\n           select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;\r\n          with familys as\r\n           (\r\n             select a.*,b.ClassID from JC_FamilyInfos a left join JC_StudentInfos b on a.StudentId=b.ID and b.SchoolYear=@SchoolYear where a.ColumnID=@ColumnId and ISNULL(a.UserName,'')<>'' and b.ID is not null\r\n           ),\r\n           weixin as\r\n           (\r\n             select * from WX_Users a where a.ColumnId=@ColumnId\r\n           ),\r\n           schools_stat as\r\n           (\r\n           select b.OrderId,a.ColumnID,a.AreaName,b.ClassName,b.ID as ClassId,\r\n           --家长数量\r\n           (select COUNT(1) from familys e where e.ClassID=b.ID) FamilyCount,\r\n           --家长关注数量\r\n           (select COUNT(1) from familys m left join weixin n on m.UserName=n.UserName where CHARINDEX(',8,',','+RoleLevel+',')>0 and m.ClassID=b.ID and n.Status=1) FamilyGZCount,\r\n           --家长未关注数量\r\n           (select COUNT(1) from familys m where m.ColumnId=@ColumnId and m.ClassID=b.ID and m.UserName not in (select UserName from weixin where CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1)) FamilyWGZCount\r\n            from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId\r\n           )\r\n           select * from (\r\n           select * from schools_stat union all\r\n           select \r\n           -1  OrderId,\r\n           @ColumnId ColumnID,\r\n           '合计：' AreaName,\r\n           cast((select COUNT(1) from JC_ClassInfos a where a.SchoolId=@ColumnId and a.SchoolYear=@SchoolYear) as nvarchar(20)) ClassName,\r\n           '00000000-0000-0000-0000-000000000000' ClassId,\r\n           (select count(1) from familys) FamilyCount,\r\n           (select count(1) from weixin a left join familys b on a.UserId=b.UserId where b.UserId is not null and CHARINDEX(',8,',','+RoleLevel+',')>0 and a.Status='1') FamilyGZCount,\r\n           (select count(1) from familys a where a.UserName not in (select UserName from weixin b where CHARINDEX(',8,',','+RoleLevel+',')>0 and b.Status='1')) FamilyWGZCount\r\n           ) a order by a.OrderId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007684 File Offset: 0x00005884
		public DataSet GetFamilyStatusStatBySchool(int columnId)
		{
			string text = "declare @ColumnPath nvarchar(100)\r\n            select @ColumnPath=ColumnPath from BM_Areas where ColumnId=@ColumnId\r\n            select \r\n            a.ColumnID,a.AreaName,\r\n            (select COUNT(1) from JC_ClassInfos b where b.SchoolId=a.ColumnID) ClassName,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnID=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null) FamilyCount ,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1) FamilyGZCount,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnId=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null and b.UserName not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1)) FamilyWGZCount\r\n            from BM_Areas a where ColumnPath like @ColumnPath+'|%' and IsSchool=1 order by ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000076CC File Offset: 0x000058CC
		public DataSet GetStudentStatusStatByClass(int columnId)
		{
			string text = " declare @SchoolYear nvarchar(10);\r\n           select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;\r\n           with students as\r\n           (\r\n             select * from JC_StudentInfos a where a.ColumnId=@ColumnId and a.SchoolYear=@SchoolYear\r\n           ),\r\n           weixin as\r\n           (\r\n             select * from WX_Users a where a.ColumnId=@ColumnId\r\n           ),\r\n           schools_stat as\r\n           (\r\n           select b.OrderId,a.ColumnID,a.AreaName,b.ClassName,b.ID as ClassId,\r\n           --学生数量\r\n           (select COUNT(1) from students d where d.ClassID=b.ID) StudentCount,\r\n           --学生关注数量\r\n           (select COUNT(1) from students m left join weixin n on m.UserName=n.UserName where CHARINDEX(',7,',','+RoleLevel+',')>0 and m.ClassID=b.ID and n.Status=1) StudentGZCount,\r\n           --学生未关注数量\r\n           (select COUNT(1) from students m where m.ColumnId=@ColumnId and m.ClassID=b.ID and m.UserName not in (select UserName from weixin where CHARINDEX(',7,',','+RoleLevel+',')>0 and Status=1)) StudentWGZCount\r\n            from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId\r\n           )\r\n           select * from (\r\n           select * from schools_stat union all\r\n           select \r\n           -1  OrderId,\r\n           @ColumnId ColumnID,\r\n           '合计：' AreaName,\r\n           cast((select COUNT(1) from JC_ClassInfos a where a.SchoolId=@ColumnId and a.SchoolYear=@SchoolYear) as nvarchar(20)) ClassName,\r\n           '00000000-0000-0000-0000-000000000000' ClassId,\r\n           (select COUNT(1) from students) StudentCount,\r\n           (select count(1) from weixin a where CHARINDEX(',7,',','+RoleLevel+',')>0 and a.Status='1') StudentGZCount,\r\n           (select count(1) from students a where a.UserName not in (select UserName from weixin b where CHARINDEX(',7,',','+RoleLevel+',')>0 and b.Status='1')) StudentWGZCount\r\n           ) a order by a.OrderId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00007714 File Offset: 0x00005914
		public DataSet GetStudentStatusStatBySchool(int columnId)
		{
			string text = "declare @ColumnPath nvarchar(100)\r\n            select @ColumnPath=ColumnPath from BM_Areas where ColumnId=@ColumnId\r\n            select \r\n            a.ColumnID,a.AreaName,\r\n            (select COUNT(1) from JC_ClassInfos b where b.SchoolId=a.ColumnID) ClassName,\r\n            (select COUNT(1) from JC_StudentInfos b where b.ColumnId=a.ColumnID) StudentCount,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',7,',','+RoleLevel+',')>0 and Status=1) StudentGZCount,\r\n            (select COUNT(1) from JC_StudentInfos b where b.ColumnId=a.ColumnID and UserName not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',7,',','+RoleLevel+',')>0 and Status=1)) StudentWGZCount\r\n            from BM_Areas a where ColumnPath like @ColumnPath+'|%' and IsSchool=1 order by ColumnID";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000775C File Offset: 0x0000595C
		public DataSet GetTeachers(int columnId, string status, Guid classId, int pageSize, int currentPageIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			SqlParameter sqlParameter = new SqlParameter("@ColumnId", SqlDbType.Int, 4);
			sqlParameter.Value = columnId;
			SqlParameter sqlParameter2 = new SqlParameter("@StartIndex", SqlDbType.Int, 4);
			sqlParameter2.Value = (currentPageIndex - 1) * pageSize + 1;
			SqlParameter sqlParameter3 = new SqlParameter("@EndIndex", SqlDbType.Int, 4);
			sqlParameter3.Value = currentPageIndex * pageSize;
			list.Add(sqlParameter);
			list.Add(sqlParameter2);
			list.Add(sqlParameter3);
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256) ");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId ");
			bool flag = false;
			if (classId == Guid.Empty)
			{
				stringBuilder.Append("SELECT * FROM (");
				if (status == "1")
				{
					stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.UserCName) AS Row,");
					stringBuilder.Append(" @AreaName AreaName,a.UserName,a.UserCName,a.Mobile from WX_Users a  where a.ColumnId=@ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and isnull(a.Status,'')=1");
				}
				else
				{
					flag = true;
					stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.TName) AS Row,");
					stringBuilder.Append(" @AreaName AreaName,a.UserNo UserName,a.TName UserCName,a.MobilePhone Mobile from UserInfos a where a.ColumnId=@ColumnId and UserNo not in (select UserName from WX_Users where ColumnId=@ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and isnull(Status,'')=1)");
				}
				stringBuilder.Append(") TT WHERE TT.Row between @StartIndex and @EndIndex");
			}
			else
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append("declare @ClassName nvarchar(100) ");
				stringBuilder.Append("select @ClassName=ClassName from JC_ClassInfos a where a.ID=@ClassId ");
				stringBuilder.Append("SELECT * FROM (");
				stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by UserCName) AS Row,");
				stringBuilder.Append("@AreaName AreaName,@ClassName ClassName,a.TeacherNo UserName,a.TName UserCName,b.Mobile from JC_Subjects a left join WX_Users b on a.ColumnId=b.ColumnId and a.TeacherNo=b.UserName ");
				stringBuilder.Append(" where a.ColumnId=@ColumnId and a.StatusCode=1 and a.ClassID=@ClassId and a.SchoolYear=@SchoolYear ");
				if (status == "1")
				{
					stringBuilder.Append(" and isnull(b.Status,'')=1 ");
				}
				else
				{
					stringBuilder.Append(" and isnull(b.Status,'')<>1 ");
				}
				stringBuilder.Append(") TT WHERE TT.Row between @StartIndex and @EndIndex");
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
			if (flag && dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["Mobile"] = DESEncrypt.Decrypt(dataRow["Mobile"].ToString());
				}
			}
			return dataSet;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000079F0 File Offset: 0x00005BF0
		public int GetTeachersCount(int columnId, string status, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			list.Add(new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			{
				Value = columnId
			});
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256) ");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId ");
			if (classId == Guid.Empty)
			{
				stringBuilder.Append("SELECT count(1) FROM (");
				if (status == "1")
				{
					stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.UserCName) AS Row,");
					stringBuilder.Append(" @AreaName AreaName,a.UserName,a.UserCName,a.Mobile from WX_Users a  where a.ColumnId=@ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and isnull(a.Status,'')=1");
				}
				else
				{
					stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.TName) AS Row,");
					stringBuilder.Append(" @AreaName AreaName,a.UserNo UserName,a.TName UserCName,a.MobilePhone Mobile from UserInfos a where a.ColumnId=@ColumnId and UserNo not in (select UserName from WX_Users where ColumnId=@ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and isnull(Status,'')=1)");
				}
				stringBuilder.Append(") TT");
			}
			else
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append("declare @ClassName nvarchar(100) ");
				stringBuilder.Append("select @ClassName=ClassName from JC_ClassInfos a where a.ID=@ClassId ");
				stringBuilder.Append("SELECT count(1) FROM (");
				stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by UserCName) AS Row,");
				stringBuilder.Append("@AreaName AreaName,@ClassName ClassName,b.UserName,b.UserCName,b.Mobile from JC_Subjects a left join WX_Users b on a.ColumnId=b.ColumnId and a.TeacherNo=b.UserName ");
				stringBuilder.Append(" where a.ColumnId=@ColumnId and a.StatusCode=1 and a.ClassID=@ClassId ");
				if (status == "1")
				{
					stringBuilder.Append(" and isnull(b.Status,'')=1 ");
				}
				else
				{
					stringBuilder.Append(" and isnull(b.Status,'')<>1 ");
				}
				stringBuilder.Append(") TT");
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), list.ToArray(), null);
			if (single != null)
			{
				return int.Parse(single.ToString());
			}
			return 0;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00007B88 File Offset: 0x00005D88
		public DataSet GetFamilys(int columnId, string status, Guid classId, int pageSize, int currentPageIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			SqlParameter sqlParameter = new SqlParameter("@ColumnId", SqlDbType.Int, 4);
			sqlParameter.Value = columnId;
			SqlParameter sqlParameter2 = new SqlParameter("@StartIndex", SqlDbType.Int, 4);
			sqlParameter2.Value = (currentPageIndex - 1) * pageSize + 1;
			SqlParameter sqlParameter3 = new SqlParameter("@EndIndex", SqlDbType.Int, 4);
			sqlParameter3.Value = currentPageIndex * pageSize;
			list.Add(sqlParameter);
			list.Add(sqlParameter2);
			list.Add(sqlParameter3);
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256) ");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId ");
			stringBuilder.Append("SELECT * FROM (");
			stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.Name) AS Row,");
			stringBuilder.Append("@AreaName AreaName,d.ClassName,a.UserName,a.Name UserCName,c.StudentName,a.TelPhone Mobile ");
			stringBuilder.Append("from JC_FamilyInfos a left join WX_Users b on a.UserName=b.UserName and a.ColumnID=b.ColumnId ");
			stringBuilder.Append(" left join JC_StudentInfos c on a.StudentId=c.Id left join JC_ClassInfos d on c.ClassID=d.ID ");
			stringBuilder.Append(" where a.ColumnID=@ColumnId and c.SchoolYear=@SchoolYear and ISNULL(a.UserName,'')<>''");
			if (classId != Guid.Empty)
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append(" and d.ID=@ClassId ");
			}
			if (status == "1")
			{
				stringBuilder.Append(" and isnull(b.Status,'')='1' ");
			}
			else
			{
				stringBuilder.Append(" and isnull(b.Status,'')<>'1' ");
			}
			stringBuilder.Append(") TT WHERE TT.Row between @StartIndex and @EndIndex");
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007D10 File Offset: 0x00005F10
		public int GetFamilysCount(int columnId, string status, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			list.Add(new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			{
				Value = columnId
			});
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256);");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId;");
			stringBuilder.Append("SELECT count(1) FROM (");
			stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.Name) AS Row,");
			stringBuilder.Append("@AreaName AreaName,d.ClassName,a.UserName,a.Name UserCName,c.StudentName,a.TelPhone Mobile ");
			stringBuilder.Append("from JC_FamilyInfos a left join WX_Users b on a.UserName=b.UserName and a.ColumnID=b.ColumnId ");
			stringBuilder.Append(" left join JC_StudentInfos c on a.StudentId=c.Id left join JC_ClassInfos d on c.ClassID=d.ID ");
			stringBuilder.Append(" where  a.ColumnID=@ColumnId and c.SchoolYear=@SchoolYear and ISNULL(a.UserName,'')<>''");
			if (classId != Guid.Empty)
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append(" and d.ID=@ClassId ");
			}
			if (status == "1")
			{
				stringBuilder.Append(" and isnull(b.Status,'')='1' ");
			}
			else
			{
				stringBuilder.Append(" and isnull(b.Status,'')<>'1' ");
			}
			stringBuilder.Append(") TT");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), list.ToArray(), null);
			if (single != null)
			{
				return int.Parse(single.ToString());
			}
			return 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007E58 File Offset: 0x00006058
		public DataSet GetStudents(int columnId, string status, Guid classId, int pageSize, int currentPageIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			SqlParameter sqlParameter = new SqlParameter("@ColumnId", SqlDbType.Int, 4);
			sqlParameter.Value = columnId;
			SqlParameter sqlParameter2 = new SqlParameter("@StartIndex", SqlDbType.Int, 4);
			sqlParameter2.Value = (currentPageIndex - 1) * pageSize + 1;
			SqlParameter sqlParameter3 = new SqlParameter("@EndIndex", SqlDbType.Int, 4);
			sqlParameter3.Value = currentPageIndex * pageSize;
			list.Add(sqlParameter);
			list.Add(sqlParameter2);
			list.Add(sqlParameter3);
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256) ");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId ");
			stringBuilder.Append("SELECT * FROM (");
			stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.StudentName) AS Row,");
			stringBuilder.Append("@AreaName AreaName,c.ClassName,a.UserName,a.StudentName UserCName,a.TelPhone Mobile ");
			stringBuilder.Append(" from JC_StudentInfos a left join WX_Users b on a.UserName=b.UserName and a.ColumnID=b.ColumnId ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassID=c.ID ");
			stringBuilder.Append(" where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear ");
			if (classId != Guid.Empty)
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append(" and a.ClassID=@ClassId ");
			}
			if (status == "1")
			{
				stringBuilder.Append(" and isnull(b.Status,'')=1 ");
			}
			else
			{
				stringBuilder.Append(" and isnull(b.Status,'')<>1 ");
			}
			stringBuilder.Append(") TT WHERE TT.Row between @StartIndex and @EndIndex");
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007FE0 File Offset: 0x000061E0
		public int GetStudentsCount(int columnId, string status, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			list.Add(new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			{
				Value = columnId
			});
			stringBuilder.Append(" declare @SchoolYear nvarchar(10);");
			stringBuilder.Append("select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;");
			stringBuilder.Append("declare @AreaName nvarchar(256) ");
			stringBuilder.Append("select @AreaName=a.AreaName from BM_Areas a where a.ColumnID=@ColumnId ");
			stringBuilder.Append("SELECT count(1) FROM (");
			stringBuilder.Append("SELECT ROW_NUMBER() OVER (order by a.StudentName) AS Row,");
			stringBuilder.Append("@AreaName AreaName,c.ClassName,a.UserName,a.StudentName UserCName,a.TelPhone Mobile ");
			stringBuilder.Append(" from JC_StudentInfos a left join WX_Users b on a.UserName=b.UserName and a.ColumnID=b.ColumnId ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassID=c.ID ");
			stringBuilder.Append(" where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear ");
			if (classId != Guid.Empty)
			{
				list.Add(new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
				{
					Value = classId
				});
				stringBuilder.Append(" and a.ClassID=@ClassId ");
			}
			if (status == "1")
			{
				stringBuilder.Append(" and isnull(b.Status,'')=1 ");
			}
			else
			{
				stringBuilder.Append(" and isnull(b.Status,'')<>1 ");
			}
			stringBuilder.Append(") TT");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), list.ToArray(), null);
			if (single != null)
			{
				return int.Parse(single.ToString());
			}
			return 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00008128 File Offset: 0x00006328
		public WX_Users GetModel(string userName, Guid corpConfigId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel,Department,CorpConfigId from WX_Users ");
			stringBuilder.Append(" where UserName=@UserName and CorpConfigId=@CorpConfigId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NChar, 50),
				new SqlParameter("@CorpConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userName;
			array[1].Value = corpConfigId;
			new WX_Users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
