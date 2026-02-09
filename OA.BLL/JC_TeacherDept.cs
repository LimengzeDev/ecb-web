using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000033 RID: 51
	public class JC_TeacherDept
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x000300B4 File Offset: 0x0002E2B4
		public JC_TeacherDept()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._YunEduConnection[0] = connectionString;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000300F4 File Offset: 0x0002E2F4
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TeacherDept_Exists", array, out num2, this._YunEduConnection);
			return num == 1;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00030144 File Offset: 0x0002E344
		public bool Add(JC_TeacherDept model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@FirstRoleCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 18)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TeacherNo;
			array[2].Value = model.DeptId;
			array[3].Value = model.FirstRoleCode;
			array[4].Value = model.LastEditDate;
			array[5].Value = Guid.NewGuid();
			array[6].Value = model.DeptPath;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TeacherDept_ADD", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0003025C File Offset: 0x0002E45C
		public bool Update(JC_TeacherDept model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@FirstRoleCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 18)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TeacherNo;
			array[2].Value = model.DeptId;
			array[3].Value = model.FirstRoleCode;
			array[4].Value = model.LastEditDate;
			array[5].Value = model.LastEditBy;
			array[6].Value = model.DeptPath;
			DbHelperSQL.RunProcedure("UP_JC_TeacherDept_Update", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00030378 File Offset: 0x0002E578
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TeacherDept_Delete", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000303CC File Offset: 0x0002E5CC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherDept ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0003041C File Offset: 0x0002E61C
		public JC_TeacherDept GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new JC_TeacherDept();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TeacherDept_GetModel", array, "ds", this._YunEduConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000304A8 File Offset: 0x0002E6A8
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
			}
			return jc_TeacherDept;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00030624 File Offset: 0x0002E824
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,DeptId,FirstRoleCode,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherDept ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00030684 File Offset: 0x0002E884
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,DeptId,FirstRoleCode,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherDept ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00030720 File Offset: 0x0002E920
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherDept ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), this._YunEduConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00030780 File Offset: 0x0002E980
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
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0003083C File Offset: 0x0002EA3C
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
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000308D4 File Offset: 0x0002EAD4
		public DataSet GetListByDeptId(string deptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.UserID,b.TName,b.MobilePhone,isnull(b.Birthday,'') Birthday FROM JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.IsDelete=0");
			stringBuilder.Append(" AND a.DeptId=" + deptId);
			stringBuilder.Append(" ORDER BY  b.TName");
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00030924 File Offset: 0x0002EB24
		public bool DeleteByTeacherNo(string teacherNo, string deptId)
		{
			string sqlstring = "delete from  JC_TeacherDept where TeacherNo='" + teacherNo + "' and DeptId=" + deptId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0003095C File Offset: 0x0002EB5C
		public DataSet GetDeptUsers(int ColumnId, string DeptPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"  select b.UserId, c.DeptName, b.TName, b.Telephone, b.MobilePhone, b.UserNo, a.OrderId from jc_teacherDept a left join userinfos b on a.teacherno= b.UserNo left join JC_Department c on a.DeptId= c.ID where schoolColumnId = '",
				ColumnId,
				"' and c.DeptPath+'|' like '",
				DeptPath,
				"|%' Order by ISNULL(a.OrderId,9999),a.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000309BC File Offset: 0x0002EBBC
		public DataSet GetTeacherDepts(string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = teacherNo;
			string sqlstring = "select b.ID,b.DeptPath,b.DeptName,a.TeacherNo from JC_TeacherDept a inner join JC_Department b on a.DeptId=b.ID where TeacherNo=@TeacherNo Order by ISNULL(a.OrderId,9999),a.OrderId";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x04000014 RID: 20
		private string[] _YunEduConnection = new string[1];
	}
}
