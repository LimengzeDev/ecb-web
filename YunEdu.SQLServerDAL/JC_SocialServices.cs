using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000028 RID: 40
	public class JC_SocialServices : IJC_SocialServices
	{
		// Token: 0x06000221 RID: 545 RVA: 0x00022624 File Offset: 0x00020824
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SocialServices_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00022688 File Offset: 0x00020888
		public bool Add(JC_SocialServices model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@Project", SqlDbType.NVarChar, 255),
				new SqlParameter("@Count", SqlDbType.NVarChar, 255),
				new SqlParameter("@Comment", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.StudentId;
			array[7].Value = model.StudentCode;
			array[8].Value = model.Project;
			array[9].Value = model.Count;
			array[10].Value = model.Comment;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SocialServices_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00022874 File Offset: 0x00020A74
		public bool Update(JC_SocialServices model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@Project", SqlDbType.NVarChar, 255),
				new SqlParameter("@Count", SqlDbType.NVarChar, 255),
				new SqlParameter("@Comment", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.StudentId;
			array[7].Value = model.StudentCode;
			array[8].Value = model.Project;
			array[9].Value = model.Count;
			array[10].Value = model.Comment;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_SocialServices_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00022A60 File Offset: 0x00020C60
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SocialServices_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00022AC0 File Offset: 0x00020CC0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SocialServices ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00022B1C File Offset: 0x00020D1C
		public JC_SocialServices GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SocialServices jc_SocialServices = new JC_SocialServices();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SocialServices_GetModel", array, "ds", null);
			JC_SocialServices result;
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

		// Token: 0x06000227 RID: 551 RVA: 0x00022BB8 File Offset: 0x00020DB8
		public JC_SocialServices DataRowToModel(DataRow row)
		{
			JC_SocialServices jc_SocialServices = new JC_SocialServices();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SocialServices.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_SocialServices.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_SocialServices.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_SocialServices.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_SocialServices.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_SocialServices.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_SocialServices.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["StudentCode"] != null)
				{
					jc_SocialServices.StudentCode = row["StudentCode"].ToString();
				}
				if (row["Project"] != null)
				{
					jc_SocialServices.Project = row["Project"].ToString();
				}
				if (row["Count"] != null)
				{
					jc_SocialServices.Count = row["Count"].ToString();
				}
				if (row["Comment"] != null)
				{
					jc_SocialServices.Comment = row["Comment"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_SocialServices.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_SocialServices;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00022EC8 File Offset: 0x000210C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_SocialServices ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00022F30 File Offset: 0x00021130
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_SocialServices ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00022FDC File Offset: 0x000211DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SocialServices ");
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

		// Token: 0x0600022B RID: 555 RVA: 0x00023050 File Offset: 0x00021250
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
			stringBuilder.Append(")AS Row, T.*  from JC_SocialServices T ");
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
