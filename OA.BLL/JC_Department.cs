using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000030 RID: 48
	public class JC_Department
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0002D298 File Offset: 0x0002B498
		public JC_Department()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._YunEduConnection[0] = connectionString;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0002D2D8 File Offset: 0x0002B4D8
		public bool Exists(int ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Department_Exists", array, out num2, this._YunEduConnection);
			return num == 1;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0002D328 File Offset: 0x0002B528
		public bool Add(JC_Department model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeptDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChildsNum", SqlDbType.Int, 4)
			};
			array[0].Value = model.DeptName;
			array[1].Value = model.ParentId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.Columnpath;
			array[4].Value = model.DeptPhone;
			array[5].Value = model.DeptDesc;
			array[6].Value = model.ChildsNum;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Department_ADD", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0002D43C File Offset: 0x0002B63C
		public bool Update(JC_Department model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeptDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChildsNum", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.DeptName;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.Columnpath;
			array[5].Value = model.DeptPhone;
			array[6].Value = model.DeptDesc;
			array[7].Value = model.ChildsNum;
			DbHelperSQL.RunProcedure("UP_JC_Department_Update", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0002D574 File Offset: 0x0002B774
		public bool Delete(int ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Department_Delete", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0002D5C4 File Offset: 0x0002B7C4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Department ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0002D614 File Offset: 0x0002B814
		public JC_Department GetModel(int ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			new JC_Department();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Department_GetModel", array, "ds", this._YunEduConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0002D69C File Offset: 0x0002B89C
		public JC_Department DataRowToModel(DataRow row)
		{
			JC_Department jc_Department = new JC_Department();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Department.ID = int.Parse(row["ID"].ToString());
				}
				if (row["DeptName"] != null)
				{
					jc_Department.DeptName = row["DeptName"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					jc_Department.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Department.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					jc_Department.Columnpath = row["Columnpath"].ToString();
				}
				if (row["DeptPhone"] != null)
				{
					jc_Department.DeptPhone = row["DeptPhone"].ToString();
				}
				if (row["DeptDesc"] != null)
				{
					jc_Department.DeptDesc = row["DeptDesc"].ToString();
				}
				if (row["ChildsNum"] != null && row["ChildsNum"].ToString() != "")
				{
					jc_Department.ChildsNum = new int?(int.Parse(row["ChildsNum"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jc_Department.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["DeptDepth"] != null && row["DeptDepth"].ToString() != "")
				{
					jc_Department.DeptDepth = new int?(int.Parse(row["DeptDepth"].ToString()));
				}
				if (row["DeptPath"] != null && row["DeptPath"].ToString() != "")
				{
					jc_Department.DeptPath = row["DeptPath"].ToString();
				}
			}
			return jc_Department;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0002D934 File Offset: 0x0002BB34
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,DeptName,ParentId,ColumnId,Columnpath,DeptPhone,DeptDesc,ChildsNum,OrderId,DeptDepth,DeptPath ");
			stringBuilder.Append(" FROM JC_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0002D994 File Offset: 0x0002BB94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,DeptName,ParentId,ColumnId,Columnpath,DeptPhone,DeptDesc,ChildsNum,OrderId,DeptDepth,DeptPath ");
			stringBuilder.Append(" FROM JC_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0002DA30 File Offset: 0x0002BC30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Department ");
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

		// Token: 0x06000273 RID: 627 RVA: 0x0002DA90 File Offset: 0x0002BC90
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
			stringBuilder.Append(")AS Row, T.*  from JC_Department T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0002DB4C File Offset: 0x0002BD4C
		public List<JC_Department> GetModelByUserId(Guid userId)
		{
			List<JC_Department> list = new List<JC_Department>();
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			stringBuilder.Append("SELECT * FROM JC_Department WHERE id IN (");
			stringBuilder.Append("SELECT ISNULL(deptid,'') deptid FROM BM_Areas WHERE userid=@UserId");
			stringBuilder.Append(" UNION ");
			stringBuilder.Append("SELECT ISNULL(a.deptid,'') deptid FROM JC_TeacherDept a inner JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.userid=@UserId");
			stringBuilder.Append(")");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, this._YunEduConnection);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					JC_Department item = this.DataRowToModel(row);
					list.Add(item);
				}
				return list;
			}
			return null;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0002DC7C File Offset: 0x0002BE7C
		public DataSet GetDeptList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,DeptName,OrderId");
			stringBuilder.Append(" from JC_Department");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0002DCDC File Offset: 0x0002BEDC
		public DataSet GetDeptList(string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,DeptName,OrderId,DeptDepth,ParentId");
			stringBuilder.Append(" from JC_Department");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" ORDER BY  " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x04000011 RID: 17
		private string[] _YunEduConnection = new string[1];
	}
}
