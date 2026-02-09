using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000065 RID: 101
	public class WX_Users : IWX_Users
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x0005E0FC File Offset: 0x0005C2FC
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WX_Users_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0005E160 File Offset: 0x0005C360
		public bool Add(WX_Users model)
		{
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
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50)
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
			int num;
			DbHelperSQL.RunProcedure("UP_WX_Users_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0005E314 File Offset: 0x0005C514
		public bool Update(WX_Users model)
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
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50)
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
			DbHelperSQL.RunProcedure("UP_WX_Users_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0005E4C8 File Offset: 0x0005C6C8
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WX_Users_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0005E528 File Offset: 0x0005C728
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WX_Users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0005E584 File Offset: 0x0005C784
		public WX_Users GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WX_Users wx_Users = new WX_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WX_Users_GetModel", array, "ds", null);
			WX_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0005E620 File Offset: 0x0005C820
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
			}
			return wx_Users;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0005E894 File Offset: 0x0005CA94
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel ");
			stringBuilder.Append(" FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0005E8FC File Offset: 0x0005CAFC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserName,UserCName,UserId,ColumnId,ColumnPath,Mobile,WeixinId,Avatar,Status,RoleLevel ");
			stringBuilder.Append(" FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0005E9A8 File Offset: 0x0005CBA8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WX_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0005EA1C File Offset: 0x0005CC1C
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

		// Token: 0x06000582 RID: 1410 RVA: 0x0005EAE0 File Offset: 0x0005CCE0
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
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50)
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
			DbHelperSQL.RunProcedure("UP_WX_Users_SynchroData", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0005EC94 File Offset: 0x0005CE94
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

		// Token: 0x06000584 RID: 1412 RVA: 0x0005ED5C File Offset: 0x0005CF5C
		public DataSet GetUserConcernStat(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n           declare @SchoolYear nvarchar(10);\r\n           select @SchoolYear=a.SchoolYear from JC_TermInfos a where a.SchoolColumnId=@ColumnId and a.IsCurrentTerm=1;\r\n           with teachers as\r\n           (\r\n             select * from JC_Subjects a where a.ColumnID=@ColumnId and a.SchoolYear=@SchoolYear\r\n           ),\r\n           students as\r\n           (\r\n             select * from JC_StudentInfos a where a.ColumnId=@ColumnId and a.SchoolYear=@SchoolYear\r\n           ),\r\n           familys as\r\n           (\r\n             select a.*,b.ClassID from JC_FamilyInfos a left join JC_StudentInfos b on a.StudentId=b.ID and b.SchoolYear=@SchoolYear where a.ColumnID=@ColumnId and ISNULL(a.UserName,'')<>'' and b.ID is not null\r\n           ),\r\n           weixin as\r\n           (\r\n             select * from WX_Users a where a.ColumnId=@ColumnId\r\n           ),\r\n           schools_stat as\r\n           (\r\n           select b.OrderId,a.ColumnID,a.AreaName,b.ClassName,\r\n           --教师数量\r\n           (select COUNT(1) from teachers c where c.ClassID=b.ID) TeacherCount,\r\n           --学生数量\r\n           (select COUNT(1) from students d where d.ClassID=b.ID) StudentCount,\r\n           --家长数量\r\n           (select COUNT(1) from familys e where e.ClassID=b.ID) FamilyCount,\r\n           --教师关注数量\r\n           (select COUNT(1) from teachers g left join weixin h on g.TeacherNo=h.UserName where g.ClassID=b.ID and h.Status=1) TeacherGZCount,\r\n           --教师未关注数量\r\n           (select COUNT(1) from teachers g where g.ColumnId=@ColumnId and g.ClassID=b.ID and g.TeacherNo not in (select UserName from weixin where Status=1)) TeacherWGZCount,\r\n           --家长关注数量\r\n           (select COUNT(1) from familys m left join weixin n on m.UserName=n.UserName where m.ClassID=b.ID and n.Status=1) FamilyGZCount,\r\n           --家长未关注数量\r\n           (select COUNT(1) from familys m where m.ColumnId=@ColumnId and m.ClassID=b.ID and m.UserName not in (select UserName from weixin where Status=1)) FamilyWGZCount\r\n            from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId\r\n           )\r\n           select * from (\r\n           select * from schools_stat union all\r\n           select \r\n           -1  OrderId,\r\n           @ColumnId ColumnID,\r\n           '合计：未任课教师:'+convert(nvarchar(20),(select COUNT(1) from UserInfos b where b.ColumnId=@ColumnId and b.UserNo not in (select TeacherNo from teachers))) AreaName,\r\n           cast((select COUNT(1) from BM_Areas a\r\n           left join JC_ClassInfos b on a.ColumnID=b.SchoolId and b.SchoolYear=@SchoolYear\r\n           where a.ColumnID=@ColumnId group by a.ColumnID) as nvarchar(20)) ClassName,\r\n           (select count(1) from (select TeacherNo from teachers a group by a.TeacherNo) a) TeacherCount,\r\n           (select COUNT(1) from students) StudentCount,\r\n           (select count(1) from familys) FamilyCount,\r\n           (select count(1) from weixin a where CHARINDEX(',6,',','+RoleLevel+',')>0 and a.Status='1') TeacherGZCount,\r\n           (select count(distinct TeacherNo) from teachers a where a.TeacherNo not in (select UserName from weixin b where CHARINDEX(',6,',','+b.RoleLevel+',')>0 and b.Status='1')) TeacherWGZCount,\r\n           (select count(1) from weixin a where CHARINDEX(',8,',','+RoleLevel+',')>0 and a.Status='1') FamilyGZCount,\r\n           (select count(1) from familys a where a.UserName not in (select UserName from weixin b where CHARINDEX(',8,',','+RoleLevel+',')>0 and b.Status='1')) FamilyWGZCount\r\n           ) a order by a.OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0005EDB4 File Offset: 0x0005CFB4
		public DataSet GetSchoolsStat(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n            declare @ColumnPath nvarchar(100)\r\n            select @ColumnPath=ColumnPath from BM_Areas where ColumnId=@ColumnId\r\n            select \r\n            a.ColumnID,a.AreaName,\r\n            (select COUNT(1) from JC_ClassInfos b where b.SchoolId=a.ColumnID) ClassName,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID) TeacherCount,\r\n            (select COUNT(1) from JC_StudentInfos b where b.ColumnId=a.ColumnID) StudentCount,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnID=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null) FamilyCount ,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1) TeacherGZCount,\r\n            (select COUNT(1) from UserInfos b where b.ColumnId=a.ColumnID and b.UserNo not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',6,',','+RoleLevel+',')>0 and Status=1)) TeacherWGZCount,\r\n            (select COUNT(1) from WX_Users b where b.ColumnId=a.ColumnID and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1) FamilyGZCount,\r\n            (select COUNT(1) from JC_FamilyInfos b left join JC_StudentInfos c on b.StudentId=c.ID where b.ColumnId=a.ColumnID and ISNULL(b.UserName,'')<>'' and c.ID is not null and b.UserName not in (select UserName from WX_Users where ColumnId=a.ColumnId and CHARINDEX(',8,',','+RoleLevel+',')>0 and Status=1)) FamilyWGZCount\r\n            from BM_Areas a where ColumnPath like @ColumnPath+'|%' and IsSchool=1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
