using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000012 RID: 18
	public class JC_EC_User : IJC_EC_User
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x0000FF2C File Offset: 0x0000E12C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_EC_User_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000FF90 File Offset: 0x0000E190
		public bool Add(JC_EC_User model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ElectiveCoursesId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EnrollTime", SqlDbType.DateTime),
				new SqlParameter("@Score", SqlDbType.NVarChar, 10),
				new SqlParameter("@Rank", SqlDbType.Int, 4),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@Evaluate", SqlDbType.NVarChar, 255),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ElectiveCoursesId;
			array[6].Value = model.UserId;
			array[7].Value = model.EnrollTime;
			array[8].Value = model.Score;
			array[9].Value = model.Rank;
			array[10].Value = model.Remarks;
			array[11].Value = model.Evaluate;
			array[12].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_EC_User_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000101A0 File Offset: 0x0000E3A0
		public bool Update(JC_EC_User model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ElectiveCoursesId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EnrollTime", SqlDbType.DateTime),
				new SqlParameter("@Score", SqlDbType.NVarChar, 10),
				new SqlParameter("@Rank", SqlDbType.Int, 4),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@Evaluate", SqlDbType.NVarChar, 255),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ElectiveCoursesId;
			array[6].Value = model.UserId;
			array[7].Value = model.EnrollTime;
			array[8].Value = model.Score;
			array[9].Value = model.Rank;
			array[10].Value = model.Remarks;
			array[11].Value = model.Evaluate;
			array[12].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_EC_User_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000103B0 File Offset: 0x0000E5B0
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_EC_User_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00010410 File Offset: 0x0000E610
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_EC_User ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0001046C File Offset: 0x0000E66C
		public JC_EC_User GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_EC_User jc_EC_User = new JC_EC_User();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_EC_User_GetModel", array, "ds", null);
			JC_EC_User result;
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

		// Token: 0x060000F8 RID: 248 RVA: 0x00010508 File Offset: 0x0000E708
		public JC_EC_User DataRowToModel(DataRow row)
		{
			JC_EC_User jc_EC_User = new JC_EC_User();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_EC_User.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_EC_User.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_EC_User.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_EC_User.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_EC_User.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ElectiveCoursesId"] != null && row["ElectiveCoursesId"].ToString() != "")
				{
					jc_EC_User.ElectiveCoursesId = new Guid(row["ElectiveCoursesId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_EC_User.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["EnrollTime"] != null && row["EnrollTime"].ToString() != "")
				{
					jc_EC_User.EnrollTime = new DateTime?(DateTime.Parse(row["EnrollTime"].ToString()));
				}
				if (row["Score"] != null)
				{
					jc_EC_User.Score = row["Score"].ToString();
				}
				if (row["Rank"] != null && row["Rank"].ToString() != "")
				{
					jc_EC_User.Rank = new int?(int.Parse(row["Rank"].ToString()));
				}
				if (row["Remarks"] != null)
				{
					jc_EC_User.Remarks = row["Remarks"].ToString();
				}
				if (row["Evaluate"] != null)
				{
					jc_EC_User.Evaluate = row["Evaluate"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_EC_User.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_EC_User;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00010894 File Offset: 0x0000EA94
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_EC_User ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000108FC File Offset: 0x0000EAFC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_EC_User ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000109A8 File Offset: 0x0000EBA8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_EC_User ");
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

		// Token: 0x060000FC RID: 252 RVA: 0x00010A1C File Offset: 0x0000EC1C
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
			stringBuilder.Append(")AS Row, T.*  from JC_EC_User T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		public bool Delete(Guid UserID, Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_EC_User ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where UserId = '",
				UserID,
				"' and TermId ='",
				TermID,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
