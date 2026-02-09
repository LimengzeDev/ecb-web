using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000013 RID: 19
	public class JC_ElectiveCourses : IJC_ElectiveCourses
	{
		// Token: 0x060000FF RID: 255 RVA: 0x00010B70 File Offset: 0x0000ED70
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_ElectiveCourses_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00010BD4 File Offset: 0x0000EDD4
		public bool Add(JC_ElectiveCourses model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseName", SqlDbType.NVarChar, 100),
				new SqlParameter("@CourseType", SqlDbType.NVarChar, 10),
				new SqlParameter("@TeacherId", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.NVarChar, 500),
				new SqlParameter("@MaxQuantity", SqlDbType.Int, 4),
				new SqlParameter("@MinQuantity", SqlDbType.Int, 4),
				new SqlParameter("@CourseAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@CourseTime", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsEnroll", SqlDbType.Bit, 1),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@createTime", SqlDbType.DateTime),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.CourseName;
			array[5].Value = model.CourseType;
			array[6].Value = model.TeacherId;
			array[7].Value = model.GradeId;
			array[8].Value = model.MaxQuantity;
			array[9].Value = model.MinQuantity;
			array[10].Value = model.CourseAddress;
			array[11].Value = model.CourseTime;
			array[12].Value = model.IsEnroll;
			array[13].Value = model.Remarks;
			array[14].Value = model.createTime;
			array[15].Value = model.IsRequired;
			array[16].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_ElectiveCourses_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00010E70 File Offset: 0x0000F070
		public bool Update(JC_ElectiveCourses model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseName", SqlDbType.NVarChar, 100),
				new SqlParameter("@CourseType", SqlDbType.NVarChar, 10),
				new SqlParameter("@TeacherId", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.NVarChar, 500),
				new SqlParameter("@MaxQuantity", SqlDbType.Int, 4),
				new SqlParameter("@MinQuantity", SqlDbType.Int, 4),
				new SqlParameter("@CourseAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@CourseTime", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsEnroll", SqlDbType.Bit, 1),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.CourseName;
			array[5].Value = model.CourseType;
			array[6].Value = model.TeacherId;
			array[7].Value = model.GradeId;
			array[8].Value = model.MaxQuantity;
			array[9].Value = model.MinQuantity;
			array[10].Value = model.CourseAddress;
			array[11].Value = model.CourseTime;
			array[12].Value = model.IsEnroll;
			array[13].Value = model.Remarks;
			array[14].Value = model.IsRequired;
			array[15].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_ElectiveCourses_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000110E8 File Offset: 0x0000F2E8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_ElectiveCourses_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00011148 File Offset: 0x0000F348
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ElectiveCourses ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000111A4 File Offset: 0x0000F3A4
		public JC_ElectiveCourses GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_ElectiveCourses jc_ElectiveCourses = new JC_ElectiveCourses();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_ElectiveCourses_GetModel", array, "ds", null);
			JC_ElectiveCourses result;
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

		// Token: 0x06000105 RID: 261 RVA: 0x00011240 File Offset: 0x0000F440
		public JC_ElectiveCourses DataRowToModel(DataRow row)
		{
			JC_ElectiveCourses jc_ElectiveCourses = new JC_ElectiveCourses();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_ElectiveCourses.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_ElectiveCourses.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_ElectiveCourses.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_ElectiveCourses.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["CourseName"] != null)
				{
					jc_ElectiveCourses.CourseName = row["CourseName"].ToString();
				}
				if (row["CourseType"] != null)
				{
					jc_ElectiveCourses.CourseType = row["CourseType"].ToString();
				}
				if (row["TeacherId"] != null)
				{
					jc_ElectiveCourses.TeacherId = row["TeacherId"].ToString();
				}
				if (row["GradeId"] != null)
				{
					jc_ElectiveCourses.GradeId = row["GradeId"].ToString();
				}
				if (row["MaxQuantity"] != null && row["MaxQuantity"].ToString() != "")
				{
					jc_ElectiveCourses.MaxQuantity = new int?(int.Parse(row["MaxQuantity"].ToString()));
				}
				if (row["MinQuantity"] != null && row["MinQuantity"].ToString() != "")
				{
					jc_ElectiveCourses.MinQuantity = new int?(int.Parse(row["MinQuantity"].ToString()));
				}
				if (row["CourseAddress"] != null)
				{
					jc_ElectiveCourses.CourseAddress = row["CourseAddress"].ToString();
				}
				if (row["CourseTime"] != null)
				{
					jc_ElectiveCourses.CourseTime = row["CourseTime"].ToString();
				}
				if (row["IsEnroll"] != null && row["IsEnroll"].ToString() != "")
				{
					if (row["IsEnroll"].ToString() == "1" || row["IsEnroll"].ToString().ToLower() == "true")
					{
						jc_ElectiveCourses.IsEnroll = true;
					}
					else
					{
						jc_ElectiveCourses.IsEnroll = false;
					}
				}
				if (row["Remarks"] != null)
				{
					jc_ElectiveCourses.Remarks = row["Remarks"].ToString();
				}
				if (row["createTime"] != null && row["createTime"].ToString() != "")
				{
					jc_ElectiveCourses.createTime = new DateTime?(DateTime.Parse(row["createTime"].ToString()));
				}
				if (row["IsRequired"] != null && row["IsRequired"].ToString() != "")
				{
					if (row["IsRequired"].ToString() == "1" || row["IsRequired"].ToString().ToLower() == "true")
					{
						jc_ElectiveCourses.IsRequired = true;
					}
					else
					{
						jc_ElectiveCourses.IsRequired = false;
					}
				}
				if (row["SchoolYear"] != null)
				{
					jc_ElectiveCourses.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_ElectiveCourses;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011700 File Offset: 0x0000F900
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_ElectiveCourses ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00011768 File Offset: 0x0000F968
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_ElectiveCourses ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00011814 File Offset: 0x0000FA14
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ElectiveCourses ");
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

		// Token: 0x06000109 RID: 265 RVA: 0x00011888 File Offset: 0x0000FA88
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
			stringBuilder.Append(")AS Row, T.*  from JC_ElectiveCourses T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
