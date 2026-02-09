using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000058 RID: 88
	public class JC_TeacherDept
	{
		// Token: 0x060005ED RID: 1517 RVA: 0x00059EE0 File Offset: 0x000580E0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TeacherDept_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00059F44 File Offset: 0x00058144
		public bool Add(JC_TeacherDept model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_TeacherDept]");
			stringBuilder.AppendLine("([ID],[TeacherNo],[DeptId],[FirstRoleCode],[LastEditDate],[LastEditBy],[DeptPath],[SchoolColumnID],[SchoolColumnPath],OrderId)");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"VALUES(NEWID(),'",
				model.TeacherNo,
				"','",
				model.DeptId,
				"','",
				model.FirstRoleCode,
				"','",
				model.LastEditDate,
				"','",
				model.LastEditBy,
				"','",
				model.DeptPath,
				"',",
				model.SchoolColumnID,
				",'",
				model.SchoolColumnPath,
				"',",
				model.OrderId,
				")"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0005A070 File Offset: 0x00058270
		public bool Update(JC_TeacherDept model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_TeacherDept]");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"SET [TeacherNo] = '",
				model.TeacherNo,
				"',[DeptId] = ",
				model.DeptId,
				",[FirstRoleCode] = '",
				model.FirstRoleCode,
				"',[LastEditDate] = '",
				model.LastEditDate,
				"',[LastEditBy] = '",
				model.LastEditBy,
				"',[DeptPath] = '",
				model.DeptPath,
				"',[SchoolColumnID] = ",
				model.SchoolColumnID,
				",[SchoolColumnPath] = '",
				model.SchoolColumnPath,
				"',[OrderId] = '",
				model.OrderId,
				"'"
			}));
			stringBuilder.AppendLine("WHERE ID='" + model.ID + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0005A1B0 File Offset: 0x000583B0
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TeacherDept_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0005A210 File Offset: 0x00058410
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherDept ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0005A26C File Offset: 0x0005846C
		public JC_TeacherDept GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherDept jc_TeacherDept = new JC_TeacherDept();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TeacherDept_GetModel", array, "ds", null);
			JC_TeacherDept result;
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

		// Token: 0x060005F3 RID: 1523 RVA: 0x0005A308 File Offset: 0x00058508
		public JC_TeacherDept DataRowToModel(DataRow row)
		{
			JC_TeacherDept jc_TeacherDept = new JC_TeacherDept();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TeacherDept.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					jc_TeacherDept.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					jc_TeacherDept.DeptId = new int?(int.Parse(row["DeptId"].ToString()));
				}
				if (row["FirstRoleCode"] != null)
				{
					jc_TeacherDept.FirstRoleCode = row["FirstRoleCode"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_TeacherDept.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_TeacherDept.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_TeacherDept.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_TeacherDept.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					jc_TeacherDept.DeptPath = row["DeptPath"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jc_TeacherDept.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return jc_TeacherDept;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0005A5CC File Offset: 0x000587CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TeacherDept ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0005A634 File Offset: 0x00058834
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TeacherDept ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0005A6E0 File Offset: 0x000588E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherDept ");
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

		// Token: 0x060005F7 RID: 1527 RVA: 0x0005A754 File Offset: 0x00058954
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherDept T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0005A818 File Offset: 0x00058A18
		public DataSet GetListByDeptId(string deptId, string month, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.UserID,b.TName,b.MobilePhone,isnull(b.Birthday,'') Birthday FROM JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.IsDelete=0");
			stringBuilder.Append(" AND a.DeptId=" + deptId);
			if (!month.Equals(""))
			{
				stringBuilder.Append(string.Format(" AND charindex('-{0}-',b.Birthday)>0", month.Trim()));
			}
			if (!name.Equals(""))
			{
				stringBuilder.Append(string.Format(" AND b.TName like '%{0}%'", name.Trim()));
			}
			stringBuilder.Append(" ORDER BY\r\n       MONTH(\r\n           CASE \r\n                WHEN ISDATE(b.Birthday) = 1 THEN b.Birthday\r\n                ELSE '9999-12-30'\r\n           END\r\n       ),\r\n       DAY(\r\n           CASE \r\n                WHEN ISDATE(b.Birthday) = 1 THEN b.Birthday\r\n                ELSE '9999-12-30'\r\n           END\r\n       )");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0005A8B8 File Offset: 0x00058AB8
		public DataSet GetListByDeptId(string deptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.OrderId,b.UserID,b.TName,b.MobilePhone,isnull(b.Birthday,'') Birthday FROM JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.IsDelete=0");
			stringBuilder.Append(" AND a.DeptId=" + deptId);
			stringBuilder.Append(" ORDER BY  ISNULL(a.OrderId,9999),a.OrderId,b.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0005A908 File Offset: 0x00058B08
		public bool DeleteByTeacherNo(string teacherNo, string deptId)
		{
			string sqlstring = "delete from  JC_TeacherDept where TeacherNo='" + teacherNo + "' and DeptId=" + deptId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return num > 0;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0005A948 File Offset: 0x00058B48
		public DataSet GetUserInfos(int columnId, int deptId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@deptId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = deptId;
			string sqlstring = "select b.UserId,c.DeptName,b.TName,b.Telephone,b.MobilePhone,b.UserNo,a.OrderId,d.Photo from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID left join aspnet_Membership d on b.UserId=d.UserId where schoolColumnId=@ColumnId and a.deptId=@deptId Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0005A9B4 File Offset: 0x00058BB4
		public DataSet GetUserInfos(int columnId, string keyword)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 20)
			};
			array[0].Value = columnId;
			array[1].Value = keyword;
			string sqlstring = "select b.UserId,c.DeptName,b.TName,b.Telephone,b.MobilePhone,a.OrderId from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where schoolColumnId=@ColumnId and b.TName like @keyword+'%' Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0005AA1C File Offset: 0x00058C1C
		public DataSet GetDeptUsers(int columnId, string deptPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = columnId;
			array[1].Value = deptPath;
			string sqlstring = "select b.UserId,c.DeptName,b.TName,b.Telephone,b.MobilePhone,b.UserNo,a.OrderId from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where schoolColumnId=@ColumnId and c.DeptPath+'|' like @DeptPath+'|%' Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0005AA88 File Offset: 0x00058C88
		public DataSet GetUserInfosBySchoolId(int schoolId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = schoolId;
			string sqlstring = "select b.UserId,c.DeptName,b.TName,b.Telephone,b.MobilePhone,b.UserNo from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where c.ColumnId=@ColumnId Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0005AAD4 File Offset: 0x00058CD4
		public DataSet GetTeacherBySchoolId(int schoolId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = schoolId;
			string sqlstring = "select distinct b.UserId,b.TName,b.MobilePhone from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where c.ColumnId=@ColumnId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0005AB20 File Offset: 0x00058D20
		public DataSet GetTeacherDepts(string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = teacherNo;
			string sqlstring = "select b.ID,b.DeptName,a.TeacherNo from JC_TeacherDept a inner join JC_Department b on a.DeptId=b.ID where TeacherNo=@TeacherNo Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0005AB6C File Offset: 0x00058D6C
		public DataSet GetOrgUserInfos(string where)
		{
			string text = "select b.UserId,c.DeptName,b.TName,b.MobilePhone Phone,b.UserNo UserName from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where b.IsOrg=1";
			if (!string.IsNullOrEmpty(where))
			{
				text = text + " and " + where;
			}
			return DbHelperSQL.Query(text, null);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0005ABA8 File Offset: 0x00058DA8
		public DataSet GetContactList(string ColumnId, string keyword, string DeptPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.UserID,a.UserNo,a.TName,a.Birthday,d.Photo,a.IdCard,d.MobilePhone,a.Email,a.UserQQ,a.UserTypeName,isnull(c.DeptPath,'0') as DeptPath,isnull(c.DeptName,'其他') as DeptName, ");
			stringBuilder.Append(" case when c.DeptPath is null then 0 when c.DeptPath is not null then 1 end as type ,case when a.UserTypeID =2 then 4 when (a.UserTypeID =3 AND a.UserTypeName !='无'AND a.UserTypeName !='其他') then 5 when (a.UserTypeID =1 and  a.UserTypeName !='普通教师' AND a.UserTypeName !='') then 6 when a.UserTypeID=0 then 99 when ((a.UserTypeID=1 OR a.UserTypeID=3)  and (a.UserTypeName='普通教师' or a.UserTypeName ='' or a.UserTypeName ='无'OR  a.UserTypeName ='其他')) then 9 end as sort  from UserInfos a ");
			stringBuilder.Append(" left join JC_TeacherDept b on a.UserNo=b.TeacherNo left join JC_Department c on c.ParentId=0 and charindex(c.DeptPath,b.DeptPath)>0 and c.ColumnId=" + ColumnId + " ");
			stringBuilder.Append(" left join aspnet_Membership d on d.UserId=a.UserID ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where a.ColumnId=",
				ColumnId,
				" and c.DeptPath",
				DeptPath,
				" "
			}));
			stringBuilder.Append(" and TName like '%" + keyword + "%'");
			stringBuilder.Append(" order by sort,UserTypeName desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
