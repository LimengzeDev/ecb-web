using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000035 RID: 53
	public class JC_TeacherDept : IJC_TeacherDept
	{
		// Token: 0x060002DA RID: 730 RVA: 0x0002FA44 File Offset: 0x0002DC44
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

		// Token: 0x060002DB RID: 731 RVA: 0x0002FAA8 File Offset: 0x0002DCA8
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

		// Token: 0x060002DC RID: 732 RVA: 0x0002FBD4 File Offset: 0x0002DDD4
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

		// Token: 0x060002DD RID: 733 RVA: 0x0002FD14 File Offset: 0x0002DF14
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

		// Token: 0x060002DE RID: 734 RVA: 0x0002FD74 File Offset: 0x0002DF74
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherDept ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0002FDD0 File Offset: 0x0002DFD0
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

		// Token: 0x060002E0 RID: 736 RVA: 0x0002FE6C File Offset: 0x0002E06C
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

		// Token: 0x060002E1 RID: 737 RVA: 0x00030130 File Offset: 0x0002E330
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

		// Token: 0x060002E2 RID: 738 RVA: 0x00030198 File Offset: 0x0002E398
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

		// Token: 0x060002E3 RID: 739 RVA: 0x00030244 File Offset: 0x0002E444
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

		// Token: 0x060002E4 RID: 740 RVA: 0x000302B8 File Offset: 0x0002E4B8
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

		// Token: 0x060002E5 RID: 741 RVA: 0x0003037C File Offset: 0x0002E57C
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

		// Token: 0x060002E6 RID: 742 RVA: 0x0003041C File Offset: 0x0002E61C
		public DataSet GetListByDeptId(string deptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.OrderId,b.UserID,b.TName,b.MobilePhone,isnull(b.Birthday,'') Birthday FROM JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.IsDelete=0");
			stringBuilder.Append(" AND a.DeptId=" + deptId);
			stringBuilder.Append(" ORDER BY  ISNULL(a.OrderId,9999),a.OrderId,b.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0003046C File Offset: 0x0002E66C
		public DataSet GetListByDeptId(string deptId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.OrderId,b.UserID,b.TName,b.MobilePhone,isnull(b.Birthday,'') Birthday FROM JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.IsDelete=0");
			stringBuilder.Append("AND b.TName like '%" + name + "%' AND a.DeptId=" + deptId);
			stringBuilder.Append(" ORDER BY  ISNULL(a.OrderId,9999),a.OrderId,b.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000304C0 File Offset: 0x0002E6C0
		public bool DeleteByTeacherNo(string teacherNo, string deptId)
		{
			string sqlstring = "delete from  JC_TeacherDept where TeacherNo='" + teacherNo + "' and DeptId=" + deptId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return num > 0;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00030500 File Offset: 0x0002E700
		public DataSet GetUserInfos(int columnId, int deptId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@deptId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = deptId;
			string sqlstring = "select b.UserId,c.DeptName,b.TName,b.Telephone,b.MobilePhone,b.UserNo,a.OrderId from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where schoolColumnId=@ColumnId and a.deptId=@deptId Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0003056C File Offset: 0x0002E76C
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

		// Token: 0x060002EB RID: 747 RVA: 0x000305D4 File Offset: 0x0002E7D4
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

		// Token: 0x060002EC RID: 748 RVA: 0x00030640 File Offset: 0x0002E840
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

		// Token: 0x060002ED RID: 749 RVA: 0x0003068C File Offset: 0x0002E88C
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

		// Token: 0x060002EE RID: 750 RVA: 0x000306D8 File Offset: 0x0002E8D8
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

		// Token: 0x060002EF RID: 751 RVA: 0x00030724 File Offset: 0x0002E924
		public DataSet GetOrgUserInfos(string where)
		{
			string text = "select b.UserId,c.DeptName,b.TName,b.MobilePhone Phone,b.UserNo UserName from jc_teacherDept a left join userinfos b on a.teacherno=b.UserNo left join JC_Department c on a.DeptId=c.ID where b.IsOrg=1";
			if (!string.IsNullOrEmpty(where))
			{
				text = text + " and " + where;
			}
			return DbHelperSQL.Query(text, null);
		}
	}
}
